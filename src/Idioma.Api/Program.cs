using Idioma.Aplicacao;
using Idioma.Aplicacao.Usuarios;
using Idioma.Api.Usuarios;
using Idioma.Infraestrutura;
using Idioma.Infraestrutura.Dados;
using Microsoft.AspNetCore.Identity;

var construtor = WebApplication.CreateBuilder(args);

construtor.Services.AddControllers();
construtor.Services.AddOpenApi();
construtor.Services.AdicionarAplicacao();
construtor.Services.AdicionarInfraestrutura();

// Sessão: cookie do ASP.NET Identity (ADR 015). A API nunca redireciona para uma página de login:
// sem sessão, responde 401 e o front decide para onde ir. Só o cookie da aplicação é usado (sem login externo nem 2FA),
// mas os esquemas do Identity ficam todos registrados: quando o carimbo de segurança não confere (cookie de outro banco,
// senha trocada), o Identity encerra também os cookies externo e de 2FA, e sem eles a API respondia 500 em vez de 401.
construtor.Services.AddHttpContextAccessor();
construtor.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
construtor.Services.ConfigureApplicationCookie(cookie =>
{
    cookie.Cookie.Name = "idioma.sessao";
    cookie.Cookie.HttpOnly = true;
    cookie.Cookie.SameSite = SameSiteMode.Strict;
    // O app roda em HTTP no computador e pela rede local: Secure só quando a requisição é HTTPS.
    cookie.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    cookie.ExpireTimeSpan = TimeSpan.FromDays(30);
    cookie.SlidingExpiration = true;
    cookie.Events.OnRedirectToLogin = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    cookie.Events.OnRedirectToAccessDenied = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});
construtor.Services.AddAuthorization();
construtor.Services.AddScoped<IUsuarioAtual, UsuarioDaSessao>();

var aplicacao = construtor.Build();

aplicacao.Services.PrepararBanco(aplicacao.Configuration);

if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi();
}

aplicacao.UseAuthentication();
aplicacao.UseAuthorization();

// Toda rota da API exige sessão; só cadastro, entrar e sair são [AllowAnonymous].
aplicacao.MapControllers().RequireAuthorization();
aplicacao.Run();

public partial class Program;
