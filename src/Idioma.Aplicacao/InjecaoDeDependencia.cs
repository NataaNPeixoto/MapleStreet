using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Tentativas;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Idioma.Aplicacao;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection servicos)
    {
        servicos.AddScoped<ObterInicio>();
        servicos.AddScoped<ObterProximaHistoria>();
        servicos.AddScoped<RegistrarTentativa>();
        servicos.TryAddSingleton(TimeProvider.System);
        return servicos;
    }
}
