namespace Idioma.Aplicacao.Geracao;

public interface IGeradorDeHistorias
{
    /// Devolve o JSON da história (schema da spec §7.2). Lança `GeracaoIndisponivel` se o serviço não responder.
    Task<string> Gerar(PedidoDeGeracao pedido, CancellationToken cancelamento);
}
