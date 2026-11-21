namespace Idioma.Infraestrutura.Reserva;

/// Configuração da reserva em segundo plano (seção "Reserva" do appsettings).
public sealed class OpcoesDaReserva
{
    public const string Secao = "Reserva";

    /// Temas repostos ao subir quando `Temas` está vazio: os quatro do A2. A fila é sequencial,
    /// então as reservas são geradas uma de cada vez (respeitando o intervalo entre chamadas ao Gemini).
    public static readonly IReadOnlyList<string> TemasPadrao = ["cafe", "restaurante", "saude", "trabalho"];

    /// Falso nos testes: não gera nada em segundo plano e ignora os pedidos.
    public bool Habilitada { get; set; } = true;

    /// Temas cuja reserva é reposta ao subir a API. Vazio = `TemasPadrao`.
    /// (Sem valor inicial na lista: o binder da configuração acrescentaria os itens configurados a ele.)
    public List<string> Temas { get; set; } = [];

    /// Espera antes de atender o primeiro pedido, para a voz e o banco terminarem de subir.
    public TimeSpan AtrasoAoIniciar { get; set; } = TimeSpan.FromSeconds(20);

    /// O usuário cuja reserva é reposta ao subir (enquanto não há login, o usuário único).
    public int UsuarioId { get; set; } = 1;

    public IReadOnlyList<string> TemasParaRepor()
        => Temas.Count == 0
            ? TemasPadrao
            : Temas.Where(tema => !string.IsNullOrWhiteSpace(tema)).Select(tema => tema.Trim()).Distinct().ToList();
}
