using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

public class RegistrarTentativaTestes
{
    private static readonly DateTime Agora = new(2026, 11, 7, 15, 0, 0, DateTimeKind.Utc);

    private static readonly ConteudoDaHistoria Conteudo = new(
        "T", "T pt", "s",
        [
            new PassoDeNarracao("N"),
            new PassoDeCompreensao("neighborhood", "P?", ["A", "B"], 0),
            new PassoDeFala("marcus", Emocao.Feliz, [new Trecho("Hi", "Oi")]),
            new PassoDeCompletar("here you are", "C", "Here you", ".", ["are"], "", new Fala("lia", Emocao.Feliz, [new Trecho("Here you are.", "Aqui está.")])),
        ],
        [new TermoDoVocabulario("Neighborhood", "bairro", false), new TermoDoVocabulario("here you are", "aqui está", false)]);

    private readonly TentativasFalsas tentativas = new();
    private readonly PalavrasFalsas palavras = new();
    private readonly UnidadeDeTrabalhoFalsa unidade = new();
    private readonly FilaDeReservaFalsa fila = new();

    private RegistrarTentativa CriarCaso(int? donoDaHistoria = null) => CriarCaso(new HistoriasFalsas(CriarHistoria(donoDaHistoria)));

    private RegistrarTentativa CriarCaso(HistoriasFalsas historias) => new(historias, tentativas, palavras, unidade, fila, new AcessoAoNivel(new UsuariosNoNivel(NiveisDeTeste.A2())), new RelogioFixo(Agora));

    private static Historia CriarHistoria(int? dono, OrigemDaHistoria origem = OrigemDaHistoria.Base, SituacaoDaHistoria situacao = SituacaoDaHistoria.Pronta)
        => new()
        {
            Id = 5, UsuarioId = dono, Origem = origem, Situacao = situacao, Conteudo = SerializacaoDaHistoria.Escrever(Conteudo),
            Tema = new Tema { Id = 1, Codigo = "cafe", Nivel = NiveisDeTeste.A2() },
        };

    private static NovaTentativaDto Respostas(int? opcao, string? texto) => new(
        Agora.AddMinutes(-3),
        [new RespostaEnviadaDto(1, opcao, null), new RespostaEnviadaDto(3, null, texto)]);

    [Fact]
    public async Task Confere_as_respostas_no_servidor_e_calcula_o_xp()
    {
        var resultado = await CriarCaso().Executar(1, 5, Respostas(0, "ARE"));

        Assert.NotNull(resultado);
        Assert.Equal((2, 2, 20), (resultado.Acertos, resultado.TotalDeInteracoes, resultado.XpGanho));
        Assert.Empty(resultado.TermosErrados);
        var tentativa = Assert.Single(tentativas.Todas);
        Assert.Equal((1, 5, 2, 2, 20), (tentativa.UsuarioId, tentativa.HistoriaId, tentativa.Acertos, tentativa.TotalDeInteracoes, tentativa.XpGanho));
        Assert.Equal(Agora, tentativa.ConcluidaEm);
        Assert.Equal(["0", "ARE"], tentativa.Respostas.Select(r => r.RespostaDada));
        Assert.Equal(1, unidade.VezesSalvo);
    }

    [Fact]
    public async Task Erro_conta_na_palavra_e_volta_no_resultado()
    {
        var resultado = await CriarCaso().Executar(1, 5, Respostas(1, "is"));

        Assert.Equal(0, resultado!.Acertos);
        Assert.Equal(10, resultado.XpGanho);
        Assert.Equal(["neighborhood", "here you are"], resultado.TermosErrados);
        var vizinhanca = palavras.Todas.Single(p => p.Termo == "neighborhood");
        Assert.Equal((1, 1, "bairro"), (vizinhanca.VezesVista, vizinhanca.VezesErrada, vizinhanca.Traducao));
    }

