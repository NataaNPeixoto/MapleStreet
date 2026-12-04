using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Api;

/// A fábrica e o banco são compartilhados: no fim de cada teste, apaga as histórias geradas, as tentativas
/// delas e os registros de geração (elas mudariam a próxima história e as situações recentes dos outros testes).
[Collection("Api")]
public class GeracaoApiTestes : IAsyncLifetime
{
    private static readonly NovaTentativaDto RespostasDoCafe = new(
        new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(6, 0, null), new(8, 1, null), new(11, null, "are")]);

    private readonly FabricaDaApi fabrica;

    public GeracaoApiTestes(FabricaDaApi fabrica)
    {
        this.fabrica = fabrica;
        fabrica.GeradorDeHistorias.Reiniciar();
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var geradas = banco.Historias.Where(h => h.Origem == OrigemDaHistoria.Gerada).Select(h => h.Id);
        await banco.RegistrosDeGeracao.ExecuteDeleteAsync();
        await banco.Tentativas.Where(t => geradas.Contains(t.HistoriaId)).ExecuteDeleteAsync();
        await banco.Historias.Where(h => h.Origem == OrigemDaHistoria.Gerada).ExecuteDeleteAsync();
    }

    [Fact]
    public async Task Gerar_responde_201_e_a_gerada_e_a_proxima_ate_ser_jogada()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var resposta = await cliente.PostAsync("/api/temas/cafe/historias", null);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var resultado = await resposta.Content.ReadFromJsonAsync<ResultadoDaGeracaoDto>();
        Assert.True(resultado!.Sucesso);
        Assert.Equal(1, resultado.Tentativas);
        Assert.Empty(resultado.Erros);
        Assert.Equal($"/api/historias/{resultado.HistoriaId}", resposta.Headers.Location!.ToString());

        var proxima = await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/cafe/proxima-historia");
        Assert.Equal(resultado.HistoriaId, proxima!.Id);
        Assert.NotEqual(1, proxima.Id);
        Assert.Equal(GeradorDeHistoriasFalso.TituloPtPadrao, proxima.Titulo);

        var tentativa = await cliente.PostAsJsonAsync($"/api/historias/{proxima.Id}/tentativas", RespostasDoCafe);
        Assert.Equal(HttpStatusCode.OK, tentativa.StatusCode);

        var depoisDeJogar = await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/cafe/proxima-historia");
        Assert.Equal(1, depoisDeJogar!.Id);
    }

    [Fact]
    public async Task Inicio_mostra_no_continuar_o_titulo_da_gerada_pronta()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var resposta = await cliente.PostAsync("/api/temas/cafe/historias", null);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);

        var inicio = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");
        Assert.Equal(("cafe", GeradorDeHistoriasFalso.TituloPtPadrao), (inicio!.Continuar!.CodigoDoTema, inicio.Continuar.TituloDaHistoria));
    }

    [Fact]
    public async Task Tres_respostas_invalidas_respondem_422_e_a_proxima_continua_a_base()
    {
        var falanteDeFora = JsonNode.Parse(GeradorDeHistoriasFalso.JsonPadrao)!;
        falanteDeFora["passos"]![1]!["falante"] = "grace";
        fabrica.GeradorDeHistorias.Enfileirar("{}", "não é json", falanteDeFora.ToJsonString());
        var cliente = await fabrica.CriarClienteDoNatan();

        var resposta = await cliente.PostAsync("/api/temas/cafe/historias", null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        var resultado = await resposta.Content.ReadFromJsonAsync<ResultadoDaGeracaoDto>();
        Assert.False(resultado!.Sucesso);
        Assert.Null(resultado.HistoriaId);
        Assert.Equal(3, resultado.Tentativas);
        Assert.Contains(resultado.Erros, erro => erro.StartsWith("Tentativa 1: JSON inválido"));
        Assert.Contains(resultado.Erros, erro => erro.StartsWith("Tentativa 3: Passo 1:") && erro.Contains("grace"));

        var proxima = await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/cafe/proxima-historia");
        Assert.Equal(1, proxima!.Id);
    }

    [Fact]
    public async Task Tema_inexistente_responde_404()
    {
        var resposta = await (await fabrica.CriarClienteDoNatan()).PostAsync("/api/temas/inexistente/historias", null);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Gerador_indisponivel_responde_503_com_a_mensagem()
    {
        fabrica.GeradorDeHistorias.Falha = new GeracaoIndisponivel("A chave do Gemini não está configurada.");
        var cliente = await fabrica.CriarClienteDoNatan();

        var resposta = await cliente.PostAsync("/api/temas/cafe/historias", null);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("A chave do Gemini não está configurada.", problema!.Detail);
        var proxima = await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/cafe/proxima-historia");
        Assert.Equal(1, proxima!.Id);
    }
}
