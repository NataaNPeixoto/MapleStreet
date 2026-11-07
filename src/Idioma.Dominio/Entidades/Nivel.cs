namespace Idioma.Dominio.Entidades;

public class Nivel
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public int Ordem { get; set; }
    public string Regras { get; set; } = "";
    public List<Tema> Temas { get; set; } = [];
}
