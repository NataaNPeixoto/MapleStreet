namespace Idioma.Infraestrutura.Reserva;

/// Configuração da reserva em segundo plano (seção "Reserva" do appsettings).
public sealed class OpcoesDaReserva
{
    public const string Secao = "Reserva";

    /// Falso nos testes: não gera nada em segundo plano e ignora os pedidos.
    public bool Habilitada { get; set; } = true;

    /// Filtro opcional dos lugares repostos ao subir a API, ao criar a conta, ao entrar e ao subir de nível: vazio =
    /// todos os lugares do nível atual de cada usuário; com códigos, só os que estiverem nessa lista (para poupar a
    /// cota do Gemini). Não afeta a reposição pedida por uma tentativa nem pela próxima história.
    /// (Sem valor inicial na lista: o binder da configuração acrescentaria os itens configurados a ele.)
    public List<string> Temas { get; set; } = [];

    /// Espera antes de atender o primeiro pedido, para a voz e o banco terminarem de subir.
    public TimeSpan AtrasoAoIniciar { get; set; } = TimeSpan.FromSeconds(20);

    /// Os lugares do nível (na ordem dada) que passam pelo filtro `Temas`.
    public IReadOnlyList<string> TemasParaRepor(IReadOnlyList<string> doNivel)
    {
        var filtro = Temas.Where(tema => !string.IsNullOrWhiteSpace(tema)).Select(tema => tema.Trim()).ToHashSet(StringComparer.Ordinal);
        return doNivel.Where(tema => filtro.Count == 0 || filtro.Contains(tema)).Distinct().ToList();
    }
}
