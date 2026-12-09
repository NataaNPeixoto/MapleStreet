using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Niveis;

/// Quanto o front ajuda numa história deste nível (spec 2026-12-07 §4.3). No A2 tudo é falso (a ajuda de sempre);
/// no B1: perguntas em inglês, tradução atrás de um botão e escuta da frase inteira; no B2, além disso: tradução só no
/// resumo, "Devagar" só depois de ouvir, escuta da fala inteira e narração em inglês. Os campos do B2 se somam aos do
/// B1 (`TraducaoSoNoResumo` vale sobre `TraducaoEscondida`; `EscutaFalaInteira` sobre `EscutaFraseInteira`).
public sealed record AjudaDto(
    bool PerguntasEmIngles,
    bool TraducaoEscondida,
    bool DevagarSoDepoisDeOuvir,
    bool EscutaFraseInteira,
    bool TraducaoSoNoResumo = false,
    bool EscutaFalaInteira = false,
    bool NarracaoEmIngles = false)
{
    public static AjudaDto De(Nivel nivel)
        => new(nivel.PerguntasEmIngles, nivel.TraducaoEscondida, nivel.DevagarSoDepoisDeOuvir, nivel.EscutaFraseInteira,
            nivel.TraducaoSoNoResumo, nivel.EscutaFalaInteira, nivel.NarracaoEmIngles);
}
