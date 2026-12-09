using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

public class ObterProximaHistoriaTestes
{
    private const string ConteudoMinimo = """
        { "titulo": "T", "tituloPt": "T pt", "situacao": "s",
          "passos": [ { "tipo": "narracao", "texto": "N" }, { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [ { "en": "Hi", "pt": "Oi" } ] } ],
          "vocabulario": [] }
        """;

    /// A base do degrau 1 do café (id 7); o tema tem 3 degraus (ids 1 a 3).
    private static Historia CriarHistoriaDoCafe()
    {
        var tema = new Tema
        {
            Id = 1,
            Codigo = "cafe",
            Nome = "Café",
            Nivel = NiveisDeTeste.A2(),
            Personagens =
            [
                new TemaPersonagem { Personagem = new Personagem { Codigo = "marcus", Nome = "Marcus" } },
                new TemaPersonagem { PersonagemId = 1, Personagem = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia" }, Protagonista = true },
            ],
        };
        var degraus = DegrausDeTeste.Para(tema, primeiroId: 1);
        return new Historia { Id = 7, Titulo = "O primeiro café", Conteudo = ConteudoMinimo, Tema = tema, TemaId = 1, Degrau = degraus[0], DegrauId = 1 };
    }

    /// Uma base de outro degrau no mesmo tema da história dada.
    private static Historia BaseDoDegrau(Historia doCafe, int ordem, int id)
    {
        var degrau = doCafe.Tema!.Degraus[ordem - 1];
        return new Historia { Id = id, Titulo = $"Base do degrau {ordem}", Conteudo = ConteudoMinimo, Tema = doCafe.Tema, TemaId = 1, Degrau = degrau, DegrauId = degrau.Id };
    }

    private readonly TentativasFalsas tentativas = new();
    private readonly FilaDeReservaFalsa reserva = new();
    private readonly UsuariosNoNivel usuarios = new(NiveisDeTeste.A2());

    private ObterProximaHistoria Criar(HistoriasFalsas historias, IFilaDeReserva? fila = null, IEstadoDaReserva? estado = null)
    {
        var temas = new TemasFalsos(historias.Todas.Select(h => h.Tema!).DistinctBy(t => t.Codigo).ToArray());
        return new(usuarios, new ObterProgressoDoTema(temas, tentativas), historias, tentativas, estado ?? reserva, fila ?? reserva, new AcessoAoNivel(usuarios));
    }

    /// A mesma história, mas num lugar do B1 (o "hotel").
    private static Historia NoB1(Historia doCafe)
    {
        doCafe.Tema!.Codigo = "hotel";
        doCafe.Tema.Nivel = NiveisDeTeste.B1();
        return doCafe;
    }

    [Fact]
    public async Task Lugar_de_nivel_nao_alcancado_e_barrado()
    {
        var historia = NoB1(CriarHistoriaDoCafe());

        var erro = await Assert.ThrowsAsync<NivelNaoAlcancado>(() => Criar(new HistoriasFalsas(historia)).Executar(1, "hotel"));

        Assert.Equal("B1", erro.CodigoDoNivel);
        Assert.Empty(reserva.Pedidos);
    }

    [Fact]
    public async Task No_nivel_alcancado_a_historia_traz_o_nivel_e_a_ajuda_dele()
    {
        usuarios.Nivel = NiveisDeTeste.B1();
        var historia = NoB1(CriarHistoriaDoCafe());

        var dto = await Criar(new HistoriasFalsas(historia)).Executar(1, "hotel");

        Assert.Equal(new NivelDaHistoriaDto("B1", "Intermediário", "Maple Avenue"), dto!.Nivel);
        Assert.Equal(new AjudaDto(PerguntasEmIngles: true, TraducaoEscondida: true, DevagarSoDepoisDeOuvir: false, EscutaFraseInteira: true), dto.Ajuda);
    }

    [Fact]
    public async Task Um_lugar_do_A2_continua_aberto_no_B1_com_a_ajuda_do_A2()
    {
        usuarios.Nivel = NiveisDeTeste.B1();

        var dto = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.Equal("A2", dto!.Nivel.Codigo);
        Assert.False(dto.Ajuda.PerguntasEmIngles);
    }

    [Fact]
    public async Task Obter_por_id_barra_historia_de_nivel_nao_alcancado()
    {
        var historia = NoB1(CriarHistoriaDoCafe());

        await Assert.ThrowsAsync<NivelNaoAlcancado>(() => new ObterHistoria(new HistoriasFalsas(historia), new AcessoAoNivel(usuarios)).Executar(1, 7));
    }

    private void Jogou(int usuarioId, int historiaId)
        => tentativas.Todas.Add(new Tentativa { UsuarioId = usuarioId, HistoriaId = historiaId, ConcluidaEm = DateTime.UtcNow });

    /// Tentativas com acerto total em duas histórias (ids `primeiraHistoria` e seguinte) do degrau.
    private void ConcluiuODegrau(Historia doCafe, int ordem, int primeiraHistoria)
    {
        var degrau = doCafe.Tema!.Degraus[ordem - 1];
        for (var id = primeiraHistoria; id < primeiraHistoria + 2; id++)
        {
            tentativas.Todas.Add(new Tentativa
            {
                UsuarioId = 1, HistoriaId = id, Historia = new Historia { Id = id, TemaId = 1, DegrauId = degrau.Id },
                Acertos = 4, TotalDeInteracoes = 4, ConcluidaEm = new DateTime(2026, 12, ordem, 10, id % 60, 0),
            });
        }
    }

    [Fact]
    public async Task Com_o_degrau_1_concluido_devolve_a_base_do_degrau_2()
    {
        var doCafe = CriarHistoriaDoCafe();
        ConcluiuODegrau(doCafe, 1, primeiraHistoria: 40);

        var historia = await Criar(new HistoriasFalsas(doCafe, BaseDoDegrau(doCafe, 2, 8), BaseDoDegrau(doCafe, 3, 9))).Executar(1, "cafe");

        Assert.Equal(8, historia!.Id);
        Assert.Equal(new DegrauResumoDto(2, "Escolher"), historia.Degrau);
    }

    [Fact]
    public async Task Gerada_pronta_de_um_degrau_ja_concluido_nao_e_oferecida()
    {
        var doCafe = CriarHistoriaDoCafe();
        ConcluiuODegrau(doCafe, 1, primeiraHistoria: 40);
        var geradaDoDegrau1 = CriarGerada(20, 1, DateTime.UtcNow);

        var historia = await Criar(new HistoriasFalsas(doCafe, geradaDoDegrau1, BaseDoDegrau(doCafe, 2, 8))).Executar(1, "cafe");

        Assert.Equal(8, historia!.Id);
    }

    [Fact]
    public async Task Com_o_lugar_concluido_devolve_a_do_ultimo_degrau()
    {
        var doCafe = CriarHistoriaDoCafe();
        ConcluiuODegrau(doCafe, 1, primeiraHistoria: 40);
        ConcluiuODegrau(doCafe, 2, primeiraHistoria: 42);
        ConcluiuODegrau(doCafe, 3, primeiraHistoria: 44);

        var historia = await Criar(new HistoriasFalsas(doCafe, BaseDoDegrau(doCafe, 2, 8), BaseDoDegrau(doCafe, 3, 9))).Executar(1, "cafe");

        Assert.Equal((9, 3), (historia!.Id, historia.Degrau.Ordem));
    }

    [Fact]
    public async Task Degrau_em_jogo_sem_historia_devolve_nulo()
    {
        var doCafe = CriarHistoriaDoCafe();
        ConcluiuODegrau(doCafe, 1, primeiraHistoria: 40);

        Assert.Null(await Criar(new HistoriasFalsas(doCafe)).Executar(1, "cafe"));
    }

    [Fact]
    public async Task Devolve_a_historia_com_o_tema_e_o_conteudo_lido()
    {
        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.NotNull(historia);
        Assert.Equal(7, historia.Id);
        Assert.Equal(new TemaDaHistoriaDto("cafe", "Café", 3), historia.Tema);
        Assert.Equal(new DegrauResumoDto(1, "Pedir"), historia.Degrau);
        Assert.Equal(2, historia.Conteudo.Passos.Count);
        Assert.IsType<PassoDeFala>(historia.Conteudo.Passos[1]);
    }

    [Fact]
    public async Task Lista_o_protagonista_primeiro()
    {
        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.Equal(
            new[] { new PersonagemDaHistoriaDto("lia", "Lia", true), new PersonagemDaHistoriaDto("marcus", "Marcus", false) },
            historia!.Personagens);
    }

    [Theory]
    [InlineData("restaurante", "lia:Lia:n", "ben:Ben:f", "oliver:Oliver:n", "lia,oliver,ben")]
    [InlineData("saude", "mrlee:Mr. Lee:f", "priya:Priya:n", "lia:Lia:n", "lia,priya,mrlee")]
    [InlineData("trabalho", "chefe:Mrs. Carter:f", "lia:Lia:n", "colega:Maya:f", "lia,colega,chefe")]
    public async Task Lista_protagonista_depois_nao_figurantes_depois_figurantes(
        string codigoDoTema, string primeiro, string segundo, string terceiro, string ordemEsperada)
    {
        var historia = CriarHistoriaDoCafe();
        historia.Tema!.Codigo = codigoDoTema;
        historia.Tema.Personagens = [.. new[] { primeiro, segundo, terceiro }.Select(CriarParticipacao)];

        var dto = await Criar(new HistoriasFalsas(historia)).Executar(1, codigoDoTema);

        Assert.Equal(ordemEsperada.Split(','), dto!.Personagens.Select(p => p.Codigo));
    }

    /// "codigo:Nome:f" cria um figurante e "codigo:Nome:n" um não figurante; a Lia é a protagonista.
    private static TemaPersonagem CriarParticipacao(string descricao)
    {
        var partes = descricao.Split(':');
        var lia = partes[0] == "lia";
        return new TemaPersonagem
        {
            PersonagemId = lia ? 1 : 0,
            Personagem = new Personagem { Id = lia ? 1 : 0, Codigo = partes[0], Nome = partes[1], Figurante = partes[2] == "f" },
            Protagonista = lia,
        };
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_tema_nao_tem_historia()
    {
        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "trabalho");

        Assert.Null(historia);
    }

    [Fact]
    public async Task Obter_por_id_respeita_o_dono_da_historia()
    {
        var historia = CriarHistoriaDoCafe();
        var caso = new ObterHistoria(new HistoriasFalsas(historia), new AcessoAoNivel(usuarios));

        Assert.Equal(7, (await caso.Executar(1, 7))!.Id);
        historia.UsuarioId = 2;
        Assert.Null(await caso.Executar(1, 7));
        Assert.Null(await caso.Executar(1, 99));
    }

    private static Historia CriarGerada(int id, int usuarioId, DateTime criadaEm)
    {
        var historia = CriarHistoriaDoCafe();
        historia.Id = id;
        historia.UsuarioId = usuarioId;
        historia.Origem = OrigemDaHistoria.Gerada;
        historia.Situacao = SituacaoDaHistoria.Pronta;
        historia.CriadaEm = criadaEm;
        return historia;
    }

    [Fact]
    public async Task Historia_gerada_pronta_do_usuario_tem_prioridade_sobre_a_base()
    {
        var hoje = new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc);
        var historias = new HistoriasFalsas(CriarHistoriaDoCafe(), CriarGerada(21, 1, hoje), CriarGerada(20, 1, hoje.AddHours(-1)), CriarGerada(30, 2, hoje.AddHours(-2)));
        var caso = Criar(historias);

        Assert.Equal(20, (await caso.Executar(1, "cafe"))!.Id);
        Assert.Equal(30, (await caso.Executar(2, "cafe"))!.Id);
        Assert.Equal(7, (await caso.Executar(3, "cafe"))!.Id);
    }

