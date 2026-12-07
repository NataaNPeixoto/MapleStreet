using System.Net;
using System.Net.Http.Json;
using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Tentativas;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class ProgressoApiTestes(FabricaDaApi fabrica)
{
    private static readonly NovaTentativaDto RespostasDoCafe = new(
        new DateTime(2026, 11, 7, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(6, 1, null), new(8, 1, null), new(11, null, "is")]);

    [Fact]
    public async Task Jogar_a_historia_atualiza_o_inicio_e_o_historico()
    {
        var cliente = await fabrica.CriarClienteDoNatan();
        var antes = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");

        var resposta = await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var resultado = await resposta.Content.ReadFromJsonAsync<ResultadoDaTentativaDto>();
        Assert.Equal((2, 4, 20), (resultado!.Acertos, resultado.TotalDeInteracoes, resultado.XpGanho));
        Assert.Equal(["recommend", "here you are"], resultado.TermosErrados);

        var depois = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");
        Assert.Equal(antes!.XpTotal + 20, depois!.XpTotal);
        Assert.True(depois.PalavrasParaReforcar >= 2);
        Assert.True(depois.Temas[0].Degraus[0].HistoriasConcluidas >= 1);

        var historico = await cliente.GetFromJsonAsync<HistoricoDto>("/api/historico");
        var cafe = historico!.Temas.Single(t => t.Codigo == "cafe");
        Assert.Contains(cafe.Historias, h => h.HistoriaId == 1 && h.Acertos == 2 && h.Degrau == new DegrauResumoDto(1, "Pedir"));
    }

    [Fact]
    public async Task Jogar_a_historia_pede_a_reposicao_da_reserva_do_tema()
    {
        fabrica.FilaDeReserva.Limpar();
        var cliente = await fabrica.CriarClienteDoNatan();

        var resposta = await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal([(1, "cafe")], fabrica.FilaDeReserva.Pedidos);
    }

    [Fact]
    public async Task Respostas_incompletas_respondem_400_e_historia_inexistente_404()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var incompleta = await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe with { Respostas = [new(4, 0, null)] });
        var inexistente = await cliente.PostAsJsonAsync("/api/historias/999/tentativas", RespostasDoCafe);

        Assert.Equal(HttpStatusCode.BadRequest, incompleta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }

    [Fact]
    public async Task Historia_por_id_devolve_o_conteudo_e_404_quando_nao_existe()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var historia = await cliente.GetFromJsonAsync<HistoriaDto>("/api/historias/1");
        var inexistente = await cliente.GetAsync("/api/historias/999");

        Assert.Equal("cafe", historia!.Tema.Codigo);
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }
}
