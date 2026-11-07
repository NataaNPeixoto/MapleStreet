using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace Idioma.Testes.Infraestrutura;

public class InicializadorDoBancoTestes
{
    private sealed class AmbienteFalso : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "Idioma.Testes";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    [Fact]
    public void Recusa_recriar_o_banco_fora_do_ambiente_de_testes()
    {
        var servicos = new ServiceCollection();
        servicos.AddSingleton<IHostEnvironment>(new AmbienteFalso());
        servicos.AddDbContext<IdiomaDbContext>(o => o.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=IdiomaNuncaCriado;Trusted_Connection=True;TrustServerCertificate=True"));

        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Banco:RecriarAoIniciar"] = "true" })
            .Build();

        var provedor = servicos.BuildServiceProvider();

        Assert.Throws<InvalidOperationException>(() => provedor.PrepararBanco(configuracao));
    }
}
