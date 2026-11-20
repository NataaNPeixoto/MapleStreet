using System.Text.Json.Nodes;

namespace Idioma.Infraestrutura.Gemini;

/// JSON Schema do contrato da história (spec §7.2) enviado no `responseJsonSchema`.
/// Montado por pedido: o `falante` só aceita os códigos dos participantes do tema.
/// Cada tipo de passo é um objeto do `anyOf`, com `tipo` num `enum` de um valor só.
/// O schema garante a forma; as regras de conteúdo ficam com o `ValidadorDeHistoria`.
public static class SchemaDaHistoria
{
    public static readonly string[] Emocoes = ["neutra", "feliz", "triste", "confusa", "surpresa"];

    public static JsonObject Montar(IReadOnlyCollection<string> codigosDosParticipantes)
    {
        var falante = Enum(codigosDosParticipantes);
        var trechos = new JsonObject
        {
            ["type"] = "array",
            ["minItems"] = 1,
            ["items"] = Objeto(("en", Texto()), ("pt", Texto())),
        };
        var fala = Objeto(("falante", falante.DeepClone()), ("emocao", Enum(Emocoes)), ("trechos", trechos.DeepClone()));
        var opcoes = new JsonObject
        {
            ["type"] = "array",
            ["minItems"] = 2,
            ["maxItems"] = 4,
            ["items"] = Texto(),
        };

        JsonObject Passo(string tipo, params (string Nome, JsonNode Schema)[] campos)
            => Objeto([("tipo", Enum([tipo])), .. campos]);

        var passos = new JsonArray(
            Passo("narracao", ("texto", Texto())),
            Passo("fala", ("falante", falante.DeepClone()), ("emocao", Enum(Emocoes)), ("trechos", trechos.DeepClone())),
            Passo("compreensao", ("termo", Texto()), ("pergunta", Texto()), ("opcoes", opcoes.DeepClone()), ("correta", Indice())),
            Passo("suaVez", ("termo", Texto()), ("pergunta", Texto()), ("opcoes", opcoes.DeepClone()), ("correta", Indice()), ("falaSeguinte", fala.DeepClone())),
            Passo("escuta", ("termo", Texto()), ("falante", falante.DeepClone()), ("audio", Texto()), ("pergunta", Texto()), ("opcoes", opcoes.DeepClone()), ("correta", Indice())),
            Passo("completar",
                ("termo", Texto()), ("pergunta", Texto()), ("textoAntes", Texto()), ("textoDepois", Texto()),
                ("respostas", new JsonObject { ["type"] = "array", ["minItems"] = 1, ["items"] = Texto() }),
                ("dica", Texto()), ("falaSeguinte", fala.DeepClone())));

        return Objeto(
            ("titulo", Texto()),
            ("tituloPt", Texto()),
            ("situacao", Texto()),
            ("passos", new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["anyOf"] = passos } }),
            ("vocabulario", new JsonObject
            {
                ["type"] = "array",
                ["items"] = Objeto(("en", Texto()), ("pt", Texto()), ("reforco", new JsonObject { ["type"] = "boolean" })),
            }));
    }

    /// Objeto com todos os campos obrigatórios, na ordem dada (o Gemini segue a ordem das propriedades).
    private static JsonObject Objeto(params (string Nome, JsonNode Schema)[] campos)
    {
        var propriedades = new JsonObject();
        foreach (var (nome, schema) in campos)
        {
            propriedades[nome] = schema;
        }

        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = propriedades,
            ["required"] = new JsonArray([.. campos.Select(campo => (JsonNode)JsonValue.Create(campo.Nome))]),
        };
    }

    private static JsonObject Texto() => new() { ["type"] = "string" };

    private static JsonObject Indice() => new() { ["type"] = "integer", ["minimum"] = 0 };

    private static JsonObject Enum(IEnumerable<string> valores) => new()
    {
        ["type"] = "string",
        ["enum"] = new JsonArray([.. valores.Select(valor => (JsonNode)JsonValue.Create(valor))]),
    };
}
