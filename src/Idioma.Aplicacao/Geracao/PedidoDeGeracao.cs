namespace Idioma.Aplicacao.Geracao;

public sealed record ParticipanteDoPedido(string Codigo, string Nome, string Personalidade, string JeitoDeFalar, bool Protagonista);

/// Tudo o que a IA recebe para escrever uma história (spec §7.1).
/// `ErrosDaTentativaAnterior` vem vazio na 1ª tentativa e, nas seguintes, traz o motivo da reprovação.
public sealed record PedidoDeGeracao(
    string Nivel,
    string RegrasDoNivel,
    string Tema,
    string Cenario,
    IReadOnlyList<string> Situacoes,
    IReadOnlyList<string> VocabularioAlvo,
    IReadOnlyList<ParticipanteDoPedido> Participantes,
    IReadOnlyList<string> SituacoesRecentes,
    IReadOnlyList<string> PalavrasDeReforco,
    IReadOnlyList<string> ErrosDaTentativaAnterior);
