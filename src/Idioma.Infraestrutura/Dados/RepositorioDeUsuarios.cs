using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeUsuarios(IdiomaDbContext banco) : IRepositorioDeUsuarios
{
    public Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento)
        => banco.Usuarios
            .AsNoTracking()
            .Include(u => u.NivelAtual!)
                .ThenInclude(n => n.Temas)
                    .ThenInclude(t => t.Personagens)
                        .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == usuarioId, cancelamento);
}
