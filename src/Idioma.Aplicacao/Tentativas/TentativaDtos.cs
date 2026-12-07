using Idioma.Aplicacao.Progresso;

namespace Idioma.Aplicacao.Tentativas;

public sealed record NovaTentativaDto(DateTime IniciadaEm, IReadOnlyList<RespostaEnviadaDto> Respostas);

/// `Opcao` nas interações de opções; `Texto` no completar.
public sealed record RespostaEnviadaDto(int IndiceDoPasso, int? Opcao, string? Texto);

/// `DegrauConcluido`: o degrau da história, se esta tentativa o concluiu (não estava concluído antes e está depois).
/// `ProximoDegrau`: o seguinte, quando um degrau foi concluído e não era o último. `LugarConcluido`: esta tentativa
/// concluiu o último degrau que faltava no lugar.
public sealed record ResultadoDaTentativaDto(
    int Acertos,
    int TotalDeInteracoes,
    int XpGanho,
    IReadOnlyList<string> TermosErrados,
    DegrauResumoDto? DegrauConcluido = null,
    DegrauResumoDto? ProximoDegrau = null,
    bool LugarConcluido = false);
