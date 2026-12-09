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
    private static readonly string[] Hotel = ["lia", "grace", "recepcionista"];
    private static readonly string[] Entrevista = ["lia", "marcus", "entrevistador"];
    private static readonly string[] Consulta = ["lia", "priya", "enfermeira"];
    private static readonly string[] Apartamento = ["lia", "oliver", "proprietario"];

    /// As regras do nível como no seed de `Niveis` (ADR 018): A2 = perguntas em português, escuta de um trecho, 8–14 falas;
    /// B1 = perguntas em inglês, escuta da frase inteira, 10–16 falas.
    private static readonly RegrasDaHistoria A2 = RegrasDaHistoria.A2;
    private static readonly RegrasDaHistoria B1 = new(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 10, MaximoDeFalas: 16);

    /// Tema e degrau (só para a mensagem), JSON, participantes reais do tema (seed de `TemasPersonagens`),
    /// o limite de palavras por frase do degrau (seed de `Degraus`: 10, 12 e 14 no A2; 14, 16 e 18 no B1) e as regras do nível.
    public static TheoryData<string, string, string[], int, RegrasDaHistoria> Historias => new()
    {
        { "cafe 1", HistoriaBaseDoCafe.Json, Cafe, 10, A2 },
        { "cafe 2", HistoriaBaseDoCafeEscolher.Json, Cafe, 12, A2 },
        { "cafe 3", HistoriaBaseDoCafeResolver.Json, Cafe, 14, A2 },
        { "restaurante 1", HistoriaBaseDoRestaurante.Json, Restaurante, 10, A2 },
        { "restaurante 2", HistoriaBaseDoRestauranteOpinar.Json, Restaurante, 12, A2 },
        { "restaurante 3", HistoriaBaseDoRestauranteReclamar.Json, Restaurante, 14, A2 },
        { "saude 1", HistoriaBaseDaSaude.Json, Saude, 10, A2 },
        { "saude 2", HistoriaBaseDaSaudePosologia.Json, Saude, 12, A2 },
        { "saude 3", HistoriaBaseDaSaudeRemarcar.Json, Saude, 14, A2 },
        { "trabalho 1", HistoriaBaseDoTrabalho.Json, Trabalho, 10, A2 },
        { "trabalho 2", HistoriaBaseDoTrabalhoPedirAjuda.Json, Trabalho, 12, A2 },
        { "trabalho 3", HistoriaBaseDoTrabalhoReunioes.Json, Trabalho, 14, A2 },
        { "mercado 1", HistoriaBaseDoMercado.Json, Mercado, 10, A2 },
        { "mercado 2", HistoriaBaseDoMercadoQuantidades.Json, Mercado, 12, A2 },
        { "mercado 3", HistoriaBaseDoMercadoCaixa.Json, Mercado, 14, A2 },
        { "estacao 1", HistoriaBaseDaEstacao.Json, Estacao, 10, A2 },
        { "estacao 2", HistoriaBaseDaEstacaoDirecoes.Json, Estacao, 12, A2 },
        { "estacao 3", HistoriaBaseDaEstacaoAtraso.Json, Estacao, 14, A2 },
        { "hotel 1", HistoriaBaseDoHotel.Json, Hotel, 14, B1 },
        { "hotel 2", HistoriaBaseDoHotelReclamar.Json, Hotel, 16, B1 },
        { "hotel 3", HistoriaBaseDoHotelPasseios.Json, Hotel, 18, B1 },
        { "entrevista 1", HistoriaBaseDaEntrevista.Json, Entrevista, 14, B1 },
        { "entrevista 2", HistoriaBaseDaEntrevistaPerguntas.Json, Entrevista, 16, B1 },
        { "entrevista 3", HistoriaBaseDaEntrevistaProposta.Json, Entrevista, 18, B1 },
        { "consulta 1", HistoriaBaseDaConsulta.Json, Consulta, 14, B1 },
        { "consulta 2", HistoriaBaseDaConsultaAcidente.Json, Consulta, 16, B1 },
        { "consulta 3", HistoriaBaseDaConsultaTratamento.Json, Consulta, 18, B1 },
        { "apartamento 1", HistoriaBaseDoApartamento.Json, Apartamento, 14, B1 },
        { "apartamento 2", HistoriaBaseDoApartamentoDecidir.Json, Apartamento, 16, B1 },
        { "apartamento 3", HistoriaBaseDoApartamentoContrato.Json, Apartamento, 18, B1 },
    };

    [Theory]
    [MemberData(nameof(Historias))]
    public void Passa_no_validador_com_os_participantes_do_tema_o_limite_do_degrau_e_as_regras_do_nivel(
        string degrau, string json, string[] participantes, int limite, RegrasDaHistoria regras)
    {
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var erros = ValidadorDeHistoria.Validar(conteudo, new ContextoDaValidacao(participantes, "lia", [], limite, regras));

        Assert.True(erros.Count == 0, $"{degrau}: {string.Join(" | ", erros)}");
    }

    [Theory]
    [MemberData(nameof(Historias))]
    public void Todos_os_participantes_falam_e_o_vocabulario_cobre_os_termos_das_interacoes(
        string degrau, string json, string[] participantes, int limite, RegrasDaHistoria regras)
    {
        _ = (limite, regras);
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
    public void Volta_igual_depois_de_escrita_e_lida_de_novo(string degrau, string json, string[] participantes, int limite, RegrasDaHistoria regras)
    {
        _ = (participantes, limite, regras);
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
            HistoriaBaseDoMercado.Titulo, HistoriaBaseDoMercadoQuantidades.Titulo, HistoriaBaseDoMercadoCaixa.Titulo,
            HistoriaBaseDaEstacao.Titulo, HistoriaBaseDaEstacaoDirecoes.Titulo, HistoriaBaseDaEstacaoAtraso.Titulo,
            HistoriaBaseDoHotel.Titulo, HistoriaBaseDoHotelReclamar.Titulo, HistoriaBaseDoHotelPasseios.Titulo,
            HistoriaBaseDaEntrevista.Titulo, HistoriaBaseDaEntrevistaPerguntas.Titulo, HistoriaBaseDaEntrevistaProposta.Titulo,
            HistoriaBaseDaConsulta.Titulo, HistoriaBaseDaConsultaAcidente.Titulo, HistoriaBaseDaConsultaTratamento.Titulo,
            HistoriaBaseDoApartamento.Titulo, HistoriaBaseDoApartamentoDecidir.Titulo, HistoriaBaseDoApartamentoContrato.Titulo,
        ];

        Assert.Equal(titulos.Length, titulos.Distinct().Count());
    }
}
