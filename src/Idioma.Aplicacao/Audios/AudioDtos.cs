namespace Idioma.Aplicacao.Audios;

/// Pedido do áudio de uma fala: o texto, o código de quem fala e se é a versão lenta.
public sealed record PedidoDeAudioDto(string Texto, string Personagem, bool Lento);

/// Áudio pronto: o hash (para baixar o WAV), a duração em segundos e os fonemas com tempos.
public sealed record AudioPreparadoDto(string Hash, double Duracao, IReadOnlyList<Fonema> Fonemas);
