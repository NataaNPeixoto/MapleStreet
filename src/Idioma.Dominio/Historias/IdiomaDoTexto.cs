using System.Text.RegularExpressions;

namespace Idioma.Dominio.Historias;

/// Heurística para saber se um texto curto (pergunta, opção, dica) está em português ou em inglês:
/// conta as palavras funcionais de cada língua, fora de aspas (uma citação em inglês dentro de uma
/// pergunta em português não conta). Palavras que existem nas duas (`a`, `as`, `do`, `no`, `for`) ficam de fora.
public static partial class IdiomaDoTexto
{
    private static readonly HashSet<string> Portugues = new(StringComparer.OrdinalIgnoreCase)
    {
        "o", "os", "um", "uma", "uns", "umas", "que", "de", "da", "dos", "das", "em", "na", "nas", "nos", "num", "numa",
        "para", "pra", "por", "pelo", "pela", "com", "não", "nao", "é", "está", "esta", "são", "foi", "ela", "ele", "elas", "eles",
        "qual", "quais", "quem", "onde", "quando", "como", "porque", "se", "ao", "aos", "à", "mais", "muito", "sua", "seu",
        "dela", "dele", "deveria", "diz", "disse", "quer", "vai", "ou", "mas", "isso", "esse", "essa", "ouça", "escolha",
    };

    private static readonly HashSet<string> Ingles = new(StringComparer.OrdinalIgnoreCase)
    {
        "the", "what", "does", "did", "is", "are", "was", "were", "to", "of", "and", "in", "on", "with", "not", "she", "he",
        "her", "his", "they", "their", "which", "who", "where", "when", "how", "why", "should", "say", "says", "said",
        "want", "wants", "will", "would", "it", "this", "that", "from", "at", "has", "have", "can", "listen", "choose",
    };

    public static int ContarPortugues(string texto) => Palavras(texto).Count(Portugues.Contains);

    public static int ContarIngles(string texto) => Palavras(texto).Count(Ingles.Contains);

    /// Mais palavras do português que do inglês (fora de aspas).
    public static bool PareceMaisPortugues(string texto) => ContarPortugues(texto) > ContarIngles(texto);

    /// Mais palavras do inglês que do português (fora de aspas).
    public static bool PareceMaisIngles(string texto) => ContarIngles(texto) > ContarPortugues(texto);

    /// O texto sem os trechos entre aspas (retas, curvas ou simples em volta de palavras).
    public static string SemAspas(string texto) => Citacao().Replace(texto, " ");

    private static IEnumerable<string> Palavras(string texto) => Palavra().Matches(SemAspas(texto)).Select(m => m.Value);

    [GeneratedRegex(@"""[^""]*""|“[^”]*”|‘[^’]*’|(?<!\p{L})'[^']*'(?!\p{L})")]
    private static partial Regex Citacao();

    [GeneratedRegex(@"[\p{L}]+")]
    private static partial Regex Palavra();
}
