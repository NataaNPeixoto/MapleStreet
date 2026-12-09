using Idioma.Aplicacao.Niveis;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeNiveis(IdiomaDbContext banco) : IRepositorioDeNiveis
{
    public async Task<IReadOnlyList<Nivel>> ListarComTemas(CancellationToken cancelamento)
        => await banco.Niveis
            .AsNoTracking()
            .Include(n => n.Temas)
                .ThenInclude(t => t.Degraus)
            .Include(n => n.Temas)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .OrderBy(n => n.Ordem)
            .ToListAsync(cancelamento);
}
