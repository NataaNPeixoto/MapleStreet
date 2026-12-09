namespace Idioma.Aplicacao.Reserva;

/// Pedidos de reposição da reserva (a próxima história já pronta de um tema), atendidos em segundo plano.
public interface IFilaDeReserva
{
    /// Não espera a reposição: só a agenda. Pedidos repetidos ainda pendentes são ignorados.
    void Enfileirar(int usuarioId, string codigoDoTema);

    /// Agenda a reposição dos lugares do nível atual do usuário (ao criar a conta, ao entrar, ao subir de nível e ao
    /// subir a API). A fila pode filtrá-los pela configuração (`Reserva:Temas`).
    void EnfileirarTemas(int usuarioId, IReadOnlyList<string> codigosDosTemas);
}
