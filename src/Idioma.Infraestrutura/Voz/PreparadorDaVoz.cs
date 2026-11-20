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
    /// Tempo total máximo para o download inteiro do modelo (dezenas de MB, rede lenta incluída).
    /// Não é 'const'/'readonly' para os testes poderem encurtar e simular o estouro sem esperar.
    internal static TimeSpan TimeoutTotalDoDownload = TimeSpan.FromMinutes(30);

    /// Aborta o download se ficar esse tempo sem receber nenhum byte novo (conexão travada).
    internal static TimeSpan TimeoutSemProgresso = TimeSpan.FromMinutes(2);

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

        var caminho = configuracao.ResolverCaminhoDoModelo();
        try
        {
            if (!File.Exists(caminho))
            {
                await BaixarModelo(configuracao.UrlDoModelo, caminho, cancelamento);
            }

            log.LogInformation("Carregando o modelo de voz de {Caminho}...", caminho);
            var cronometro = Stopwatch.StartNew();
            try
            {
                await Task.Run(() => gerador.Carregar(caminho), cancelamento);
            }
            catch (Exception erro) when (erro is not OperationCanceledException)
            {
                log.LogError(erro,
                    "Não foi possível carregar o modelo de voz de {Caminho}; apague o arquivo para forçar um novo download na próxima vez. As falas usam a voz do navegador.",
                    caminho);
                return;
            }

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

    internal async Task BaixarModelo(string url, string caminho, CancellationToken cancelamento)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new InvalidOperationException($"O modelo não existe em '{caminho}' e Voz:UrlDoModelo está vazio.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        var temporario = caminho + ".baixando";
        log.LogInformation("Baixando o modelo de voz de {Url} para {Caminho}...", url, caminho);

        using var http = new HttpClient { Timeout = TimeoutTotalDoDownload };
        using var semProgresso = new CancellationTokenSource(TimeoutSemProgresso);
        using var vinculado = CancellationTokenSource.CreateLinkedTokenSource(cancelamento, semProgresso.Token);

        try
        {
            using var resposta = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, vinculado.Token);
            resposta.EnsureSuccessStatusCode();
            var total = resposta.Content.Headers.ContentLength;

            await using var origem = await resposta.Content.ReadAsStreamAsync(vinculado.Token);
            await CopiarComRelogioDeInatividade(origem, temporario, total, semProgresso, vinculado.Token);
        }
        catch (OperationCanceledException) when (semProgresso.IsCancellationRequested && !cancelamento.IsCancellationRequested)
        {
            File.Delete(temporario);
            throw new IOException($"Download do modelo de voz interrompido: mais de {TimeoutSemProgresso.TotalMinutes:F0} min sem receber dados.");
        }
        catch
        {
            // Falha (inclusive a API parando): não deixa um .baixando incompleto para trás.
            File.Delete(temporario);
            throw;
        }

        File.Move(temporario, caminho, overwrite: true);
        log.LogInformation("Modelo de voz baixado.");
    }

    /// Copia o fluxo para o arquivo temporário, reiniciando o relógio de inatividade (passado em
    /// <paramref name="semProgresso"/>) a cada byte recebido. Lança se o total declarado pela
    /// resposta não bater com o que realmente chegou (conexão fechada no meio do download).
    /// Separado de <see cref="BaixarModelo"/> para os testes simularem o fluxo sem rede real.
    internal async Task CopiarComRelogioDeInatividade(Stream origem, string temporario, long? total, CancellationTokenSource semProgresso, CancellationToken cancelamento)
    {
        await using var destino = File.Create(temporario);
        var buffer = new byte[81_920];
        long baixados = 0;
        var proximoAviso = 10;
        int lidos;
        while ((lidos = await origem.ReadAsync(buffer, cancelamento)) > 0)
        {
            semProgresso.CancelAfter(TimeoutSemProgresso); // chegou byte novo: reinicia o relógio de inatividade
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
}
