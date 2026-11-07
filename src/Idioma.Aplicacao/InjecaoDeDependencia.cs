using Idioma.Aplicacao.Inicio;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Aplicacao;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection servicos)
    {
        servicos.AddScoped<ObterInicio>();
        return servicos;
    }
}
