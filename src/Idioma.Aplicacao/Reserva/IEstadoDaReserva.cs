namespace Idioma.Aplicacao.Reserva;

/// O que a reserva em segundo plano está fazendo agora, para a tela avisar "Preparando uma história nova…".
public interface IEstadoDaReserva
{
    /// Verdadeiro se a reposição do tema para o usuário está na fila, sendo atendida ou esperando um
    /// reagendamento (geração indisponível). Falso com a reserva desligada ou depois que ela desistiu.
    bool EstaPreparando(int usuarioId, string codigoDoTema);
}
