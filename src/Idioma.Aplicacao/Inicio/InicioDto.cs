namespace Idioma.Aplicacao.Inicio;

public sealed record InicioDto(UsuarioDto Usuario, NivelDto Nivel, IReadOnlyList<TemaResumoDto> Temas);

public sealed record UsuarioDto(string Nome);

public sealed record NivelDto(string Codigo, string Nome);

public sealed record TemaResumoDto(
    string Codigo,
    string Nome,
    string Descricao,
    int MinimoDeHistorias,
    IReadOnlyList<string> Personagens);
