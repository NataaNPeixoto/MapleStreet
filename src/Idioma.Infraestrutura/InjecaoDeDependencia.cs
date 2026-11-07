using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Usuarios;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Infraestrutura;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection servicos)
    {
        servicos.AddDbContext<IdiomaDbContext>((provedor, opcoes) =>
            opcoes.UseSqlServer(provedor.GetRequiredService<IConfiguration>().GetConnectionString("Idioma")));

        servicos.AddScoped<IRepositorioDeUsuarios, RepositorioDeUsuarios>();
        servicos.AddScoped<IRepositorioDeHistorias, RepositorioDeHistorias>();
        return servicos;
    }
}
