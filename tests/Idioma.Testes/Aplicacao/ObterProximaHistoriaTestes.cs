using Idioma.Aplicacao.Historias;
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

    [Fact]
    public async Task Devolve_a_historia_com_o_tema_e_o_conteudo_lido()
    {
        var historia = await new ObterProximaHistoria(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar("cafe");

        Assert.NotNull(historia);
        Assert.Equal(7, historia.Id);
        Assert.Equal(new TemaDaHistoriaDto("cafe", "Café"), historia.Tema);
        Assert.Equal(2, historia.Conteudo.Passos.Count);
        Assert.IsType<PassoDeFala>(historia.Conteudo.Passos[1]);
    }

    [Fact]
    public async Task Lista_o_protagonista_primeiro()
    {
        var historia = await new ObterProximaHistoria(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar("cafe");

        Assert.Equal(
            new[] { new PersonagemDaHistoriaDto("lia", "Lia", true), new PersonagemDaHistoriaDto("marcus", "Marcus", false) },
            historia!.Personagens);
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_tema_nao_tem_historia()
    {
        var historia = await new ObterProximaHistoria(new HistoriasFalsas(CriarHistoriaDoCafe())).Executar("trabalho");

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
}
