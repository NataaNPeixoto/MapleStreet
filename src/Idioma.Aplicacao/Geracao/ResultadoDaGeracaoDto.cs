namespace Idioma.Aplicacao.Geracao;

/// `Erros` traz os problemas das tentativas reprovadas, cada um com o número da tentativa.
public sealed record ResultadoDaGeracaoDto(bool Sucesso, int? HistoriaId, int Tentativas, IReadOnlyList<string> Erros);
