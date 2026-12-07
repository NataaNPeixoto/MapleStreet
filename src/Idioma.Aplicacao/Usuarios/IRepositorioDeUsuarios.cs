using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Usuarios;

public interface IRepositorioDeUsuarios
{
    /// Deve carregar o nível atual, os temas do nível com os degraus, as participações e o personagem de cada participação.
    Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento);

    /// Os usuários que têm conta (a reserva os repõe ao subir a API).
    Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento);
}
