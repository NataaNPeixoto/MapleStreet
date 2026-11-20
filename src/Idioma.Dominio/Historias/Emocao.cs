using System.Text.Json.Serialization;

namespace Idioma.Dominio.Historias;

[JsonConverter(typeof(ConversorDeEmocao))]
public enum Emocao
{
    [JsonStringEnumMemberName("neutra")] Neutra,
    [JsonStringEnumMemberName("feliz")] Feliz,
    [JsonStringEnumMemberName("triste")] Triste,
    [JsonStringEnumMemberName("confusa")] Confusa,
    [JsonStringEnumMemberName("surpresa")] Surpresa,
}

/// A emoção só é aceita como texto: um número (ex. `3`) não diz nada e seria aceito em silêncio.
public sealed class ConversorDeEmocao() : JsonStringEnumConverter<Emocao>(allowIntegerValues: false);
