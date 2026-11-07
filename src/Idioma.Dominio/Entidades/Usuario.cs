namespace Idioma.Dominio.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int NivelAtualId { get; set; }
    public Nivel? NivelAtual { get; set; }
    public DateTime CriadoEm { get; set; }
}
