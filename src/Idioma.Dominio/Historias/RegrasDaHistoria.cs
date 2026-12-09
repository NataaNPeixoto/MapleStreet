namespace Idioma.Dominio.Historias;

/// O que muda numa história conforme o nível (spec 2026-12-07 §4.3): a língua das perguntas, das opções da
/// compreensão e das dicas; se a escuta é um trecho (A2) ou uma frase inteira (B1); e quantas falas ela tem.
/// Vem do `Nivel` (`Nivel.RegrasDaHistoria()`) e vale igual para o prompt e para o validador.
public sealed record RegrasDaHistoria(bool PerguntasEmIngles, bool EscutaFraseInteira, int MinimoDeFalas, int MaximoDeFalas)
{
    /// As regras do A2, que valiam para toda história antes da entrega 17.
    public static RegrasDaHistoria A2 { get; } = new(false, false, ValidadorDeHistoria.MinimoDeFalas, ValidadorDeHistoria.MaximoDeFalas);
}
