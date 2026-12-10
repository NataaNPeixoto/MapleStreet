using Idioma.Aplicacao.Personagens;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDePersonagens(IdiomaDbContext banco) : IRepositorioDePersonagens
{
    public async Task<string?> ObterVoz(string codigo, CancellationToken cancelamento)
    {
        var voz = await banco.Personagens
            .AsNoTracking()
            .Where(p => p.Codigo == codigo)
            .Select(p => p.Voz)
            .FirstOrDefaultAsync(cancelamento);
        return string.IsNullOrWhiteSpace(voz) ? null : voz;
    }

    public async Task<IReadOnlyList<Personagem>> ListarProtagonistas(CancellationToken cancelamento)
        => await banco.Personagens
            .AsNoTracking()
            .Where(p => p.Temas.Any(t => t.Protagonista))
            .OrderBy(p => p.Id)
            .ToListAsync(cancelamento);
}
