using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Progresso;

namespace Idioma.Aplicacao.Inicio;

/// `Nivel` é o nível exibido (o atual ou, com `?nivel=`, um anterior); `Continuar` e `Temas` são desse nível.
/// `NivelAtual` é o código do nível atual do usuário; `Niveis` é o seletor de bairro (o atual e os anteriores com
/// lugares). `ProximoNivel` é sempre relativo ao nível atual. `XpTotal` e `PalavrasParaReforcar` são da conta inteira.
/// `Protagonistas`: quem pode ser protagonista (a tela de escolha, ADR 021). Os `Personagens` dos lugares e do `Continuar`
/// trazem o protagonista da conta e o elenco do lugar (nunca o outro protagonista).
public sealed record InicioDto(
    UsuarioDto Usuario,
    NivelDto Nivel,
    int XpTotal,
    int PalavrasParaReforcar,
    ContinuarDto? Continuar,
    IReadOnlyList<TemaResumoDto> Temas,
    ProximoNivelDto? ProximoNivel,
    string NivelAtual,
    IReadOnlyList<NivelDoSeletorDto> Niveis,
    IReadOnlyList<ProtagonistaDto> Protagonistas);

/// `Protagonista`: o da conta (a Lia, se nunca escolheu). `EscolheuProtagonista`: falso só numa conta criada a partir da
/// entrega 20 que ainda não escolheu — o front mostra a tela "Quem vai se mudar para a Maple Street?".
public sealed record UsuarioDto(string Nome, ProtagonistaDto Protagonista, bool EscolheuProtagonista);

/// `TemasConcluidos` (lugares com todos os degraus concluídos) de `TotalDeTemas`. `Bairro`: a parte da cidade do nível
/// (Maple Street, Maple Avenue). `Atual`: é o nível atual do usuário. `Ajuda`: como o front mostra as histórias dele.
public sealed record NivelDto(string Codigo, string Nome, int TemasConcluidos, int TotalDeTemas, string Bairro, bool Atual, AjudaDto Ajuda);

/// Um bairro que o usuário pode abrir: o nível atual ou um anterior. `Concluido`: todos os lugares concluídos.
public sealed record NivelDoSeletorDto(string Codigo, string Nome, string Bairro, bool Atual, bool Concluido);

/// O nível seguinte ao atual por `Ordem` (nulo no último). `Liberado`: todos os lugares do nível atual concluídos.
/// `EmBreve`: o seguinte ainda não tem lugares. Dá para entrar nele (`POST /api/nivel/avancar`) com `Liberado && !EmBreve`.
public sealed record ProximoNivelDto(string Codigo, string Nome, bool Liberado, string Bairro, bool EmBreve);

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
