namespace Idioma.Dominio.Entidades;

public class Personagem
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Personalidade { get; set; } = "";
    public string JeitoDeFalar { get; set; } = "";
    /// Nome da voz Kokoro, ex. `af_heart`.
    public string? Voz { get; set; }
    public bool Figurante { get; set; }
    public Genero Genero { get; set; }
    public List<TemaPersonagem> Temas { get; set; } = [];
}