    [Fact]
    public async Task Depois_de_jogada_a_gerada_da_lugar_a_base()
    {
        var historias = new HistoriasFalsas(CriarHistoriaDoCafe(), CriarGerada(20, 1, DateTime.UtcNow));
        var caso = Criar(historias);

        var registrar = new RegistrarTentativa(historias, new TentativasFalsas(), new PalavrasFalsas(), new UnidadeDeTrabalhoFalsa(), new FilaDeReservaFalsa(), new AcessoAoNivel(usuarios), TimeProvider.System);

        Assert.Equal(20, (await caso.Executar(1, "cafe"))!.Id);
        await registrar.Executar(1, 20, new NovaTentativaDto(DateTime.UtcNow, []));

        Assert.Equal(7, (await caso.Executar(1, "cafe"))!.Id);
    }

    [Fact]
    public async Task Historia_nunca_jogada_nao_avisa_nem_pede_reposicao()
    {
        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.False(historia!.JaJogada);
        Assert.False(historia.NovaEmPreparo);
        Assert.Empty(reserva.Pedidos);
    }

    [Fact]
    public async Task Base_ja_jogada_com_reposicao_em_andamento_avisa_sem_pedir_outra()
    {
        Jogou(1, 7);
        reserva.Preparar(1, "cafe");

        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.True(historia!.JaJogada);
        Assert.True(historia.NovaEmPreparo);
        Assert.Empty(reserva.Pedidos);
    }

