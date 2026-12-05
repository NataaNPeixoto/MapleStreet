using System.Buffers.Binary;

namespace Idioma.Infraestrutura.Audios;

/// Detecta áudio mudo: o modelo fp16 do Kokoro devolve, para algumas frases, um "waveform" todo
/// NaN, que vira PCM16 todo 0 (ver ADR 010, "Áudio mudo"). Usada pelo gerador (antes de montar o
/// WAV) e pelo armazenamento (para descartar WAVs mudos gravados antes da correção).
internal static class VerificacaoDeAudio
{
    /// Pico mínimo (em float, ±1) para considerar que há fala; a voz normal fica em 0,3–0,7.
    public const float PicoMinimo = 0.01f;

    /// O mesmo limiar em PCM16.
    private const int PicoMinimoEmPcm16 = (int)(PicoMinimo * short.MaxValue);

    /// Falso se houver qualquer NaN/infinito ou se o pico não chegar a <see cref="PicoMinimo"/>.
    public static bool AmostrasAudiveis(ReadOnlySpan<float> amostras)
    {
        var pico = 0f;
        foreach (var amostra in amostras)
        {
            if (!float.IsFinite(amostra))
            {
                return false;
            }

            pico = Math.Max(pico, Math.Abs(amostra));
        }

        return pico >= PicoMinimo;
    }

    /// Falso só para um WAV PCM16 (cabeçalho de 44 bytes, como o gerador monta) cujo pico não chega
    /// ao limiar. Qualquer outra coisa é considerada audível: sem saber ler, não descarta.
    public static bool WavAudivel(ReadOnlySpan<byte> wav)
    {
        if (wav.Length < 44
            || !wav[..4].SequenceEqual("RIFF"u8)
            || !wav[8..12].SequenceEqual("WAVE"u8)
            || BinaryPrimitives.ReadInt16LittleEndian(wav[34..]) != 16
            || !wav[36..40].SequenceEqual("data"u8))
        {
            return true;
        }

        var dados = wav[44..];
        for (var i = 0; i + 1 < dados.Length; i += 2)
        {
            if (Math.Abs((int)BinaryPrimitives.ReadInt16LittleEndian(dados[i..])) >= PicoMinimoEmPcm16)
            {
                return true;
            }
        }

        return false;
    }
}
