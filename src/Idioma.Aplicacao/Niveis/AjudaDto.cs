using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Niveis;

/// Quanto o front ajuda numa história deste nível (spec 2026-12-07 §4.3). No A2 tudo é falso (a ajuda de sempre);
/// no B1: perguntas em inglês, tradução atrás de um botão e escuta da frase inteira.
public sealed record AjudaDto(bool PerguntasEmIngles, bool TraducaoEscondida, bool DevagarSoDepoisDeOuvir, bool EscutaFraseInteira)
{
    public static AjudaDto De(Nivel nivel)
        => new(nivel.PerguntasEmIngles, nivel.TraducaoEscondida, nivel.DevagarSoDepoisDeOuvir, nivel.EscutaFraseInteira);
}
