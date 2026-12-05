using Idioma.Dominio.Entidades;
using Microsoft.AspNetCore.Identity;

namespace Idioma.Infraestrutura.Contas;

/// A conta de acesso (ASP.NET Identity: nome de usuário, hash da senha, bloqueio), ligada 1:1 ao
/// `Usuario` do domínio, dono do progresso. Fica na Infraestrutura: o domínio não sabe de senhas.
public sealed class ContaDeUsuario : IdentityUser<int>
{
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
