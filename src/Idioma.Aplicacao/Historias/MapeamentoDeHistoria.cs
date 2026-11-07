using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

internal static class MapeamentoDeHistoria
{
    /// Exige o tema carregado com as participações e os personagens.
    public static HistoriaDto ParaDto(Historia historia)
    {
        var tema = historia.Tema ?? throw new InvalidOperationException("A história precisa vir com o tema carregado.");
        var personagens = tema.Personagens
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Nome)
            .Select(participacao => new PersonagemDaHistoriaDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome, participacao.Protagonista))
            .ToList();

        return new HistoriaDto(historia.Id, historia.Titulo, new TemaDaHistoriaDto(tema.Codigo, tema.Nome), personagens, SerializacaoDaHistoria.Ler(historia.Conteudo));
    }
}
