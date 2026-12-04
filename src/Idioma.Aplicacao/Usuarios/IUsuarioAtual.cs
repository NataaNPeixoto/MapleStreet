namespace Idioma.Aplicacao.Usuarios;

/// Quem está usando o app: o usuário (do domínio) da sessão aberta.
public interface IUsuarioAtual
{
    int Id { get; }

    /// O nome de usuário, como foi cadastrado.
    string Nome { get; }
}
