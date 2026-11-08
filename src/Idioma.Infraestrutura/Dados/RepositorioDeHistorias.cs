using Idioma.Aplicacao.Historias;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeHistorias(IdiomaDbContext banco) : IRepositorioDeHistorias
{
    public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
        => banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .Where(h => h.Tema!.Codigo == codigoDoTema
                        && h.Origem == OrigemDaHistoria.Base
                        && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .FirstOrDefaultAsync(cancelamento);

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(h => h.Id == id, cancelamento);

    public async Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => await banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema)
            .Where(h => h.Origem == OrigemDaHistoria.Base && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .ToListAsync(cancelamento);
}
