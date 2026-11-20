using System.Text.Json.Nodes;
using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Idioma.Infraestrutura.Gemini;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Idioma.Testes.Infraestrutura;

public class GeminiGeradorERevisorTestes
{
    private static ClienteGemini Cliente(HttpFalsoDoGemini http)
        => new(http, Options.Create(new OpcoesDoGemini { Chave = "chave", IntervaloMinimoEntreChamadas = TimeSpan.Zero }), TimeProvider.System, NullLogger<ClienteGemini>.Instance);

    [Fact]
    public async Task Gerador_pede_com_o_schema_dos_participantes_e_temperatura_alta()
    {
        var http = new HttpFalsoDoGemini().ResponderTexto(HistoriaBaseDoCafe.Json);

        var json = await new GeradorDeHistoriasGemini(Cliente(http)).Gerar(MontadorDoPromptTestes.Pedido, CancellationToken.None);

        Assert.Equal(HistoriaBaseDoCafe.Json, json);
        var configuracao = JsonNode.Parse(http.Pedidos[0].Corpo)!["generationConfig"]!;
        Assert.Equal(GeradorDeHistoriasGemini.Temperatura, (double)configuracao["temperature"]!);
        var falante = configuracao["responseJsonSchema"]!["properties"]!["passos"]!["items"]!["anyOf"]![1]!["properties"]!["falante"]!["enum"]!;
        Assert.Equal(["lia", "marcus"], falante.AsArray().Select(v => (string)v!));
    }

    [Fact]
    public async Task Revisor_le_os_problemas_com_o_passo_e_a_gravidade()
    {
        var http = new HttpFalsoDoGemini().ResponderTexto("""
            {"problemas":[
              {"gravidade":"erro","passo":3,"descricao":"Tradução errada."},
              {"gravidade":"sugestao","passo":5,"descricao":"Poderia ser mais curto."},
              {"gravidade":"grave","passo":1,"descricao":"Gravidade inventada."}]}
            """);

        var problemas = await new RevisorDeHistoriasGemini(Cliente(http))
            .Revisar(SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json), MontadorDoPromptTestes.Pedido, CancellationToken.None);

        Assert.Equal(
            [
                new ProblemaDeRevisao("erro", "Passo 3: Tradução errada."),
                new ProblemaDeRevisao("sugestao", "Passo 5: Poderia ser mais curto."),
                new ProblemaDeRevisao("erro", "Passo 1: Gravidade inventada."),
            ],
            problemas);
        Assert.Equal(RevisorDeHistoriasGemini.Temperatura, (double)JsonNode.Parse(http.Pedidos[0].Corpo)!["generationConfig"]!["temperature"]!);
    }

    [Theory]
    [InlineData("não é json")]
    [InlineData("""{"outra":"coisa"}""")]
    public void Revisao_fora_do_formato_vira_InvalidOperationException(string json)
    {
        Assert.Throws<InvalidOperationException>(() => RevisorDeHistoriasGemini.Ler(json));
    }
}
