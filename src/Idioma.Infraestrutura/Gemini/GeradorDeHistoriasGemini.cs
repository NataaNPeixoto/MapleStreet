using Idioma.Aplicacao.Geracao;

namespace Idioma.Infraestrutura.Gemini;

/// Pede ao Gemini uma história no schema da spec §7.2. Temperatura alta: queremos variedade.
public sealed class GeradorDeHistoriasGemini(ClienteGemini cliente) : IGeradorDeHistorias
{
    public const double Temperatura = 0.9;

    public Task<string> Gerar(PedidoDeGeracao pedido, CancellationToken cancelamento)
        => cliente.GerarJson(
            MontadorDoPrompt.InstrucaoDoGerador(pedido),
            MontadorDoPrompt.PedidoDoGerador(pedido),
            SchemaDaHistoria.Montar(pedido.Participantes.Select(p => p.Codigo).ToList()),
            Temperatura,
            cancelamento);
}
