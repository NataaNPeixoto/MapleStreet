using Idioma.Aplicacao.Progresso;

namespace Idioma.Aplicacao.Inicio;

public sealed record InicioDto(
    UsuarioDto Usuario,
    NivelDto Nivel,
    int XpTotal,
    int PalavrasParaReforcar,
    ContinuarDto? Continuar,
    IReadOnlyList<TemaResumoDto> Temas,
    ProximoNivelDto? ProximoNivel);

public sealed record UsuarioDto(string Nome);

/// `TemasConcluidos` (lugares com todos os degraus concluídos) de `TotalDeTemas`.
public sealed record NivelDto(string Codigo, string Nome, int TemasConcluidos, int TotalDeTemas);

/// O nível seguinte por `Ordem` (nulo no último). `Liberado`: todos os lugares do nível atual concluídos.
public sealed record ProximoNivelDto(string Codigo, string Nome, bool Liberado);

public sealed record PersonagemResumoDto(string Codigo, string Nome);

/// A próxima história sugerida: do tema jogado por último, se ainda não concluído; senão, do primeiro tema não concluído.
/// `TituloDaHistoria` é o da gerada pronta do usuário no degrau em jogo (a reserva), se houver; senão, o da história-base
/// do degrau. `Degrau` é o degrau em jogo do tema. `PreparandoHistoria`: o mesmo do `TemaResumoDto` do tema sugerido.
public sealed record ContinuarDto(
    string CodigoDoTema,
    string NomeDoTema,
    string TituloDaHistoria,
    IReadOnlyList<PersonagemResumoDto> Personagens,
    bool PreparandoHistoria,
    DegrauResumoDto Degrau);

/// `Concluido`: o lugar, com todos os degraus concluídos. `TemHistoria`: há história (gerada pronta ou base) no degrau em jogo.
/// `PreparandoHistoria`: ainda não há história gerada pronta no degrau em jogo e a reserva está preparando uma
/// (na fila, gerando ou esperando um reagendamento) — a tela mostra "Preparando uma história nova…".
/// `DegrauAtual`: a `Ordem` do degrau atual (o primeiro não concluído); nulo com o lugar concluído.
public sealed record TemaResumoDto(
    string Codigo,
    string Nome,
    string Descricao,
    bool Concluido,
    bool TemHistoria,
    IReadOnlyList<PersonagemResumoDto> Personagens,
    bool PreparandoHistoria,
    IReadOnlyList<DegrauDoTemaDto> Degraus,
    int? DegrauAtual);

/// Um degrau no balcão do lugar. `HistoriasConcluidas`/`AcertoMedio`: histórias distintas jogadas no degrau e a média
/// da última tentativa de cada uma (nula sem tentativas). `Atual`: o primeiro não concluído (no máximo um por tema).
/// `Bloqueado`: depois do atual e ainda não concluído.
public sealed record DegrauDoTemaDto(
    int Ordem,
    string Nome,
    int HistoriasConcluidas,
    int MinimoDeHistorias,
    decimal? AcertoMedio,
    decimal AcertoMinimo,
    bool Concluido,
    bool Atual,
    bool Bloqueado);
