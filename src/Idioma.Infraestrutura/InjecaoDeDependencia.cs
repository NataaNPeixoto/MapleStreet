using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Temas;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Infraestrutura.Audios;
using Idioma.Infraestrutura.Contas;
using Idioma.Infraestrutura.Dados;
using Idioma.Infraestrutura.Gemini;
using Idioma.Infraestrutura.Reserva;
using Idioma.Infraestrutura.Voz;
using Microsoft.AspNetCore.Identity;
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
        servicos.AddScoped<IRepositorioDeNiveis, RepositorioDeNiveis>();
        servicos.AddScoped<IRepositorioDeHistorias, RepositorioDeHistorias>();
        servicos.AddScoped<IRepositorioDeTemas, RepositorioDeTemas>();
        servicos.AddScoped<IUnidadeDeTrabalho>(provedor => provedor.GetRequiredService<IdiomaDbContext>());
        servicos.AddScoped<IRepositorioDeTentativas, RepositorioDeTentativas>();
        servicos.AddScoped<IRepositorioDePalavras, RepositorioDePalavras>();
        servicos.AddScoped<IRepositorioDePersonagens, RepositorioDePersonagens>();
        servicos.AddScoped<IRepositorioDeGeracao, RepositorioDeGeracao>();
        servicos.AdicionarContas();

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

        // Uma única instância: é a fila (IFilaDeReserva), o estado consultável (IEstadoDaReserva) e quem consome a fila em segundo plano.
        servicos.AddOptions<OpcoesDaReserva>().BindConfiguration(OpcoesDaReserva.Secao);
        servicos.AddSingleton<ServicoDeReserva>();
        servicos.AddSingleton<IFilaDeReserva>(provedor => provedor.GetRequiredService<ServicoDeReserva>());
        servicos.AddSingleton<IEstadoDaReserva>(provedor => provedor.GetRequiredService<ServicoDeReserva>());
        servicos.AddHostedService(provedor => provedor.GetRequiredService<ServicoDeReserva>());
        return servicos;
    }

    /// ASP.NET Identity só com contas (sem papéis), gravado no `IdiomaDbContext`. As regras do nome de
    /// usuário e da senha repetem as de `RegrasDaConta` (que valida antes, com mensagens em português).
    /// O esquema de autenticação (cookie) é configurado pela API.
    public static IServiceCollection AdicionarContas(this IServiceCollection servicos)
    {
        servicos.AddIdentityCore<ContaDeUsuario>(opcoes =>
            {
                opcoes.User.AllowedUserNameCharacters = RegrasDaConta.CaracteresDoNome;
                opcoes.User.RequireUniqueEmail = false;
                opcoes.Password.RequiredLength = RegrasDaConta.TamanhoMinimoDaSenha;
                opcoes.Password.RequiredUniqueChars = 1;
                opcoes.Password.RequireDigit = false;
                opcoes.Password.RequireLowercase = false;
                opcoes.Password.RequireUppercase = false;
                opcoes.Password.RequireNonAlphanumeric = false;
                opcoes.Lockout.AllowedForNewUsers = true;
                opcoes.Lockout.MaxFailedAccessAttempts = 5;
                opcoes.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                opcoes.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<IdiomaDbContext>()
            .AddSignInManager()
            .AddClaimsPrincipalFactory<FabricaDeClaimsDaConta>();
        servicos.AddScoped<CadastroDeContas>();
        servicos.AddScoped<IServicoDeContas, ServicoDeContas>();
        return servicos;
    }
}
