using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Api;

/// Gerador dos testes de API: nunca chama o Gemini. Devolve as respostas da fila e, com a fila vazia,
/// a história-base do café com outro título (passa no validador e é jogável com as mesmas respostas).
public sealed class GeradorDeHistoriasFalso : IGeradorDeHistorias
{
    public const string TituloPtPadrao = "Outro café na Maple Street";

    private readonly ConcurrentQueue<string> respostas = new();

    /// Se definida, Gerar lança essa exceção (ex. `GeracaoIndisponivel`).
    public Exception? Falha { get; set; }

    public static string JsonPadrao { get; } = CriarJsonPadrao();

    private readonly ConcurrentQueue<PedidoDeGeracao> pedidos = new();

    /// Os pedidos recebidos, na ordem (a coleção "Api" roda um teste por vez).
    public IReadOnlyList<PedidoDeGeracao> Pedidos => pedidos.ToList();

    public void Enfileirar(params string[] jsons)
    {
        foreach (var json in jsons)
        {
            respostas.Enqueue(json);
        }
    }

    /// Volta ao padrão: fila vazia e sem falha. Cada teste chama no início (a fábrica é compartilhada).
    public void Reiniciar()
    {
        respostas.Clear();
        Falha = null;
    }

    public Task<string> Gerar(PedidoDeGeracao pedido, CancellationToken cancelamento)
    {
        pedidos.Enqueue(pedido);
        if (Falha is not null)
        {
            throw Falha;
        }

        return Task.FromResult(respostas.TryDequeue(out var json) ? json : JsonPadrao);
    }

    private static string CriarJsonPadrao()
    {
        var historia = JsonNode.Parse(HistoriaBaseDoCafe.Json)!;
        historia["titulo"] = "Another coffee on Maple Street";
        historia["tituloPt"] = TituloPtPadrao;
        return historia.ToJsonString();
    }
}

/// Revisor dos testes de API: aprova tudo.
public sealed class RevisorDeHistoriasFalso : IRevisorDeHistorias
{
    public Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<ProblemaDeRevisao>>([]);
}
