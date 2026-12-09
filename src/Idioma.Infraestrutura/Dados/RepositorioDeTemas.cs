using Idioma.Aplicacao.Temas;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeTemas(IdiomaDbContext banco) : IRepositorioDeTemas
{
    public Task<Tema?> ObterComDegraus(string codigo, CancellationToken cancelamento)
        => banco.Temas
            .AsNoTracking()
            .Include(t => t.Nivel)
            .Include(t => t.Degraus)
            .Include(t => t.Personagens)
                .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Codigo == codigo, cancelamento);
}
