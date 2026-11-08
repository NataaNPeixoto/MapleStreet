namespace Idioma.Aplicacao.Tentativas;

public sealed record NovaTentativaDto(DateTime IniciadaEm, IReadOnlyList<RespostaEnviadaDto> Respostas);

/// `Opcao` nas interações de opções; `Texto` no completar.
public sealed record RespostaEnviadaDto(int IndiceDoPasso, int? Opcao, string? Texto);

public sealed record ResultadoDaTentativaDto(int Acertos, int TotalDeInteracoes, int XpGanho, IReadOnlyList<string> TermosErrados);
