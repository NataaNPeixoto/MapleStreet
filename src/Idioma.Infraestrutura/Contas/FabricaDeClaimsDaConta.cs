using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Idioma.Infraestrutura.Contas;

/// Acrescenta às claims padrão do Identity (id da conta, nome de usuário, carimbo de segurança) o id do
/// `Usuario` do domínio. Também é usada quando o Identity revalida o cookie.
public sealed class FabricaDeClaimsDaConta(UserManager<ContaDeUsuario> contas, IOptions<IdentityOptions> opcoes)
    : UserClaimsPrincipalFactory<ContaDeUsuario>(contas, opcoes)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ContaDeUsuario conta)
    {
        var identidade = await base.GenerateClaimsAsync(conta);
        identidade.AddClaim(new Claim(TiposDeClaim.UsuarioId, conta.UsuarioId.ToString(CultureInfo.InvariantCulture)));
        return identidade;
    }
}
