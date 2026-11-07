using System.Text.Json.Serialization;

namespace Idioma.Dominio.Historias;

[JsonConverter(typeof(JsonStringEnumConverter<Emocao>))]
public enum Emocao
{
    [JsonStringEnumMemberName("neutra")] Neutra,
    [JsonStringEnumMemberName("feliz")] Feliz,
    [JsonStringEnumMemberName("triste")] Triste,
    [JsonStringEnumMemberName("confusa")] Confusa,
    [JsonStringEnumMemberName("surpresa")] Surpresa,
}
