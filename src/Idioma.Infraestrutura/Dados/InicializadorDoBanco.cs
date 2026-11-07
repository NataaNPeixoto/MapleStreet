using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Idioma.Infraestrutura.Dados;

public static class InicializadorDoBanco
{
    /// Lê "Banco:RecriarAoIniciar" (só aceito no ambiente Testes) e "Banco:AplicarMigracoesAoIniciar".
    public static void PrepararBanco(this IServiceProvider servicos, IConfiguration configuracao)
    {
        using var escopo = servicos.CreateScope();

        if (configuracao.GetValue<bool>("Banco:RecriarAoIniciar"))
        {
            var ambiente = escopo.ServiceProvider.GetRequiredService<IHostEnvironment>();
            if (!ambiente.IsEnvironment("Testes"))
            {
                throw new InvalidOperationException("Banco:RecriarAoIniciar só pode ser usado no ambiente Testes.");
            }

            escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>().Database.EnsureDeleted();
        }

        if (configuracao.GetValue<bool>("Banco:AplicarMigracoesAoIniciar"))
        {
            escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>().Database.Migrate();
        }
    }
}
