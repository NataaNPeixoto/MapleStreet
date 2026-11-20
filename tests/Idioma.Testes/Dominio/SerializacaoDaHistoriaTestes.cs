using System.Text.Json;
using System.Text.Json.Nodes;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Dominio;

public class SerializacaoDaHistoriaTestes
{
    private const string Exemplo = """
        {
          "titulo": "Test", "tituloPt": "Teste", "situacao": "pedir no balcão",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia entra no café." },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Hi!", "pt": "Oi!" } ] },
            { "falante": "marcus", "tipo": "escuta", "termo": "latte", "audio": "latte", "pergunta": "O que ele disse?", "opcoes": ["tea", "latte"], "correta": 1 },
            { "tipo": "compreensao", "termo": "hi", "pergunta": "O que a Lia disse?", "opcoes": ["Oi", "Tchau"], "correta": 0 },
            { "tipo": "suaVez", "termo": "thanks", "pergunta": "O que responder?", "opcoes": ["Thanks!", "Bye!"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Thanks!", "pt": "Obrigada!" } ] } },
            { "tipo": "completar", "termo": "here you are", "pergunta": "Complete:", "textoAntes": "Here you", "textoDepois": ".",
              "respostas": ["are"], "dica": "Aqui está.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [ { "en": "Here you are.", "pt": "Aqui está." } ] } }
          ],
          "vocabulario": [ { "en": "latte", "pt": "latte", "reforco": true } ]
        }
        """;

    [Fact]
    public void Le_os_seis_tipos_de_passo_mesmo_com_o_tipo_fora_de_ordem()
    {
        var conteudo = SerializacaoDaHistoria.Ler(Exemplo);

        Assert.IsType<PassoDeNarracao>(conteudo.Passos[0]);
        Assert.IsType<PassoDeFala>(conteudo.Passos[1]);
        Assert.IsType<PassoDeEscuta>(conteudo.Passos[2]);
        Assert.IsType<PassoDeCompreensao>(conteudo.Passos[3]);
        Assert.IsType<PassoSuaVez>(conteudo.Passos[4]);
        Assert.IsType<PassoDeCompletar>(conteudo.Passos[5]);
    }

    [Fact]
    public void Le_a_emocao_os_trechos_e_a_fala_seguinte()
    {
        var conteudo = SerializacaoDaHistoria.Ler(Exemplo);

        var fala = Assert.IsType<PassoDeFala>(conteudo.Passos[1]);
        Assert.Equal(Emocao.Feliz, fala.Emocao);
        Assert.Equal(new Trecho("Hi!", "Oi!"), fala.Trechos[0]);
        var completar = Assert.IsType<PassoDeCompletar>(conteudo.Passos[5]);
        Assert.Equal(Emocao.Neutra, completar.FalaSeguinte.Emocao);
        Assert.True(conteudo.Vocabulario[0].Reforco);
    }

    [Fact]
    public void Escreve_o_tipo_e_a_emocao_no_formato_do_contrato()
    {
        var json = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(Exemplo));

        Assert.Contains("\"tipo\":\"suaVez\"", json);
        Assert.Contains("\"emocao\":\"feliz\"", json);
        Assert.Contains("\"tituloPt\":\"Teste\"", json);
    }

    [Fact]
    public void Ida_e_volta_preserva_o_conteudo()
    {
        var escrito = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(Exemplo));

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Exemplo), JsonNode.Parse(escrito)));
    }

    [Fact]
    public void Tipo_de_passo_desconhecido_e_rejeitado()
    {
        const string invalido = """{ "titulo": "T", "tituloPt": "T", "situacao": "s", "passos": [ { "tipo": "danca" } ], "vocabulario": [] }""";

        Assert.Throws<JsonException>(() => SerializacaoDaHistoria.Ler(invalido));
    }

    [Theory]
    [InlineData("falaSeguinte")]
    [InlineData("trechos")]
    [InlineData("opcoes")]
    [InlineData("reforco")]
    public void Campo_obrigatorio_ausente_e_rejeitado(string campo)
    {
        var json = JsonNode.Parse(Exemplo)!;
        foreach (var objeto in json.ObjetosDescendentes())
        {
            objeto.Remove(campo);
        }

        Assert.Throws<JsonException>(() => SerializacaoDaHistoria.Ler(json.ToJsonString()));
    }

    [Fact]
    public void Campo_obrigatorio_nulo_e_rejeitado()
    {
        var json = JsonNode.Parse(Exemplo)!;
        json["passos"]![4]!["falaSeguinte"] = null;

        Assert.Throws<JsonException>(() => SerializacaoDaHistoria.Ler(json.ToJsonString()));
    }

    [Fact]
    public void Emocao_numerica_e_rejeitada()
    {
        var json = JsonNode.Parse(Exemplo)!;
        json["passos"]![1]!["emocao"] = 3;

        Assert.Throws<JsonException>(() => SerializacaoDaHistoria.Ler(json.ToJsonString()));
    }
}

internal static class ExtensoesDeJsonNode
{
    /// Todos os objetos da árvore, inclusive a raiz.
    public static IEnumerable<JsonObject> ObjetosDescendentes(this JsonNode no)
    {
        switch (no)
        {
            case JsonObject objeto:
                yield return objeto;
                foreach (var filho in objeto.Select(p => p.Value).OfType<JsonNode>().ToList())
                {
                    foreach (var descendente in filho.ObjetosDescendentes()) yield return descendente;
                }
                break;
            case JsonArray lista:
                foreach (var filho in lista.OfType<JsonNode>().ToList())
                {
                    foreach (var descendente in filho.ObjetosDescendentes()) yield return descendente;
                }
                break;
        }
    }
}
