using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

/// `JaJogada` e `NovaEmPreparo` só são preenchidos pela próxima história do tema (`ObterProximaHistoria`):
/// o usuário já terminou esta história; e a reserva está preparando uma nova para o tema.
/// Pelo id (`ObterHistoria`, rejogar pelo Histórico), os dois vêm falsos.
/// `Degrau` é o degrau da história (com `Tema.TotalDeDegraus`, a tela mostra "Degrau 2 de 3 · Escolher").
/// `Nivel` e `Ajuda` são do nível **da história** (uma história do A2 rejogada no B1 continua com a ajuda do A2).
public sealed record HistoriaDto(
    int Id,
    string Titulo,
    TemaDaHistoriaDto Tema,
    DegrauResumoDto Degrau,
    IReadOnlyList<PersonagemDaHistoriaDto> Personagens,
    ConteudoDaHistoria Conteudo,
    NivelDaHistoriaDto Nivel,
    AjudaDto Ajuda,
    bool JaJogada = false,
    bool NovaEmPreparo = false);

public sealed record NivelDaHistoriaDto(string Codigo, string Nome, string Bairro);

public sealed record TemaDaHistoriaDto(string Codigo, string Nome, int TotalDeDegraus);

public sealed record PersonagemDaHistoriaDto(string Codigo, string Nome, bool Protagonista);
