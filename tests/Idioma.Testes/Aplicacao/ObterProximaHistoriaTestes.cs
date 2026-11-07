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

    private sealed class RepositorioFalso(Historia? historia) : IRepositorioDeHistorias
    {
        public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
            => Task.FromResult(historia?.Tema?.Codigo == codigoDoTema ? historia : null);

        // Provisório: trocado por HistoriasFalsas na Tarefa 3 do plano da entrega 04.
        public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
            => Task.FromResult(historia?.Id == id ? historia : null);

        public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
            => Task.FromResult<IReadOnlyList<Historia>>(historia is null ? [] : [historia]);
    }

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
        var historia = await new ObterProximaHistoria(new RepositorioFalso(CriarHistoriaDoCafe())).Executar("cafe");

        Assert.NotNull(historia);
        Assert.Equal(7, historia.Id);
        Assert.Equal(new TemaDaHistoriaDto("cafe", "Café"), historia.Tema);
        Assert.Equal(2, historia.Conteudo.Passos.Count);
        Assert.IsType<PassoDeFala>(historia.Conteudo.Passos[1]);
    }

    [Fact]
    public async Task Lista_o_protagonista_primeiro()
    {
        var historia = await new ObterProximaHistoria(new RepositorioFalso(CriarHistoriaDoCafe())).Executar("cafe");

        Assert.Equal(
            new[] { new PersonagemDaHistoriaDto("lia", "Lia", true), new PersonagemDaHistoriaDto("marcus", "Marcus", false) },
            historia!.Personagens);
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_tema_nao_tem_historia()
    {
        var historia = await new ObterProximaHistoria(new RepositorioFalso(CriarHistoriaDoCafe())).Executar("trabalho");

        Assert.Null(historia);
    }
}
