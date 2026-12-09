using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Infraestrutura;

/// As histórias-base escritas à mão: fallback permanente de cada degrau e exemplo de qualidade para a IA.
public class HistoriasBaseTestes
{
    private static readonly string[] Cafe = ["lia", "marcus"];
    private static readonly string[] Restaurante = ["lia", "oliver", "garcom"];
    private static readonly string[] Saude = ["lia", "priya", "farmaceutico"];
    private static readonly string[] Trabalho = ["lia", "colega", "chefe"];
    private static readonly string[] Mercado = ["lia", "grace", "caixa"];
    private static readonly string[] Estacao = ["lia", "theo", "bilheteiro"];

    /// Tema e degrau (só para a mensagem), JSON, participantes reais do tema (seed de `TemasPersonagens`)
    /// e o limite de palavras por frase do degrau (seed de `Degraus`: 10, 12 e 14).
    public static TheoryData<string, string, string[], int> Historias => new()
    {
        { "cafe 1", HistoriaBaseDoCafe.Json, Cafe, 10 },
        { "cafe 2", HistoriaBaseDoCafeEscolher.Json, Cafe, 12 },
        { "cafe 3", HistoriaBaseDoCafeResolver.Json, Cafe, 14 },
        { "restaurante 1", HistoriaBaseDoRestaurante.Json, Restaurante, 10 },
        { "restaurante 2", HistoriaBaseDoRestauranteOpinar.Json, Restaurante, 12 },
        { "restaurante 3", HistoriaBaseDoRestauranteReclamar.Json, Restaurante, 14 },
        { "saude 1", HistoriaBaseDaSaude.Json, Saude, 10 },
        { "saude 2", HistoriaBaseDaSaudePosologia.Json, Saude, 12 },
        { "saude 3", HistoriaBaseDaSaudeRemarcar.Json, Saude, 14 },
        { "trabalho 1", HistoriaBaseDoTrabalho.Json, Trabalho, 10 },
        { "trabalho 2", HistoriaBaseDoTrabalhoPedirAjuda.Json, Trabalho, 12 },
        { "trabalho 3", HistoriaBaseDoTrabalhoReunioes.Json, Trabalho, 14 },
        { "mercado 1", HistoriaBaseDoMercado.Json, Mercado, 10 },
        { "mercado 2", HistoriaBaseDoMercadoQuantidades.Json, Mercado, 12 },
        { "mercado 3", HistoriaBaseDoMercadoCaixa.Json, Mercado, 14 },
        { "estacao 1", HistoriaBaseDaEstacao.Json, Estacao, 10 },
        { "estacao 2", HistoriaBaseDaEstacaoDirecoes.Json, Estacao, 12 },
        { "estacao 3", HistoriaBaseDaEstacaoAtraso.Json, Estacao, 14 },
    };

    [Theory]
    [MemberData(nameof(Historias))]
    public void Passa_no_validador_com_os_participantes_do_tema_e_o_limite_do_degrau(string degrau, string json, string[] participantes, int limite)
    {
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var erros = ValidadorDeHistoria.Validar(conteudo, new ContextoDaValidacao(participantes, "lia", [], limite));

        Assert.True(erros.Count == 0, $"{degrau}: {string.Join(" | ", erros)}");
    }

    [Theory]
    [MemberData(nameof(Historias))]
    public void Todos_os_participantes_falam_e_o_vocabulario_cobre_os_termos_das_interacoes(string degrau, string json, string[] participantes, int limite)
    {
        _ = limite;
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var falantes = conteudo.Passos.OfType<PassoDeFala>().Select(f => f.Falante).ToHashSet();
        Assert.True(participantes.All(falantes.Contains), $"{degrau}: nem todos os participantes falam.");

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
    public void Volta_igual_depois_de_escrita_e_lida_de_novo(string degrau, string json, string[] participantes, int limite)
    {
        _ = (participantes, limite);
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var relida = SerializacaoDaHistoria.Ler(SerializacaoDaHistoria.Escrever(conteudo));

        Assert.True(SerializacaoDaHistoria.Escrever(relida) == SerializacaoDaHistoria.Escrever(conteudo), $"{degrau}: ida e volta mudou o conteúdo.");
    }

    [Fact]
    public void Os_titulos_das_historias_base_sao_distintos()
    {
        string[] titulos =
        [
            HistoriaBaseDoCafe.Titulo, HistoriaBaseDoCafeEscolher.Titulo, HistoriaBaseDoCafeResolver.Titulo,
            HistoriaBaseDoRestaurante.Titulo, HistoriaBaseDoRestauranteOpinar.Titulo, HistoriaBaseDoRestauranteReclamar.Titulo,
            HistoriaBaseDaSaude.Titulo, HistoriaBaseDaSaudePosologia.Titulo, HistoriaBaseDaSaudeRemarcar.Titulo,
            HistoriaBaseDoTrabalho.Titulo, HistoriaBaseDoTrabalhoPedirAjuda.Titulo, HistoriaBaseDoTrabalhoReunioes.Titulo,
        ];

        Assert.Equal(titulos.Length, titulos.Distinct().Count());
    }
}