    [Fact]
    public async Task Base_ja_jogada_sem_nada_em_preparo_pede_a_reposicao_do_tema()
    {
        Jogou(1, 7);

        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.True(historia!.JaJogada);
        Assert.Equal([(1, "cafe")], reserva.Pedidos);
        Assert.True(historia.NovaEmPreparo);
    }

    [Fact]
    public async Task Com_a_reserva_desligada_o_pedido_e_ignorado_e_nada_fica_em_preparo()
    {
        Jogou(1, 7);
        var semReserva = new ReservaDesligada();

        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe()), semReserva, semReserva).Executar(1, "cafe");

        Assert.True(historia!.JaJogada);
        Assert.False(historia.NovaEmPreparo);
        Assert.Equal(1, semReserva.Pedidos);
    }

    [Fact]
    public async Task Tentativa_de_outro_usuario_nao_conta_como_jogada()
    {
        Jogou(2, 7);

        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.False(historia!.JaJogada);
        Assert.Empty(reserva.Pedidos);
    }

    [Fact]
    public async Task Obter_por_id_nunca_avisa_que_ja_foi_jogada()
    {
        Jogou(1, 7);

        var historia = await new ObterHistoria(new HistoriasFalsas(CriarHistoriaDoCafe()), new AcessoAoNivel(usuarios)).Executar(1, 7);

        Assert.False(historia!.JaJogada);
        Assert.False(historia.NovaEmPreparo);
    }

    /// Como o serviço com `Reserva:Habilitada = false`: aceita o pedido, mas nada fica em preparo.
    private sealed class ReservaDesligada : Idioma.Aplicacao.Reserva.IFilaDeReserva, Idioma.Aplicacao.Reserva.IEstadoDaReserva
    {
        public int Pedidos { get; private set; }

        public void Enfileirar(int usuarioId, string codigoDoTema) => Pedidos++;

        public void EnfileirarTemas(int usuarioId, IReadOnlyList<string> codigosDosTemas) => Pedidos++;

        public bool EstaPreparando(int usuarioId, string codigoDoTema) => false;
    }
}
