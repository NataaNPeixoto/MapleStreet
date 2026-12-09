using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

internal static class MapeamentoDeHistoria
{
    /// Exige o degrau e o tema carregados, com o nível, os degraus, as participações e os personagens.
    public static HistoriaDto ParaDto(Historia historia)
    {
        var tema = historia.Tema ?? throw new InvalidOperationException("A história precisa vir com o tema carregado.");
        var degrau = historia.Degrau ?? throw new InvalidOperationException("A história precisa vir com o degrau carregado.");
        var nivel = tema.Nivel ?? throw new InvalidOperationException("A história precisa vir com o nível do tema carregado.");
        var personagens = OrdemDoElenco.Ordenar(tema.Personagens)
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
            AjudaDto.De(nivel));
    }
}
