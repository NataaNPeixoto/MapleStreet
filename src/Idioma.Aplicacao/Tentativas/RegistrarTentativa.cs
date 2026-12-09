using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Tentativas;

/// Registra uma história jogada até o fim: confere as respostas, calcula o XP, atualiza as palavras do usuário
/// e, se era uma história gerada ainda não jogada, a marca como `Jogada` (sai da fila da próxima história).
/// Por fim, pede a reposição da reserva do tema (a próxima história gerada, em segundo plano).
/// Uma história de um lugar de nível ainda não alcançado lança `NivelNaoAlcancado`.
public sealed class RegistrarTentativa(
    IRepositorioDeHistorias historias,
    IRepositorioDeTentativas tentativas,
    IRepositorioDePalavras palavras,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    IFilaDeReserva filaDeReserva,
    AcessoAoNivel acessoAoNivel,
    TimeProvider relogio)
{
    /// Nulo se a história não existir ou não for acessível ao usuário.
    public async Task<ResultadoDaTentativaDto?> Executar(int usuarioId, int historiaId, NovaTentativaDto nova, CancellationToken cancelamento = default)
    {
        var historia = await historias.ObterPorId(historiaId, cancelamento);
        if (historia is null || (historia.UsuarioId is not null && historia.UsuarioId != usuarioId))
        {
            return null;
        }

        if (historia.Tema is not null)
        {
            await acessoAoNivel.Garantir(usuarioId, historia.Tema, cancelamento);
        }

        var conteudo = SerializacaoDaHistoria.Ler(historia.Conteudo);
        var interacoes = conteudo.Passos
            .Select((passo, indice) => (passo, indice))
            .Where(item => VerificadorDeRespostas.EhInteracao(item.passo))
            .ToList();
        ValidarRespostas(nova.Respostas, interacoes);

        // Lidas antes de gravar: a consulta não vê a tentativa nova, e o progresso "antes" é este.
        var anteriores = await tentativas.ListarDoUsuario(usuarioId, cancelamento);

        var agora = relogio.GetUtcNow().UtcDateTime;
        var respostas = interacoes.Select(interacao =>
        {
            var enviada = nova.Respostas.Single(r => r.IndiceDoPasso == interacao.indice);
            return new RespostaDaTentativa
            {
                IndiceDoPasso = interacao.indice,
                RespostaDada = enviada.Opcao?.ToString() ?? enviada.Texto ?? "",
                Correta = VerificadorDeRespostas.EstaCorreta(interacao.passo, new RespostaDada(enviada.Opcao, enviada.Texto)),
            };
        }).ToList();

        var acertos = respostas.Count(r => r.Correta);
        var tentativa = new Tentativa
        {
            UsuarioId = usuarioId,
            HistoriaId = historia.Id,
            IniciadaEm = EmUtc(nova.IniciadaEm),
            ConcluidaEm = agora,
            Acertos = acertos,
            TotalDeInteracoes = respostas.Count,
            XpGanho = RegrasDeProgresso.CalcularXp(acertos),
            Respostas = respostas,
        };
        tentativas.Adicionar(tentativa);

        var termosErrados = interacoes
            .Where(interacao => !respostas.Single(r => r.IndiceDoPasso == interacao.indice).Correta)
            .Select(interacao => PalavraDoUsuario.NormalizarTermo(VerificadorDeRespostas.TermoDa(interacao.passo)))
            .Distinct()
            .ToArray();
        await AtualizarPalavras(usuarioId, conteudo, interacoes.Select(i => VerificadorDeRespostas.TermoDa(i.passo)), termosErrados, agora, cancelamento);

        await unidadeDeTrabalho.Salvar(cancelamento);

        // Depois de gravar a tentativa: se a marcação falhar, a história só volta a ser oferecida, nada se perde.
        if (historia is { Origem: OrigemDaHistoria.Gerada, Situacao: SituacaoDaHistoria.Pronta })
        {
            await historias.MarcarComoJogada(historia.Id, cancelamento);
        }

        // Depois de marcar: a reposição precisa ver que a gerada já foi jogada para gerar a próxima.
        if (historia.Tema is not null)
        {
            filaDeReserva.Enfileirar(usuarioId, historia.Tema.Codigo);
        }

        var (degrauConcluido, proximoDegrau, lugarConcluido) = AvancoNoLugar(historia, anteriores, tentativa);
        return new ResultadoDaTentativaDto(acertos, respostas.Count, tentativa.XpGanho, termosErrados, degrauConcluido, proximoDegrau, lugarConcluido);
    }

    /// Compara o progresso do lugar antes e depois desta tentativa. Exige a história com o degrau e o tema com os degraus.
    private static (DegrauResumoDto? DegrauConcluido, DegrauResumoDto? ProximoDegrau, bool LugarConcluido) AvancoNoLugar(
        Historia historia, IReadOnlyList<Tentativa> anteriores, Tentativa nova)
    {
        if (historia.Tema is null || historia.Degrau is null)
        {
            return (null, null, false);
        }

        var doTema = anteriores.Where(t => t.Historia?.TemaId == historia.TemaId).ToList();
        // Uma cópia fora do EF, com a história, só para o cálculo (a nova não pode ganhar navegação: o EF a gravaria).
        var copia = new Tentativa
        {
            Id = int.MaxValue,
            HistoriaId = nova.HistoriaId,
            Historia = historia,
            ConcluidaEm = nova.ConcluidaEm,
            Acertos = nova.Acertos,
            TotalDeInteracoes = nova.TotalDeInteracoes,
        };
        var antes = RegrasDeProgresso.CalcularProgressoDoTema(historia.Tema.Degraus, doTema);
        var depois = RegrasDeProgresso.CalcularProgressoDoTema(historia.Tema.Degraus, [.. doTema, copia]);

        var concluidoAntes = antes.Degraus.FirstOrDefault(d => d.Degrau.Id == historia.DegrauId)?.Concluido;
        var concluidoDepois = depois.Degraus.FirstOrDefault(d => d.Degrau.Id == historia.DegrauId)?.Concluido;
        if (concluidoAntes is not false || concluidoDepois is not true)
        {
            return (null, null, false);
        }

        var seguinte = historia.Tema.Degraus.Where(d => d.Ordem > historia.Degrau.Ordem).MinBy(d => d.Ordem);
        return (
            DegrauResumoDto.De(historia.Degrau),
            seguinte is null ? null : DegrauResumoDto.De(seguinte),
            !antes.Concluido && depois.Concluido);
    }

    /// O JSON com fuso (`-03:00`) chega como hora local; sem fuso, assume-se que já está em UTC.
    private static DateTime EmUtc(DateTime data) => data.Kind switch
    {
        DateTimeKind.Local => data.ToUniversalTime(),
        DateTimeKind.Unspecified => DateTime.SpecifyKind(data, DateTimeKind.Utc),
        _ => data,
    };

    private static void ValidarRespostas(IReadOnlyList<RespostaEnviadaDto> enviadas, List<(Passo passo, int indice)> interacoes)
    {
        var indicesEsperados = interacoes.Select(i => i.indice).Order().ToList();
        var indicesEnviados = enviadas.Select(r => r.IndiceDoPasso).Order().ToList();
        if (!indicesEsperados.SequenceEqual(indicesEnviados))
        {
            throw new ErroDeValidacao("As respostas devem cobrir cada interação da história exatamente uma vez.");
        }

        foreach (var (passo, indice) in interacoes)
        {
            var enviada = enviadas.Single(r => r.IndiceDoPasso == indice);
            var opcoes = passo switch
            {
                PassoDeCompreensao p => p.Opcoes.Count,
                PassoSuaVez p => p.Opcoes.Count,
                PassoDeEscuta p => p.Opcoes.Count,
                _ => (int?)null,
            };
            var valida = opcoes is null
                ? enviada.Texto is not null && enviada.Texto.Length <= 200
                : enviada.Opcao is >= 0 && enviada.Opcao < opcoes;
            if (!valida)
            {
                throw new ErroDeValidacao($"Resposta inválida para o passo {indice}.");
            }
        }
    }

    private async Task AtualizarPalavras(
        int usuarioId, ConteudoDaHistoria conteudo, IEnumerable<string> termosDasInteracoes,
        IReadOnlyCollection<string> termosErrados, DateTime agora, CancellationToken cancelamento)
    {
        var existentes = (await palavras.ListarDoUsuario(usuarioId, cancelamento)).ToDictionary(p => p.Termo);
        var traducoes = conteudo.Vocabulario
            .GroupBy(termo => PalavraDoUsuario.NormalizarTermo(termo.En))
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First().Pt);
        var vistos = traducoes.Keys
            .Concat(termosDasInteracoes.Select(PalavraDoUsuario.NormalizarTermo))
            .Distinct();

        foreach (var termo in vistos)
        {
            if (!existentes.TryGetValue(termo, out var palavra))
            {
                palavra = new PalavraDoUsuario { UsuarioId = usuarioId, Termo = termo, Traducao = traducoes.GetValueOrDefault(termo, "") };
                palavras.Adicionar(palavra);
                existentes[termo] = palavra;
            }
            else if (palavra.Traducao.Length == 0 && traducoes.TryGetValue(termo, out var traducao))
            {
                palavra.Traducao = traducao;
            }

            palavra.RegistrarVista(agora);
            if (termosErrados.Contains(termo))
            {
                palavra.RegistrarErro();
            }
        }
    }
}
