namespace Idioma.Infraestrutura.Contas;

/// Claims próprias gravadas no cookie de sessão.
public static class TiposDeClaim
{
    /// O id do `Usuario` (do domínio) da conta: é o que a API usa como usuário atual.
    public const string UsuarioId = "idioma.usuario";
}
