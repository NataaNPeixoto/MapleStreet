using Idioma.Aplicacao.Usuarios;

namespace Idioma.Api.Usuarios;

/// Enquanto não há login, toda requisição é do usuário 1 (criado nos dados iniciais).
public sealed class UsuarioUnico : IUsuarioAtual
{
    public int Id => 1;
}
