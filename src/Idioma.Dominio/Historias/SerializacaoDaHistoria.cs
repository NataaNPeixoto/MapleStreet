using System.Text.Json;

namespace Idioma.Dominio.Historias;

public static class SerializacaoDaHistoria
{
    /// O `tipo` do passo pode vir em qualquer posição: a IA não garante a ordem das propriedades.
    public static JsonSerializerOptions Opcoes { get; } = new(JsonSerializerDefaults.Web)
    {
        AllowOutOfOrderMetadataProperties = true,
    };

    public static ConteudoDaHistoria Ler(string json)
        => JsonSerializer.Deserialize<ConteudoDaHistoria>(json, Opcoes)
           ?? throw new JsonException("O conteúdo da história está vazio.");

    public static string Escrever(ConteudoDaHistoria conteudo) => JsonSerializer.Serialize(conteudo, Opcoes);
}
