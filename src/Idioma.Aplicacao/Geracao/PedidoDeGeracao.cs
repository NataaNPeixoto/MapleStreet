using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Geracao;

/// `Genero` decide os pronomes e a concordância (do protagonista, principalmente: ADR 021).
public sealed record ParticipanteDoPedido(string Codigo, string Nome, string Personalidade, string JeitoDeFalar, bool Protagonista, Genero Genero);

/// O degrau para o qual a história é escrita: `Ordem` de `Total` ("Step 2 of 3"), o nome, a meta de linguagem
/// e o limite de palavras por frase (o mesmo que o validador usa).
public sealed record DegrauDoPedido(int Ordem, int Total, string Nome, string MetaDeLinguagem, int MaximoDePalavrasPorFrase);

/// Tudo o que a IA recebe para escrever uma história (spec §7.1; degraus na spec 2026-12-07 §2.6).
/// `Regras` são as do nível (língua das perguntas, escuta, quantidade de falas; spec 2026-12-07 §4.3), as mesmas do validador.
/// `Situacoes` e `VocabularioAlvo` são os do degrau. `ErrosDaTentativaAnterior` vem vazio na 1ª tentativa e,
/// nas seguintes, traz o motivo da reprovação. `Participantes` traz um protagonista só: o da conta (ADR 021).
public sealed record PedidoDeGeracao(
    string Nivel,
    string RegrasDoNivel,
    string Tema,
    string Cenario,
    DegrauDoPedido Degrau,
    IReadOnlyList<string> Situacoes,
    IReadOnlyList<string> VocabularioAlvo,
    IReadOnlyList<ParticipanteDoPedido> Participantes,
    IReadOnlyList<string> SituacoesRecentes,
    IReadOnlyList<string> PalavrasDeReforco,
    IReadOnlyList<string> ErrosDaTentativaAnterior,
    RegrasDaHistoria Regras);
