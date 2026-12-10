using System.Collections.Concurrent;
using System.Text;
using Idioma.Aplicacao.Audios;

namespace Idioma.Testes.Api;

/// Gerador de voz dos testes de API: não usa o modelo e devolve um WAV mínimo válido.
public sealed class GeradorDeVozFalso : IGeradorDeVoz
{
    private readonly ConcurrentDictionary<string, int> chamadasPorTexto = new();

    public bool Pronto { get; set; } = true;

    /// Se definida, Gerar lança essa exceção em vez de devolver áudio (simula texto/voz inválidos).
    public Exception? Falha { get; set; }

    public int Chamadas(string texto) => chamadasPorTexto.GetValueOrDefault(texto);

    private readonly ConcurrentDictionary<string, string> vozPorTexto = new();

    /// A voz pedida na última síntese do texto (nula se o texto nunca foi sintetizado).
    public string? VozDe(string texto) => vozPorTexto.GetValueOrDefault(texto);

    public Task<VozGerada> Gerar(string texto, string voz, double velocidade, CancellationToken cancelamento)
    {
        chamadasPorTexto.AddOrUpdate(texto, 1, (_, atual) => atual + 1);
        vozPorTexto[texto] = voz;
        if (Falha is not null)
        {
            throw Falha;
        }

        return Task.FromResult(new VozGerada(WavMinimo(texto), 0.5, [new Fonema("h", 0, 0.1), new Fonema("ˈ", 0.1, 0.15), new Fonema("I", 0.15, 0.4)]));
    }

    /// Cabeçalho RIFF de 44 bytes (PCM 16 bits mono 24 kHz) + 4 amostras que variam com o texto.
    public static byte[] WavMinimo(string texto)
    {
        var amostras = BitConverter.GetBytes(texto.GetHashCode()).Concat(new byte[4]).ToArray();
        using var memoria = new MemoryStream();
        using var escritor = new BinaryWriter(memoria);
        escritor.Write(Encoding.ASCII.GetBytes("RIFF"));
        escritor.Write(36 + amostras.Length);
        escritor.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        escritor.Write(16);
        escritor.Write((short)1);
        escritor.Write((short)1);
        escritor.Write(24_000);
        escritor.Write(48_000);
        escritor.Write((short)2);
        escritor.Write((short)16);
        escritor.Write(Encoding.ASCII.GetBytes("data"));
        escritor.Write(amostras.Length);
        escritor.Write(amostras);
        escritor.Flush();
        return memoria.ToArray();
    }
}
