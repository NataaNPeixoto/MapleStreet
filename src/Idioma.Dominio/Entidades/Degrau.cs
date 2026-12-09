namespace Idioma.Dominio.Entidades;

/// Um degrau de um lugar (tema): metas de linguagem crescentes dentro do nível (spec 2026-12-07 §2).
/// Só o degrau atual (o primeiro não concluído) recebe histórias; o lugar conclui com todos os degraus.
public class Degrau
{
    public const int MinimoDeHistoriasPadrao = 2;
    public const decimal AcertoMinimoPadrao = 0.80m;

    public int Id { get; set; }
    public int TemaId { get; set; }
    public Tema? Tema { get; set; }
    /// 1 a 3, na ordem em que o usuário sobe.
    public int Ordem { get; set; }
    /// Nome curto exibido ("Pedir", "Escolher"...).
    public string Nome { get; set; } = "";
    /// Funções comunicativas e estruturas gramaticais do degrau, enviadas ao Gemini.
    public string MetaDeLinguagem { get; set; } = "";
    /// Uma situação por linha.
    public string Situacoes { get; set; } = "";
    /// Um termo por linha.
    public string VocabularioAlvo { get; set; } = "";
    /// Limite do validador e do prompt (no A2: 10, 12 e 14 nos degraus 1, 2 e 3).
    public int MaximoDePalavrasPorFrase { get; set; }
    public int MinimoDeHistorias { get; set; } = MinimoDeHistoriasPadrao;
    public decimal AcertoMinimo { get; set; } = AcertoMinimoPadrao;
}
