namespace Idioma.Dominio.Entidades;

/// Um lugar da rua dentro de um nível. O que a IA recebe por história (situações, vocabulário, meta)
/// e as regras de conclusão ficam nos `Degraus` (desde a entrega 15).
public class Tema
{
    public int Id { get; set; }
    public int NivelId { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string Cenario { get; set; } = "";
    public int Ordem { get; set; }
    public Nivel? Nivel { get; set; }
    public List<TemaPersonagem> Personagens { get; set; } = [];
    public List<Degrau> Degraus { get; set; } = [];
}
