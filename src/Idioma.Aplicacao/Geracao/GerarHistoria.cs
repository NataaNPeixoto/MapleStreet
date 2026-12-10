using System.Text.Json;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Dominio.Progresso;
using Microsoft.Extensions.Logging;

namespace Idioma.Aplicacao.Geracao;

/// Gera uma história nova com a IA (spec §7): até 3 tentativas de gerar, ler, validar e revisar.
/// Cada tentativa vira um `RegistroDeGeracao`; a aprovada é salva `Pronta` para o usuário.
/// Se todas falharem, nada muda para o usuário: a história-base continua valendo.
/// O pedido leva as palavras que o usuário mais erra (`SelecionarPalavrasDeReforco`) e é escrito para o degrau em jogo
/// do usuário no lugar (meta, situações, vocabulário e limite de palavras do degrau; ver `ProgressoDoTema.EmJogo`),
/// com as regras do nível do lugar (`Nivel.RegrasParaHistorias`) no pedido e no validador.
/// A história é escrita para o protagonista da conta (ADR 021): o outro protagonista sai do elenco do pedido e o validador
/// reprova uma história que o cite.
public sealed class GerarHistoria(
    IRepositorioDeUsuarios usuarios,
    IRepositorioDeGeracao repositorio,
    IRepositorioDePalavras palavras,
    IRepositorioDeTentativas tentativas,
    IGeradorDeHistorias gerador,
    IRevisorDeHistorias revisor,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    AcessoAoNivel acessoAoNivel,
    TimeProvider relogio,
    ILogger<GerarHistoria> log)
{
    public const int MaximoDeTentativas = 3;
    public const int QuantidadeDeSituacoesRecentes = 5;

    /// Lança `ErroDeValidacao` se o tema não existir, `NivelNaoAlcancado` se o lugar for de um nível acima do atual
    /// e `GeracaoIndisponivel` se a IA não responder
    /// (nesse caso, sem novas tentativas; os registros feitos até ali são gravados).
    /// Uma exceção inesperada numa tentativa também é registrada e gravada antes de ser repassada;
    /// o cancelamento pelo chamador grava só as tentativas concluídas.
    public async Task<ResultadoDaGeracaoDto> Executar(int usuarioId, string codigoDoTema, CancellationToken cancelamento = default)
    {
        var tema = await repositorio.ObterTemaParaGeracao(codigoDoTema, cancelamento)
                   ?? throw new ErroDeValidacao($"O tema '{codigoDoTema}' não existe.");
        await acessoAoNivel.Garantir(usuarioId, tema, cancelamento);
        var situacoesRecentes = await repositorio.SituacoesRecentes(usuarioId, tema.Id, QuantidadeDeSituacoesRecentes, cancelamento);
        var palavrasDeReforco = SelecionarPalavrasDeReforco.Selecionar(await palavras.ListarDoUsuario(usuarioId, cancelamento));
        var degrau = await DegrauEmJogo(usuarioId, tema, cancelamento);
        var protagonistaId = (await usuarios.ObterComNivelAtual(usuarioId, cancelamento))?.ProtagonistaId ?? Usuario.ProtagonistaPadraoId;
        var pedido = MontarPedido(tema, degrau, protagonistaId, situacoesRecentes, palavrasDeReforco);
        log.LogInformation("Gerando uma história de '{Tema}' (degrau {Degrau}) para o usuário {UsuarioId}; palavras de reforço: {Palavras}.",
            codigoDoTema, degrau.Ordem, usuarioId, palavrasDeReforco.Count == 0 ? "nenhuma" : string.Join(", ", palavrasDeReforco));
        var contexto = new ContextoDaValidacao(
            pedido.Participantes.Select(p => p.Codigo).ToList(),
            pedido.Participantes.Single(p => p.Protagonista).Codigo,
            pedido.PalavrasDeReforco,
            degrau.MaximoDePalavrasPorFrase,
            pedido.Regras,
            OutrosProtagonistas: tema.Personagens
                .Where(p => p.Protagonista && p.PersonagemId != protagonistaId)
                .Select(p => p.Personagem!.Nome)
                .ToList());

        var errosDoResultado = new List<string>();
        for (var numero = 1; numero <= MaximoDeTentativas; numero++)
        {
            var inicio = relogio.GetTimestamp();
            Avaliacao avaliacao;
            try
            {
                avaliacao = await Tentar(pedido, contexto, cancelamento);
            }
            catch (GeracaoIndisponivel erro)
            {
                repositorio.Adicionar(CriarRegistro(tema.Id, usuarioId, numero, inicio, sucesso: false, [$"Geração indisponível: {erro.Message}"]));
                await unidadeDeTrabalho.Salvar(cancelamento);
                throw;
            }
            catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
            {
                // A API está parando: a tentativa em andamento não vira registro (ficaria pela metade);
                // as concluídas são gravadas mesmo assim, sem o token já cancelado.
                await unidadeDeTrabalho.Salvar(CancellationToken.None);
                throw;
            }
            catch (Exception erro)
            {
                repositorio.Adicionar(CriarRegistro(tema.Id, usuarioId, numero, inicio, sucesso: false, [$"Erro inesperado ({erro.GetType().Name}): {erro.Message}"]));
                await unidadeDeTrabalho.Salvar(cancelamento);
                throw;
            }

            var registro = CriarRegistro(tema.Id, usuarioId, numero, inicio, avaliacao.Aprovada, [.. avaliacao.Erros, .. avaliacao.Sugestoes]);
            repositorio.Adicionar(registro);

            if (avaliacao.Aprovada)
            {
                var historia = new Historia
                {
                    TemaId = tema.Id,
                    DegrauId = degrau.Id,
                    UsuarioId = usuarioId,
                    ProtagonistaId = protagonistaId,
                    Origem = OrigemDaHistoria.Gerada,
                    Situacao = SituacaoDaHistoria.Pronta,
                    Titulo = avaliacao.Conteudo!.TituloPt,
                    Conteudo = SerializacaoDaHistoria.Escrever(avaliacao.Conteudo),
                    CriadaEm = relogio.GetUtcNow().UtcDateTime,
                };
                registro.Historia = historia;
                repositorio.AdicionarHistoria(historia);
                await unidadeDeTrabalho.Salvar(cancelamento);
                return new ResultadoDaGeracaoDto(true, historia.Id, numero, errosDoResultado);
            }

            errosDoResultado.AddRange(avaliacao.Erros.Select(erro => $"Tentativa {numero}: {erro}"));
            pedido = pedido with { ErrosDaTentativaAnterior = avaliacao.Erros };
        }

        await unidadeDeTrabalho.Salvar(cancelamento);
        return new ResultadoDaGeracaoDto(false, null, MaximoDeTentativas, errosDoResultado);
    }

    private sealed record Avaliacao(ConteudoDaHistoria? Conteudo, IReadOnlyList<string> Erros, IReadOnlyList<string> Sugestoes)
    {
        public bool Aprovada => Conteudo is not null && Erros.Count == 0;
    }

    /// Uma tentativa: gerar → ler → validar → revisar. Para no primeiro passo que reprova.
    private async Task<Avaliacao> Tentar(PedidoDeGeracao pedido, ContextoDaValidacao contexto, CancellationToken cancelamento)
    {
        ConteudoDaHistoria conteudo;
        try
        {
            conteudo = SerializacaoDaHistoria.Ler(await gerador.Gerar(pedido, cancelamento));
        }
        catch (JsonException erro)
        {
            return new Avaliacao(null, [$"JSON inválido: {erro.Message}"], []);
        }
        catch (InvalidOperationException erro)
        {
            // Resposta bloqueada ou sem conteúdo: a próxima tentativa pode dar certo.
            return new Avaliacao(null, [$"Resposta da IA recusada: {erro.Message}"], []);
        }

        var errosDaValidacao = ValidadorDeHistoria.Validar(conteudo, contexto);
        if (errosDaValidacao.Count > 0)
        {
            return new Avaliacao(conteudo, errosDaValidacao, []);
        }

        IReadOnlyList<ProblemaDeRevisao> problemas;
        try
        {
            problemas = await revisor.Revisar(conteudo, pedido, cancelamento);
        }
        catch (InvalidOperationException erro)
        {
            return new Avaliacao(conteudo, [$"Revisão recusada pela IA: {erro.Message}"], []);
        }

        var erros = problemas
            .Where(p => p.Gravidade != ProblemaDeRevisao.Sugestao)
            .Select(p => $"Revisor: {p.Descricao}")
            .ToList();
        var sugestoes = problemas
            .Where(p => p.Gravidade == ProblemaDeRevisao.Sugestao)
            .Select(p => $"Sugestão: {p.Descricao}")
            .ToList();
        return new Avaliacao(conteudo, erros, sugestoes);
    }

    private RegistroDeGeracao CriarRegistro(int temaId, int usuarioId, int numero, long inicio, bool sucesso, IReadOnlyList<string> erros)
    {
        var texto = string.Join('\n', erros);
        return new RegistroDeGeracao
        {
            TemaId = temaId,
            UsuarioId = usuarioId,
            NumeroDaTentativa = numero,
            Sucesso = sucesso,
            Erros = texto.Length > RegistroDeGeracao.TamanhoMaximoDosErros ? texto[..RegistroDeGeracao.TamanhoMaximoDosErros] : texto,
            DuracaoEmMs = (int)relogio.GetElapsedTime(inicio).TotalMilliseconds,
            CriadoEm = relogio.GetUtcNow().UtcDateTime,
        };
    }

    /// O degrau atual do usuário no lugar ou, com o lugar concluído, o último.
    private async Task<Degrau> DegrauEmJogo(int usuarioId, Tema tema, CancellationToken cancelamento)
    {
        var doTema = (await tentativas.ListarDoUsuario(usuarioId, cancelamento)).Where(t => t.Historia?.TemaId == tema.Id);
        return RegrasDeProgresso.CalcularProgressoDoTema(tema.Degraus, doTema).EmJogo?.Degrau
               ?? throw new InvalidOperationException($"O tema '{tema.Codigo}' não tem degraus.");
    }

    private static PedidoDeGeracao MontarPedido(
        Tema tema, Degrau degrau, int protagonistaId, IReadOnlyList<string> situacoesRecentes, IReadOnlyList<string> palavrasDeReforco)
    {
        var nivel = tema.Nivel ?? throw new InvalidOperationException("O tema precisa vir com o nível carregado.");
        var participantes = tema.Personagens
            .Where(p => !p.Protagonista || p.PersonagemId == protagonistaId)
            .OrderByDescending(p => p.Protagonista)
            .ThenBy(p => p.Personagem!.Nome)
            .Select(p => new ParticipanteDoPedido(p.Personagem!.Codigo, p.Personagem.Nome, p.Personagem.Personalidade, p.Personagem.JeitoDeFalar, p.Protagonista, p.Personagem.Genero))
            .ToList();
        if (participantes.Count(p => p.Protagonista) != 1)
        {
            throw new InvalidOperationException($"O tema '{tema.Codigo}' não tem o protagonista {protagonistaId} da conta.");
        }

        return new PedidoDeGeracao(
            nivel.Codigo,
            nivel.Regras,
            tema.Nome,
            tema.Cenario,
            new DegrauDoPedido(degrau.Ordem, tema.Degraus.Count, degrau.Nome, degrau.MetaDeLinguagem, degrau.MaximoDePalavrasPorFrase),
            Linhas(degrau.Situacoes),
            Linhas(degrau.VocabularioAlvo),
            participantes,
            situacoesRecentes,
            palavrasDeReforco,
            ErrosDaTentativaAnterior: [],
            nivel.RegrasParaHistorias());
    }

    private static IReadOnlyList<string> Linhas(string texto)
        => texto.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
