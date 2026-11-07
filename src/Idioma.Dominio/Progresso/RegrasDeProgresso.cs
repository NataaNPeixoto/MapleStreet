using Idioma.Dominio.Entidades;

namespace Idioma.Dominio.Progresso;

/// Progresso de um tema, calculado das tentativas (não há tabela de progresso).
public sealed record ProgressoDoTema(int HistoriasConcluidas, decimal? AcertoMedio, bool Concluido);

public static class RegrasDeProgresso
{
    public const int XpPorHistoria = 10;
    public const int XpPorAcerto = 5;

    public static int CalcularXp(int acertos) => XpPorHistoria + XpPorAcerto * acertos;

    /// Histórias concluídas = histórias distintas jogadas; acerto médio = média da última tentativa de cada uma.
    public static ProgressoDoTema CalcularProgressoDoTema(IEnumerable<Tentativa> tentativasDoTema, int minimoDeHistorias, decimal acertoMinimo)
    {
        var ultimas = tentativasDoTema
            .GroupBy(tentativa => tentativa.HistoriaId)
            .Select(grupo => grupo.OrderByDescending(tentativa => tentativa.ConcluidaEm).First())
            .ToList();
        if (ultimas.Count == 0)
        {
            return new ProgressoDoTema(0, null, false);
        }

        var acertoMedio = Math.Round(ultimas.Average(tentativa => tentativa.Acerto), 4);
        return new ProgressoDoTema(ultimas.Count, acertoMedio, ultimas.Count >= minimoDeHistorias && acertoMedio >= acertoMinimo);
    }
}
