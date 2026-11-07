namespace Idioma.Dominio.Entidades;

public class TemaPersonagem
{
    public int TemaId { get; set; }
    public int PersonagemId { get; set; }
    public bool Protagonista { get; set; }
    public Tema? Tema { get; set; }
    public Personagem? Personagem { get; set; }
}
