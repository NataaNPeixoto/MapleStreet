namespace Idioma.Infraestrutura.Voz;

/// Configuração da voz Kokoro (seção "Voz" do appsettings).
public sealed class OpcoesDaVoz
{
    public const string Secao = "Voz";

    /// Pasta dos WAV e JSON gerados. Vazio = %LOCALAPPDATA%\Idioma\audios.
    public string PastaDosAudios { get; set; } = "";

    /// Caminho do .onnx. Vazio = %LOCALAPPDATA%\Idioma\modelos\<nome do arquivo de UrlDoModelo>.
    public string CaminhoDoModelo { get; set; } = "";

    public string UrlDoModelo { get; set; } = "";

    /// Falso nos testes: não baixa nem carrega o modelo.
    public bool Habilitada { get; set; } = true;

    /// %LOCALAPPDATA%\Idioma: base das pastas padrão.
    public static string PastaDoAplicativo
        => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Idioma");

    /// Caminho absoluto da pasta dos áudios.
    public string ResolverPastaDosAudios()
        => Path.GetFullPath(string.IsNullOrWhiteSpace(PastaDosAudios)
            ? Path.Combine(PastaDoAplicativo, "audios")
            : PastaDosAudios);

    /// Caminho absoluto do modelo; o nome padrão vem do último segmento de UrlDoModelo.
    public string ResolverCaminhoDoModelo()
    {
        if (!string.IsNullOrWhiteSpace(CaminhoDoModelo))
        {
            return Path.GetFullPath(CaminhoDoModelo);
        }

        var nomeDoArquivo = Uri.TryCreate(UrlDoModelo, UriKind.Absolute, out var url)
            ? Path.GetFileName(url.AbsolutePath)
            : "";
        if (string.IsNullOrWhiteSpace(nomeDoArquivo))
        {
            throw new InvalidOperationException("Configure Voz:UrlDoModelo ou Voz:CaminhoDoModelo.");
        }

        return Path.Combine(PastaDoAplicativo, "modelos", nomeDoArquivo);
    }
}
