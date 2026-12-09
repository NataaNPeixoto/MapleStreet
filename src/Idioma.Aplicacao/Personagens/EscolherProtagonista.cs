using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Personagens;

/// Escolhe (depois do cadastro) ou troca (pelo menu da conta) o protagonista do usuário (ADR 021). O progresso é da conta
/// e não muda. Ao trocar, as histórias geradas prontas do outro protagonista são descartadas e a reserva dos lugares do
/// nível atual é pedida de novo, já para o protagonista novo. Escolher o mesmo só tira a pendência da escolha.
public sealed class EscolherProtagonista(
    IRepositorioDePersonagens personagens,
    IRepositorioDeUsuarios usuarios,
    IRepositorioDeHistorias historias,
    IFilaDeReserva filaDeReserva)
{
    /// Lança `ErroDeValidacao` se o código não for de um protagonista. Falso se o usuário não existir.
    public async Task<bool> Executar(int usuarioId, string? codigo, CancellationToken cancelamento = default)
    {
        var pedido = codigo?.Trim() ?? "";
        var protagonistas = await personagens.ListarProtagonistas(cancelamento);
        var escolhido = protagonistas.FirstOrDefault(p => string.Equals(p.Codigo, pedido, StringComparison.OrdinalIgnoreCase))
                        ?? throw new ErroDeValidacao(
                            $"'{pedido}' não é um protagonista; escolha {string.Join(" ou ", protagonistas.Select(p => p.Codigo))}.");

        var usuario = await usuarios.ObterComNivelAtual(usuarioId, cancelamento);
        if (usuario is null)
        {
            return false;
        }

        var anterior = usuario.ProtagonistaId;
        await usuarios.MudarProtagonista(usuarioId, escolhido.Id, cancelamento);
        var descartadas = await historias.DescartarGeradasProntasDeOutroProtagonista(usuarioId, escolhido.Id, cancelamento);
        if (anterior != escolhido.Id || descartadas > 0)
        {
            filaDeReserva.EnfileirarTemas(usuarioId, await usuarios.ListarTemasDoNivelAtual(usuarioId, cancelamento));
        }

        return true;
    }
}
