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

/// `TemasConcluidos` de `TotalDeTemas`.
public sealed record NivelDto(string Codigo, string Nome, int TemasConcluidos, int TotalDeTemas);

/// O nível seguinte por `Ordem` (nulo no último). `Liberado`: todos os temas do nível atual concluídos.
public sealed record ProximoNivelDto(string Codigo, string Nome, bool Liberado);

public sealed record PersonagemResumoDto(string Codigo, string Nome);

/// A próxima história sugerida: do tema jogado por último, se ainda não concluído; senão, do primeiro tema não concluído.
/// `TituloDaHistoria` é o da gerada pronta do usuário no tema (a reserva), se houver; senão, o da história-base.
public sealed record ContinuarDto(string CodigoDoTema, string NomeDoTema, string TituloDaHistoria, IReadOnlyList<PersonagemResumoDto> Personagens);

public sealed record TemaResumoDto(
    string Codigo,
    string Nome,
    string Descricao,
    int MinimoDeHistorias,
    decimal AcertoMinimo,
    int HistoriasConcluidas,
    decimal? AcertoMedio,
    bool Concluido,
    bool TemHistoria,
    IReadOnlyList<PersonagemResumoDto> Personagens);
