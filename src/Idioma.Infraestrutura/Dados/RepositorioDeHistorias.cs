using Idioma.Aplicacao.Historias;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeHistorias(IdiomaDbContext banco) : IRepositorioDeHistorias
{
    public Task<Historia?> ObterBaseDoDegrau(int degrauId, CancellationToken cancelamento)
        => Completa()
            .Where(h => h.DegrauId == degrauId
                        && h.Origem == OrigemDaHistoria.Base
                        && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .FirstOrDefaultAsync(cancelamento);

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => Completa()
            .Where(h => h.Situacao != SituacaoDaHistoria.Gerando && h.Situacao != SituacaoDaHistoria.Descartada)
            .FirstOrDefaultAsync(h => h.Id == id, cancelamento);

    public Task<Historia?> ObterGeradaPronta(int usuarioId, int degrauId, CancellationToken cancelamento)
        => Completa()
            .Where(h => h.DegrauId == degrauId
                        && h.UsuarioId == usuarioId
                        && h.Origem == OrigemDaHistoria.Gerada
                        && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .ThenBy(h => h.Id)
            .FirstOrDefaultAsync(cancelamento);

    public Task MarcarComoJogada(int historiaId, CancellationToken cancelamento)
        => banco.Historias
            .Where(h => h.Id == historiaId && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .ExecuteUpdateAsync(atualizacao => atualizacao.SetProperty(h => h.Situacao, SituacaoDaHistoria.Jogada), cancelamento);

    public Task<int> DescartarGeradasProntasForaDoDegrau(int usuarioId, int temaId, int degrauId, CancellationToken cancelamento)
        => banco.Historias
            .Where(h => h.UsuarioId == usuarioId
                        && h.TemaId == temaId
                        && h.DegrauId != degrauId
                        && h.Origem == OrigemDaHistoria.Gerada
                        && h.Situacao == SituacaoDaHistoria.Pronta)
            .ExecuteUpdateAsync(atualizacao => atualizacao.SetProperty(h => h.Situacao, SituacaoDaHistoria.Descartada), cancelamento);

    public async Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => await banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema)
            .Where(h => h.Origem == OrigemDaHistoria.Base && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento)
        => await banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema)
            .Where(h => h.UsuarioId == usuarioId && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .ThenBy(h => h.Id)
            .ToListAsync(cancelamento);

    /// A história com o degrau e o tema com o nível, os degraus, as participações e os personagens.
    private IQueryable<Historia> Completa()
        => banco.Historias
            .AsNoTracking()
            .Include(h => h.Degrau)
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Nivel)
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Degraus)
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery();
}
