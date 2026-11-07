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
    private readonly Usuario usuario;

    public ObterInicioTestes()
    {
        var lia = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia" };
        var marcus = new Personagem { Id = 2, Codigo = "marcus", Nome = "Marcus" };

        var cafe = new Tema
        {
            Id = 1, Codigo = "cafe", Nome = "Café", Descricao = "Pedido no balcão", MinimoDeHistorias = 3, AcertoMinimo = 0.8m, Ordem = 1,
            Personagens = [new TemaPersonagem { Personagem = marcus }, new TemaPersonagem { Personagem = lia, Protagonista = true }]
        };
        var trabalho = new Tema
        {
            Id = 2, Codigo = "trabalho", Nome = "Trabalho", Descricao = "Reunião no escritório", MinimoDeHistorias = 3, AcertoMinimo = 0.8m, Ordem = 2
        };

        usuario = new Usuario { Id = 1, Nome = "Natan", NivelAtual = new Nivel { Codigo = "A2", Nome = "Básico", Temas = [trabalho, cafe] } };
        historiaDoCafe = new Historia
        {
            Id = 1, TemaId = cafe.Id, Tema = cafe, Titulo = "O primeiro café",
            Origem = OrigemDaHistoria.Base, Situacao = SituacaoDaHistoria.Pronta, Conteudo = ConteudoMinimo,
        };
    }

    private ObterInicio CriarCaso(bool semNivel = false)
    {
        var usuarioFinal = semNivel ? new Usuario { Id = 1, Nome = "Natan" } : usuario;
        return new ObterInicio(new UsuariosFalsos(usuarioFinal), tentativas, palavras, new HistoriasFalsas(historiaDoCafe));
    }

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
    public async Task Usuario_sem_nivel_devolve_nulo()
    {
        Assert.Null(await CriarCaso(semNivel: true).Executar(1));
    }
}
