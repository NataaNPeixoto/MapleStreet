namespace Idioma.Dominio.Entidades;

public class RespostaDaTentativa
{
    public int TentativaId { get; set; }
    public int IndiceDoPasso { get; set; }
    /// O índice da opção escolhida ou o texto digitado.
    public string RespostaDada { get; set; } = "";
    public bool Correta { get; set; }
}
