using System.Buffers.Binary;
using Idioma.Infraestrutura.Audios;

namespace Idioma.Testes.Infraestrutura;

/// Detecção de áudio mudo: o modelo fp16 do Kokoro às vezes devolve só NaN (vira PCM16 todo 0).
public class VerificacaoDeAudioTestes
{
    [Fact]
    public void Sinal_normal_e_audivel()
    {
        Assert.True(VerificacaoDeAudio.AmostrasAudiveis(Senoide(0.5f)));
    }

    [Fact]
    public void Amostras_com_nan_nao_sao_audiveis_mesmo_com_sinal_no_resto()
    {
        var amostras = Senoide(0.5f);
        amostras[100] = float.NaN;

        Assert.False(VerificacaoDeAudio.AmostrasAudiveis(amostras));
    }

    [Fact]
    public void Amostras_so_com_nan_nao_sao_audiveis()
    {
        Assert.False(VerificacaoDeAudio.AmostrasAudiveis(Enumerable.Repeat(float.NaN, 1000).ToArray()));
    }

    [Theory]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void Amostras_com_infinito_nao_sao_audiveis(float infinito)
    {
        var amostras = Senoide(0.5f);
        amostras[10] = infinito;

        Assert.False(VerificacaoDeAudio.AmostrasAudiveis(amostras));
    }

    [Fact]
    public void Zeros_nao_sao_audiveis()
    {
        Assert.False(VerificacaoDeAudio.AmostrasAudiveis(new float[1000]));
    }

    [Fact]
    public void Sinal_abaixo_do_limiar_nao_e_audivel()
    {
        Assert.False(VerificacaoDeAudio.AmostrasAudiveis(Senoide(0.005f)));
    }

    [Fact]
    public void Nenhuma_amostra_nao_e_audivel()
    {
        Assert.False(VerificacaoDeAudio.AmostrasAudiveis([]));
    }

    [Fact]
    public void Wav_com_sinal_e_audivel()
    {
        Assert.True(VerificacaoDeAudio.WavAudivel(Wav(Senoide(0.5f))));
    }

    [Fact]
    public void Wav_so_com_zeros_nao_e_audivel()
    {
        Assert.False(VerificacaoDeAudio.WavAudivel(Wav(new float[49_800])));
    }

    [Fact]
    public void Wav_com_sinal_abaixo_do_limiar_nao_e_audivel()
    {
        Assert.False(VerificacaoDeAudio.WavAudivel(Wav(Senoide(0.005f))));
    }

    [Theory]
    [InlineData(new byte[] { 1, 2, 3, 4 })]
    [InlineData(new byte[0])]
    public void Arquivo_que_nao_e_um_wav_pcm16_nao_e_considerado_mudo(byte[] bytes)
    {
        // Sem como saber, não descarta (só o WAV PCM16 que o próprio gerador monta é verificado).
        Assert.True(VerificacaoDeAudio.WavAudivel(bytes));
    }

    private static float[] Senoide(float amplitude)
        => Enumerable.Range(0, 2400).Select(i => amplitude * MathF.Sin(i * 0.1f)).ToArray();

    /// WAV PCM16 mono 24 kHz no mesmo formato do GeradorDeVozKokoro.
    private static byte[] Wav(float[] amostras)
    {
        var wav = new byte[44 + amostras.Length * 2];
        "RIFF"u8.CopyTo(wav);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(4), 36 + amostras.Length * 2);
        "WAVE"u8.CopyTo(wav.AsSpan(8));
        "fmt "u8.CopyTo(wav.AsSpan(12));
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(16), 16);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(20), 1);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(22), 1);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(24), 24_000);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(28), 48_000);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(32), 2);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(34), 16);
        "data"u8.CopyTo(wav.AsSpan(36));
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(40), amostras.Length * 2);
        for (var i = 0; i < amostras.Length; i++)
        {
            BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(44 + i * 2), (short)Math.Round(amostras[i] * short.MaxValue));
        }

        return wav;
    }

    internal static byte[] WavDeTeste(float amplitude) => Wav(Senoide(amplitude));

    internal static byte[] WavMudo() => Wav(new float[2400]);
}
