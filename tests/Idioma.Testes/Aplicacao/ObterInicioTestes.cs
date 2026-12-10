using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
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
    private readonly Nivel b1;
    private readonly NiveisFalsos niveis = new();
    private readonly FilaDeReservaFalsa reserva = new();
    private int proximoId = 100;

    public ObterInicioTestes()
    {
        var lia = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia" };
        var marcus = new Personagem { Id = 2, Codigo = "marcus", Nome = "Marcus" };

        cafe = new Tema
        {
            Id = 1, Codigo = "cafe", Nome = "Café", Descricao = "Pedido no balcão", Ordem = 1,
            Personagens = [new TemaPersonagem { PersonagemId = 2, Personagem = marcus }, new TemaPersonagem { PersonagemId = 1, Personagem = lia, Protagonista = true }]
        };
        trabalho = new Tema { Id = 2, Codigo = "trabalho", Nome = "Trabalho", Descricao = "Reunião no escritório", Ordem = 2 };
        DegrausDeTeste.Para(cafe, primeiroId: 1);
        DegrausDeTeste.Para(trabalho, primeiroId: 4);

        usuario = new Usuario { Id = 1, Nome = "Natan", NivelAtual = new Nivel { Id = 1, Codigo = "A2", Nome = "Básico", Ordem = 2, Bairro = "Maple Street", Temas = [trabalho, cafe] } };
        b1 = NiveisDeTeste.B1();
        niveis.Todos.Add(usuario.NivelAtual);
        niveis.Todos.Add(new Nivel { Id = 3, Codigo = "C1", Nome = "Avançado", Ordem = 4, Bairro = "Maple Heights" });
        niveis.Todos.Add(b1);
        historiaDoCafe = Base(1, cafe, ordem: 1, "O primeiro café");
    }

    private static readonly PersonagensFalsos Protagonistas = new(
        new Personagem { Id = 1, Codigo = "lia", Nome = "Lia", Genero = Genero.Feminino },
        new Personagem { Id = 29, Codigo = "noah", Nome = "Noah", Genero = Genero.Masculino });

    private ObterInicio CriarCaso(bool semNivel = false, params Historia[] outrasHistorias)
    {
        var usuarioFinal = semNivel ? new Usuario { Id = 1, Nome = "Natan" } : usuario;
        return new ObterInicio(new UsuariosFalsos(usuarioFinal), tentativas, palavras, new HistoriasFalsas([historiaDoCafe, .. outrasHistorias]), niveis, Protagonistas, reserva);
    }

    private static Historia Base(int id, Tema tema, int ordem, string titulo)
    {
        var degrau = tema.Degraus[ordem - 1];
        return new Historia
        {
            Id = id, TemaId = tema.Id, Tema = tema, DegrauId = degrau.Id, Degrau = degrau, Titulo = titulo,
            Origem = OrigemDaHistoria.Base, Situacao = SituacaoDaHistoria.Pronta, Conteudo = ConteudoMinimo,
        };
    }

    private Historia HistoriaDoTrabalho() => Base(2, trabalho, ordem: 1, "A reunião");

    private void Jogou(Historia historia, int acertos, int total, int dia)
        => tentativas.Todas.Add(new Tentativa
        {
            UsuarioId = 1, HistoriaId = historia.Id, Historia = historia, Acertos = acertos, TotalDeInteracoes = total, ConcluidaEm = new DateTime(2026, 11, dia),
        });

    /// Duas histórias com acerto total no degrau (conclui o degrau).
    private void ConcluiuODegrau(Tema tema, int ordem, int dia)
    {
        var degrau = tema.Degraus[ordem - 1];
        for (var i = 0; i < 2; i++)
        {
            var id = proximoId++;
            tentativas.Todas.Add(new Tentativa
            {
                UsuarioId = 1, HistoriaId = id, Historia = new Historia { Id = id, TemaId = tema.Id, Tema = tema, DegrauId = degrau.Id, Degrau = degrau },
                Acertos = 4, TotalDeInteracoes = 4, ConcluidaEm = new DateTime(2026, 11, dia, 10, i, 0),
            });
        }
    }

    private void ConcluiuOLugar(Tema tema, int dia)
    {
        for (var ordem = 1; ordem <= 3; ordem++)
        {
            ConcluiuODegrau(tema, ordem, dia);
        }
    }

    [Fact]
    public async Task Sem_tentativas_mostra_tudo_zerado_e_sugere_o_primeiro_tema_com_historia()
    {
        var inicio = await CriarCaso().Executar(1);

        Assert.NotNull(inicio);
        Assert.Equal((0, 0), (inicio.XpTotal, inicio.PalavrasParaReforcar));
        Assert.Equal(new NivelDto("A2", "Básico", 0, 2, "Maple Street", Atual: true, new AjudaDto(false, false, false, false)), inicio.Nivel);
        Assert.Equal("A2", inicio.NivelAtual);
        Assert.Equal([new NivelDoSeletorDto("A2", "Básico", "Maple Street", Atual: true, Concluido: false)], inicio.Niveis);
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
        Assert.Equal("O primeiro café", inicio.Continuar.TituloDaHistoria);
        Assert.Equal(new DegrauResumoDto(1, "Pedir"), inicio.Continuar.Degrau);
        Assert.Equal([new PersonagemResumoDto("lia", "Lia"), new PersonagemResumoDto("marcus", "Marcus")], inicio.Continuar.Personagens);
        Assert.Equal([true, false], inicio.Temas.Select(t => t.TemHistoria));
        Assert.False(inicio.Temas[0].Concluido);
        Assert.Equal(1, inicio.Temas[0].DegrauAtual);
    }

    [Fact]
    public async Task Cada_tema_traz_os_tres_degraus_com_atual_e_bloqueados()
    {
        var inicio = await CriarCaso().Executar(1);

        Assert.Equal(
            [
                new DegrauDoTemaDto(1, "Pedir", 0, 2, null, 0.8m, false, Atual: true, Bloqueado: false),
                new DegrauDoTemaDto(2, "Escolher", 0, 2, null, 0.8m, false, Atual: false, Bloqueado: true),
                new DegrauDoTemaDto(3, "Resolver", 0, 2, null, 0.8m, false, Atual: false, Bloqueado: true),
            ],
            inicio!.Temas[0].Degraus);
    }

    [Fact]
    public async Task Soma_o_xp_conta_as_palavras_fracas_e_calcula_o_progresso_do_degrau()
    {
        tentativas.Todas.Add(new Tentativa { UsuarioId = 1, HistoriaId = 1, Historia = historiaDoCafe, Acertos = 3, TotalDeInteracoes = 4, XpGanho = 25, ConcluidaEm = new DateTime(2026, 11, 7) });
        tentativas.Todas.Add(new Tentativa { UsuarioId = 2, HistoriaId = 1, Historia = historiaDoCafe, Acertos = 4, TotalDeInteracoes = 4, XpGanho = 30, ConcluidaEm = new DateTime(2026, 11, 7) });
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "recommend", VezesVista = 1, VezesErrada = 1 });
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "latte", VezesVista = 1, VezesErrada = 0 });

        var inicio = await CriarCaso().Executar(1);

        Assert.Equal((25, 1), (inicio!.XpTotal, inicio.PalavrasParaReforcar));
        var degrau = inicio.Temas[0].Degraus[0];
        Assert.Equal((1, (decimal?)0.75m, false), (degrau.HistoriasConcluidas, degrau.AcertoMedio, degrau.Concluido));
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
    }

    [Fact]
    public async Task Concluir_o_degrau_1_abre_o_degrau_2_com_a_base_dele()
    {
        ConcluiuODegrau(cafe, 1, dia: 5);

        var inicio = await CriarCaso(outrasHistorias: Base(3, cafe, ordem: 2, "Doce ou forte?")).Executar(1);

        var tema = inicio!.Temas.Single(t => t.Codigo == "cafe");
        Assert.Equal(2, tema.DegrauAtual);
        Assert.Equal([true, false, false], tema.Degraus.Select(d => d.Concluido));
        Assert.Equal([false, true, false], tema.Degraus.Select(d => d.Atual));
        Assert.Equal([false, false, true], tema.Degraus.Select(d => d.Bloqueado));
        Assert.False(tema.Concluido);
        Assert.Equal(("cafe", "Doce ou forte?"), (inicio.Continuar!.CodigoDoTema, inicio.Continuar.TituloDaHistoria));
        Assert.Equal(new DegrauResumoDto(2, "Escolher"), inicio.Continuar.Degrau);
    }

    [Fact]
    public async Task Degrau_em_jogo_sem_historia_deixa_o_tema_sem_historia()
    {
        ConcluiuODegrau(cafe, 1, dia: 5);

        var inicio = await CriarCaso().Executar(1);

        Assert.False(inicio!.Temas.Single(t => t.Codigo == "cafe").TemHistoria);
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
    public async Task Lugar_concluido_tem_os_tres_degraus_concluidos_e_nenhum_atual()
    {
        ConcluiuOLugar(cafe, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: [Base(3, cafe, 3, "Base do degrau 3"), HistoriaDoTrabalho()]).Executar(1);

        var tema = inicio!.Temas.Single(t => t.Codigo == "cafe");
        Assert.True(tema.Concluido);
        Assert.Null(tema.DegrauAtual);
        Assert.All(tema.Degraus, d => Assert.True(d.Concluido && !d.Atual && !d.Bloqueado));
        Assert.True(tema.TemHistoria);
        Assert.Equal((1, 2), (inicio.Nivel.TemasConcluidos, inicio.Nivel.TotalDeTemas));
        Assert.Equal("trabalho", inicio.Continuar!.CodigoDoTema);
    }

    [Fact]
    public async Task Sem_tema_nao_concluido_com_historia_nao_ha_continuar()
    {
        ConcluiuOLugar(cafe, dia: 6);

        var inicio = await CriarCaso().Executar(1);

        Assert.Null(inicio!.Continuar);
    }

    [Fact]
    public async Task Usuario_sem_nivel_devolve_nulo()
    {
        Assert.Null(await CriarCaso(semNivel: true).Executar(1));
    }

    private static Historia Gerada(int id, Tema tema, string titulo, DateTime criadaEm, int usuarioId = 1, SituacaoDaHistoria situacao = SituacaoDaHistoria.Pronta, int ordem = 1)
    {
        var degrau = tema.Degraus[ordem - 1];
        return new Historia
        {
            Id = id, TemaId = tema.Id, Tema = tema, DegrauId = degrau.Id, Degrau = degrau, UsuarioId = usuarioId, Titulo = titulo, CriadaEm = criadaEm,
            Origem = OrigemDaHistoria.Gerada, Situacao = situacao, Conteudo = ConteudoMinimo,
        };
    }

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
    public async Task Gerada_pronta_de_outro_degrau_nao_e_a_proxima()
    {
        ConcluiuODegrau(cafe, 1, dia: 5);

        var inicio = await CriarCaso(outrasHistorias:
        [
            Gerada(10, cafe, "Do degrau 1", new DateTime(2026, 11, 19)),
            Gerada(11, cafe, "Do degrau 2", new DateTime(2026, 11, 20), ordem: 2),
        ]).Executar(1);

        Assert.Equal("Do degrau 2", inicio!.Continuar!.TituloDaHistoria);
    }

    [Fact]
    public async Task Tema_so_com_gerada_pronta_tem_historia()
    {
        ConcluiuOLugar(cafe, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: [Base(3, cafe, 3, "Base do degrau 3"), Gerada(10, trabalho, "Reunião gerada", new DateTime(2026, 11, 19))]).Executar(1);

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
    public async Task Proximo_nivel_e_o_seguinte_por_ordem_e_fica_bloqueado_ate_concluir_todos_os_lugares()
    {
        ConcluiuOLugar(cafe, dia: 6);
        ConcluiuODegrau(trabalho, 1, dia: 7);
        ConcluiuODegrau(trabalho, 2, dia: 7);

        var inicio = await CriarCaso(outrasHistorias: HistoriaDoTrabalho()).Executar(1);

        Assert.Equal(new ProximoNivelDto("B1", "Intermediário", Liberado: false, "Maple Avenue", EmBreve: true), inicio!.ProximoNivel);
    }

    [Fact]
    public async Task Concluir_todos_os_lugares_libera_o_proximo_nivel()
    {
        ConcluiuOLugar(cafe, dia: 5);
        ConcluiuOLugar(trabalho, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: HistoriaDoTrabalho()).Executar(1);

        Assert.Equal(new ProximoNivelDto("B1", "Intermediário", Liberado: true, "Maple Avenue", EmBreve: true), inicio!.ProximoNivel);
        Assert.Equal((2, 2), (inicio.Nivel.TemasConcluidos, inicio.Nivel.TotalDeTemas));
    }

    /// O B1 com um lugar (o hotel, 3 degraus) e a base do degrau 1.
    private Historia AbrirOHotel()
    {
        var hotel = new Tema { Id = 7, Codigo = "hotel", Nome = "Hotel", Descricao = "Check-in", Ordem = 7, Nivel = b1 };
        DegrausDeTeste.Para(hotel, primeiroId: 19);
        b1.Temas = [hotel];
        return Base(1201, hotel, ordem: 1, "Três noites no Avenue Hotel");
    }

    [Fact]
    public async Task Com_o_A2_concluido_e_o_B1_com_lugares_o_proximo_nivel_esta_liberado_e_nao_em_breve()
    {
        AbrirOHotel();
        ConcluiuOLugar(cafe, dia: 5);
        ConcluiuOLugar(trabalho, dia: 6);

        var inicio = await CriarCaso(outrasHistorias: HistoriaDoTrabalho()).Executar(1);

        Assert.Equal(new ProximoNivelDto("B1", "Intermediário", Liberado: true, "Maple Avenue", EmBreve: false), inicio!.ProximoNivel);
        Assert.Equal([new NivelDoSeletorDto("A2", "Básico", "Maple Street", Atual: true, Concluido: true)], inicio.Niveis);
    }

    [Fact]
    public async Task No_B1_mostra_a_Maple_Avenue_com_a_ajuda_do_B1_e_o_seletor_com_os_dois_bairros()
    {
        var baseDoHotel = AbrirOHotel();
        ConcluiuOLugar(cafe, dia: 5);
        ConcluiuOLugar(trabalho, dia: 6);
        usuario.NivelAtual = b1;

        var inicio = await CriarCaso(outrasHistorias: [HistoriaDoTrabalho(), baseDoHotel]).Executar(1);

        Assert.Equal(new NivelDto("B1", "Intermediário", 0, 1, "Maple Avenue", Atual: true, new AjudaDto(true, true, false, true)), inicio!.Nivel);
        Assert.Equal("B1", inicio.NivelAtual);
        Assert.Equal(
            [
                new NivelDoSeletorDto("A2", "Básico", "Maple Street", Atual: false, Concluido: true),
                new NivelDoSeletorDto("B1", "Intermediário", "Maple Avenue", Atual: true, Concluido: false),
            ],
            inicio.Niveis);
        Assert.Equal(["hotel"], inicio.Temas.Select(t => t.Codigo));
        Assert.Equal(("hotel", "Três noites no Avenue Hotel"), (inicio.Continuar!.CodigoDoTema, inicio.Continuar.TituloDaHistoria));
        Assert.Equal(new ProximoNivelDto("C1", "Avançado", Liberado: false, "Maple Heights", EmBreve: true), inicio.ProximoNivel);
    }

    [Fact]
    public async Task No_B1_o_A2_pode_ser_revisitado_pelo_codigo()
    {
        AbrirOHotel();
        usuario.NivelAtual = b1;

        var inicio = await CriarCaso().Executar(1, "a2");

        Assert.Equal(("A2", false), (inicio!.Nivel.Codigo, inicio.Nivel.Atual));
        Assert.Equal("B1", inicio.NivelAtual);
        Assert.Equal(["cafe", "trabalho"], inicio.Temas.Select(t => t.Codigo));
        Assert.Equal("C1", inicio.ProximoNivel!.Codigo);
    }

    [Fact]
    public async Task Nivel_ainda_nao_alcancado_e_barrado_e_codigo_inexistente_devolve_nulo()
    {
        AbrirOHotel();

        await Assert.ThrowsAsync<NivelNaoAlcancado>(() => CriarCaso().Executar(1, "B1"));
        Assert.Null(await CriarCaso().Executar(1, "Z9"));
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

    [Fact]
    public async Task Gerada_pronta_de_degrau_antigo_nao_impede_o_aviso_de_preparo()
    {
        ConcluiuODegrau(cafe, 1, dia: 5);
        reserva.Preparar(1, "cafe");

        var inicio = await CriarCaso(outrasHistorias: [Gerada(10, cafe, "Do degrau 1", new DateTime(2026, 11, 19)), Base(3, cafe, 2, "Base 2")]).Executar(1);

        Assert.True(inicio!.Temas.Single(t => t.Codigo == "cafe").PreparandoHistoria);
    }
}
