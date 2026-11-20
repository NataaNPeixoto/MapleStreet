using System.Text.RegularExpressions;

namespace Idioma.Aplicacao.Audios;

/// Localiza o WAV de um áudio já preparado.
public sealed partial class ObterArquivoDeAudio(IArmazenamentoDeAudios armazenamento)
{
    /// Caminho do WAV, ou nulo se o hash for inválido ou o áudio não existir.
    public string? Executar(string hash)
        => HashValido().IsMatch(hash ?? "") ? armazenamento.CaminhoDoArquivo(hash!) : null;

    [GeneratedRegex("^[0-9a-f]{64}$")]
    private static partial Regex HashValido();
}
