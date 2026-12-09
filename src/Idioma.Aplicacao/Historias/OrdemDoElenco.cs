using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Historias;

/// Ordem em que os participantes de um tema chegam ao front: protagonista, depois os não figurantes,
/// depois os figurantes, cada grupo pelo nome. O palco usa essa ordem para posicionar os atores
/// (o figurante fica na ponta direita, junto do móvel de atendimento).
internal static class OrdemDoElenco
{
    /// Exige as participações com o personagem carregado.
    public static IEnumerable<TemaPersonagem> Ordenar(IEnumerable<TemaPersonagem> participacoes)
        => participacoes
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Figurante)
            .ThenBy(participacao => participacao.Personagem!.Nome, StringComparer.Ordinal);

    /// O elenco em cena com o protagonista dado: as participações do tema sem os outros protagonistas (ADR 021), na ordem
    /// acima. Exige as participações com o personagem carregado.
    public static IEnumerable<TemaPersonagem> ComProtagonista(IEnumerable<TemaPersonagem> participacoes, int protagonistaId)
        => Ordenar(participacoes.Where(participacao => !participacao.Protagonista || participacao.PersonagemId == protagonistaId));
}
