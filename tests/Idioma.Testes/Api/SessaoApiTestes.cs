using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Inicio;
using Idioma.Infraestrutura.Contas;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Idioma.Testes.Api;

/// `POST/GET/DELETE /api/sessao`, o cookie e as rotas protegidas.
[Collection("Api")]
public class SessaoApiTestes(FabricaDaApi fabrica)
{
    private const string Incorretos = "Usuário ou senha incorretos.";
    private const string Bloqueada = "Muitas tentativas. Tente de novo em alguns minutos.";

    /// Sem guardar cookies nem seguir redirecionamentos: para ver o `Set-Cookie` e garantir que não há redirecionamento.
    private HttpClient ClienteCru() => fabrica.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false, AllowAutoRedirect = false });

    private static Task<HttpResponseMessage> Entrar(HttpClient cliente, string nome, string senha, bool lembrar = false)
        => cliente.PostAsJsonAsync("/api/sessao", new { nomeDeUsuario = nome, senha, lembrar });

    private static async Task<string?> Detalhe(HttpResponseMessage resposta)
        => (await resposta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString();

    private static string CookieDaSessao(HttpResponseMessage resposta)
        => Assert.Single(resposta.Headers.GetValues("Set-Cookie"), c => c.StartsWith("idioma.sessao=", StringComparison.Ordinal));

    [Fact]
    public async Task Entrar_responde_200_com_o_nome_gravado_mesmo_digitado_em_outra_caixa_e_pede_a_reserva()
    {
        fabrica.FilaDeReserva.Limpar();
        var cliente = fabrica.CreateClient();

        var resposta = await Entrar(cliente, " NATAN ", FabricaDaApi.SenhaDoNatan);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(new SessaoDto("Natan"), await resposta.Content.ReadFromJsonAsync<SessaoDto>());
        Assert.Equal(new SessaoDto("Natan"), await cliente.GetFromJsonAsync<SessaoDto>("/api/sessao"));
        Assert.Equal("Natan", (await cliente.GetFromJsonAsync<InicioDto>("/api/inicio"))!.Usuario.Nome);
        Assert.Equal([1], fabrica.FilaDeReserva.UsuariosRepostos);
    }

    [Theory]
    [InlineData("Natan", "senha-errada")]
    [InlineData("ninguem-com-esse-nome", "qualquer-senha")]
    [InlineData("", "")]
    public async Task Usuario_ou_senha_incorretos_respondem_401_sem_cookie(string nome, string senha)
    {
        var resposta = await Entrar(ClienteCru(), nome, senha);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal(Incorretos, await Detalhe(resposta));
        Assert.False(resposta.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Cinco_senhas_erradas_seguidas_bloqueiam_a_conta_com_423_mesmo_com_a_senha_certa()
    {
        var (_, nome) = await fabrica.CriarClienteComNovaConta();
        var cliente = ClienteCru();

        for (var i = 1; i <= 4; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await Entrar(cliente, nome, "senha-errada")).StatusCode);
        }

        var quinta = await Entrar(cliente, nome, "senha-errada");
        var certa = await Entrar(cliente, nome, FabricaDaApi.SenhaDeTeste);

        Assert.Equal((HttpStatusCode)423, quinta.StatusCode);
        Assert.Equal(Bloqueada, await Detalhe(quinta));
        Assert.Equal((HttpStatusCode)423, certa.StatusCode);
        Assert.Equal(Bloqueada, await Detalhe(certa));
        Assert.False(certa.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Sair_responde_204_e_fecha_a_sessao()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var resposta = await cliente.DeleteAsync("/api/sessao");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/sessao")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/inicio")).StatusCode);
    }

    [Fact]
    public async Task Sair_sem_sessao_tambem_responde_204()
    {
        Assert.Equal(HttpStatusCode.NoContent, (await ClienteCru().DeleteAsync("/api/sessao")).StatusCode);
    }

    public static TheoryData<string, string> RotasProtegidas => new()
    {
        { "GET", "/api/sessao" },
        { "GET", "/api/inicio" },
        { "GET", "/api/historico" },
        { "GET", "/api/temas/cafe/proxima-historia" },
        { "GET", "/api/historias/1" },
        { "POST", "/api/historias/1/tentativas" },
        { "POST", "/api/temas/cafe/historias" },
        { "POST", "/api/audios" },
        { "GET", "/api/audios/" + new string('0', 64) },
    };

    [Theory]
    [MemberData(nameof(RotasProtegidas))]
    public async Task Sem_sessao_as_rotas_respondem_401_sem_redirecionar(string metodo, string rota)
    {
        var pedido = new HttpRequestMessage(new HttpMethod(metodo), rota);
        if (metodo == "POST")
        {
            pedido.Content = JsonContent.Create(new { });
        }

        var resposta = await ClienteCru().SendAsync(pedido);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Null(resposta.Headers.Location);
    }

    [Fact]
    public async Task Cookie_adulterado_responde_401()
    {
        var pedido = new HttpRequestMessage(HttpMethod.Get, "/api/inicio");
        pedido.Headers.Add("Cookie", "idioma.sessao=CfDJ8adulterado");

        var resposta = await ClienteCru().SendAsync(pedido);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Cookie_e_httponly_samesite_strict_sem_secure_em_http_e_de_sessao_do_navegador_sem_lembrar()
    {
        var cookie = CookieDaSessao(await Entrar(ClienteCru(), FabricaDaApi.NomeDoNatan, FabricaDaApi.SenhaDoNatan));

        var atributos = cookie.ToLowerInvariant();
        Assert.Contains("httponly", atributos);
        Assert.Contains("samesite=strict", atributos);
        Assert.DoesNotContain("secure", atributos);
        Assert.DoesNotContain("expires=", atributos);
    }

    [Fact]
    public async Task Lembrar_grava_o_cookie_por_30_dias()
    {
        var cookie = CookieDaSessao(await Entrar(ClienteCru(), FabricaDaApi.NomeDoNatan, FabricaDaApi.SenhaDoNatan, lembrar: true));

        var expira = cookie.Split(';').Select(a => a.Trim()).Single(a => a.StartsWith("expires=", StringComparison.OrdinalIgnoreCase));
        var data = DateTimeOffset.Parse(expira["expires=".Length..], System.Globalization.CultureInfo.InvariantCulture);
        Assert.InRange(data - DateTimeOffset.UtcNow, TimeSpan.FromDays(29.9), TimeSpan.FromDays(30.1));
    }

    [Fact]
    public async Task Cadastro_abre_uma_sessao_do_navegador()
    {
        var resposta = await ClienteCru().PostAsJsonAsync("/api/contas", new { nomeDeUsuario = FabricaDaApi.NomeUnico(), senha = FabricaDaApi.SenhaDeTeste });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var cookie = CookieDaSessao(resposta).ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.DoesNotContain("expires=", cookie);
    }

    [Fact]
    public async Task Cookie_que_nao_vale_mais_responde_401_e_nao_500()
    {
        // Cookie de outro banco, conta apagada ou senha trocada: o validador do carimbo de segurança derruba a sessão.
        // Antes ele tentava encerrar os cookies de 2FA, que não estavam registrados, e a API respondia 500 em toda rota.
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        using (var escopo = fabrica.Services.CreateScope())
        {
            var contas = escopo.ServiceProvider.GetRequiredService<UserManager<ContaDeUsuario>>();
            await contas.UpdateSecurityStampAsync((await contas.FindByNameAsync(nome))!);
        }

        HttpResponseMessage resposta;
        fabrica.RelogioDoCarimbo.Adiantamento = TimeSpan.FromMinutes(31);
        try
        {
            resposta = await cliente.GetAsync("/api/inicio");
        }
        finally
        {
            fabrica.RelogioDoCarimbo.Adiantamento = TimeSpan.Zero;
        }

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }
}
