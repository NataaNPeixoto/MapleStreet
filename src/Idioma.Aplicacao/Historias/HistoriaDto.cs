using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

/// `JaJogada` e `NovaEmPreparo` só são preenchidos pela próxima história do tema (`ObterProximaHistoria`):
/// o usuário já terminou esta história; e a reserva está preparando uma nova para o tema.
/// Pelo id (`ObterHistoria`, rejogar pelo Histórico), os dois vêm falsos.
public sealed record HistoriaDto(
    int Id,
    string Titulo,
    TemaDaHistoriaDto Tema,
    IReadOnlyList<PersonagemDaHistoriaDto> Personagens,
    ConteudoDaHistoria Conteudo,
    bool JaJogada = false,
    bool NovaEmPreparo = false);

public sealed record TemaDaHistoriaDto(string Codigo, string Nome);

public sealed record PersonagemDaHistoriaDto(string Codigo, string Nome, bool Protagonista);
