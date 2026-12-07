using System.Text.Json;
using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeGeracao(IdiomaDbContext banco) : IRepositorioDeGeracao
{
    public void Adicionar(RegistroDeGeracao registro) => banco.RegistrosDeGeracao.Add(registro);

    public void AdicionarHistoria(Historia historia) => banco.Historias.Add(historia);

    public async Task<IReadOnlyList<string>> SituacoesRecentes(int usuarioId, int temaId, int quantidade, CancellationToken cancelamento)
    {
        var conteudos = await banco.Historias
            .AsNoTracking()
            .Where(h => h.UsuarioId == usuarioId
                        && h.TemaId == temaId
                        && h.Origem == OrigemDaHistoria.Gerada
                        && h.Situacao != SituacaoDaHistoria.Descartada)
            .OrderByDescending(h => h.CriadaEm)
            .ThenByDescending(h => h.Id)
            .Take(quantidade)
            .Select(h => h.Conteudo)
            .ToListAsync(cancelamento);

        return conteudos.Select(LerSituacao).OfType<string>().ToList();
    }

    public Task<Tema?> ObterTemaParaGeracao(string codigo, CancellationToken cancelamento)
        => banco.Temas
            .AsNoTracking()
            .Include(t => t.Nivel)
            .Include(t => t.Degraus)
            .Include(t => t.Personagens)
                .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Codigo == codigo, cancelamento);

    /// Só o campo `situacao`: um conteúdo antigo fora do formato atual não pode quebrar a geração.
    private static string? LerSituacao(string conteudo)
    {
        try
        {
            using var documento = JsonDocument.Parse(conteudo);
            return documento.RootElement.TryGetProperty("situacao", out var situacao) && situacao.ValueKind == JsonValueKind.String
                ? situacao.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
