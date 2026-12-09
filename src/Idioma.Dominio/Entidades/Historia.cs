using Idioma.Dominio.Historias;

namespace Idioma.Dominio.Entidades;

public class Historia
{
    public int Id { get; set; }
    public int TemaId { get; set; }
    public Tema? Tema { get; set; }
    /// Sempre um degrau do mesmo tema (`Degrau.TemaId == TemaId`).
    public int DegrauId { get; set; }
    public Degrau? Degrau { get; set; }
    /// Nulo nas histórias-base, que servem a qualquer usuário.
    public int? UsuarioId { get; set; }
    /// O protagonista desta história (cada história tem um só: a Lia ou o Noah).
    public int ProtagonistaId { get; set; } = Usuario.ProtagonistaPadraoId;
    public Personagem? Protagonista { get; set; }
    /// Na versão de outro protagonista de uma história-base, a história original (a da Lia); nulo nas demais.
    /// As duas versões contam como a mesma história no progresso (`RegrasDeProgresso.ChaveDaHistoria`).
    public int? HistoriaOriginalId { get; set; }
    public OrigemDaHistoria Origem { get; set; }
    public SituacaoDaHistoria Situacao { get; set; }
    public string Titulo { get; set; } = "";
    /// `ConteudoDaHistoria` em JSON (ver `SerializacaoDaHistoria`).
    public string Conteudo { get; set; } = "";
    public DateTime CriadaEm { get; set; }
}
