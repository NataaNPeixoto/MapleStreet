namespace Idioma.Dominio.Entidades;

public class Personagem
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Personalidade { get; set; } = "";
    public string JeitoDeFalar { get; set; } = "";
    public string? VozAzure { get; set; }
    public bool Figurante { get; set; }
    public List<TemaPersonagem> Temas { get; set; } = [];
}
