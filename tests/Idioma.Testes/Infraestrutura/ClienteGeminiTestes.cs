using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Idioma.Aplicacao.Geracao;
using Idioma.Infraestrutura.Gemini;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Idioma.Testes.Infraestrutura;

public class ClienteGeminiTestes
{
    private const string ChaveDeTeste = "chave-de-teste-123";
    private static readonly JsonObject SchemaSimples = new() { ["type"] = "object" };

    private static ClienteGemini Criar(HttpFalsoDoGemini http, Action<OpcoesDoGemini>? ajustar = null)
    {
        var opcoes = new OpcoesDoGemini { Chave = ChaveDeTeste, IntervaloMinimoEntreChamadas = TimeSpan.Zero };
        ajustar?.Invoke(opcoes);
        return new ClienteGemini(http, Options.Create(opcoes), TimeProvider.System, NullLogger<ClienteGemini>.Instance);
    }

    private static Task<string> Gerar(ClienteGemini cliente) => cliente.GerarJson("i", "p", SchemaSimples, 0.5, CancellationToken.None);

    [Fact]
    public async Task Envia_modelo_schema_e_chave_so_no_cabecalho_e_devolve_o_texto()
    {
        var http = new HttpFalsoDoGemini().ResponderTexto("{\"ok\":true}");

        var texto = await Criar(http).GerarJson("instrucao", "pedido", SchemaSimples, 0.9, CancellationToken.None);

        Assert.Equal("{\"ok\":true}", texto);
        var (requisicao, corpo, _) = Assert.Single(http.Pedidos);
        Assert.Equal(HttpMethod.Post, requisicao.Method);
        Assert.Equal("https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent", requisicao.RequestUri!.ToString());
        Assert.DoesNotContain(ChaveDeTeste, requisicao.RequestUri.ToString());
        Assert.Equal(ChaveDeTeste, Assert.Single(requisicao.Headers.GetValues("x-goog-api-key")));
        Assert.DoesNotContain(ChaveDeTeste, corpo);

        var json = JsonNode.Parse(corpo)!;
        Assert.Equal("instrucao", (string?)json["systemInstruction"]!["parts"]![0]!["text"]);
        Assert.Equal("user", (string?)json["contents"]![0]!["role"]);
        Assert.Equal("pedido", (string?)json["contents"]![0]!["parts"]![0]!["text"]);
        var configuracao = json["generationConfig"]!;
        Assert.Equal("application/json", (string?)configuracao["responseMimeType"]);
        Assert.True(JsonNode.DeepEquals(SchemaSimples, configuracao["responseJsonSchema"]));
        Assert.Equal(0.9, (double)configuracao["temperature"]!);
    }

    [Fact]
    public async Task Junta_as_partes_de_texto_e_ignora_os_pensamentos()
    {
        var corpo = JsonSerializer.Serialize(new
        {
            candidates = new[]
            {
                new
                {
                    content = new { parts = new object[] { new { text = "pensando...", thought = true }, new { text = "{\"a\":" }, new { text = "1}" } } },
                    finishReason = "STOP",
                },
            },
        });
        var http = new HttpFalsoDoGemini().Responder(HttpStatusCode.OK, corpo);

        Assert.Equal("{\"a\":1}", await Gerar(Criar(http)));
    }

