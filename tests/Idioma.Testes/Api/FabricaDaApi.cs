using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Idioma.Testes.Api;

/// Sobe a API inteira contra um banco LocalDB próprio dos testes, recriado a cada execução.
public sealed class FabricaDaApi : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testes");
        builder.ConfigureAppConfiguration((_, configuracao) => configuracao.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Idioma"] = "Server=(localdb)\\MSSQLLocalDB;Database=IdiomaTestes;Trusted_Connection=True;TrustServerCertificate=True",
            ["Banco:RecriarAoIniciar"] = "true",
            ["Banco:AplicarMigracoesAoIniciar"] = "true"
        }));
    }
}
