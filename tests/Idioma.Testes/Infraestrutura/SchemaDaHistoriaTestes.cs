using System.Text.Json;
using System.Text.Json.Nodes;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Idioma.Infraestrutura.Gemini;
using Json.Schema;

namespace Idioma.Testes.Infraestrutura;

public class SchemaDaHistoriaTestes
{
    private static readonly JsonSchema Schema = JsonSchema.FromText(SchemaDaHistoria.Montar(["lia", "marcus"]).ToJsonString());

    private static bool Valida(JsonNode historia)
    {
        using var documento = JsonDocument.Parse(historia.ToJsonString());
        return Schema.Evaluate(documento.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.List }).IsValid;
    }

    private static JsonNode HistoriaBase() => JsonNode.Parse(HistoriaBaseDoCafe.Json)!;

    [Fact]
    public void A_historia_base_do_cafe_valida_contra_o_schema()
    {
        Assert.True(Valida(HistoriaBase()));
    }

    [Fact]
    public void Falante_fora_dos_participantes_nao_valida()
    {
        var historia = HistoriaBase();
        historia["passos"]![1]!["falante"] = "grace";

        Assert.False(Valida(historia));
    }

    [Fact]
    public void Passo_sem_campo_obrigatorio_ou_emocao_desconhecida_nao_valida()
    {
        var semFalaSeguinte = HistoriaBase();
        semFalaSeguinte["passos"]![6]!.AsObject().Remove("falaSeguinte");
        var emocaoInventada = HistoriaBase();
        emocaoInventada["passos"]![1]!["emocao"] = "brava";

        Assert.False(Valida(semFalaSeguinte));
        Assert.False(Valida(emocaoInventada));
    }

    [Fact]
    public void Cada_tipo_de_passo_esta_no_anyOf_com_um_unico_tipo()
    {
        var tipos = SchemaDaHistoria.Montar(["lia"])["properties"]!["passos"]!["items"]!["anyOf"]!.AsArray()
            .Select(passo => passo!["properties"]!["tipo"]!["enum"]!.AsArray().Select(valor => (string)valor!).Single());

        Assert.Equal(["narracao", "fala", "compreensao", "suaVez", "escuta", "completar"], tipos);
    }

    [Fact]
    public void Todo_objeto_do_schema_exige_todas_as_suas_propriedades()
    {
        var objetos = new List<JsonObject>();
        Coletar(SchemaDaHistoria.Montar(["lia", "marcus"]), objetos);

        Assert.True(objetos.Count > 10);
        foreach (var objeto in objetos)
        {
            var propriedades = objeto["properties"]!.AsObject().Select(p => p.Key).Order();
            var obrigatorias = objeto["required"]!.AsArray().Select(r => (string)r!).Order();
            Assert.Equal(propriedades, obrigatorias);
        }
    }

    private static void Coletar(JsonNode? no, List<JsonObject> objetos)
    {
        switch (no)
        {
            case JsonObject objeto:
                if ((string?)objeto["type"] == "object")
                {
                    objetos.Add(objeto);
                }

                foreach (var (_, filho) in objeto)
                {
                    Coletar(filho, objetos);
                }
                break;
            case JsonArray lista:
                foreach (var filho in lista)
                {
                    Coletar(filho, objetos);
                }
                break;
        }
    }
}