    [Fact]
    public async Task Sem_chave_fica_indisponivel_sem_chamar_o_servico()
    {
        var http = new HttpFalsoDoGemini();

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o => o.Chave = "")));

        Assert.Contains("user-secrets", erro.Message);
        Assert.Empty(http.Pedidos);
    }

    [Fact]
    public async Task Resposta_429_espera_e_tenta_mais_uma_vez()
    {
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.TooManyRequests, "{}", r => r.Headers.RetryAfter = new(TimeSpan.Zero))
            .ResponderTexto("{}");

        Assert.Equal("{}", await Gerar(Criar(http)));
        Assert.Equal(2, http.Pedidos.Count);
    }

    [Fact]
    public async Task Dois_429_seguidos_deixam_a_geracao_indisponivel()
    {
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.TooManyRequests, "{}", r => r.Headers.RetryAfter = new(TimeSpan.Zero))
            .Responder(HttpStatusCode.TooManyRequests, "{}", r => r.Headers.RetryAfter = new(TimeSpan.Zero));

        await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http)));
        Assert.Equal(2, http.Pedidos.Count);
    }

    [Fact]
    public async Task Resposta_429_com_espera_longa_e_sem_modelo_de_reserva_fica_indisponivel_sem_nova_tentativa()
    {
        const string corpo = """
            {"error":{"code":429,"message":"Quota exceeded","status":"RESOURCE_EXHAUSTED",
             "details":[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"3600s"}]}}
            """;
        var http = new HttpFalsoDoGemini().Responder(HttpStatusCode.TooManyRequests, corpo);

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o => o.ModeloReserva = "")));

        Assert.Contains("cota", erro.Message);
        Assert.Single(http.Pedidos);
    }

    [Fact]
    public async Task Resposta_429_com_espera_longa_tenta_o_modelo_reserva_e_devolve_o_texto()
    {
        const string corpo = """
            {"error":{"code":429,"message":"Quota exceeded","status":"RESOURCE_EXHAUSTED",
             "details":[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"3600s"}]}}
            """;
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.TooManyRequests, corpo)
            .ResponderTexto("{\"ok\":true}");

        var texto = await Gerar(Criar(http, o => o.ModeloReserva = "gemini-3.5-flash-lite"));

        Assert.Equal("{\"ok\":true}", texto);
        Assert.Equal(2, http.Pedidos.Count);
        Assert.Equal(
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent",
            http.Pedidos[0].Requisicao.RequestUri!.ToString());
        Assert.Equal(
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent",
            http.Pedidos[1].Requisicao.RequestUri!.ToString());
    }

    [Fact]
    public async Task Resposta_429_com_espera_longa_e_reserva_tambem_recusando_fica_indisponivel()
    {
        const string corpo = """
            {"error":{"code":429,"message":"Quota exceeded","status":"RESOURCE_EXHAUSTED",
             "details":[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"3600s"}]}}
            """;
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.TooManyRequests, corpo)
            .Responder(HttpStatusCode.TooManyRequests, corpo);

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o => o.ModeloReserva = "gemini-3.5-flash-lite")));

        Assert.Contains("cota", erro.Message);
        Assert.Equal(2, http.Pedidos.Count);
    }

    [Fact]
    public async Task Reserva_apos_429_longo_respeita_o_intervalo_minimo_entre_chamadas()
    {
        const string corpo = """
            {"error":{"code":429,"message":"Quota exceeded",
             "details":[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"3600s"}]}}
            """;
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.TooManyRequests, corpo)
            .ResponderTexto("{}");
        var cliente = Criar(http, o =>
        {
            o.ModeloReserva = "gemini-3.5-flash-lite";
            o.IntervaloMinimoEntreChamadas = TimeSpan.FromMilliseconds(300);
        });

        await Gerar(cliente);

        Assert.True(http.Pedidos[1].Momento - http.Pedidos[0].Momento >= TimeSpan.FromMilliseconds(250));
    }

    [Fact]
    public async Task Segundo_429_com_espera_longa_apos_retentativa_curta_cai_na_reserva()
    {
        const string corpoLongo = """
            {"error":{"code":429,"message":"Quota exceeded",
             "details":[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"3600s"}]}}
            """;
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.TooManyRequests, "{}", r => r.Headers.RetryAfter = new(TimeSpan.Zero))
            .Responder(HttpStatusCode.TooManyRequests, corpoLongo)
            .ResponderTexto("{\"ok\":true}");

        var texto = await Gerar(Criar(http, o => o.ModeloReserva = "gemini-3.5-flash-lite"));

        Assert.Equal("{\"ok\":true}", texto);
        Assert.Equal(3, http.Pedidos.Count);
        Assert.Equal(
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent",
            http.Pedidos[2].Requisicao.RequestUri!.ToString());
    }

    [Fact]
    public void Le_o_retryDelay_do_corpo_do_429()
    {
        const string corpo = """{"error":{"details":[{"@type":"x"},{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"12.5s"}]}}""";

        Assert.Equal(TimeSpan.FromSeconds(12.5), ClienteGemini.EsperaPedida(null, corpo));
        Assert.Null(ClienteGemini.EsperaPedida(null, "não é json"));
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.BadRequest)]
    public async Task Erro_do_servico_deixa_a_geracao_indisponivel_com_a_mensagem_do_google(HttpStatusCode status)
    {
        // Sem reserva: testa só o mapeamento genérico de status para mensagem, não a troca de modelo.
        var http = new HttpFalsoDoGemini().Responder(status, """{"error":{"code":500,"message":"Algo deu errado"}}""");

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o => o.ModeloReserva = "")));

        Assert.Contains("Algo deu errado", erro.Message);
        Assert.DoesNotContain(ChaveDeTeste, erro.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public async Task Erro_passageiro_no_principal_tenta_o_modelo_reserva_e_devolve_o_texto(HttpStatusCode status)
    {
        var http = new HttpFalsoDoGemini()
            .Responder(status, "{}")
            .ResponderTexto("{\"ok\":true}");

        var texto = await Gerar(Criar(http, o => o.ModeloReserva = "gemini-3.5-flash-lite"));

        Assert.Equal("{\"ok\":true}", texto);
        Assert.Equal(2, http.Pedidos.Count);
        Assert.Equal(
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent",
            http.Pedidos[0].Requisicao.RequestUri!.ToString());
        Assert.Equal(
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent",
            http.Pedidos[1].Requisicao.RequestUri!.ToString());
    }

    [Fact]
    public async Task Erro_passageiro_no_principal_e_na_reserva_deixa_a_geracao_indisponivel()
    {
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.ServiceUnavailable, """{"error":{"message":"fora do ar"}}""")
            .Responder(HttpStatusCode.ServiceUnavailable, """{"error":{"message":"fora do ar"}}""");

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o => o.ModeloReserva = "gemini-3.5-flash-lite")));

        Assert.Contains("fora do ar", erro.Message);
        Assert.Equal(2, http.Pedidos.Count);
    }

    [Fact]
    public async Task Sem_modelo_de_reserva_nao_tenta_uma_segunda_chamada()
    {
        var http = new HttpFalsoDoGemini().Responder(HttpStatusCode.ServiceUnavailable, "{}");

        await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o => o.ModeloReserva = "")));

        Assert.Single(http.Pedidos);
    }

    [Fact]
    public async Task Reserva_respeita_o_intervalo_minimo_entre_chamadas()
    {
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.ServiceUnavailable, "{}")
            .ResponderTexto("{}");
        var cliente = Criar(http, o =>
        {
            o.ModeloReserva = "gemini-3.5-flash-lite";
            o.IntervaloMinimoEntreChamadas = TimeSpan.FromMilliseconds(300);
        });

        await Gerar(cliente);

        Assert.True(http.Pedidos[1].Momento - http.Pedidos[0].Momento >= TimeSpan.FromMilliseconds(250));
    }

    [Fact]
    public async Task Tempo_esgotado_sem_modelo_de_reserva_deixa_a_geracao_indisponivel()
    {
        var http = new HttpFalsoDoGemini { Atraso = TimeSpan.FromSeconds(10) }.ResponderTexto("{}");

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o =>
        {
            o.ModeloReserva = "";
            o.TempoLimite = TimeSpan.FromMilliseconds(100);
            o.TempoLimiteDoPrincipal = TimeSpan.FromSeconds(30);
        })));

        Assert.Contains("não respondeu", erro.Message);
        Assert.Single(http.Pedidos);
    }

    private static readonly TimeSpan Demora = TimeSpan.FromSeconds(10);

    private static void LimitesCurtos(OpcoesDoGemini opcoes)
    {
        opcoes.ModeloReserva = "gemini-3.5-flash-lite";
        opcoes.TempoLimiteDoPrincipal = TimeSpan.FromMilliseconds(150);
        opcoes.TempoLimite = TimeSpan.FromSeconds(5);
    }

    [Fact]
    public async Task Tempo_esgotado_no_principal_tenta_o_modelo_reserva_e_devolve_o_texto()
    {
        var http = new HttpFalsoDoGemini()
            .ResponderDepoisDe(Demora, HttpStatusCode.OK, HttpFalsoDoGemini.CorpoComTexto("{\"lento\":true}"))
            .ResponderDepoisDe(TimeSpan.FromMilliseconds(300), HttpStatusCode.OK, HttpFalsoDoGemini.CorpoComTexto("{\"ok\":true}"));

        var texto = await Gerar(Criar(http, LimitesCurtos));

        // A reserva demorou mais que o limite do principal (300 ms > 150 ms): vale o tempo-limite normal.
        Assert.Equal("{\"ok\":true}", texto);
        Assert.Equal(2, http.Pedidos.Count);
        Assert.EndsWith("/models/gemini-3.8-flash:generateContent", http.Pedidos[0].Requisicao.RequestUri!.ToString());
        Assert.EndsWith("/models/gemini-3.5-flash-lite:generateContent", http.Pedidos[1].Requisicao.RequestUri!.ToString());
    }

    [Fact]
    public async Task Tempo_esgotado_no_principal_e_na_reserva_deixa_a_geracao_indisponivel()
    {
        var http = new HttpFalsoDoGemini()
            .ResponderDepoisDe(Demora, HttpStatusCode.OK, "{}")
            .ResponderDepoisDe(Demora, HttpStatusCode.OK, "{}");

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, o =>
        {
            LimitesCurtos(o);
            o.TempoLimite = TimeSpan.FromMilliseconds(200);
        })));

        Assert.Contains("não respondeu", erro.Message);
        Assert.Equal(2, http.Pedidos.Count);
    }

    [Fact]
    public async Task Tempo_esgotado_no_principal_e_erro_na_reserva_nao_tenta_de_novo()
    {
        var http = new HttpFalsoDoGemini()
            .ResponderDepoisDe(Demora, HttpStatusCode.OK, "{}")
            .Responder(HttpStatusCode.ServiceUnavailable, """{"error":{"message":"fora do ar"}}""");

        var erro = await Assert.ThrowsAsync<GeracaoIndisponivel>(() => Gerar(Criar(http, LimitesCurtos)));

        Assert.Contains("fora do ar", erro.Message);
        Assert.Contains("gemini-3.8-flash", erro.Message);
        Assert.Equal(2, http.Pedidos.Count);
    }

    [Fact]
    public async Task Reserva_apos_tempo_esgotado_respeita_o_intervalo_minimo_entre_chamadas()
    {
        var http = new HttpFalsoDoGemini()
            .ResponderDepoisDe(Demora, HttpStatusCode.OK, "{}")
            .ResponderTexto("{}");

        await Gerar(Criar(http, o =>
        {
            LimitesCurtos(o);
            o.IntervaloMinimoEntreChamadas = TimeSpan.FromMilliseconds(400);
        }));

        Assert.True(http.Pedidos[1].Momento - http.Pedidos[0].Momento >= TimeSpan.FromMilliseconds(350));
    }

    [Fact]
    public async Task Cancelamento_de_quem_chama_nao_cai_na_reserva()
    {
        var http = new HttpFalsoDoGemini()
            .ResponderDepoisDe(Demora, HttpStatusCode.OK, "{}")
            .ResponderTexto("{}");
        using var cancelamento = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Criar(http, o =>
            {
                LimitesCurtos(o);
                o.TempoLimiteDoPrincipal = TimeSpan.FromSeconds(5);
            }).GerarJson("i", "p", SchemaSimples, 0.5, cancelamento.Token));

        Assert.Single(http.Pedidos);
    }

    [Fact]
    public async Task Principal_dentro_do_seu_limite_nao_chama_a_reserva()
    {
        var http = new HttpFalsoDoGemini()
            .ResponderDepoisDe(TimeSpan.FromMilliseconds(50), HttpStatusCode.OK, HttpFalsoDoGemini.CorpoComTexto("{}"));

        Assert.Equal("{}", await Gerar(Criar(http, o =>
        {
            LimitesCurtos(o);
            o.TempoLimiteDoPrincipal = TimeSpan.FromSeconds(5);
        })));
        Assert.Single(http.Pedidos);
    }

    [Fact]
    public void Limite_do_principal_padrao_e_menor_que_o_tempo_limite()
    {
        var opcoes = new OpcoesDoGemini();

        Assert.Equal(TimeSpan.FromSeconds(45), opcoes.TempoLimiteDoPrincipal);
        Assert.True(opcoes.TempoLimiteDoPrincipal < opcoes.TempoLimite);
    }

    [Fact]
    public async Task Pedido_bloqueado_ou_interrompido_vira_erro_da_tentativa()
    {
        var http = new HttpFalsoDoGemini()
            .Responder(HttpStatusCode.OK, """{"promptFeedback":{"blockReason":"SAFETY"}}""")
            .Responder(HttpStatusCode.OK, """{"candidates":[{"content":{"parts":[{"text":"{\"a\":"}]},"finishReason":"MAX_TOKENS"}]}""");
        var cliente = Criar(http);

        var bloqueio = await Assert.ThrowsAsync<InvalidOperationException>(() => Gerar(cliente));
        var interrupcao = await Assert.ThrowsAsync<InvalidOperationException>(() => Gerar(cliente));

        Assert.Contains("SAFETY", bloqueio.Message);
        Assert.Contains("MAX_TOKENS", interrupcao.Message);
    }

    [Fact]
    public async Task Respeita_o_intervalo_minimo_entre_chamadas()
    {
        var http = new HttpFalsoDoGemini().ResponderTexto("{}").ResponderTexto("{}");
        var cliente = Criar(http, o => o.IntervaloMinimoEntreChamadas = TimeSpan.FromMilliseconds(300));

        await Gerar(cliente);
        await Gerar(cliente);

        Assert.True(http.Pedidos[1].Momento - http.Pedidos[0].Momento >= TimeSpan.FromMilliseconds(250));
    }
}
