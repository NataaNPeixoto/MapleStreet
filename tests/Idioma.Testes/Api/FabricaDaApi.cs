using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Reserva;
using Idioma.Testes.Aplicacao;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Idioma.Testes.Api;

/// Sobe a API inteira contra um banco LocalDB próprio dos testes, recriado a cada execução.
/// A voz real fica desligada (não baixa nem carrega o modelo), o gerador de voz é trocado por um falso
/// e os áudios vão para uma pasta temporária, apagada no fim. O Gemini nunca é chamado: sem chave,
/// e o gerador e o revisor de histórias são dublês. A reserva em segundo plano fica desligada e a fila
/// de reserva é trocada por uma que só anota os pedidos.
public sealed class FabricaDaApi : WebApplicationFactory<Program>
{
    public string PastaDosAudios { get; } = Path.Combine(Path.GetTempPath(), "IdiomaTestes-audios-" + Guid.NewGuid().ToString("N"));

    public GeradorDeVozFalso GeradorDeVoz { get; } = new();

    public GeradorDeHistoriasFalso GeradorDeHistorias { get; } = new();

    /// Só anota os pedidos de reposição: nenhum teste de API dispara geração em segundo plano.
    public FilaDeReservaFalsa FilaDeReserva { get; } = new();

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
        });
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
