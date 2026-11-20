using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Idioma.Testes.Api;

/// Sobe a API inteira contra um banco LocalDB próprio dos testes, recriado a cada execução.
/// A voz real fica desligada (não baixa nem carrega o modelo) e os áudios vão para uma pasta temporária.
public sealed class FabricaDaApi : WebApplicationFactory<Program>
{
    public string PastaDosAudios { get; } = Path.Combine(Path.GetTempPath(), "IdiomaTestes-audios-" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testes");
        builder.ConfigureAppConfiguration((_, configuracao) => configuracao.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Idioma"] = "Server=(localdb)\\MSSQLLocalDB;Database=IdiomaTestes;Trusted_Connection=True;TrustServerCertificate=True",
            ["Banco:RecriarAoIniciar"] = "true",
            ["Banco:AplicarMigracoesAoIniciar"] = "true",
            ["Voz:Habilitada"] = "false",
            ["Voz:PastaDosAudios"] = PastaDosAudios
        }));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(PastaDosAudios))
        {
            Directory.Delete(PastaDosAudios, recursive: true);
        }
    }
}
