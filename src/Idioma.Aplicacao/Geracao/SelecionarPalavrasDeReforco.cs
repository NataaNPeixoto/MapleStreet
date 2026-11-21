using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Geracao;

/// Escolhe as palavras que a próxima história deve reforçar (spec §4.3): só as que precisam de reforço,
/// da maior taxa de erro para a menor; no empate, a vista há mais tempo e, por fim, o termo.
public static class SelecionarPalavrasDeReforco
{
    public const int MaximoPadrao = 5;

    public static IReadOnlyList<string> Selecionar(IEnumerable<PalavraDoUsuario> palavras, int maximo = MaximoPadrao)
        => palavras
            .Where(palavra => palavra.PrecisaDeReforco)
            .OrderByDescending(palavra => (decimal)palavra.VezesErrada / palavra.VezesVista)
            .ThenBy(palavra => palavra.UltimaVez)
            .ThenBy(palavra => palavra.Termo, StringComparer.Ordinal)
            .Take(maximo)
            .Select(palavra => palavra.Termo)
            .ToList();
}
