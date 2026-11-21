using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Infraestrutura;

/// As histórias-base escritas à mão: fallback permanente de cada tema e exemplo de qualidade para a IA.
public class HistoriasBaseTestes
{
    /// Código do tema, JSON da história-base e participantes reais do tema (seed de `TemasPersonagens`).
    public static TheoryData<string, string, string[]> Historias => new()
    {
        { "cafe", HistoriaBaseDoCafe.Json, ["lia", "marcus"] },
        { "restaurante", HistoriaBaseDoRestaurante.Json, ["lia", "oliver", "garcom"] },
        { "saude", HistoriaBaseDaSaude.Json, ["lia", "priya", "farmaceutico"] },
        { "trabalho", HistoriaBaseDoTrabalho.Json, ["lia", "colega", "chefe"] },
    };

    [Theory]
    [MemberData(nameof(Historias))]
    public void Passa_no_validador_com_os_participantes_do_tema(string tema, string json, string[] participantes)
    {
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var erros = ValidadorDeHistoria.Validar(conteudo, new ContextoDaValidacao(participantes, "lia", []));

        Assert.True(erros.Count == 0, $"{tema}: {string.Join(" | ", erros)}");
    }

    [Theory]
    [MemberData(nameof(Historias))]
    public void Todos_os_participantes_falam_e_o_vocabulario_cobre_os_termos_das_interacoes(string tema, string json, string[] participantes)
    {
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var falantes = conteudo.Passos.OfType<PassoDeFala>().Select(f => f.Falante).ToHashSet();
        Assert.True(participantes.All(falantes.Contains), $"{tema}: nem todos os participantes falam.");

        var termos = conteudo.Passos.Select(p => p switch
        {
            PassoDeCompreensao c => c.Termo,
            PassoSuaVez s => s.Termo,
            PassoDeEscuta e => e.Termo,
            PassoDeCompletar c => c.Termo,
            _ => null,
        }).OfType<string>();
        var vocabulario = conteudo.Vocabulario.Select(v => v.En).ToList();
        Assert.All(termos, termo => Assert.Contains(termo, vocabulario));
    }

    [Theory]
    [MemberData(nameof(Historias))]
    public void Volta_igual_depois_de_escrita_e_lida_de_novo(string tema, string json, string[] participantes)
    {
        _ = participantes;
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var relida = SerializacaoDaHistoria.Ler(SerializacaoDaHistoria.Escrever(conteudo));

        Assert.True(SerializacaoDaHistoria.Escrever(relida) == SerializacaoDaHistoria.Escrever(conteudo), $"{tema}: ida e volta mudou o conteúdo.");
    }
}
