using Idioma.Dominio.Historias;

namespace Idioma.Dominio.Entidades;

/// Um nível do CEFR (A2, B1...) é uma parte do bairro (`Bairro`: Maple Street, Maple Avenue...) com os seus lugares.
/// A ajuda diminui conforme o nível sobe (spec 2026-12-07 §4.3): os campos de ajuda dizem ao front como mostrar a
/// história, e `RegrasParaHistorias()` diz ao prompt e ao validador como escrevê-la.
public class Nivel
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public int Ordem { get; set; }
    public string Regras { get; set; } = "";
    public string Bairro { get; set; } = "";
    /// Perguntas, opções da compreensão e dicas em inglês (B1+) em vez de português (A2).
    public bool PerguntasEmIngles { get; set; }
    /// A tradução dos trechos fica atrás de um botão "ver tradução" (B1) em vez de aparecer ao tocar (A2).
    public bool TraducaoEscondida { get; set; }
    /// "Devagar" só depois de ouvir a fala uma vez (B2).
    public bool DevagarSoDepoisDeOuvir { get; set; }
    /// A escuta repete uma frase inteira (B1) em vez de um trecho de 2 a 5 palavras (A2).
    public bool EscutaFraseInteira { get; set; }
    /// Nada de tradução durante a história, nem atrás de botão: só no resumo (B2). Vale sobre `TraducaoEscondida`.
    public bool TraducaoSoNoResumo { get; set; }
    /// A escuta repete uma fala inteira, com todas as frases (B2). Vale sobre `EscutaFraseInteira`.
    public bool EscutaFalaInteira { get; set; }
    /// A narração da história em inglês (B2) em vez de português (A2 e B1).
    public bool NarracaoEmIngles { get; set; }
    /// Falas por história (passos `fala` mais as `falaSeguinte`): 8–14 no A2, 10–16 no B1, 12–18 no B2.
    public int MinimoDeFalas { get; set; } = ValidadorDeHistoria.MinimoDeFalas;
    public int MaximoDeFalas { get; set; } = ValidadorDeHistoria.MaximoDeFalas;
    public List<Tema> Temas { get; set; } = [];

    public RegrasDaHistoria RegrasParaHistorias()
        => new(PerguntasEmIngles, EscutaFraseInteira, MinimoDeFalas, MaximoDeFalas, EscutaFalaInteira, NarracaoEmIngles);
}
