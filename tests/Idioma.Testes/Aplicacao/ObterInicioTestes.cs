using Idioma.Aplicacao.Inicio;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

public class ObterInicioTestes
{
    private const string ConteudoMinimo = """
        { "titulo": "T", "tituloPt": "T pt", "situacao": "s",
          "passos": [ { "tipo": "narracao", "texto": "N" } ],
          "vocabulario": [] }
        """;

    private readonly TentativasFalsas tentativas = new();
    private readonly PalavrasFalsas palavras = new();
    private readonly Historia historiaDoCafe;
    private readonly Tema cafe;
    private readonly Tema trabalho;
    private readonly Usuario usuario;
    private readonly NiveisFalsos niveis = new();
    private readonly FilaDeReservaFalsa reserva = new();

    public ObterInicioTestes()
    {
        var lia = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia" };
        var marcus = new Personagem { Id = 2, Codigo = "marcus", Nome = "Marcus" };

        cafe = new Tema
        {
            Id = 1, Codigo = "cafe", Nome = "Café", Descricao = "Pedido no balcão", MinimoDeHistorias = 3, AcertoMinimo = 0.8m, Ordem = 1,
            Personagens = [new TemaPersonagem { Personagem = marcus }, new TemaPersonagem { Personagem = lia, Protagonista = true }]
        };
        trabalho = new Tema
        {
            Id = 2, Codigo = "trabalho", Nome = "Trabalho", Descricao = "Reunião no escritório", MinimoDeHistorias = 3, AcertoMinimo = 0.8m, Ordem = 2
        };

        usuario = new Usuario { Id = 1, Nome = "Natan", NivelAtual = new Nivel { Id = 1, Codigo = "A2", Nome = "Básico", Ordem = 2, Temas = [trabalho, cafe] } };
        niveis.Todos.Add(usuario.NivelAtual);
        niveis.Todos.Add(new Nivel { Id = 3, Codigo = "C1", Nome = "Avançado", Ordem = 4 });
        niveis.Todos.Add(new Nivel { Id = 2, Codigo = "B1", Nome = "Intermediário", Ordem = 3 });
        historiaDoCafe = new Historia
        {
            Id = 1, TemaId = cafe.Id, Tema = cafe, Titulo = "O primeiro café",
            Origem = OrigemDaHistoria.Base, Situacao = SituacaoDaHistoria.Pronta, Conteudo = ConteudoMinimo,
        };
    }

    private ObterInicio CriarCaso(bool semNivel = false, params Historia[] outrasHistorias)
    {
        var usuarioFinal = semNivel ? new Usuario { Id = 1, Nome = "Natan" } : usuario;
        return new ObterInicio(new UsuariosFalsos(usuarioFinal), tentativas, palavras, new HistoriasFalsas([historiaDoCafe, .. outrasHistorias]), niveis, reserva);
    }

    private Historia HistoriaDoTrabalho() => new()
    {
        Id = 2, TemaId = trabalho.Id, Tema = trabalho, Titulo = "A reunião",
        Origem = OrigemDaHistoria.Base, Situacao = SituacaoDaHistoria.Pronta, Conteudo = ConteudoMinimo,
    };

    private void Jogou(Historia historia, int acertos, int total, int dia)
        => tentativas.Todas.Add(new Tentativa
        {
            UsuarioId = 1, HistoriaId = historia.Id, Historia = historia, Acertos = acertos, TotalDeInteracoes = total, ConcluidaEm = new DateTime(2026, 11, dia),
        });

    [Fact]
    public async Task Sem_tentativas_mostra_tudo_zerado_e_sugere_o_primeiro_tema_com_historia()
    {
        var inicio = await CriarCaso().Executar(1);

        Assert.NotNull(inicio);
        Assert.Equal((0, 0), (inicio.XpTotal, inicio.PalavrasParaReforcar));
        Assert.Equal(new NivelDto("A2", "Básico", 0, 2), inicio.Nivel with { Nome = "Básico" });
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
        Assert.Equal("O primeiro café", inicio.Continuar.TituloDaHistoria);
        Assert.Equal([new PersonagemResumoDto("lia", "Lia"), new PersonagemResumoDto("marcus", "Marcus")], inicio.Continuar.Personagens);
        Assert.Equal([true, false], inicio.Temas.Select(t => t.TemHistoria));
        Assert.Equal((0, (decimal?)null, false), (inicio.Temas[0].HistoriasConcluidas, inicio.Temas[0].AcertoMedio, inicio.Temas[0].Concluido));
    }

