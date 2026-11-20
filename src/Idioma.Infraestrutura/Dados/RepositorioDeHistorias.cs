using Idioma.Aplicacao.Historias;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeHistorias(IdiomaDbContext banco) : IRepositorioDeHistorias
{
    public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
        => ComTemaEParticipantes()
            .Where(h => h.Tema!.Codigo == codigoDoTema
                        && h.Origem == OrigemDaHistoria.Base
                        && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .FirstOrDefaultAsync(cancelamento);

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => ComTemaEParticipantes()
            .Where(h => h.Situacao != SituacaoDaHistoria.Gerando && h.Situacao != SituacaoDaHistoria.Descartada)
            .FirstOrDefaultAsync(h => h.Id == id, cancelamento);

    public Task<Historia?> ObterGeradaPronta(int usuarioId, string codigoDoTema, CancellationToken cancelamento)
        => ComTemaEParticipantes()
            .Where(h => h.Tema!.Codigo == codigoDoTema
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

    public async Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => await banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema)
            .Where(h => h.Origem == OrigemDaHistoria.Base && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento)
    {
        // Poucas por usuário (normalmente uma por tema): a escolha da mais antiga de cada tema é feita em memória.
        var prontas = await banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema)
            .Where(h => h.UsuarioId == usuarioId && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .ThenBy(h => h.Id)
            .ToListAsync(cancelamento);
        return prontas.GroupBy(h => h.TemaId).Select(grupo => grupo.First()).ToList();
    }

    private IQueryable<Historia> ComTemaEParticipantes()
        => banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery();
}
