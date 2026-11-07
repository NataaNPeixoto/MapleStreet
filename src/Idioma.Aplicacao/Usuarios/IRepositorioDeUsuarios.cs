using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Usuarios;

public interface IRepositorioDeUsuarios
{
    Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento);
}
