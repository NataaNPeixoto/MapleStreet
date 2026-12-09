using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeTentativas(IdiomaDbContext banco) : IRepositorioDeTentativas
{
    public void Adicionar(Tentativa tentativa) => banco.Tentativas.Add(tentativa);

    public async Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => await banco.Tentativas
            .AsNoTracking()
            .Include(t => t.Historia!).ThenInclude(h => h.Tema)
            .Include(t => t.Historia!).ThenInclude(h => h.Degrau)
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.ConcluidaEm)
            .ToListAsync(cancelamento);

    public Task<bool> UsuarioJaJogou(int usuarioId, int chaveDaHistoria, CancellationToken cancelamento)
        => banco.Tentativas.AnyAsync(
            t => t.UsuarioId == usuarioId && (t.HistoriaId == chaveDaHistoria || t.Historia!.HistoriaOriginalId == chaveDaHistoria),
            cancelamento);
}
