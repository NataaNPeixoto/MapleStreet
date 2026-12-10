using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Progresso;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

internal static class MapeamentoDeHistoria
{
    /// Exige o degrau e o tema carregados, com o nível, os degraus, as participações e os personagens. O protagonista vem
    /// da participação do tema (ou, se o tema não o tiver, da história carregada).
    public static HistoriaDto ParaDto(Historia historia)
    {
        var tema = historia.Tema ?? throw new InvalidOperationException("A história precisa vir com o tema carregado.");
        var degrau = historia.Degrau ?? throw new InvalidOperationException("A história precisa vir com o degrau carregado.");
        var nivel = tema.Nivel ?? throw new InvalidOperationException("A história precisa vir com o nível do tema carregado.");
        var protagonista = tema.Personagens.FirstOrDefault(p => p.PersonagemId == historia.ProtagonistaId)?.Personagem
                           ?? historia.Protagonista
                           ?? throw new InvalidOperationException("A história precisa vir com o protagonista carregado.");
        var personagens = OrdemDoElenco.ComProtagonista(tema.Personagens, historia.ProtagonistaId)
            .Select(participacao => new PersonagemDaHistoriaDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome, participacao.Protagonista))
            .ToList();

        return new HistoriaDto(
            historia.Id,
            historia.Titulo,
            new TemaDaHistoriaDto(tema.Codigo, tema.Nome, tema.Degraus.Count),
            DegrauResumoDto.De(degrau),
            personagens,
            SerializacaoDaHistoria.Ler(historia.Conteudo),
            new NivelDaHistoriaDto(nivel.Codigo, nivel.Nome, nivel.Bairro),
            AjudaDto.De(nivel),
            new ProtagonistaDto(protagonista.Codigo, protagonista.Nome));
    }
}
