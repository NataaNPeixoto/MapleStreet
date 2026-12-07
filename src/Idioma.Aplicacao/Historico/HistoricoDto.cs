using Idioma.Aplicacao.Progresso;

namespace Idioma.Aplicacao.Historico;

public sealed record HistoricoDto(IReadOnlyList<HistoricoDoTemaDto> Temas);

/// Só temas com ao menos uma tentativa, na ordem do nível.
public sealed record HistoricoDoTemaDto(string Codigo, string Nome, IReadOnlyList<HistoriaJogadaDto> Historias);

/// Uma linha por tentativa, da mais recente para a mais antiga. `Degrau`: o degrau da história jogada.
public sealed record HistoriaJogadaDto(int HistoriaId, string Titulo, DateTime ConcluidaEm, int Acertos, int TotalDeInteracoes, int XpGanho, DegrauResumoDto Degrau);
