using System.Net;
using System.Text;
using System.Text.Json;

namespace Idioma.Testes.Infraestrutura;

/// Faz o papel do servidor do Gemini nos testes: devolve respostas em fila e guarda os pedidos.
public sealed class HttpFalsoDoGemini : HttpMessageHandler, IHttpClientFactory
{
    private readonly Queue<(TimeSpan? Atraso, Func<HttpResponseMessage> Criar)> respostas = new();

    public List<(HttpRequestMessage Requisicao, string Corpo, DateTimeOffset Momento)> Pedidos { get; } = [];

    /// Atraso antes de responder (para simular tempo esgotado).
    public TimeSpan Atraso { get; set; } = TimeSpan.Zero;

    public HttpFalsoDoGemini Responder(HttpStatusCode status, string corpo, Action<HttpResponseMessage>? ajustar = null)
        => ResponderDepoisDe(null, status, corpo, ajustar);

    /// Esta resposta (só ela) demora `atraso` (nulo = o `Atraso` geral); o cancelamento interrompe a espera.
    public HttpFalsoDoGemini ResponderDepoisDe(TimeSpan? atraso, HttpStatusCode status, string corpo, Action<HttpResponseMessage>? ajustar = null)
    {
        respostas.Enqueue((atraso, () =>
        {
            var resposta = new HttpResponseMessage(status) { Content = new StringContent(corpo, Encoding.UTF8, "application/json") };
            ajustar?.Invoke(resposta);
            return resposta;
        }));
        return this;
    }

    /// Resposta de sucesso com o texto dado na primeira parte do primeiro candidato.
    public HttpFalsoDoGemini ResponderTexto(string texto) => Responder(HttpStatusCode.OK, CorpoComTexto(texto));

    public static string CorpoComTexto(string texto)
        => JsonSerializer.Serialize(new
        {
            candidates = new[] { new { content = new { role = "model", parts = new[] { new { text = texto } } }, finishReason = "STOP" } },
        });

    public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Pedidos.Add((request, await request.Content!.ReadAsStringAsync(cancellationToken), DateTimeOffset.UtcNow));
        if (respostas.Count == 0)
        {
            throw new InvalidOperationException("O teste não preparou resposta para este pedido.");
        }

        var (atraso, criar) = respostas.Dequeue();
        var espera = atraso ?? Atraso;
        if (espera > TimeSpan.Zero)
        {
            await Task.Delay(espera, cancellationToken);
        }

        return criar();
    }
}
