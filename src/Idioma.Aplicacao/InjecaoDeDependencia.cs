using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Idioma.Aplicacao;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection servicos)
    {
        servicos.AddScoped<AcessoAoNivel>();
        servicos.AddScoped<AvancarNivel>();
        servicos.AddScoped<ObterProgressoDoTema>();
        servicos.AddScoped<ObterInicio>();
        servicos.AddScoped<ObterProximaHistoria>();
        servicos.AddScoped<ObterHistoria>();
        servicos.AddScoped<RegistrarTentativa>();
        servicos.AddScoped<ObterHistorico>();
        servicos.AddScoped<PrepararAudio>();
        servicos.AddScoped<ObterArquivoDeAudio>();
        servicos.AddScoped<GerarHistoria>();
        servicos.AddScoped<ReporReserva>();
        servicos.AddScoped<CriarConta>();
        servicos.AddScoped<Entrar>();
        servicos.AddScoped<EscolherProtagonista>();
        servicos.TryAddSingleton(TimeProvider.System);
        return servicos;
    }
}
