using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Inicio;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Api;

/// `POST /api/contas`. Cada teste cria contas com nomes únicos (o banco é compartilhado pela coleção).
[Collection("Api")]
public class ContasApiTestes(FabricaDaApi fabrica)
{
    private async Task<T> Consultar<T>(Func<IdiomaDbContext, Task<T>> consulta)
    {
        using var escopo = fabrica.Services.CreateScope();
        return await consulta(escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>());
    }

    private static async Task<JsonElement> LerJson(HttpResponseMessage resposta)
        => (await resposta.Content.ReadFromJsonAsync<JsonElement>());

    [Fact]
    public async Task Cadastro_responde_201_com_o_nome_abre_a_sessao_e_pede_a_reserva_do_usuario_novo()
    {
        var nome = FabricaDaApi.NomeUnico();
        var cliente = fabrica.CreateClient();

        var resposta = await cliente.PostAsJsonAsync("/api/contas", new { nomeDeUsuario = $"  {nome} ", senha = "12345678" });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        Assert.Equal(new SessaoDto(nome), await resposta.Content.ReadFromJsonAsync<SessaoDto>());
        Assert.Equal(new SessaoDto(nome), await cliente.GetFromJsonAsync<SessaoDto>("/api/sessao"));

        var inicio = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");
        Assert.Equal((nome, 0, "A2"), (inicio!.Usuario.Nome, inicio.XpTotal, inicio.Nivel.Codigo));

        var usuarioId = await Consultar(b => b.Contas.Where(c => c.UserName == nome).Select(c => c.UsuarioId).SingleAsync());
        Assert.NotEqual(1, usuarioId);
        Assert.Contains(usuarioId, fabrica.FilaDeReserva.UsuariosRepostos);
    }

    [Fact]
    public async Task Primeira_conta_herdou_o_usuario_1_e_as_seguintes_nao()
    {
        var (_, nome) = await fabrica.CriarClienteComNovaConta();

        var natan = await Consultar(b => b.Contas.Where(c => c.NormalizedUserName == "NATAN").Select(c => c.UsuarioId).SingleAsync());
        var outra = await Consultar(b => b.Contas.Where(c => c.UserName == nome).Select(c => c.UsuarioId).SingleAsync());
        var natanCliente = await fabrica.CriarClienteDoNatan();
        var inicio = await natanCliente.GetFromJsonAsync<InicioDto>("/api/inicio");

        Assert.Equal(1, natan);
        Assert.NotEqual(1, outra);
        Assert.Equal("Natan", inicio!.Usuario.Nome);
    }

    [Fact]
    public async Task Dados_invalidos_respondem_400_com_as_mensagens_por_campo_e_sem_sessao()
    {
        var cliente = fabrica.CreateClient();

        var resposta = await cliente.PostAsJsonAsync("/api/contas", new { nomeDeUsuario = "jo", senha = "1234567" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        Assert.False(resposta.Headers.Contains("Set-Cookie"));
        var erros = (await LerJson(resposta)).GetProperty("errors");
        Assert.Equal("O nome de usuário deve ter de 3 a 20 caracteres.", erros.GetProperty("nomeDeUsuario")[0].GetString());
        Assert.Equal("A senha deve ter pelo menos 8 caracteres.", erros.GetProperty("senha")[0].GetString());
    }

    [Fact]
    public async Task Corpo_sem_os_campos_responde_400_pedindo_os_dois()
    {
        var resposta = await fabrica.CreateClient().PostAsJsonAsync("/api/contas", new { });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var erros = (await LerJson(resposta)).GetProperty("errors");
        Assert.Equal("Informe o nome de usuário.", erros.GetProperty("nomeDeUsuario")[0].GetString());
        Assert.Equal("Informe a senha.", erros.GetProperty("senha")[0].GetString());
    }

    [Fact]
    public async Task Caracteres_fora_das_regras_respondem_400()
    {
        var resposta = await fabrica.CreateClient().PostAsJsonAsync("/api/contas", new { nomeDeUsuario = "joão", senha = "12345678" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal(
            "Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_).",
            (await LerJson(resposta)).GetProperty("errors").GetProperty("nomeDeUsuario")[0].GetString());
    }

    [Theory]
    [InlineData("Natan")]
    [InlineData("nAtAn")]
    public async Task Nome_em_uso_responde_409_sem_diferenciar_maiusculas(string nome)
    {
        var resposta = await fabrica.CreateClient().PostAsJsonAsync("/api/contas", new { nomeDeUsuario = nome, senha = "outra-senha" });

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        Assert.Equal("Esse nome de usuário já está em uso.", (await LerJson(resposta)).GetProperty("detail").GetString());
        Assert.False(resposta.Headers.Contains("Set-Cookie"));
    }
}
