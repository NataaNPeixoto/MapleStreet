using Idioma.Dominio.Entidades;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Idioma.Testes.Infraestrutura;

/// O elenco de cada lugar no seed (`TemasPersonagens`, ADR 020 e 021): os protagonistas (Lia e Noah) em todos os temas
/// e qualquer outro personagem num tema só. Lê os dados iniciais do modelo do EF, sem banco.
public class ElencoDosTemasTestes
{
    private const int Lia = 1;
    private const int Noah = 29;
    private static readonly int[] Protagonistas = [Lia, Noah];

    /// (TemaId, PersonagemId, Protagonista) de cada participação do seed.
    public static IReadOnlyList<(int TemaId, int PersonagemId, bool Protagonista)> Participacoes()
        => SeedDe<TemaPersonagem>()
            .Select(linha => ((int)linha["TemaId"]!, (int)linha["PersonagemId"]!, (bool)linha["Protagonista"]!))
            .ToList();

    /// Código de cada personagem do seed, pelo id.
    public static IReadOnlyDictionary<int, string> CodigosDosPersonagens()
        => SeedDe<Personagem>().ToDictionary(linha => (int)linha["Id"]!, linha => (string)linha["Codigo"]!);

    /// Os dados iniciais (`HasData`) de uma entidade, pelo modelo de design (o modelo de execução não guarda o seed).
    private static List<IDictionary<string, object?>> SeedDe<T>()
    {
        var opcoes = new DbContextOptionsBuilder<IdiomaDbContext>()
            .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=IdiomaNuncaAberto;Trusted_Connection=True")
            .Options;
        using var banco = new IdiomaDbContext(opcoes);
        var modelo = banco.GetService<IDesignTimeModel>().Model;
        return modelo.FindEntityType(typeof(T))!.GetSeedData().Select(linha => (IDictionary<string, object?>)linha.ToDictionary()).ToList();
    }

    /// Voz de cada personagem do seed, pelo código.
    public static IReadOnlyDictionary<string, string> VozesDosPersonagens()
        => SeedDe<Personagem>().ToDictionary(linha => (string)linha["Codigo"]!, linha => (string)linha["Voz"]!);

    /// Gênero de cada personagem do seed, pelo código.
    public static IReadOnlyDictionary<string, string> GenerosDosPersonagens()
        => SeedDe<Personagem>().ToDictionary(linha => (string)linha["Codigo"]!, linha => linha["Genero"]!.ToString()!);

    [Fact]
    public void A_Lia_e_o_Noah_sao_os_protagonistas_de_todos_os_temas_e_ninguem_mais_e_protagonista()
    {
        var participacoes = Participacoes();
        var temas = participacoes.Select(p => p.TemaId).Distinct().ToList();

        Assert.Equal(14, temas.Count);
        Assert.All(temas, tema => Assert.Contains((tema, Lia, true), participacoes));
        Assert.All(temas, tema => Assert.Contains((tema, Noah, true), participacoes));
        Assert.All(participacoes.Where(p => p.Protagonista), p => Assert.Contains(p.PersonagemId, Protagonistas));
        Assert.All(participacoes.Where(p => Protagonistas.Contains(p.PersonagemId)), p => Assert.True(p.Protagonista));
    }

    [Fact]
    public void O_Noah_e_um_homem_e_a_Lia_uma_mulher()
    {
        var codigos = CodigosDosPersonagens();
        var generos = GenerosDosPersonagens();

        Assert.Equal("noah", codigos[Noah]);
        Assert.Equal("Masculino", generos["noah"]);
        Assert.Equal("Feminino", generos["lia"]);
        Assert.Equal(codigos.Count, generos.Count);
    }

    [Fact]
    public void Nenhum_personagem_alem_dos_protagonistas_participa_de_mais_de_um_tema()
    {
        var codigos = CodigosDosPersonagens();
        var repetidos = Participacoes()
            .Where(p => !Protagonistas.Contains(p.PersonagemId))
            .GroupBy(p => p.PersonagemId)
            .Where(grupo => grupo.Count() > 1)
            .Select(grupo => $"{codigos[grupo.Key]} (temas {string.Join(", ", grupo.Select(p => p.TemaId))})")
            .ToList();

        Assert.True(repetidos.Count == 0, $"Personagens em mais de um tema: {string.Join("; ", repetidos)}");
    }

    [Fact]
    public void Todo_personagem_participa_de_algum_tema()
    {
        var participantes = Participacoes().Select(p => p.PersonagemId).ToHashSet();

        var sobrando = CodigosDosPersonagens().Where(p => !participantes.Contains(p.Key)).Select(p => p.Value).ToList();

        Assert.True(sobrando.Count == 0, $"Personagens sem tema: {string.Join(", ", sobrando)}");
    }
}
