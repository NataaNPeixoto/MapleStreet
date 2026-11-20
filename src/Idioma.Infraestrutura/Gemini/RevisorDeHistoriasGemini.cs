using System.Text.Json;
using System.Text.Json.Nodes;
using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Historias;

namespace Idioma.Infraestrutura.Gemini;

/// Segunda leitura da história por outra chamada ao Gemini (spec §7.3). Temperatura baixa: queremos consistência.
/// Só `erro` reprova; `sugestao` vai para o registro da geração.
public sealed class RevisorDeHistoriasGemini(ClienteGemini cliente) : IRevisorDeHistorias
{
    public const double Temperatura = 0.2;

    public async Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento)
    {
        var json = await cliente.GerarJson(
            MontadorDoPrompt.InstrucaoDoRevisor(pedido),
            MontadorDoPrompt.PedidoDoRevisor(conteudo, pedido),
            Schema,
            Temperatura,
            cancelamento);
        return Ler(json);
    }

    /// `{ problemas: [{ gravidade: "erro"|"sugestao", passo, descricao }] }`.
    public static JsonObject Schema { get; } = new()
    {
        ["type"] = "object",
        ["properties"] = new JsonObject
        {
            ["problemas"] = new JsonObject
            {
                ["type"] = "array",
                ["items"] = new JsonObject
                {
                    ["type"] = "object",
                    ["properties"] = new JsonObject
                    {
                        ["gravidade"] = new JsonObject { ["type"] = "string", ["enum"] = new JsonArray(ProblemaDeRevisao.Erro, ProblemaDeRevisao.Sugestao) },
                        ["passo"] = new JsonObject { ["type"] = "integer" },
                        ["descricao"] = new JsonObject { ["type"] = "string" },
                    },
                    ["required"] = new JsonArray("gravidade", "passo", "descricao"),
                },
            },
        },
        ["required"] = new JsonArray("problemas"),
    };

    /// Resposta fora do formato vira `InvalidOperationException` (a tentativa é reprovada e a próxima pode dar certo).
    internal static IReadOnlyList<ProblemaDeRevisao> Ler(string json)
    {
        try
        {
            using var documento = JsonDocument.Parse(json);
            return documento.RootElement.GetProperty("problemas").EnumerateArray()
                .Select(problema =>
                {
                    var gravidade = problema.GetProperty("gravidade").GetString();
                    var passo = problema.TryGetProperty("passo", out var indice) && indice.ValueKind == JsonValueKind.Number ? indice.GetInt32() : (int?)null;
                    var descricao = problema.GetProperty("descricao").GetString() ?? "";
                    // Qualquer gravidade desconhecida conta como erro: na dúvida, reprova.
                    var normalizada = gravidade == ProblemaDeRevisao.Sugestao ? ProblemaDeRevisao.Sugestao : ProblemaDeRevisao.Erro;
                    return new ProblemaDeRevisao(normalizada, passo is null ? descricao : $"Passo {passo}: {descricao}");
                })
                .ToList();
        }
        catch (Exception erro) when (erro is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new InvalidOperationException($"A revisão não veio no formato esperado: {erro.Message}", erro);
        }
    }
}
