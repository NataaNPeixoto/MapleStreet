namespace Idioma.Dominio.Entidades;

/// Uma vez em que o usuário jogou uma história até o fim.
public class Tentativa
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int HistoriaId { get; set; }
    public Historia? Historia { get; set; }
    public DateTime IniciadaEm { get; set; }
    public DateTime ConcluidaEm { get; set; }
    public int Acertos { get; set; }
    public int TotalDeInteracoes { get; set; }
    public int XpGanho { get; set; }
    public List<RespostaDaTentativa> Respostas { get; set; } = [];

    /// De 0 a 1. Uma história sem interações conta como acerto total.
    public decimal Acerto => TotalDeInteracoes == 0 ? 1m : (decimal)Acertos / TotalDeInteracoes;
}
