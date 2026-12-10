using Idioma.Aplicacao.Niveis;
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
    private readonly TentativasFalsas tentativas = new();
    private readonly RelogioManual relogio = new(Agora);

    /// O café com 3 degraus (ids 1 a 3); o degrau 1 com as situações e o vocabulário que os testes conferem.
    internal static Tema CriarCafe()
    {
        var cafe = new Tema
        {
            Id = 1,
            Codigo = "cafe",
            Nome = "Café",
            Cenario = "Maple Café, o café da esquina.",
            Nivel = new Nivel { Codigo = "A2", Nome = "Básico", Regras = "Presente simples e passado simples." },
            Personagens =
            [
                new TemaPersonagem { Personagem = new Personagem { Codigo = "marcus", Nome = "Marcus", Personalidade = "Simpático", JeitoDeFalar = "Frases curtas", Genero = Genero.Masculino } },
                new TemaPersonagem { PersonagemId = 1, Protagonista = true, Personagem = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia", Personalidade = "Curiosa", JeitoDeFalar = "Educada" } },
            ],
        };
        var degraus = DegrausDeTeste.Para(cafe, primeiroId: 1);
        degraus[0].Situacoes = "pedir no balcão\nperguntar uma recomendação\n\n pagar e receber o troco \n";
        degraus[0].VocabularioAlvo = "coffee\nlatte\nhere you are";
        return cafe;
    }

    private readonly UsuariosNoNivel usuarios = new(NiveisDeTeste.A2());

    /// O café com o Noah também protagonista (como no seed da entrega 20) e a conta com o Noah.
    private void ComONoah()
    {
        repositorio.Temas[0].Personagens.Add(new TemaPersonagem
        {
            PersonagemId = 29, Protagonista = true,
            Personagem = new Personagem { Id = 29, Codigo = "noah", Nome = "Noah", Personalidade = "Curioso", JeitoDeFalar = "Educado", Genero = Genero.Masculino },
        });
        usuarios.ProtagonistaId = 29;
    }

    [Fact]
    public async Task Gera_para_o_protagonista_da_conta_sem_o_outro_protagonista_no_pedido()
    {
        ComONoah();
        var (caso, gerador) = Criar(new RevisorFalso(), HistoriaBaseDoCafe.JsonDoNoah);

        var resultado = await caso.Executar(1, "cafe");

        Assert.True(resultado.Sucesso);
        Assert.Equal(["noah", "marcus"], gerador.Pedidos[0].Participantes.Select(p => p.Codigo));
        Assert.Equal(Genero.Masculino, gerador.Pedidos[0].Participantes[0].Genero);
        Assert.Equal(29, Assert.Single(repositorio.Historias).ProtagonistaId);
    }

    [Fact]
    public async Task Historia_com_o_outro_protagonista_e_reprovada()
    {
        ComONoah();
        var (caso, _) = Criar(new RevisorFalso(), Valido, Valido, Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, erro => erro.Contains("'lia'"));
        Assert.Contains(resultado.Erros, erro => erro.Contains("cita 'Lia', que é outro protagonista"));
        Assert.Empty(repositorio.Historias);
    }

    [Fact]
    public async Task Lugar_de_nivel_nao_alcancado_nao_e_gerado()
    {
        repositorio.Temas[0].Nivel = NiveisDeTeste.B1();
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        await Assert.ThrowsAsync<Idioma.Aplicacao.Niveis.NivelNaoAlcancado>(() => caso.Executar(1, "cafe"));

        Assert.Empty(gerador.Pedidos);
        Assert.Empty(repositorio.Registros);
    }

    [Fact]
    public async Task O_pedido_leva_as_regras_do_nivel_do_lugar_e_o_validador_as_usa()
    {
        repositorio.Temas[0].Nivel = NiveisDeTeste.B1();
        usuarios.Nivel = NiveisDeTeste.B1();
        // A história-base do café tem perguntas em português: no B1 ela é reprovada pelo validador.
        var (caso, gerador) = Criar(new RevisorFalso(), Valido, Valido, Valido);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(new RegrasDaHistoria(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 10, MaximoDeFalas: 16), gerador.Pedidos[0].Regras);
        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, erro => erro.Contains("em inglês"));
    }

    private (GerarHistoria Caso, GeradorFalso Gerador) Criar(RevisorFalso revisor, params object[] respostas)
    {
        var gerador = new GeradorFalso(() => relogio.Avancar(TempoDaIa), respostas);
        return (new GerarHistoria(usuarios, repositorio, palavras, tentativas, gerador, revisor, unidade, new AcessoAoNivel(usuarios), relogio, NullLogger<GerarHistoria>.Instance), gerador);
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
            [new ParticipanteDoPedido("lia", "Lia", "Curiosa", "Educada", true, Genero.Feminino), new ParticipanteDoPedido("marcus", "Marcus", "Simpático", "Frases curtas", false, Genero.Masculino)],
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
        var caso = new GerarHistoria(usuarios, repositorio, palavras, tentativas, gerador, revisor, unidade, new AcessoAoNivel(usuarios), relogio, NullLogger<GerarHistoria>.Instance);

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
        var caso = new GerarHistoria(usuarios, repositorio, palavras, tentativas, gerador, new RevisorFalso(), unidade, new AcessoAoNivel(usuarios), relogio, NullLogger<GerarHistoria>.Instance);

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

    private void ConcluiuODegrau1()
    {
        foreach (var id in new[] { 50, 51 })
        {
            tentativas.Todas.Add(new Tentativa
            {
                UsuarioId = 1, HistoriaId = id, Historia = new Historia { Id = id, TemaId = 1, DegrauId = 1 },
                Acertos = 4, TotalDeInteracoes = 4, ConcluidaEm = Agora.AddDays(-1).AddMinutes(id),
            });
        }
    }

    /// A história válida com uma fala de 11 palavras (passa no degrau 2, limite 12; reprova no degrau 1, limite 10).
    private static string ComFalaDeOnzePalavras()
    {
        var conteudo = SerializacaoDaHistoria.Ler(Valido);
        var passos = conteudo.Passos.ToList();
        passos[10] = new PassoDeFala("marcus", Emocao.Neutra,
            [new Trecho("That's four dollars", "São quatro dólares"), new Trecho("for the latte and the small muffin today.", "pelo latte e o muffin pequeno hoje.")]);
        return SerializacaoDaHistoria.Escrever(conteudo with { Passos = passos });
    }

    [Fact]
    public async Task Pedido_traz_a_meta_as_situacoes_o_vocabulario_e_o_limite_do_degrau_em_jogo()
    {
        ConcluiuODegrau1();
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        var resultado = await caso.Executar(1, "cafe");

        var pedido = Assert.Single(gerador.Pedidos);
        Assert.Equal(new DegrauDoPedido(2, 3, "Escolher", "meta do degrau 2", 12), pedido.Degrau);
        Assert.Equal(["situação 2a", "situação 2b"], pedido.Situacoes);
        Assert.Equal(["palavra 2"], pedido.VocabularioAlvo);
        Assert.True(resultado.Sucesso);
        Assert.Equal(2, Assert.Single(repositorio.Historias).DegrauId);
    }

    [Fact]
    public async Task Sem_progresso_gera_para_o_degrau_1()
    {
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        await caso.Executar(1, "cafe");

        Assert.Equal((1, "Pedir", 10), (gerador.Pedidos[0].Degrau.Ordem, gerador.Pedidos[0].Degrau.Nome, gerador.Pedidos[0].Degrau.MaximoDePalavrasPorFrase));
        Assert.Equal(1, Assert.Single(repositorio.Historias).DegrauId);
    }

    [Fact]
    public async Task Tentativas_de_outro_usuario_ou_de_outro_tema_nao_mudam_o_degrau()
    {
        ConcluiuODegrau1();
        tentativas.Todas.ForEach(t => t.UsuarioId = 2);
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        await caso.Executar(1, "cafe");

        Assert.Equal(1, gerador.Pedidos[0].Degrau.Ordem);
    }

    [Fact]
    public async Task O_validador_usa_o_limite_de_palavras_do_degrau()
    {
        var onze = ComFalaDeOnzePalavras();
        var (noDegrau1, _) = Criar(new RevisorFalso(), onze, onze, onze);

        var reprovada = await noDegrau1.Executar(1, "cafe");

        Assert.False(reprovada.Sucesso);
        Assert.Contains(reprovada.Erros, erro => erro.Contains("o degrau permite no máximo 10 por frase"));

        ConcluiuODegrau1();
        var (noDegrau2, _) = Criar(new RevisorFalso(), onze);
        Assert.True((await noDegrau2.Executar(1, "cafe")).Sucesso);
    }

    [Fact]
    public async Task Com_o_lugar_concluido_gera_para_o_ultimo_degrau()
    {
        var id = 60;
        foreach (var degrau in new[] { 1, 2, 3 })
        {
            for (var i = 0; i < 2; i++, id++)
            {
                tentativas.Todas.Add(new Tentativa
                {
                    UsuarioId = 1, HistoriaId = id, Historia = new Historia { Id = id, TemaId = 1, DegrauId = degrau },
                    Acertos = 4, TotalDeInteracoes = 4, ConcluidaEm = Agora.AddMinutes(-100 + id),
                });
            }
        }

        var (caso, gerador) = Criar(new RevisorFalso(), Valido);
        await caso.Executar(1, "cafe");

        Assert.Equal(3, gerador.Pedidos[0].Degrau.Ordem);
    }

    [Fact]
    public async Task Tema_sem_degraus_nao_gera()
    {
        repositorio.Temas[0].Degraus.Clear();
        var (caso, gerador) = Criar(new RevisorFalso(), Valido);

        await Assert.ThrowsAsync<InvalidOperationException>(() => caso.Executar(1, "cafe"));
        Assert.Empty(gerador.Pedidos);
    }

    private sealed class RevisorQueFalha(Exception erro) : IRevisorDeHistorias
    {
        public Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento)
            => Task.FromException<IReadOnlyList<ProblemaDeRevisao>>(erro);
    }
}
