using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Reserva;

public static class ExtensoesDaFila
{
    /// Lê os lugares do nível atual do usuário e pede a reposição de cada um.
    public static async Task EnfileirarTemasDoNivelAtual(
        this IFilaDeReserva fila, IRepositorioDeUsuarios usuarios, int usuarioId, CancellationToken cancelamento)
        => fila.EnfileirarTemas(usuarioId, await usuarios.ListarTemasDoNivelAtual(usuarioId, cancelamento));
}
