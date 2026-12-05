using Idioma.Aplicacao.Historias;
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

    private static Historia CriarHistoriaDoCafe() => new()
    {
        Id = 7,
        Titulo = "O primeiro café",
        Conteudo = ConteudoMinimo,
        Tema = new Tema
        {
            Codigo = "cafe",
            Nome = "Café",
            Personagens =
            [
                new TemaPersonagem { Personagem = new Personagem { Codigo = "marcus", Nome = "Marcus" } },
                new TemaPersonagem { Personagem = new Personagem { Codigo = "lia", Nome = "Lia" }, Protagonista = true },
            ],
        },
    };

    private readonly TentativasFalsas tentativas = new();
    private readonly FilaDeReservaFalsa reserva = new();

    private ObterProximaHistoria Criar(HistoriasFalsas historias) => new(historias, tentativas, reserva, reserva);

    private void Jogou(int usuarioId, int historiaId)
        => tentativas.Todas.Add(new Tentativa { UsuarioId = usuarioId, HistoriaId = historiaId, ConcluidaEm = DateTime.UtcNow });

    [Fact]
    public async Task Devolve_a_historia_com_o_tema_e_o_conteudo_lido()
    {
        var historia = await Criar(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, "cafe");

        Assert.NotNull(historia);
        Assert.Equal(7, historia.Id);
        Assert.Equal(new TemaDaHistoriaDto("cafe", "Café"), historia.Tema);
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
        return new TemaPersonagem
        {
            Personagem = new Personagem { Codigo = partes[0], Nome = partes[1], Figurante = partes[2] == "f" },
            Protagonista = partes[0] == "lia",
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
        var caso = new ObterHistoria(new HistoriasFalsas(historia));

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

        var registrar = new RegistrarTentativa(historias, new TentativasFalsas(), new PalavrasFalsas(), new UnidadeDeTrabalhoFalsa(), new FilaDeReservaFalsa(), TimeProvider.System);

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

        var historia = await new ObterProximaHistoria(new HistoriasFalsas(CriarHistoriaDoCafe()), tentativas, semReserva, semReserva).Executar(1, "cafe");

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

        var historia = await new ObterHistoria(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar(1, 7);

        Assert.False(historia!.JaJogada);
        Assert.False(historia.NovaEmPreparo);
    }

    /// Como o serviço com `Reserva:Habilitada = false`: aceita o pedido, mas nada fica em preparo.
    private sealed class ReservaDesligada : Idioma.Aplicacao.Reserva.IFilaDeReserva, Idioma.Aplicacao.Reserva.IEstadoDaReserva
    {
        public int Pedidos { get; private set; }

        public void Enfileirar(int usuarioId, string codigoDoTema) => Pedidos++;

        public void EnfileirarTodosOsTemas(int usuarioId) => Pedidos++;

        public bool EstaPreparando(int usuarioId, string codigoDoTema) => false;
    }
}
