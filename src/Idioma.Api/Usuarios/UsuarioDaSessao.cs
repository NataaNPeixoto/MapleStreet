using System.Globalization;
using System.Security.Claims;
using Idioma.Aplicacao.Usuarios;
using Idioma.Infraestrutura.Contas;

namespace Idioma.Api.Usuarios;

/// O usuário da sessão aberta: lido das claims do cookie (`idioma.usuario` e o nome de usuário).
/// Só é usado em rotas que exigem sessão; sem ela, a requisição já parou com 401.
public sealed class UsuarioDaSessao(IHttpContextAccessor acessor) : IUsuarioAtual
{
    public int Id => int.Parse(
        Sessao.FindFirstValue(TiposDeClaim.UsuarioId) ?? throw new InvalidOperationException("A sessão não tem o usuário."),
        CultureInfo.InvariantCulture);

    public string Nome => Sessao.Identity?.Name ?? throw new InvalidOperationException("A sessão não tem o nome de usuário.");

    private ClaimsPrincipal Sessao => acessor.HttpContext?.User ?? throw new InvalidOperationException("Fora de uma requisição não há usuário atual.");
}
