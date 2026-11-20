using Idioma.Aplicacao.Personagens;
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
}
