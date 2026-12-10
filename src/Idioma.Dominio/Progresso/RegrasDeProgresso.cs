using Idioma.Dominio.Entidades;

namespace Idioma.Dominio.Progresso;

/// Progresso de um degrau, calculado das tentativas (não há tabela de progresso).
/// `HistoriasConcluidas` e `AcertoMedio` são os de hoje (última tentativa de cada história);
/// `Concluido` fica verdadeiro desde a primeira vez em que a regra foi atingida.
public sealed record ProgressoDoDegrau(Degrau Degrau, int HistoriasConcluidas, decimal? AcertoMedio, bool Concluido);

/// Progresso de um lugar: os degraus em ordem. `Atual` é o primeiro não concluído (nulo com o lugar concluído);
/// `EmJogo` é o degrau que recebe histórias: o atual ou, com o lugar concluído, o último (para seguir praticando).
public sealed record ProgressoDoTema(IReadOnlyList<ProgressoDoDegrau> Degraus)
{
    public ProgressoDoDegrau? Atual => Degraus.FirstOrDefault(degrau => !degrau.Concluido);

    /// Um lugar sem degraus nunca está concluído (não há o que jogar).
    public bool Concluido => Degraus.Count > 0 && Atual is null;

    public ProgressoDoDegrau? EmJogo => Atual ?? Degraus.LastOrDefault();

    /// Depois do atual e ainda não concluído.
    public bool Bloqueado(ProgressoDoDegrau degrau)
        => !degrau.Concluido && Atual is not null && degrau.Degrau.Ordem > Atual.Degrau.Ordem;
}

public static class RegrasDeProgresso
{
    public const int XpPorHistoria = 10;
    public const int XpPorAcerto = 5;

    public static int CalcularXp(int acertos) => XpPorHistoria + XpPorAcerto * acertos;

    /// A história que conta para o progresso: a original, numa versão de outro protagonista de uma história-base
    /// (ADR 021), ou a própria. As duas versões de uma base são a mesma história: jogar uma depois da outra não soma.
    public static int ChaveDa(Historia historia) => historia.HistoriaOriginalId ?? historia.Id;

    /// A chave da história da tentativa (precisa da história carregada para reconhecer uma versão; sem ela, o id).
    public static int ChaveDa(Tentativa tentativa) => tentativa.Historia is null ? tentativa.HistoriaId : ChaveDa(tentativa.Historia);

    /// Histórias concluídas = histórias distintas jogadas (pela `ChaveDa`); acerto médio = média da última tentativa de cada uma.
    /// O degrau conclui quando, depois de alguma tentativa (na ordem de `ConcluidaEm`), havia ao menos
    /// `MinimoDeHistorias` histórias e a média (arredondada a 4 casas) era ≥ `AcertoMinimo`; rejogar mal depois
    /// não desfaz a conclusão (não rebloqueia o degrau seguinte).
    public static ProgressoDoDegrau CalcularProgressoDoDegrau(Degrau degrau, IEnumerable<Tentativa> tentativasDoDegrau)
    {
        var ultimas = new Dictionary<int, Tentativa>();
        var alcancou = false;
        foreach (var tentativa in tentativasDoDegrau.OrderBy(t => t.ConcluidaEm).ThenBy(t => t.Id))
        {
            ultimas[ChaveDa(tentativa)] = tentativa;
            alcancou |= ultimas.Count >= degrau.MinimoDeHistorias && Media(ultimas.Values) >= degrau.AcertoMinimo;
        }

        return ultimas.Count == 0
            ? new ProgressoDoDegrau(degrau, 0, null, false)
            : new ProgressoDoDegrau(degrau, ultimas.Count, Media(ultimas.Values), alcancou);
    }

    /// Cada tentativa conta para o degrau da sua história (`Historia.DegrauId`, que precisa vir carregada).
    public static ProgressoDoTema CalcularProgressoDoTema(IEnumerable<Degrau> degraus, IEnumerable<Tentativa> tentativasDoTema)
    {
        var porDegrau = tentativasDoTema.ToLookup(tentativa => tentativa.Historia?.DegrauId);
        return new ProgressoDoTema(degraus
            .OrderBy(degrau => degrau.Ordem)
            .Select(degrau => CalcularProgressoDoDegrau(degrau, porDegrau[degrau.Id]))
            .ToList());
    }

    /// O nível conclui quando todos os lugares dele estão concluídos (e há ao menos um).
    public static bool NivelConcluido(IEnumerable<ProgressoDoTema> lugares)
    {
        var lista = lugares.ToList();
        return lista.Count > 0 && lista.All(lugar => lugar.Concluido);
    }

    /// Um lugar de um nível acima do atual ainda não foi alcançado: não se joga, não se gera e não se mostra.
    /// Os níveis anteriores continuam abertos.
    public static bool NivelAlcancado(Nivel doLugar, Nivel atual) => doLugar.Ordem <= atual.Ordem;

    /// Dá para entrar no `seguinte` quando todos os lugares do nível atual estão concluídos e ele já tem lugares.
    public static bool PodeAvancar(IEnumerable<ProgressoDoTema> lugaresDoAtual, Nivel? seguinte)
        => seguinte is not null && seguinte.Temas.Count > 0 && NivelConcluido(lugaresDoAtual);

    private static decimal Media(IEnumerable<Tentativa> tentativas) => Math.Round(tentativas.Average(t => t.Acerto), 4);
}
