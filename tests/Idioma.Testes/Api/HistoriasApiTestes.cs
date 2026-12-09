using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Tentativas;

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
        Assert.Equal(3, historia.GetProperty("tema").GetProperty("totalDeDegraus").GetInt32());
        Assert.Equal((1, "Pedir"), (historia.GetProperty("degrau").GetProperty("ordem").GetInt32(), historia.GetProperty("degrau").GetProperty("nome").GetString()));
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

    private static readonly NovaTentativaDto RespostasDoCafe = new(
        new DateTime(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(6, 1, null), new(8, 1, null), new(11, null, "is")]);

    private static async Task<JsonElement> ProximaDoCafe(HttpClient cliente)
    {
        var resposta = await cliente.GetAsync("/api/temas/cafe/proxima-historia");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await resposta.Content.ReadFromJsonAsync<JsonElement>();
    }

    private int PedidosDoCafe(int usuarioId) => fabrica.FilaDeReserva.Pedidos.Count(p => p == (usuarioId, "cafe"));

    [Fact]
    public async Task Proxima_historia_nunca_jogada_vem_sem_aviso_e_nao_pede_reposicao()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);

        var historia = await ProximaDoCafe(cliente);

        Assert.False(historia.GetProperty("jaJogada").GetBoolean());
        Assert.False(historia.GetProperty("novaEmPreparo").GetBoolean());
        Assert.Equal(0, PedidosDoCafe(usuarioId));
    }

    [Fact]
    public async Task Proxima_historia_ja_jogada_avisa_e_pede_reposicao_so_quando_nada_esta_em_preparo()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);
        (await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe)).EnsureSuccessStatusCode();
        Assert.Equal(1, PedidosDoCafe(usuarioId));

        // A reposição pedida pela tentativa ainda está em preparo: avisa, sem pedir outra.
        var emPreparo = await ProximaDoCafe(cliente);
        Assert.Equal(1, emPreparo.GetProperty("id").GetInt32());
        Assert.True(emPreparo.GetProperty("jaJogada").GetBoolean());
        Assert.True(emPreparo.GetProperty("novaEmPreparo").GetBoolean());
        Assert.Equal(1, PedidosDoCafe(usuarioId));

        // A reserva desistiu: abrir o tema de novo pede a reposição.
        fabrica.FilaDeReserva.Concluir(usuarioId, "cafe");
        var semPreparo = await ProximaDoCafe(cliente);
        Assert.True(semPreparo.GetProperty("jaJogada").GetBoolean());
        Assert.True(semPreparo.GetProperty("novaEmPreparo").GetBoolean());
        Assert.Equal(2, PedidosDoCafe(usuarioId));
    }

    [Fact]
    public async Task Historia_pelo_id_nunca_avisa_que_ja_foi_jogada()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);
        (await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe)).EnsureSuccessStatusCode();

        var historia = await cliente.GetFromJsonAsync<JsonElement>("/api/historias/1");

        Assert.False(historia.GetProperty("jaJogada").GetBoolean());
        Assert.False(historia.GetProperty("novaEmPreparo").GetBoolean());
        Assert.Equal(1, PedidosDoCafe(usuarioId));
    }
}
