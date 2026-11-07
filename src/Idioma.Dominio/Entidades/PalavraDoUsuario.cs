namespace Idioma.Dominio.Entidades;

/// Quantas vezes o usuário viu e errou um termo de vocabulário.
public class PalavraDoUsuario
{
    /// A partir desta taxa de erro (e com ao menos um erro), o termo volta nas próximas histórias.
    public const decimal TaxaDeErroParaReforco = 0.25m;

    public int UsuarioId { get; set; }
    /// Termo em inglês, em minúsculas e sem espaços nas pontas.
    public string Termo { get; set; } = "";
    public string Traducao { get; set; } = "";
    public int VezesVista { get; set; }
    public int VezesErrada { get; set; }
    public DateTime UltimaVez { get; set; }

    public bool PrecisaDeReforco
        => VezesErrada > 0 && VezesVista > 0 && (decimal)VezesErrada / VezesVista >= TaxaDeErroParaReforco;

    public static string NormalizarTermo(string termo) => termo.Trim().ToLowerInvariant();

    public void RegistrarVista(DateTime quando)
    {
        VezesVista++;
        UltimaVez = quando;
    }

    public void RegistrarErro() => VezesErrada++;
}
