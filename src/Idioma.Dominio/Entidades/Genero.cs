namespace Idioma.Dominio.Entidades;

/// Gênero de um personagem: decide os pronomes em inglês (she/her × he/him/his) e a concordância em português
/// ("a Lia", "obrigada" × "o Noah", "obrigado") quando ele é o protagonista de uma história (ADR 021).
public enum Genero
{
    Feminino,
    Masculino,
}
