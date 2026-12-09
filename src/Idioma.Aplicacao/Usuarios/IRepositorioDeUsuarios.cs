using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Usuarios;

public interface IRepositorioDeUsuarios
{
    /// O usuário com o nível atual (sem os temas) e o protagonista; nulo se não existir.
    Task<Usuario?> ObterComNivelAtual(int usuarioId, CancellationToken cancelamento);

    /// Os códigos dos lugares do nível atual do usuário, na ordem (a reserva repõe esses).
    Task<IReadOnlyList<string>> ListarTemasDoNivelAtual(int usuarioId, CancellationToken cancelamento);

    /// Passa o usuário de `deNivelId` para `paraNivelId`. Grava na hora, fora da unidade de trabalho; só muda se o
    /// nível atual ainda for `deNivelId` (dois pedidos ao mesmo tempo não pulam dois níveis). Devolve se mudou.
    Task<bool> MudarNivelAtual(int usuarioId, int deNivelId, int paraNivelId, CancellationToken cancelamento);

    /// Troca o protagonista do usuário e tira a pendência da escolha. Grava na hora, fora da unidade de trabalho.
    /// Devolve se o usuário existe.
    Task<bool> MudarProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento);

    /// Os usuários que têm conta (a reserva os repõe ao subir a API).
    Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento);
}
