using Idioma.Aplicacao.Niveis;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeNiveis(IdiomaDbContext banco) : IRepositorioDeNiveis
{
    public Task<Nivel?> ObterSeguinte(int ordem, CancellationToken cancelamento)
        => banco.Niveis
            .AsNoTracking()
            .Where(n => n.Ordem > ordem)
            .OrderBy(n => n.Ordem)
            .FirstOrDefaultAsync(cancelamento);
}
