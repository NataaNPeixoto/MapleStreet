using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

public sealed record HistoriaDto(
    int Id,
    string Titulo,
    TemaDaHistoriaDto Tema,
    IReadOnlyList<PersonagemDaHistoriaDto> Personagens,
    ConteudoDaHistoria Conteudo);

public sealed record TemaDaHistoriaDto(string Codigo, string Nome);

public sealed record PersonagemDaHistoriaDto(string Codigo, string Nome, bool Protagonista);
