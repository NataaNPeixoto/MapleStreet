namespace Idioma.Dominio.Entidades;

public class Usuario
{
    /// A Lia (Id 1 em `Personagens`): o protagonista de quem não escolheu outro (ADR 021).
    public const int ProtagonistaPadraoId = 1;

    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int NivelAtualId { get; set; }
    public Nivel? NivelAtual { get; set; }
    /// O protagonista das histórias do usuário (a Lia ou o Noah): a versão servida e para quem a reserva gera.
    public int ProtagonistaId { get; set; } = ProtagonistaPadraoId;
    public Personagem? Protagonista { get; set; }
    /// A conta foi criada e ainda não escolheu o protagonista: o front mostra a tela de escolha. Falso nas contas
    /// anteriores à entrega 20 (ficam com a Lia sem perguntar).
    public bool EscolhaDeProtagonistaPendente { get; set; }
    public DateTime CriadoEm { get; set; }
}
