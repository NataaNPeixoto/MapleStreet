using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Idioma.Aplicacao.Geracao;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Idioma.Infraestrutura.Gemini;

/// Chama o `generateContent` do Gemini pedindo saída JSON num schema (`responseJsonSchema`).
/// Singleton: as chamadas são feitas uma de cada vez, com um intervalo mínimo entre elas (plano gratuito).
/// A chave vai só no cabeçalho `x-goog-api-key`: nunca na URL nem em log.
public sealed class ClienteGemini(
    IHttpClientFactory fabricaDeHttp,
    IOptions<OpcoesDoGemini> opcoes,
    TimeProvider relogio,
    ILogger<ClienteGemini> registro)
{
    public const string NomeDoHttpClient = "Gemini";

    /// Sem `Retry-After` nem `retryDelay` na resposta 429, espera isto antes da nova tentativa.
    public static readonly TimeSpan EsperaPadraoApos429 = TimeSpan.FromSeconds(30);

    /// Um 429 que pede mais do que isto é cota diária esgotada: não adianta esperar.
    public static readonly TimeSpan EsperaMaximaApos429 = TimeSpan.FromSeconds(90);

    /// Status que valem uma segunda tentativa com o `ModeloReserva`: alta demanda ou fora do ar passageiro.
    private static readonly HashSet<HttpStatusCode> StatusDeErroPassageiro =
    [
        HttpStatusCode.InternalServerError,
        HttpStatusCode.BadGateway,
        HttpStatusCode.ServiceUnavailable,
        HttpStatusCode.GatewayTimeout,
    ];

    private readonly SemaphoreSlim umaDeCadaVez = new(1, 1);
    private long? inicioDaUltimaChamada;

    /// Devolve o texto (JSON) da primeira resposta do modelo.
    /// Lança `GeracaoIndisponivel` (sem chave, cota, fora do ar, tempo esgotado) ou
    /// `InvalidOperationException` (resposta bloqueada ou sem conteúdo: vale tentar de novo).
    public async Task<string> GerarJson(string instrucaoDoSistema, string pedido, JsonNode schema, double temperatura, CancellationToken cancelamento)
    {
        var configuracao = opcoes.Value;
        if (string.IsNullOrWhiteSpace(configuracao.Chave))
        {
            throw new GeracaoIndisponivel(
                "A chave do Gemini não está configurada. Grave-a com: dotnet user-secrets set \"Gemini:Chave\" \"<sua chave>\" --project src/Idioma.Api");
        }

        var corpo = MontarCorpo(instrucaoDoSistema, pedido, schema, temperatura);
        await umaDeCadaVez.WaitAsync(cancelamento);
        try
        {
            await EsperarIntervalo(configuracao.IntervaloMinimoEntreChamadas, cancelamento);
            var modelo = configuracao.Modelo;
            var resposta = await EnviarAoPrincipal(configuracao, corpo, cancelamento);
            if (resposta.Modelo != configuracao.Modelo)
            {
                return RespostaDaReservaAposTempoEsgotado(configuracao, resposta);
            }

            if (resposta.Status == HttpStatusCode.TooManyRequests)
            {
                var espera = resposta.EsperaPedida ?? EsperaPadraoApos429;
                if (espera > EsperaMaximaApos429)
                {
                    resposta = await TentarModeloReservaApos429(configuracao, corpo, espera, cancelamento);
                    modelo = configuracao.ModeloReserva;
                }
                else
                {
                    registro.LogWarning("Gemini respondeu 429; nova tentativa em {Segundos:0} s.", espera.TotalSeconds);
                    await Task.Delay(espera, relogio, cancelamento);
                    await EsperarIntervalo(configuracao.IntervaloMinimoEntreChamadas, cancelamento);
                    resposta = await EnviarAoPrincipal(configuracao, corpo, cancelamento);
                    if (resposta.Modelo != configuracao.Modelo)
                    {
                        return RespostaDaReservaAposTempoEsgotado(configuracao, resposta);
                    }

                    if (resposta.Status == HttpStatusCode.TooManyRequests)
                    {
                        var esperaDaSegunda = resposta.EsperaPedida ?? EsperaPadraoApos429;
                        if (esperaDaSegunda > EsperaMaximaApos429)
                        {
                            resposta = await TentarModeloReservaApos429(configuracao, corpo, esperaDaSegunda, cancelamento);
                            modelo = configuracao.ModeloReserva;
                        }
                        else
                        {
                            throw new GeracaoIndisponivel("O Gemini continua recusando por limite de uso (429). Tente mais tarde.");
                        }
                    }
                }
            }

            if (StatusDeErroPassageiro.Contains(resposta.Status) && !string.IsNullOrWhiteSpace(configuracao.ModeloReserva))
            {
                registro.LogWarning("Gemini {Modelo} respondeu {Status}; tentando o modelo reserva {ModeloReserva}.",
                    modelo, (int)resposta.Status, configuracao.ModeloReserva);
                await EsperarIntervalo(configuracao.IntervaloMinimoEntreChamadas, cancelamento);
                modelo = configuracao.ModeloReserva;
                resposta = await Enviar(configuracao, corpo, modelo, configuracao.TempoLimite, cancelamento);
            }

            if (resposta.Status != HttpStatusCode.OK)
            {
                throw new GeracaoIndisponivel($"O Gemini respondeu {(int)resposta.Status}: {MensagemDeErro(resposta.Corpo)}");
            }

            registro.LogInformation("Gemini gerou a resposta com o modelo {Modelo}.", modelo);
            return ExtrairTexto(resposta.Corpo);
        }
        finally
        {
            umaDeCadaVez.Release();
        }
    }

    /// A espera pedida pelo 429 era longa demais (cota diária): em vez de esperar, tenta uma vez
    /// o `ModeloReserva` (que tem cota própria), respeitando o intervalo mínimo. Lança
    /// `GeracaoIndisponivel` se não houver modelo de reserva ou se ele também falhar (429/5xx).
    private async Task<Resposta> TentarModeloReservaApos429(OpcoesDoGemini configuracao, string corpo, TimeSpan espera, CancellationToken cancelamento)
    {
        if (string.IsNullOrWhiteSpace(configuracao.ModeloReserva))
        {
            throw new GeracaoIndisponivel($"A cota do Gemini acabou (pede para esperar {espera.TotalSeconds:0} s). Tente mais tarde.");
        }

        registro.LogWarning("Gemini respondeu 429 pedindo {Segundos:0} s (cota diária); tentando o modelo reserva {ModeloReserva}.",
            espera.TotalSeconds, configuracao.ModeloReserva);
        await EsperarIntervalo(configuracao.IntervaloMinimoEntreChamadas, cancelamento);
        var resposta = await Enviar(configuracao, corpo, configuracao.ModeloReserva, configuracao.TempoLimite, cancelamento);
        if (resposta.Status != HttpStatusCode.OK)
        {
            throw new GeracaoIndisponivel($"A cota do Gemini acabou (pede para esperar {espera.TotalSeconds:0} s) e o modelo reserva também falhou ({(int)resposta.Status}): {MensagemDeErro(resposta.Corpo)}");
        }

        return resposta;
    }

    /// Chama o modelo principal. Com `ModeloReserva` configurado, o principal tem um tempo-limite próprio,
    /// menor (`TempoLimiteDoPrincipal`): se estourar, a mesma chamada vai uma vez para a reserva, com o
    /// `TempoLimite` normal — `Resposta.Modelo` diz quem respondeu. Sem reserva, vale o `TempoLimite`.
    /// O cancelamento pedido por quem chama continua sendo cancelamento (não cai na reserva).
    private async Task<Resposta> EnviarAoPrincipal(OpcoesDoGemini configuracao, string corpo, CancellationToken cancelamento)
    {
        if (string.IsNullOrWhiteSpace(configuracao.ModeloReserva))
        {
            return await Enviar(configuracao, corpo, configuracao.Modelo, configuracao.TempoLimite, cancelamento);
        }

        try
        {
            return await EnviarOuEsgotar(configuracao, corpo, configuracao.Modelo, configuracao.TempoLimiteDoPrincipal, cancelamento);
        }
        catch (TempoEsgotado)
        {
            registro.LogWarning("Gemini {Modelo} não respondeu em {Segundos:0} s; tentando o modelo reserva {ModeloReserva}.",
                configuracao.Modelo, configuracao.TempoLimiteDoPrincipal.TotalSeconds, configuracao.ModeloReserva);
            await EsperarIntervalo(configuracao.IntervaloMinimoEntreChamadas, cancelamento);
            return await Enviar(configuracao, corpo, configuracao.ModeloReserva, configuracao.TempoLimite, cancelamento);
        }
    }

    /// A reserva já foi a segunda chance (o principal esgotou o tempo): qualquer status fora de 200 desiste.
    private string RespostaDaReservaAposTempoEsgotado(OpcoesDoGemini configuracao, Resposta resposta)
    {
        if (resposta.Status != HttpStatusCode.OK)
        {
            throw new GeracaoIndisponivel(
                $"O Gemini {configuracao.Modelo} não respondeu em {configuracao.TempoLimiteDoPrincipal.TotalSeconds:0} s e o modelo reserva respondeu {(int)resposta.Status}: {MensagemDeErro(resposta.Corpo)}");
        }

        registro.LogInformation("Gemini gerou a resposta com o modelo {Modelo}.", resposta.Modelo);
        return ExtrairTexto(resposta.Corpo);
    }

    private sealed record Resposta(HttpStatusCode Status, string Corpo, TimeSpan? EsperaPedida, string Modelo);

    /// O tempo-limite da chamada estourou (não o cancelamento de quem chamou).
    private sealed class TempoEsgotado(TimeSpan limite) : Exception($"O Gemini não respondeu em {limite.TotalSeconds:0} s.");

    /// Como `EnviarOuEsgotar`, mas o tempo esgotado já vira `GeracaoIndisponivel`.
    private async Task<Resposta> Enviar(OpcoesDoGemini configuracao, string corpo, string modelo, TimeSpan tempoLimite, CancellationToken cancelamento)
    {
        try
        {
            return await EnviarOuEsgotar(configuracao, corpo, modelo, tempoLimite, cancelamento);
        }
        catch (TempoEsgotado erro)
        {
            throw new GeracaoIndisponivel(erro.Message);
        }
    }

    private async Task<Resposta> EnviarOuEsgotar(OpcoesDoGemini configuracao, string corpo, string modelo, TimeSpan tempoLimite, CancellationToken cancelamento)
    {
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelamento);
        limite.CancelAfter(tempoLimite);
        inicioDaUltimaChamada = relogio.GetTimestamp();

        using var requisicao = new HttpRequestMessage(HttpMethod.Post, $"{configuracao.UrlBase.TrimEnd('/')}/models/{modelo}:generateContent");
        requisicao.Headers.Add("x-goog-api-key", configuracao.Chave);
        requisicao.Content = new StringContent(corpo, Encoding.UTF8, "application/json");
        try
        {
            using var resposta = await fabricaDeHttp.CreateClient(NomeDoHttpClient).SendAsync(requisicao, limite.Token);
            var texto = await resposta.Content.ReadAsStringAsync(limite.Token);
            registro.LogInformation("Gemini {Modelo} respondeu {Status} em {Segundos:0.0} s.",
                modelo, (int)resposta.StatusCode, relogio.GetElapsedTime(inicioDaUltimaChamada.Value).TotalSeconds);
            return new Resposta(resposta.StatusCode, texto, resposta.StatusCode == HttpStatusCode.TooManyRequests ? EsperaPedida(resposta.Headers.RetryAfter, texto) : null, modelo);
        }
        catch (OperationCanceledException) when (!cancelamento.IsCancellationRequested)
        {
            throw new TempoEsgotado(tempoLimite);
        }
        catch (HttpRequestException erro)
        {
            throw new GeracaoIndisponivel($"Não foi possível falar com o Gemini: {erro.Message}");
        }
    }

    private async Task EsperarIntervalo(TimeSpan intervalo, CancellationToken cancelamento)
    {
        if (inicioDaUltimaChamada is not { } inicio)
        {
            return;
        }

        var falta = intervalo - relogio.GetElapsedTime(inicio);
        if (falta > TimeSpan.Zero)
        {
            await Task.Delay(falta, relogio, cancelamento);
        }
    }

    internal static string MontarCorpo(string instrucaoDoSistema, string pedido, JsonNode schema, double temperatura)
    {
        var corpo = new JsonObject
        {
            ["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = instrucaoDoSistema }) },
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = pedido }),
            }),
            ["generationConfig"] = new JsonObject
            {
                ["responseMimeType"] = "application/json",
                ["responseJsonSchema"] = schema.DeepClone(),
                ["temperature"] = temperatura,
            },
        };
        return corpo.ToJsonString();
    }

    /// Junta o texto das partes do primeiro candidato (ignorando os "pensamentos" do modelo).
    internal static string ExtrairTexto(string corpo)
    {
        using var documento = JsonDocument.Parse(corpo);
        var raiz = documento.RootElement;
        if (!raiz.TryGetProperty("candidates", out var candidatos) || candidatos.GetArrayLength() == 0)
        {
            var motivo = raiz.TryGetProperty("promptFeedback", out var retorno) && retorno.TryGetProperty("blockReason", out var bloqueio)
                ? bloqueio.GetString()
                : "sem candidatos";
            throw new InvalidOperationException($"O Gemini não devolveu resposta ({motivo}).");
        }

        var candidato = candidatos[0];
        var fim = candidato.TryGetProperty("finishReason", out var razao) ? razao.GetString() : null;
        var texto = new StringBuilder();
        if (candidato.TryGetProperty("content", out var conteudo) && conteudo.TryGetProperty("parts", out var partes))
        {
            foreach (var parte in partes.EnumerateArray())
            {
                var pensamento = parte.TryGetProperty("thought", out var ehPensamento) && ehPensamento.ValueKind == JsonValueKind.True;
                if (!pensamento && parte.TryGetProperty("text", out var trecho))
                {
                    texto.Append(trecho.GetString());
                }
            }
        }

        if (fim is not null and not "STOP")
        {
            throw new InvalidOperationException($"O Gemini interrompeu a resposta (finishReason {fim}).");
        }

        if (texto.Length == 0)
        {
            throw new InvalidOperationException($"O Gemini devolveu uma resposta vazia (finishReason {fim ?? "ausente"}).");
        }

        return texto.ToString();
    }

    /// `Retry-After` do cabeçalho ou, no corpo, o `retryDelay` do `google.rpc.RetryInfo` (ex. "34s").
    internal static TimeSpan? EsperaPedida(RetryConditionHeaderValue? cabecalho, string corpo)
    {
        if (cabecalho?.Delta is { } delta)
        {
            return delta;
        }

        if (cabecalho?.Date is { } data)
        {
            var falta = data - DateTimeOffset.UtcNow;
            return falta > TimeSpan.Zero ? falta : TimeSpan.Zero;
        }

        try
        {
            using var documento = JsonDocument.Parse(corpo);
            if (documento.RootElement.TryGetProperty("error", out var erro) && erro.TryGetProperty("details", out var detalhes))
            {
                foreach (var detalhe in detalhes.EnumerateArray())
                {
                    if (detalhe.TryGetProperty("retryDelay", out var atraso) && atraso.GetString() is { } valor
                        && valor.EndsWith('s')
                        && double.TryParse(valor[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out var segundos))
                    {
                        return TimeSpan.FromSeconds(segundos);
                    }
                }
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }

    /// A `error.message` do corpo de erro do Google (nunca traz a chave), resumida.
    private static string MensagemDeErro(string corpo)
    {
        string mensagem;
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            mensagem = documento.RootElement.TryGetProperty("error", out var erro) && erro.TryGetProperty("message", out var texto)
                ? texto.GetString() ?? ""
                : corpo;
        }
        catch (JsonException)
        {
            mensagem = corpo;
        }

        return mensagem.Length > 500 ? mensagem[..500] + "…" : mensagem;
    }
}
