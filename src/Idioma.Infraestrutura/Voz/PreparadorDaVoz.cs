using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Idioma.Infraestrutura.Voz;

/// Ao subir a API, baixa o modelo do Kokoro (só na primeira vez) e o carrega, em segundo plano.
/// Enquanto isso o gerador fica "não pronto" e a API responde 503 (o front usa a voz do navegador).
/// Falhas são logadas e não derrubam a API.
public sealed class PreparadorDaVoz(
    GeradorDeVozKokoro gerador,
    IOptions<OpcoesDaVoz> opcoes,
    ILogger<PreparadorDaVoz> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancelamento)
    {
        // Libera o startup imediatamente: todo o trabalho segue fora do caminho de inicialização.
        await Task.Yield();

        var configuracao = opcoes.Value;
        if (!configuracao.Habilitada)
        {
            log.LogInformation("Voz desabilitada (Voz:Habilitada = false); as falas usam a voz do navegador.");
            return;
        }

        try
        {
            var caminho = configuracao.ResolverCaminhoDoModelo();
            if (!File.Exists(caminho))
            {
                await BaixarModelo(configuracao.UrlDoModelo, caminho, cancelamento);
            }

            log.LogInformation("Carregando o modelo de voz de {Caminho}...", caminho);
            var cronometro = Stopwatch.StartNew();
            await Task.Run(() => gerador.Carregar(caminho), cancelamento);
            log.LogInformation("Voz pronta (modelo carregado em {Segundos:F1} s).", cronometro.Elapsed.TotalSeconds);
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
            // A API está parando.
        }
        catch (Exception erro)
        {
            log.LogError(erro, "Não foi possível preparar a voz; as falas usam a voz do navegador.");
        }
    }

    private async Task BaixarModelo(string url, string caminho, CancellationToken cancelamento)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new InvalidOperationException($"O modelo não existe em '{caminho}' e Voz:UrlDoModelo está vazio.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        var temporario = caminho + ".baixando";
        log.LogInformation("Baixando o modelo de voz de {Url} para {Caminho}...", url, caminho);

        using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        using var resposta = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancelamento);
        resposta.EnsureSuccessStatusCode();
        var total = resposta.Content.Headers.ContentLength;

        await using (var origem = await resposta.Content.ReadAsStreamAsync(cancelamento))
        await using (var destino = File.Create(temporario))
        {
            var buffer = new byte[81_920];
            long baixados = 0;
            var proximoAviso = 10;
            int lidos;
            while ((lidos = await origem.ReadAsync(buffer, cancelamento)) > 0)
            {
                await destino.WriteAsync(buffer.AsMemory(0, lidos), cancelamento);
                baixados += lidos;
                if (total > 0 && baixados * 100 / total.Value >= proximoAviso)
                {
                    log.LogInformation("Modelo de voz: {Porcentagem}% baixado ({Megas:F0} MB).", baixados * 100 / total.Value, baixados / 1_048_576.0);
                    proximoAviso = (int)(baixados * 100 / total.Value / 10 + 1) * 10;
                }
            }

            if (total > 0 && baixados != total)
            {
                throw new IOException($"Download incompleto do modelo de voz: {baixados} de {total} bytes.");
            }
        }

        File.Move(temporario, caminho, overwrite: true);
        log.LogInformation("Modelo de voz baixado.");
    }
}
