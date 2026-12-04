using System.Net;
using System.Text.Json;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class HistoriasApiTestes(FabricaDaApi fabrica)
{
    [Fact]
    public async Task Proxima_historia_do_cafe_vem_com_os_participantes_e_os_passos()
    {
        var resposta = await (await fabrica.CriarClienteDoNatan()).GetAsync("/api/temas/cafe/proxima-historia");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        using var json = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
        var historia = json.RootElement;
        Assert.Equal("O primeiro café na Maple Street", historia.GetProperty("titulo").GetString());
        Assert.Equal("cafe", historia.GetProperty("tema").GetProperty("codigo").GetString());
        Assert.Equal(
            new[] { "lia", "marcus" },
            historia.GetProperty("personagens").EnumerateArray().Select(p => p.GetProperty("codigo").GetString()!));
        var passos = historia.GetProperty("conteudo").GetProperty("passos");
        Assert.Equal("narracao", passos[0].GetProperty("tipo").GetString());
        Assert.Equal("feliz", passos[1].GetProperty("emocao").GetString());
    }

    [Fact]
    public async Task Tema_sem_historia_responde_404()
    {
        var resposta = await (await fabrica.CriarClienteDoNatan()).GetAsync("/api/temas/inexistente/proxima-historia");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
