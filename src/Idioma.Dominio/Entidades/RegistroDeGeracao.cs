namespace Idioma.Dominio.Entidades;

/// Uma tentativa de gerar uma história com a IA, aprovada ou não.
public class RegistroDeGeracao
{
    public const int TamanhoMaximoDosErros = 4000;

    public int Id { get; set; }
    public int TemaId { get; set; }
    public int UsuarioId { get; set; }
    /// De 1 a 3, dentro de uma mesma geração.
    public int NumeroDaTentativa { get; set; }
    public bool Sucesso { get; set; }
    /// Um problema por linha (erros da validação ou do revisor e sugestões), cortado em `TamanhoMaximoDosErros`.
    public string Erros { get; set; } = "";
    public int DuracaoEmMs { get; set; }
    /// A história salva, quando a tentativa foi aprovada.
    public int? HistoriaId { get; set; }
    public Historia? Historia { get; set; }
    public DateTime CriadoEm { get; set; }
}