    [Fact]
    public async Task Soma_o_xp_conta_as_palavras_fracas_e_calcula_o_progresso_do_tema()
    {
        tentativas.Todas.Add(new Tentativa { UsuarioId = 1, HistoriaId = 1, Historia = historiaDoCafe, Acertos = 3, TotalDeInteracoes = 4, XpGanho = 25, ConcluidaEm = new DateTime(2026, 11, 7) });
        tentativas.Todas.Add(new Tentativa { UsuarioId = 2, HistoriaId = 1, Historia = historiaDoCafe, Acertos = 4, TotalDeInteracoes = 4, XpGanho = 30, ConcluidaEm = new DateTime(2026, 11, 7) });
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "recommend", VezesVista = 1, VezesErrada = 1 });
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "latte", VezesVista = 1, VezesErrada = 0 });

        var inicio = await CriarCaso().Executar(1);

        Assert.Equal((25, 1), (inicio!.XpTotal, inicio.PalavrasParaReforcar));
        Assert.Equal((1, (decimal?)0.75m, false), (inicio.Temas[0].HistoriasConcluidas, inicio.Temas[0].AcertoMedio, inicio.Temas[0].Concluido));
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
    }

    [Fact]
    public async Task Continuar_prefere_o_tema_jogado_por_ultimo()
    {
        var historiaDoTrabalho = HistoriaDoTrabalho();
        Jogou(historiaDoCafe, 1, 4, dia: 5);
        Jogou(historiaDoTrabalho, 1, 4, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: historiaDoTrabalho).Executar(1);

        Assert.Equal("trabalho", inicio!.Continuar!.CodigoDoTema);
        Assert.Equal("A reunião", inicio.Continuar.TituloDaHistoria);
    }

    [Fact]
    public async Task Tema_jogado_por_ultimo_ja_concluido_cede_ao_primeiro_nao_concluido()
    {
        cafe.MinimoDeHistorias = 1;
        Jogou(historiaDoCafe, 4, 4, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: HistoriaDoTrabalho()).Executar(1);

        Assert.True(inicio!.Temas.Single(t => t.Codigo == "cafe").Concluido);
        Assert.Equal((1, 2), (inicio.Nivel.TemasConcluidos, inicio.Nivel.TotalDeTemas));
        Assert.Equal("trabalho", inicio.Continuar!.CodigoDoTema);
    }

    [Fact]
    public async Task Sem_tema_nao_concluido_com_historia_nao_ha_continuar()
    {
        cafe.MinimoDeHistorias = 1;
        Jogou(historiaDoCafe, 4, 4, dia: 6);

        var inicio = await CriarCaso().Executar(1);

        Assert.Null(inicio!.Continuar);
    }

    [Fact]
    public async Task Usuario_sem_nivel_devolve_nulo()
    {
        Assert.Null(await CriarCaso(semNivel: true).Executar(1));
    }

    private Historia Gerada(int id, Tema tema, string titulo, DateTime criadaEm, int usuarioId = 1, SituacaoDaHistoria situacao = SituacaoDaHistoria.Pronta) => new()
    {
        Id = id, TemaId = tema.Id, Tema = tema, UsuarioId = usuarioId, Titulo = titulo, CriadaEm = criadaEm,
        Origem = OrigemDaHistoria.Gerada, Situacao = situacao, Conteudo = ConteudoMinimo,
    };

    [Fact]
    public async Task Continuar_mostra_o_titulo_da_proxima_gerada_pronta()
    {
        var inicio = await CriarCaso(outrasHistorias:
        [
            Gerada(10, cafe, "Um muffin para viagem", new DateTime(2026, 11, 19)),
            Gerada(11, cafe, "A mais nova", new DateTime(2026, 11, 20)),
            Gerada(12, cafe, "Já jogada", new DateTime(2026, 11, 18), situacao: SituacaoDaHistoria.Jogada),
            Gerada(13, cafe, "De outro usuário", new DateTime(2026, 11, 17), usuarioId: 2),
        ]).Executar(1);

        Assert.Equal(("cafe", "Um muffin para viagem"), (inicio!.Continuar!.CodigoDoTema, inicio.Continuar.TituloDaHistoria));
    }

    [Fact]
    public async Task Tema_so_com_gerada_pronta_tem_historia()
    {
        cafe.MinimoDeHistorias = 1;
        Jogou(historiaDoCafe, 4, 4, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: Gerada(10, trabalho, "Reunião gerada", new DateTime(2026, 11, 19))).Executar(1);

        Assert.Equal([true, true], inicio!.Temas.Select(t => t.TemHistoria));
        Assert.Equal(("trabalho", "Reunião gerada"), (inicio.Continuar!.CodigoDoTema, inicio.Continuar.TituloDaHistoria));
    }

    [Fact]
    public async Task Sem_gerada_pronta_continuar_usa_o_titulo_da_base()
    {
        var inicio = await CriarCaso(outrasHistorias: Gerada(10, cafe, "Já jogada", new DateTime(2026, 11, 19), situacao: SituacaoDaHistoria.Jogada)).Executar(1);

        Assert.Equal("O primeiro café", inicio!.Continuar!.TituloDaHistoria);
    }

    [Fact]
    public async Task Proximo_nivel_e_o_seguinte_por_ordem_e_fica_bloqueado_ate_concluir_todos_os_temas()
    {
        cafe.MinimoDeHistorias = 1;
        Jogou(historiaDoCafe, 4, 4, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: HistoriaDoTrabalho()).Executar(1);

        Assert.Equal(new ProximoNivelDto("B1", "Intermediário", Liberado: false), inicio!.ProximoNivel);
    }

    [Fact]
    public async Task Concluir_todos_os_temas_libera_o_proximo_nivel()
    {
        var historiaDoTrabalho = HistoriaDoTrabalho();
        cafe.MinimoDeHistorias = 1;
        trabalho.MinimoDeHistorias = 1;
        Jogou(historiaDoCafe, 4, 4, dia: 5);
        Jogou(historiaDoTrabalho, 4, 4, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: historiaDoTrabalho).Executar(1);

        Assert.Equal(new ProximoNivelDto("B1", "Intermediário", Liberado: true), inicio!.ProximoNivel);
    }

    [Fact]
    public async Task Ultimo_nivel_nao_tem_proximo()
    {
        niveis.Todos.RemoveAll(n => n.Ordem > 2);

        var inicio = await CriarCaso().Executar(1);

        Assert.Null(inicio!.ProximoNivel);
    }

    [Fact]
    public async Task Sem_reposicao_em_andamento_nenhum_tema_esta_preparando()
    {
        var inicio = await CriarCaso().Executar(1);

        Assert.All(inicio!.Temas, tema => Assert.False(tema.PreparandoHistoria));
        Assert.False(inicio.Continuar!.PreparandoHistoria);
    }

    [Fact]
    public async Task Tema_com_reposicao_em_andamento_e_sem_gerada_pronta_esta_preparando_tambem_no_continuar()
    {
        reserva.Preparar(1, "cafe");
        reserva.Preparar(2, "trabalho");

        var inicio = await CriarCaso().Executar(1);

        Assert.Equal([true, false], inicio!.Temas.Select(t => t.PreparandoHistoria));
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
        Assert.True(inicio.Continuar.PreparandoHistoria);
    }

    [Fact]
    public async Task Com_gerada_pronta_o_tema_nao_esta_preparando_mesmo_com_reposicao_na_fila()
    {
        reserva.Preparar(1, "cafe");

        var inicio = await CriarCaso(outrasHistorias: Gerada(10, cafe, "Um muffin para viagem", new DateTime(2026, 11, 19))).Executar(1);

        Assert.False(inicio!.Temas.Single(t => t.Codigo == "cafe").PreparandoHistoria);
        Assert.False(inicio.Continuar!.PreparandoHistoria);
    }
}
