using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Infraestrutura.Audios;
using Idioma.Infraestrutura.Dados;
using Idioma.Infraestrutura.Gemini;
using Idioma.Infraestrutura.Voz;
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
        servicos.AddScoped<IUnidadeDeTrabalho>(provedor => provedor.GetRequiredService<IdiomaDbContext>());
        servicos.AddScoped<IRepositorioDeTentativas, RepositorioDeTentativas>();
        servicos.AddScoped<IRepositorioDePalavras, RepositorioDePalavras>();
        servicos.AddScoped<IRepositorioDePersonagens, RepositorioDePersonagens>();
        servicos.AddScoped<IRepositorioDeGeracao, RepositorioDeGeracao>();

        servicos.AddOptions<OpcoesDaVoz>().BindConfiguration(OpcoesDaVoz.Secao);
        servicos.AddSingleton<IArmazenamentoDeAudios, ArmazenamentoDeAudiosEmDisco>();
        servicos.AddSingleton<GeradorDeVozKokoro>();
        servicos.AddSingleton<IGeradorDeVoz>(provedor => provedor.GetRequiredService<GeradorDeVozKokoro>());
        servicos.AddHostedService<PreparadorDaVoz>();

        servicos.AddOptions<OpcoesDoGemini>().BindConfiguration(OpcoesDoGemini.Secao);
        // O tempo limite é aplicado por chamada no ClienteGemini (OpcoesDoGemini.TempoLimite).
        servicos.AddHttpClient(ClienteGemini.NomeDoHttpClient, cliente => cliente.Timeout = Timeout.InfiniteTimeSpan);
        servicos.AddSingleton<ClienteGemini>();
        servicos.AddScoped<IGeradorDeHistorias, GeradorDeHistoriasGemini>();
        servicos.AddScoped<IRevisorDeHistorias, RevisorDeHistoriasGemini>();
        return servicos;
    }
}