    [Fact]
    public async Task Atualiza_palavras_existentes_sem_duplicar()
    {
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "neighborhood", Traducao = "bairro", VezesVista = 2, VezesErrada = 1 });

        await CriarCaso().Executar(1, 5, Respostas(0, "are"));

        Assert.Equal(2, palavras.Todas.Count);
        var vizinhanca = palavras.Todas.Single(p => p.Termo == "neighborhood");
        Assert.Equal((3, 1, Agora), (vizinhanca.VezesVista, vizinhanca.VezesErrada, vizinhanca.UltimaVez));
    }

    [Fact]
    public async Task Inicio_com_fuso_e_gravado_em_utc()
    {
        var inicioLocal = Agora.AddMinutes(-3).ToLocalTime();

        await CriarCaso().Executar(1, 5, Respostas(0, "are") with { IniciadaEm = inicioLocal });

        var iniciadaEm = Assert.Single(tentativas.Todas).IniciadaEm;
        Assert.Equal(DateTimeKind.Utc, iniciadaEm.Kind);
        Assert.Equal(Agora.AddMinutes(-3), iniciadaEm);
    }

    [Fact]
    public async Task Historia_inexistente_ou_de_outro_usuario_devolve_nulo()
    {
        Assert.Null(await CriarCaso().Executar(1, 99, Respostas(0, "are")));
        Assert.Null(await CriarCaso(donoDaHistoria: 2).Executar(1, 5, Respostas(0, "are")));
        Assert.Empty(tentativas.Todas);
    }

    [Theory]
    [InlineData("faltando")]
    [InlineData("repetida")]
    [InlineData("fora")]
    [InlineData("nao-interacao")]
    [InlineData("opcao-invalida")]
    public async Task Respostas_que_nao_batem_com_as_interacoes_sao_rejeitadas(string caso)
    {
        RespostaEnviadaDto[] respostas = caso switch
        {
            "faltando" => [new(1, 0, null)],
            "repetida" => [new(1, 0, null), new(1, 0, null), new(3, null, "are")],
            "fora" => [new(1, 0, null), new(3, null, "are"), new(9, 0, null)],
            "nao-interacao" => [new(0, 0, null), new(1, 0, null), new(3, null, "are")],
            _ => [new(1, 7, null), new(3, null, "are")],
        };

        await Assert.ThrowsAsync<ErroDeValidacao>(() => CriarCaso().Executar(1, 5, new NovaTentativaDto(Agora, respostas)));
        Assert.Empty(tentativas.Todas);
    }

    [Fact]
    public async Task Jogar_uma_historia_gerada_pronta_a_marca_como_jogada()
    {
        var historia = CriarHistoria(1, OrigemDaHistoria.Gerada);
        var historias = new HistoriasFalsas(historia);

        await CriarCaso(historias).Executar(1, 5, Respostas(0, "are"));

        Assert.Equal([5], historias.MarcadasComoJogadas);
        Assert.Equal(SituacaoDaHistoria.Jogada, historia.Situacao);
        Assert.Single(tentativas.Todas);
    }

    [Fact]
    public async Task Rejogar_a_historia_base_ou_uma_ja_jogada_nao_muda_a_situacao()
    {
        var historias = new HistoriasFalsas(CriarHistoria(null));
        var jogadas = new HistoriasFalsas(CriarHistoria(1, OrigemDaHistoria.Gerada, SituacaoDaHistoria.Jogada));

        await CriarCaso(historias).Executar(1, 5, Respostas(0, "are"));
        await CriarCaso(jogadas).Executar(1, 5, Respostas(0, "are"));

        Assert.Equal(0, historias.ChamadasDeMarcar);
        Assert.Equal(0, jogadas.ChamadasDeMarcar);
        Assert.Equal(2, tentativas.Todas.Count);
    }

    [Fact]
    public async Task Depois_de_salvar_pede_a_reposicao_da_reserva_do_tema()
    {
        var historia = CriarHistoria(1, OrigemDaHistoria.Gerada);
        var situacaoAoEnfileirar = (SituacaoDaHistoria?)null;
        var salvosAoEnfileirar = -1;
        fila.AoEnfileirar = () => (situacaoAoEnfileirar, salvosAoEnfileirar) = (historia.Situacao, unidade.VezesSalvo);

        await CriarCaso(new HistoriasFalsas(historia)).Executar(1, 5, Respostas(0, "are"));

        Assert.Equal([(1, "cafe")], fila.Pedidos);
        // Só depois de gravar e de tirar a gerada da fila: senão a reposição a acharia ainda pronta.
        Assert.Equal((SituacaoDaHistoria.Jogada, 1), (situacaoAoEnfileirar, salvosAoEnfileirar));
    }

    [Fact]
    public async Task Tentativa_rejeitada_ou_de_historia_inacessivel_nao_pede_reposicao()
    {
        await Assert.ThrowsAsync<ErroDeValidacao>(() => CriarCaso().Executar(1, 5, Respostas(null, "are")));
        Assert.Null(await CriarCaso(donoDaHistoria: 2).Executar(1, 5, Respostas(0, "are")));

        Assert.Empty(fila.Pedidos);
    }

    /// O café com 3 degraus (ids 1 a 3) e duas histórias-base em cada um: ids 11 e 12 (degrau 1), 21 e 22, 31 e 32.
    private static HistoriasFalsas CafeComDegraus()
    {
        var tema = new Tema { Id = 1, Codigo = "cafe", Nivel = NiveisDeTeste.A2() };
        var degraus = DegrausDeTeste.Para(tema, primeiroId: 1);
        return new HistoriasFalsas(degraus.SelectMany(degrau => new[] { 1, 2 }.Select(n => new Historia
        {
            Id = 10 * degrau.Ordem + n, TemaId = 1, Tema = tema, DegrauId = degrau.Id, Degrau = degrau,
            Origem = OrigemDaHistoria.Base, Situacao = SituacaoDaHistoria.Pronta, Conteudo = SerializacaoDaHistoria.Escrever(Conteudo),
        })).ToArray());
    }

    private void JaJogou(HistoriasFalsas historias, int historiaId, int acertos = 2, int minutosAntes = 60)
        => tentativas.Todas.Add(new Tentativa
        {
            UsuarioId = 1, HistoriaId = historiaId, Historia = historias.Todas.Single(h => h.Id == historiaId),
            Acertos = acertos, TotalDeInteracoes = 2, ConcluidaEm = Agora.AddMinutes(-minutosAntes),
        });

    [Fact]
    public async Task Primeira_historia_do_degrau_nao_conclui_nada()
    {
        var resultado = await CriarCaso(CafeComDegraus()).Executar(1, 11, Respostas(0, "are"));

        Assert.Equal((null, null, false), (resultado!.DegrauConcluido, resultado.ProximoDegrau, resultado.LugarConcluido));
    }

    [Fact]
    public async Task Segunda_historia_boa_conclui_o_degrau_e_aponta_o_proximo()
    {
        var historias = CafeComDegraus();
        JaJogou(historias, 12);

        var resultado = await CriarCaso(historias).Executar(1, 11, Respostas(0, "are"));

        Assert.Equal(new DegrauResumoDto(1, "Pedir"), resultado!.DegrauConcluido);
        Assert.Equal(new DegrauResumoDto(2, "Escolher"), resultado.ProximoDegrau);
        Assert.False(resultado.LugarConcluido);
    }

    [Fact]
    public async Task Segunda_historia_com_acerto_baixo_nao_conclui()
    {
        var historias = CafeComDegraus();
        JaJogou(historias, 12);

        var resultado = await CriarCaso(historias).Executar(1, 11, Respostas(1, "is"));

        Assert.Null(resultado!.DegrauConcluido);
    }

    [Fact]
    public async Task Rejogar_um_degrau_ja_concluido_nao_avisa_de_novo()
    {
        var historias = CafeComDegraus();
        JaJogou(historias, 11, minutosAntes: 90);
        JaJogou(historias, 12);

        var resultado = await CriarCaso(historias).Executar(1, 11, Respostas(0, "are"));

        Assert.Equal((null, null, false), (resultado!.DegrauConcluido, resultado.ProximoDegrau, resultado.LugarConcluido));
    }

    [Fact]
    public async Task Concluir_o_ultimo_degrau_conclui_o_lugar()
    {
        var historias = CafeComDegraus();
        foreach (var id in new[] { 11, 12, 21, 22, 32 })
        {
            JaJogou(historias, id, minutosAntes: 100 - id);
        }

        var resultado = await CriarCaso(historias).Executar(1, 31, Respostas(0, "are"));

        Assert.Equal(new DegrauResumoDto(3, "Resolver"), resultado!.DegrauConcluido);
        Assert.Null(resultado.ProximoDegrau);
        Assert.True(resultado.LugarConcluido);
    }

    [Fact]
    public async Task Tentativas_de_outro_usuario_nao_contam_para_o_degrau()
    {
        var historias = CafeComDegraus();
        JaJogou(historias, 12);
        tentativas.Todas[0].UsuarioId = 2;

        var resultado = await CriarCaso(historias).Executar(1, 11, Respostas(0, "are"));

        Assert.Null(resultado!.DegrauConcluido);
    }
}
