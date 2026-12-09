using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Geracao;
using System.Net.Http.Json;
using Idioma.Aplicacao.Reserva;
using Idioma.Infraestrutura.Contas;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Idioma.Testes.Aplicacao;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Idioma.Testes.Api;

/// Sobe a API inteira contra um banco LocalDB próprio dos testes, recriado a cada execução.
/// A voz real fica desligada (não baixa nem carrega o modelo), o gerador de voz é trocado por um falso
/// e os áudios vão para uma pasta temporária, apagada no fim. O Gemini nunca é chamado: sem chave,
/// e o gerador e o revisor de histórias são dublês. A reserva em segundo plano fica desligada e a fila
/// de reserva é trocada por uma que só anota os pedidos.
/// Logo depois de subir, cria a conta "Natan": sempre a primeira, então herda o usuário 1 em qualquer
/// ordem dos testes. Todas as rotas exigem sessão: use `CriarClienteDoNatan` ou `CriarClienteComNovaConta`.
public sealed class FabricaDaApi : WebApplicationFactory<Program>
{
    public const string NomeDoNatan = "Natan";
    public const string SenhaDoNatan = "senha-do-natan";
    public const string SenhaDeTeste = "senha-de-teste";

    public string PastaDosAudios { get; } = Path.Combine(Path.GetTempPath(), "IdiomaTestes-audios-" + Guid.NewGuid().ToString("N"));

    public GeradorDeVozFalso GeradorDeVoz { get; } = new();

    public GeradorDeHistoriasFalso GeradorDeHistorias { get; } = new();

    /// Só anota os pedidos de reposição: nenhum teste de API dispara geração em segundo plano.
    public FilaDeReservaFalsa FilaDeReserva { get; } = new();

    /// Relógio que o validador do carimbo de segurança usa; `Adiantar` faz a próxima requisição conferir o carimbo.
    public RelogioAjustavel RelogioDoCarimbo { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testes");
        builder.ConfigureAppConfiguration((_, configuracao) => configuracao.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Idioma"] = "Server=(localdb)\\MSSQLLocalDB;Database=IdiomaTestes;Trusted_Connection=True;TrustServerCertificate=True",
            ["Banco:RecriarAoIniciar"] = "true",
            ["Banco:AplicarMigracoesAoIniciar"] = "true",
            ["Voz:Habilitada"] = "false",
            ["Reserva:Habilitada"] = "false",
            ["Voz:PastaDosAudios"] = PastaDosAudios,
            ["Gemini:Chave"] = ""
        }));
        builder.ConfigureTestServices(servicos =>
        {
            servicos.Replace(ServiceDescriptor.Singleton<IGeradorDeVoz>(GeradorDeVoz));
            servicos.Replace(ServiceDescriptor.Singleton<IGeradorDeHistorias>(GeradorDeHistorias));
            servicos.Replace(ServiceDescriptor.Singleton<IRevisorDeHistorias>(new RevisorDeHistoriasFalso()));
            servicos.RemoveAll<IFilaDeReserva>();
            servicos.AddSingleton<IFilaDeReserva>(FilaDeReserva);
            servicos.RemoveAll<IEstadoDaReserva>();
            servicos.AddSingleton<IEstadoDaReserva>(FilaDeReserva);
            // Relógio do validador do carimbo de segurança (confere a cada 30 min): adiantável para testar a sessão que deixou de valer.
            servicos.Configure<SecurityStampValidatorOptions>(opcoes => opcoes.TimeProvider = RelogioDoCarimbo);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var escopo = host.Services.CreateScope();
        var natan = escopo.ServiceProvider.GetRequiredService<CadastroDeContas>()
            .Criar(NomeDoNatan, SenhaDoNatan, CancellationToken.None).GetAwaiter().GetResult();
        if (natan?.UsuarioId != CadastroDeContas.UsuarioDoProgressoAnterior)
        {
            throw new InvalidOperationException("A conta Natan dos testes deveria herdar o usuário 1.");
        }

        return host;
    }

    /// Um cliente com a sessão do Natan (usuário 1) aberta; o cookie fica guardado no próprio cliente.
    public Task<HttpClient> CriarClienteDoNatan() => CriarClienteQueEntrou(NomeDoNatan, SenhaDoNatan);

    public async Task<HttpClient> CriarClienteQueEntrou(string nomeDeUsuario, string senha)
    {
        var cliente = CreateClient();
        var resposta = await cliente.PostAsJsonAsync("/api/sessao", new { nomeDeUsuario, senha, lembrar = false });
        resposta.EnsureSuccessStatusCode();
        return cliente;
    }

    /// Cria uma conta nova (usuário novo, sem progresso) com nome único e devolve o cliente já com a sessão dela.
    public async Task<(HttpClient Cliente, string Nome)> CriarClienteComNovaConta()
    {
        var nome = NomeUnico();
        var cliente = CreateClient();
        var resposta = await cliente.PostAsJsonAsync("/api/contas", new { nomeDeUsuario = nome, senha = SenhaDeTeste });
        resposta.EnsureSuccessStatusCode();
        return (cliente, nome);
    }

    /// O id do usuário (progresso) ligado à conta com esse nome.
    public async Task<int> UsuarioIdDe(string nomeDeUsuario)
    {
        using var escopo = Services.CreateScope();
        return await escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>()
            .Contas.Where(c => c.UserName == nomeDeUsuario).Select(c => c.UsuarioId).SingleAsync();
    }

    /// Nome de usuário válido e único (o banco é compartilhado pela coleção).
    public static string NomeUnico() => "t" + Guid.NewGuid().ToString("N")[..12];

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(PastaDosAudios))
        {
            Directory.Delete(PastaDosAudios, recursive: true);
        }
    }
}

/// A hora do sistema mais um adiantamento que o teste controla.
public sealed class RelogioAjustavel : TimeProvider
{
    public TimeSpan Adiantamento { get; set; }

    public override DateTimeOffset GetUtcNow() => System.GetUtcNow() + Adiantamento;
}
