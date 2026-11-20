namespace Idioma.Aplicacao.Audios;

/// Um fonema falado e o intervalo (em segundos, desde o início do áudio) em que ele soa.
public sealed record Fonema(string Simbolo, double Inicio, double Fim);

/// Resultado de uma síntese: WAV completo, duração em segundos e fonemas com tempos.
public sealed record VozGerada(byte[] Wav, double Duracao, IReadOnlyList<Fonema> Fonemas);

/// Sintetiza fala. Implementações podem demorar segundos; uma chamada por vez é aceitável.
public interface IGeradorDeVoz
{
    /// Falso enquanto o modelo está sendo baixado ou carregado.
    bool Pronto { get; }

    Task<VozGerada> Gerar(string texto, string voz, double velocidade, CancellationToken cancelamento);
}
