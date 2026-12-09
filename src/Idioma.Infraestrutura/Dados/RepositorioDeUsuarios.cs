using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeUsuarios(IdiomaDbContext banco) : IRepositorioDeUsuarios
{
    public Task<Usuario?> ObterComNivelAtual(int usuarioId, CancellationToken cancelamento)
        => banco.Usuarios
            .AsNoTracking()
            .Include(u => u.NivelAtual)
            .Include(u => u.Protagonista)
            .FirstOrDefaultAsync(u => u.Id == usuarioId, cancelamento);

    public async Task<IReadOnlyList<string>> ListarTemasDoNivelAtual(int usuarioId, CancellationToken cancelamento)
        => await banco.Temas
            .AsNoTracking()
            .Where(t => banco.Usuarios.Any(u => u.Id == usuarioId && u.NivelAtualId == t.NivelId))
            .OrderBy(t => t.Ordem)
            .Select(t => t.Codigo)
            .ToListAsync(cancelamento);

    public async Task<bool> MudarNivelAtual(int usuarioId, int deNivelId, int paraNivelId, CancellationToken cancelamento)
        => await banco.Usuarios
            .Where(u => u.Id == usuarioId && u.NivelAtualId == deNivelId)
            .ExecuteUpdateAsync(atualizacao => atualizacao.SetProperty(u => u.NivelAtualId, paraNivelId), cancelamento) == 1;

    public async Task<bool> MudarProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento)
        => await banco.Usuarios
            .Where(u => u.Id == usuarioId)
            .ExecuteUpdateAsync(atualizacao => atualizacao
                .SetProperty(u => u.ProtagonistaId, protagonistaId)
                .SetProperty(u => u.EscolhaDeProtagonistaPendente, false), cancelamento) == 1;

    public async Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento)
        => await banco.Contas.OrderBy(c => c.UsuarioId).Select(c => c.UsuarioId).ToListAsync(cancelamento);
}
