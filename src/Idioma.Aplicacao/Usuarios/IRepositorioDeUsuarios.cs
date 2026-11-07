using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Usuarios;

public interface IRepositorioDeUsuarios
{
    /// Deve carregar o nível atual, os temas do nível, as participações e o personagem de cada participação.
    Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento);
}
