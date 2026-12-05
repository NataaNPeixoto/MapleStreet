using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Tentativas;

public interface IRepositorioDeTentativas
{
    void Adicionar(Tentativa tentativa);

    /// Tentativas do usuário com a história e o tema de cada uma, da mais recente para a mais antiga.
    Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento);

    /// Se o usuário já terminou a história ao menos uma vez.
    Task<bool> UsuarioJaJogou(int usuarioId, int historiaId, CancellationToken cancelamento);
}
