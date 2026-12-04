namespace Idioma.Aplicacao.Reserva;

/// Pedidos de reposição da reserva (a próxima história já pronta de um tema), atendidos em segundo plano.
public interface IFilaDeReserva
{
    /// Não espera a reposição: só a agenda. Pedidos repetidos ainda pendentes são ignorados.
    void Enfileirar(int usuarioId, string codigoDoTema);

    /// Agenda a reposição de todos os temas configurados para o usuário (ao criar a conta e ao entrar).
    void EnfileirarTodosOsTemas(int usuarioId);
}
