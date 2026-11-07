using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Infraestrutura.Dados;

public static class InicializadorDoBanco
{
    /// Lê "Banco:RecriarAoIniciar" (usado só pelos testes de integração) e "Banco:AplicarMigracoesAoIniciar".
    public static void PrepararBanco(this IServiceProvider servicos, IConfiguration configuracao)
    {
        using var escopo = servicos.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();

        if (configuracao.GetValue<bool>("Banco:RecriarAoIniciar"))
        {
            banco.Database.EnsureDeleted();
        }

        if (configuracao.GetValue<bool>("Banco:AplicarMigracoesAoIniciar"))
        {
            banco.Database.Migrate();
        }
    }
}
