namespace Idioma.Infraestrutura.Gemini;

/// Configuração do Gemini (seção "Gemini" do appsettings).
/// A `Chave` nunca vai para o appsettings: fica no user-secrets do projeto da API (`Gemini:Chave`).
public sealed class OpcoesDoGemini
{
    public const string Secao = "Gemini";

    public string Chave { get; set; } = "";

    public string Modelo { get; set; } = "gemini-3.8-flash";

    public string UrlBase { get; set; } = "https://generativelanguage.googleapis.com/v1beta";

    /// Espera mínima entre o início de duas chamadas (limite por minuto do plano gratuito).
    public TimeSpan IntervaloMinimoEntreChamadas { get; set; } = TimeSpan.FromSeconds(7);

    /// Tempo máximo de uma chamada; passou disso, a geração fica indisponível.
    public TimeSpan TempoLimite { get; set; } = TimeSpan.FromSeconds(120);
}
