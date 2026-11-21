using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Microsoft.Extensions.Logging.Abstractions;

namespace Idioma.Testes.Aplicacao;

public class GerarHistoriaTestes
{
    private static readonly DateTime Agora = new(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan TempoDaIa = TimeSpan.FromMilliseconds(1500);

    private static readonly string Valido = HistoriaBaseDoCafe.Json;
    private static readonly string Reprovado = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json) with { Titulo = "" });
    private const string NaoEJson = "{ isto não é json";

    private readonly GeracaoFalsa repositorio = new(CriarCafe());
    private readonly UnidadeDeTrabalhoFalsa unidade = new();
    private readonly PalavrasFalsas palavras = new();
    private readonly RelogioManual relogio = new(Agora);

    internal static Tema CriarCafe() => new()
    {
        Id = 1,
        Codigo = "cafe",
        Nome = "Café",
        Cenario = "Maple Café, o café da esquina.",
        Situacoes = "pedir no balcão\nperguntar uma recomendação\n\n pagar e receber o troco \n",
        VocabularioAlvo = "coffee\nlatte\nhere you are",
        Nivel = new Nivel { Codigo = "A2", Nome = "Básico", Regras = "Presente simples e passado simples." },
        Personagens =
        [
            new TemaPersonagem { Personagem = new Personagem { Codigo = "marcus", Nome = "Marcus", Personalidade = "Simpático", JeitoDeFalar = "Frases curtas" } },
            new TemaPersonagem { Protagonista = true, Personagem = new Personagem { Codigo = "lia", Nome = "Lia", Personalidade = "Curiosa", JeitoDeFalar = "Educada" } },
        ],
    };

    private (GerarHistoria Caso, GeradorFalso Gerador) Criar(RevisorFalso revisor, params object[] respostas)
    {
        var gerador = new GeradorFalso(() => relogio.Avancar(TempoDaIa), respostas);
        return (new GerarHistoria(repositorio, palavras, gerador, revisor, unidade, relogio, NullLogger<GerarHistoria>.Instance), gerador);
    }

    [Fact]
    public async Task Sucesso_na_primeira_tentativa_salva_a_historia_pronta_do_usuario()
    {
        var (caso, _) = Criar(new RevisorFalso(), Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        Assert.Equal(1, resultado.Tentativas);
        Assert.Empty(resultado.Erros);
        var historia = Assert.Single(repositorio.Historias);
        Assert.Equal(historia.Id, resultado.HistoriaId);
        Assert.Equal((1, 1, OrigemDaHistoria.Gerada, SituacaoDaHistoria.Pronta), (historia.TemaId, historia.UsuarioId!.Value, historia.Origem, historia.Situacao));
        Assert.Equal("O primeiro café na Maple Street", historia.Titulo);
        Assert.Equal(Agora + TempoDaIa, historia.CriadaEm);
        Assert.Equal("A first coffee on Maple Street", SerializacaoDaHistoria.Ler(historia.Conteudo).Titulo);

        var registro = Assert.Single(repositorio.Registros);
        Assert.Equal((1, 1, 1, true, ""), (registro.TemaId, registro.UsuarioId, registro.NumeroDaTentativa, registro.Sucesso, registro.Erros));
        Assert.Same(historia, registro.Historia);
        Assert.Equal(1500, registro.DuracaoEmMs);
        Assert.Equal(1, unidade.VezesSalvo);
    }

    [Fact]
    public async Task Json_invalido_na_primeira_e_valido_na_segunda_leva_os_erros_ao_novo_pedido()
    {
        var (caso, gerador) = Criar(new RevisorFalso(), NaoEJson, Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        Assert.Equal(2, resultado.Tentativas);
        Assert.Equal([1, 2], repositorio.Registros.Select(r => r.NumeroDaTentativa));
        Assert.False(repositorio.Registros[0].Sucesso);
        Assert.StartsWith("JSON inválido:", repositorio.Registros[0].Erros);
        Assert.True(repositorio.Registros[1].Sucesso);
        Assert.Empty(gerador.Pedidos[0].ErrosDaTentativaAnterior);
        Assert.StartsWith("JSON inválido:", Assert.Single(gerador.Pedidos[1].ErrosDaTentativaAnterior));
        Assert.Contains(resultado.Erros, e => e.StartsWith("Tentativa 1: JSON inválido:"));
    }

    [Fact]
    public async Task Validacao_reprovada_tres_vezes_nao_salva_historia_mas_salva_os_registros()
    {
        var revisor = new RevisorFalso();
        var (caso, gerador) = Criar(revisor, Reprovado, Reprovado, Reprovado);

        var resultado = await caso.Executar(1, "cafe");

        Assert.False(resultado.Sucesso);
        Assert.Null(resultado.HistoriaId);
        Assert.Equal(3, resultado.Tentativas);
        Assert.Empty(repositorio.Historias);
        Assert.Equal(3, repositorio.Registros.Count);
        Assert.All(repositorio.Registros, r => Assert.False(r.Sucesso));
        Assert.All(repositorio.Registros, r => Assert.Contains("titulo vazio", r.Erros));
        Assert.All(repositorio.Registros, r => Assert.Null(r.Historia));
        Assert.Equal(3, gerador.Pedidos.Count);
        Assert.Equal(0, revisor.Revisoes);
        Assert.Equal(1, unidade.VezesSalvo);
        Assert.Contains(resultado.Erros, e => e.StartsWith("Tentativa 3:"));
    }

    [Fact]
    public async Task Erro_do_revisor_reprova_a_tentativa()
    {
        var revisor = new RevisorFalso([new ProblemaDeRevisao("erro", "Passo 2: frase não natural.")]);
        var (caso, gerador) = Criar(revisor, Valido, Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        Assert.Equal(2, resultado.Tentativas);
        Assert.Equal("Revisor: Passo 2: frase não natural.", repositorio.Registros[0].Erros);
        Assert.Equal(["Revisor: Passo 2: frase não natural."], gerador.Pedidos[1].ErrosDaTentativaAnterior);
    }

    [Fact]
    public async Task So_sugestoes_do_revisor_aprovam_e_vao_para_o_registro()
    {
        var revisor = new RevisorFalso([new ProblemaDeRevisao("sugestao", "Passo 3: poderia ser mais curto."), new ProblemaDeRevisao("sugestao", "Passo 5: outra.")]);
        var (caso, _) = Criar(revisor, Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        var registro = Assert.Single(repositorio.Registros);
        Assert.True(registro.Sucesso);
        Assert.Equal("Sugestão: Passo 3: poderia ser mais curto.\nSugestão: Passo 5: outra.", registro.Erros);
    }

    [Fact]
    public async Task Geracao_indisponivel_interrompe_sem_novas_tentativas_e_registra()
    {
        var (caso, gerador) = Criar(new RevisorFalso(), NaoEJson, new GeracaoIndisponivel("Cota esgotada."));

        await Assert.ThrowsAsync<GeracaoIndisponivel>(() => caso.Executar(1, "cafe"));

        Assert.Equal(2, gerador.Pedidos.Count);
        Assert.Equal(2, repositorio.Registros.Count);
        Assert.Contains("Cota esgotada.", repositorio.Registros[1].Erros);
        Assert.Equal(1500, repositorio.Registros[1].DuracaoEmMs);
        Assert.Empty(repositorio.Historias);
        Assert.Equal(1, unidade.VezesSalvo);
    }

    [Fact]
    public async Task Resposta_recusada_pela_ia_vira_erro_da_tentativa()
    {
        var (caso, _) = Criar(new RevisorFalso(), new InvalidOperationException("Resposta bloqueada: SAFETY."), Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        Assert.Contains("SAFETY", repositorio.Registros[0].Erros);
    }

    [Fact]
    public async Task Tema_inexistente_e_erro_de_validacao()
    {
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        await Assert.ThrowsAsync<ErroDeValidacao>(() => caso.Executar(1, "inexistente"));

        Assert.Empty(gerador.Pedidos);
        Assert.Empty(repositorio.Registros);
    }

    [Fact]
    public async Task Pedido_traz_o_nivel_o_tema_os_participantes_e_as_situacoes_recentes()
    {
        repositorio.Situacoes.AddRange(["pedir um muffin", "pagar com cartão"]);
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        await caso.Executar(1, "cafe");

        var pedido = Assert.Single(gerador.Pedidos);
        Assert.Equal(("A2", "Presente simples e passado simples.", "Café", "Maple Café, o café da esquina."), (pedido.Nivel, pedido.RegrasDoNivel, pedido.Tema, pedido.Cenario));
        Assert.Equal(["pedir no balcão", "perguntar uma recomendação", "pagar e receber o troco"], pedido.Situacoes);
        Assert.Equal(["coffee", "latte", "here you are"], pedido.VocabularioAlvo);
        Assert.Equal(
            [new ParticipanteDoPedido("lia", "Lia", "Curiosa", "Educada", true), new ParticipanteDoPedido("marcus", "Marcus", "Simpático", "Frases curtas", false)],
            pedido.Participantes);
        Assert.Equal(["pedir um muffin", "pagar com cartão"], pedido.SituacoesRecentes);
        Assert.Empty(pedido.PalavrasDeReforco);
        Assert.Empty(pedido.ErrosDaTentativaAnterior);
    }

    [Fact]
    public async Task Pedido_leva_as_palavras_mais_fracas_do_usuario()
    {
        palavras.Todas.AddRange(
        [
            new PalavraDoUsuario { UsuarioId = 1, Termo = "recommend", VezesVista = 2, VezesErrada = 2 },
            new PalavraDoUsuario { UsuarioId = 1, Termo = "neighborhood", VezesVista = 2, VezesErrada = 1 },
            new PalavraDoUsuario { UsuarioId = 1, Termo = "latte", VezesVista = 5, VezesErrada = 0 },
            new PalavraDoUsuario { UsuarioId = 2, Termo = "receipt", VezesVista = 1, VezesErrada = 1 },
        ]);
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        Assert.Equal(["recommend", "neighborhood"], Assert.Single(gerador.Pedidos).PalavrasDeReforco);
    }

    [Fact]
    public async Task Historia_sem_as_palavras_de_reforco_e_reprovada_pelo_validador()
    {
        palavras.Todas.AddRange(
        [
            new PalavraDoUsuario { UsuarioId = 1, Termo = "receipt", VezesVista = 1, VezesErrada = 1 },
            new PalavraDoUsuario { UsuarioId = 1, Termo = "napkin", VezesVista = 1, VezesErrada = 1 },
        ]);
        var (caso, gerador) = Criar(new RevisorFalso(), Valido, Valido, Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.False(resultado.Sucesso);
        Assert.All(repositorio.Registros, r => Assert.Contains("Reforço:", r.Erros));
        Assert.All(gerador.Pedidos, p => Assert.Equal(["napkin", "receipt"], p.PalavrasDeReforco));
    }

    [Fact]
    public async Task Excecao_inesperada_grava_o_registro_da_tentativa_e_e_repassada()
    {
        var (caso, gerador) = Criar(new RevisorFalso(), NaoEJson, new HttpRequestException("Conexão recusada."));

        var erro = await Assert.ThrowsAsync<HttpRequestException>(() => caso.Executar(1, "cafe"));

        Assert.Equal("Conexão recusada.", erro.Message);
        Assert.Equal(2, gerador.Pedidos.Count);
        Assert.Equal(2, repositorio.Registros.Count);
        var registro = repositorio.Registros[1];
        Assert.Equal((2, false, 1500), (registro.NumeroDaTentativa, registro.Sucesso, registro.DuracaoEmMs));
        Assert.Equal("Erro inesperado (HttpRequestException): Conexão recusada.", registro.Erros);
        Assert.Empty(repositorio.Historias);
        Assert.Equal(1, unidade.VezesSalvo);
    }

    [Fact]
    public async Task Excecao_inesperada_do_revisor_tambem_e_registrada()
    {
        var revisor = new RevisorQueFalha(new TimeoutException("Demorou demais."));
        var gerador = new GeradorFalso(null, Valido);
        var caso = new GerarHistoria(repositorio, palavras, gerador, revisor, unidade, relogio, NullLogger<GerarHistoria>.Instance);

        await Assert.ThrowsAsync<TimeoutException>(() => caso.Executar(1, "cafe"));

        var registro = Assert.Single(repositorio.Registros);
        Assert.Equal("Erro inesperado (TimeoutException): Demorou demais.", registro.Erros);
        Assert.Equal(1, unidade.VezesSalvo);
    }

    [Fact]
    public async Task Cancelamento_nao_grava_a_tentativa_em_andamento_e_salva_as_concluidas_sem_o_token()
    {
        using var cancelador = new CancellationTokenSource();
        var chamadas = 0;
        var gerador = new GeradorFalso(
            () => { relogio.Avancar(TempoDaIa); if (++chamadas == 2) { cancelador.Cancel(); } },
            NaoEJson,
            new OperationCanceledException(cancelador.Token));
        var caso = new GerarHistoria(repositorio, palavras, gerador, new RevisorFalso(), unidade, relogio, NullLogger<GerarHistoria>.Instance);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => caso.Executar(1, "cafe", cancelador.Token));

        var registro = Assert.Single(repositorio.Registros);
        Assert.Equal(1, registro.NumeroDaTentativa);
        Assert.Empty(repositorio.Historias);
        Assert.Equal(CancellationToken.None, Assert.Single(unidade.Cancelamentos));
    }

    [Fact]
    public async Task Cancelamento_que_nao_veio_do_chamador_conta_como_excecao_inesperada()
    {
        var (caso, _) = Criar(new RevisorFalso(), new TaskCanceledException("Tempo esgotado."));

        await Assert.ThrowsAsync<TaskCanceledException>(() => caso.Executar(1, "cafe"));

        Assert.Equal("Erro inesperado (TaskCanceledException): Tempo esgotado.", Assert.Single(repositorio.Registros).Erros);
    }

    private sealed class RevisorQueFalha(Exception erro) : IRevisorDeHistorias
    {
        public Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento)
            => Task.FromException<IReadOnlyList<ProblemaDeRevisao>>(erro);
    }
}
