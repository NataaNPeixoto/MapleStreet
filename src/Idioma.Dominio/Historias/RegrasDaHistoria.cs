namespace Idioma.Dominio.Historias;

/// O que muda numa história conforme o nível (spec 2026-12-07 §4.3): a língua das perguntas, das opções da
/// compreensão e das dicas; se a escuta é um trecho (A2), uma frase inteira (B1) ou uma fala inteira (B2); quantas
/// falas ela tem; e a língua da narração (português até o B1, inglês no B2).
/// Vem do `Nivel` (`Nivel.RegrasParaHistorias()`) e vale igual para o prompt e para o validador.
/// `EscutaFalaInteira` tem precedência sobre `EscutaFraseInteira` (a fala inteira já é, no mínimo, uma frase inteira).
public sealed record RegrasDaHistoria(
    bool PerguntasEmIngles,
    bool EscutaFraseInteira,
    int MinimoDeFalas,
    int MaximoDeFalas,
    bool EscutaFalaInteira = false,
    bool NarracaoEmIngles = false)
{
    /// As regras do A2, que valiam para toda história antes da entrega 17.
    public static RegrasDaHistoria A2 { get; } = new(false, false, ValidadorDeHistoria.MinimoDeFalas, ValidadorDeHistoria.MaximoDeFalas);
}
