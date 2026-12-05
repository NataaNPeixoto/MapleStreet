using System.Net;
using System.Net.Http.Json;
using Idioma.Aplicacao.Audios;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class AudiosApiTestes(FabricaDaApi fabrica) : IAsyncLifetime
{
    private HttpClient cliente = null!;

    public async Task InitializeAsync() => cliente = await fabrica.CriarClienteDoNatan();

    public Task DisposeAsync() => Task.CompletedTask;

    /// Cada teste usa um texto próprio: a API e o cache em disco são compartilhados pela coleção.
    private static string TextoUnico() => $"Hi! I'm Lia. ({Guid.NewGuid():N})";

    [Fact]
    public async Task Post_valido_devolve_hash_duracao_e_fonemas()
    {
        var resposta = await cliente.PostAsJsonAsync("/api/audios", new PedidoDeAudioDto(TextoUnico(), "lia", false));

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var audio = await resposta.Content.ReadFromJsonAsync<AudioPreparadoDto>();
        Assert.NotNull(audio);
        Assert.Matches("^[0-9a-f]{64}$", audio.Hash);
        Assert.Equal(0.5, audio.Duracao);
        Assert.Equal(["h", "ˈ", "I"], audio.Fonemas.Select(f => f.Simbolo));
        Assert.Equal(0.4, audio.Fonemas[^1].Fim);
    }

    [Fact]
    public async Task Json_do_post_usa_os_nomes_do_contrato()
    {
        var resposta = await cliente.PostAsJsonAsync("/api/audios", new { texto = TextoUnico(), personagem = "marcus", lento = true });

        var json = await resposta.Content.ReadAsStringAsync();
        Assert.Contains("\"hash\":", json);
        Assert.Contains("\"duracao\":0.5", json);
        Assert.Contains("\"fonemas\":[{\"simbolo\":\"h\",\"inicio\":0,\"fim\":0.1}", json);
    }

    [Fact]
    public async Task Get_do_hash_devolve_o_wav_com_cache_imutavel()
    {
        var texto = TextoUnico();
        var audio = await Preparar(texto);

        var resposta = await cliente.GetAsync($"/api/audios/{audio.Hash}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("audio/wav", resposta.Content.Headers.ContentType?.MediaType);
        Assert.True(resposta.Headers.CacheControl?.Public);
        Assert.Equal(TimeSpan.FromSeconds(31536000), resposta.Headers.CacheControl?.MaxAge);
        Assert.Contains("immutable", resposta.Headers.CacheControl?.ToString());
        Assert.Equal(GeradorDeVozFalso.WavMinimo(texto), await resposta.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task Segundo_post_igual_nao_gera_de_novo()
    {
        var texto = TextoUnico();

        var primeiro = await Preparar(texto);
        var segundo = await Preparar(texto);

        Assert.Equal(primeiro.Hash, segundo.Hash);
        Assert.Equal(1, fabrica.GeradorDeVoz.Chamadas(texto));
    }

    [Theory]
    [InlineData("", "lia")]
    [InlineData("   ", "lia")]
    [InlineData("Hello.", "ninguem")]
    public async Task Texto_vazio_ou_personagem_sem_voz_devolve_400(string texto, string personagem)
    {
        var resposta = await cliente.PostAsJsonAsync("/api/audios", new PedidoDeAudioDto(texto, personagem, false));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Gerador_que_nao_processa_o_texto_ou_a_voz_devolve_400_sem_gravar()
    {
        fabrica.GeradorDeVoz.Falha = new TextoOuVozInvalidos("o texto só tem emoji.");
        try
        {
            var texto = TextoUnico();
            var resposta = await cliente.PostAsJsonAsync("/api/audios", new PedidoDeAudioDto(texto, "lia", false));

            Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        }
        finally
        {
            fabrica.GeradorDeVoz.Falha = null;
        }
    }

    [Fact]
    public async Task Gerador_nao_pronto_e_audio_novo_devolve_503()
    {
        var emCache = TextoUnico();
        await Preparar(emCache);

        fabrica.GeradorDeVoz.Pronto = false;
        try
        {
            var novo = TextoUnico();
            var resposta = await cliente.PostAsJsonAsync("/api/audios", new PedidoDeAudioDto(novo, "lia", false));
            var doCache = await cliente.PostAsJsonAsync("/api/audios", new PedidoDeAudioDto(emCache, "lia", false));

            Assert.Equal(HttpStatusCode.ServiceUnavailable, resposta.StatusCode);
            Assert.Equal(0, fabrica.GeradorDeVoz.Chamadas(novo));
            Assert.Equal(HttpStatusCode.OK, doCache.StatusCode);
        }
        finally
        {
            fabrica.GeradorDeVoz.Pronto = true;
        }
    }

    [Fact]
    public async Task Get_com_cabecalho_range_devolve_206_com_o_trecho_pedido()
    {
        var texto = TextoUnico();
        var audio = await Preparar(texto);
        var pedido = new HttpRequestMessage(HttpMethod.Get, $"/api/audios/{audio.Hash}");
        pedido.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(0, 9);

        var resposta = await cliente.SendAsync(pedido);

        Assert.Equal(HttpStatusCode.PartialContent, resposta.StatusCode);
        var conteudo = await resposta.Content.ReadAsByteArrayAsync();
        Assert.Equal(10, conteudo.Length);
        Assert.Equal(GeradorDeVozFalso.WavMinimo(texto)[..10], conteudo);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("ABCDEF0123456789abcdef0123456789abcdef0123456789abcdef0123456789")]
    [InlineData("0000000000000000000000000000000000000000000000000000000000000000")]
    public async Task Get_de_hash_invalido_ou_inexistente_devolve_404(string hash)
    {
        var resposta = await cliente.GetAsync($"/api/audios/{hash}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    private async Task<AudioPreparadoDto> Preparar(string texto)
    {
        var resposta = await cliente.PostAsJsonAsync("/api/audios", new PedidoDeAudioDto(texto, "lia", false));
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<AudioPreparadoDto>())!;
    }
}
