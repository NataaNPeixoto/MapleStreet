namespace Idioma.Dominio.Entidades;

public class Tema
{
    public int Id { get; set; }
    public int NivelId { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string Cenario { get; set; } = "";
    /// Uma situação por linha.
    public string Situacoes { get; set; } = "";
    /// Um termo por linha.
    public string VocabularioAlvo { get; set; } = "";
    public int MinimoDeHistorias { get; set; }
    public decimal AcertoMinimo { get; set; }
    public int Ordem { get; set; }
    public Nivel? Nivel { get; set; }
    public List<TemaPersonagem> Personagens { get; set; } = [];
}
