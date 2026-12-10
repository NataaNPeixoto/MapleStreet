using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Globalization;
using Idioma.Aplicacao.Audios;
using Idioma.Infraestrutura.Audios;
using KokoroSharp;
using KokoroSharp.Core;
using KokoroSharp.Processing;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace Idioma.Infraestrutura.Voz;

/// Sintetiza fala com o Kokoro-82M (variante "timestamped", que devolve também a duração de cada fonema).
/// Chama o modelo direto pelo ONNX Runtime, reaproveitando as peças públicas do KokoroSharp
/// (fonemização Misaki, vozes, conversão de durações em tempos e corte de silêncio): o
/// KokoroWavSynthesizer da biblioteca não aceita esse modelo (entradas/saídas com outros nomes).
public sealed class GeradorDeVozKokoro : IGeradorDeVoz, IDisposable
{
    public const int TaxaDeAmostragem = 24_000;

    /// Limite de fonemas por inferência do Kokoro (o mesmo da biblioteca).
    private const int MaximoDeTokens = 510;

    /// Token do '.', usado no lugar de símbolos desconhecidos (como a biblioteca faz).
    private const long TokenDoPonto = 4;

    private readonly SemaphoreSlim umaPorVez = new(1, 1);
    private InferenceSession? sessao;
    private volatile bool pronto;

    public bool Pronto => pronto;

    /// Carrega as vozes e o modelo. Lança se o modelo não tiver a saída "durations".
    public void Carregar(string caminhoDoModelo)
    {
        if (KokoroVoiceManager.Voices.Count == 0)
        {
            KokoroVoiceManager.LoadVoicesFromPath(Path.Combine(AppContext.BaseDirectory, "voices"));
        }

        var opcoes = new SessionOptions
        {
            IntraOpNumThreads = Environment.ProcessorCount,
            InterOpNumThreads = 1,
            EnableMemoryPattern = true
        };
        var novaSessao = new InferenceSession(caminhoDoModelo, opcoes);
        foreach (var saida in new[] { "waveform", "durations" })
        {
            if (!novaSessao.OutputMetadata.ContainsKey(saida))
            {
                novaSessao.Dispose();
                throw new InvalidOperationException(
                    $"O modelo '{caminhoDoModelo}' não tem a saída '{saida}'; use a variante Kokoro-82M-v1.0-ONNX-timestamped.");
            }
        }

        Interlocked.Exchange(ref sessao, novaSessao)?.Dispose();
        pronto = true;
    }

    public async Task<VozGerada> Gerar(string texto, string voz, double velocidade, CancellationToken cancelamento)
    {
        var sessaoAtual = pronto ? sessao! : throw new VozIndisponivel();
        var estilo = ObterVoz(voz);

        await umaPorVez.WaitAsync(cancelamento);
        try
        {
            return await Task.Run(() => Sintetizar(sessaoAtual, texto, estilo, (float)velocidade, cancelamento), cancelamento);
        }
        finally
        {
            umaPorVez.Release();
        }
    }

    public void Dispose()
    {
        pronto = false;
        sessao?.Dispose();
        umaPorVez.Dispose();
    }

    /// Uma voz do Kokoro pelo nome (`am_michael`) ou uma mistura de vozes (`am_fenrir+am_puck`, pesos iguais; ou
    /// `am_fenrir*0.6+am_puck*0.4`), feita com `KokoroVoiceManager.Mix` (média ponderada dos vetores de estilo; os pesos
    /// são normalizados para somar 1). Cada mistura é montada uma vez e guardada (ADR 021).
    /// Lança <see cref="TextoOuVozInvalidos"/> (nunca <see cref="ArgumentException"/>) para não derrubar a API com 500.
    internal static KokoroVoice ObterVoz(string nome)
        => nome.Contains('+') ? Misturas.GetOrAdd(nome.Trim(), Misturar) : ObterVozSimples(nome);

    private static readonly ConcurrentDictionary<string, KokoroVoice> Misturas = new(StringComparer.OrdinalIgnoreCase);

    private static KokoroVoice ObterVozSimples(string nome)
        => KokoroVoiceManager.Voices.FirstOrDefault(v => v.Name.Equals(nome.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new TextoOuVozInvalidos($"A voz '{nome}' não existe no Kokoro.");

    private static KokoroVoice Misturar(string nome)
    {
        var partes = nome.Split('+', StringSplitOptions.TrimEntries).Select(parte =>
        {
            var pedacos = parte.Split('*', StringSplitOptions.TrimEntries);
            if (pedacos.Length > 2 || pedacos[0].Length == 0)
            {
                throw new TextoOuVozInvalidos($"A mistura de vozes '{nome}' é inválida (use 'voz1+voz2' ou 'voz1*0.6+voz2*0.4').");
            }

            var peso = 1f;
            if (pedacos.Length == 2
                && (!float.TryParse(pedacos[1], NumberStyles.Float, CultureInfo.InvariantCulture, out peso) || !float.IsFinite(peso) || peso <= 0))
            {
                throw new TextoOuVozInvalidos($"O peso '{pedacos[1]}' da mistura de vozes '{nome}' precisa ser um número maior que zero.");
            }

            return (Voz: ObterVozSimples(pedacos[0]), Peso: peso);
        }).ToList();

        var total = partes.Sum(parte => parte.Peso);
        var mistura = KokoroVoiceManager.Mix([.. partes.Select(parte => (parte.Voz, parte.Peso / total))]);
        return new KokoroVoice { Name = nome, Features = mistura.Features };
    }

    /// Tokeniza o texto para o fonemizador (MisakiSharp). Lança <see cref="TextoOuVozInvalidos"/>
    /// quando o texto não pode ser processado (ex.: só emoji, o MisakiSharp lança ArgumentException)
    /// ou quando não sobra nenhum fonema reconhecido (ex.: só ideogramas) — nos dois casos não há
    /// som para gerar, então não faz sentido chamar o modelo.
    internal static int[] Tokenizar(string texto)
    {
        int[] tokens;
        try
        {
            tokens = Tokenizer.Tokenize(texto.Trim(), "en-us");
        }
        catch (ArgumentException erro)
        {
            throw new TextoOuVozInvalidos($"O texto não pôde ser transformado em fala: {erro.Message}");
        }

        if (tokens.Length > MaximoDeTokens)
        {
            Array.Resize(ref tokens, MaximoDeTokens);
        }

        if (tokens.Length == 0)
        {
            throw new TextoOuVozInvalidos("O texto não tem nenhum som que o Kokoro reconheça.");
        }

        return tokens;
    }

    private static VozGerada Sintetizar(InferenceSession sessao, string texto, KokoroVoice voz, float velocidade, CancellationToken cancelamento)
    {
        var tokens = Tokenizar(texto);
        var quantidade = tokens.Length;

        // <início>{tokens}<fim>: as pontas ficam com 0 (<pad>), como no KokoroModel da biblioteca.
        var entrada = new long[quantidade + 2];
        for (var i = 0; i < quantidade; i++)
        {
            entrada[i + 1] = tokens[i] >= 0 ? tokens[i] : TokenDoPonto;
        }

        // O estilo da voz depende do tamanho da frase: linha (quantidade - 1) da matriz da voz.
        var dimensoes = voz.Features.GetLength(2);
        var estilo = new DenseTensor<float>([1, dimensoes]);
        for (var j = 0; j < dimensoes; j++)
        {
            estilo[0, j] = voz.Features[quantidade - 1, 0, j];
        }

        var entradas = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor("input_ids", new DenseTensor<long>(entrada, [1, quantidade + 2])),
            NamedOnnxValue.CreateFromTensor("style", estilo),
            NamedOnnxValue.CreateFromTensor("speed", new DenseTensor<float>(new[] { velocidade }, [1]))
        };

        float[] amostras;
        int[] duracoes;
        using (var opcoesDeExecucao = new RunOptions())
        using (cancelamento.Register(() => opcoesDeExecucao.Terminate = true))
        {
            try
            {
                using var resultados = sessao.Run(entradas, sessao.OutputNames, opcoesDeExecucao);
                amostras = resultados.First(r => r.Name == "waveform").AsTensor<float>().ToArray();
                duracoes = LerDuracoes(resultados.First(r => r.Name == "durations"));
            }
            catch (OnnxRuntimeException) when (cancelamento.IsCancellationRequested)
            {
                throw new OperationCanceledException(cancelamento);
            }
        }

        // O modelo fp16 devolve, para algumas frases, um waveform todo NaN (virava um WAV de zeros,
        // tocando mudo). Repetir não adianta (a saída é determinística): falha só esta fala.
        if (!VerificacaoDeAudio.AmostrasAudiveis(amostras))
        {
            throw new VozFalhouNoTexto($"O modelo de voz devolveu um áudio mudo para \"{texto}\" (voz {voz.Name}, velocidade {velocidade:0.00}).");
        }

        var tempos = PhonemeTimestamp.FromModelOutput(tokens, duracoes, amostras.Length) ?? [];

        // Corta o silêncio das pontas e desloca os tempos pelo que saiu do começo (como a biblioteca faz).
        var aparadas = KokoroPlayback.PostProcessSamples(amostras, out var cortadasDoInicio);
        var duracao = aparadas.Length / (double)TaxaDeAmostragem;
        var corte = cortadasDoInicio / (double)TaxaDeAmostragem;

        // O modelo estima durações que passam do fim real do áudio: limita cada fonema à duração.
        var fonemas = new List<Fonema>(tempos.Length);
        foreach (var tempo in tempos)
        {
            var inicio = Math.Max(0, tempo.StartSecond - corte);
            if (inicio >= duracao)
            {
                continue;
            }

            var fim = Math.Min(Math.Max(inicio, tempo.EndSecond - corte), duracao);
            fonemas.Add(new Fonema(tempo.Phoneme.ToString(), Arredondar(inicio), Arredondar(fim)));
        }

        return new VozGerada(MontarWav(aparadas), Arredondar(duracao), fonemas);
    }

    /// A saída "durations" vem como float nos modelos timestamped (e como long no modelo comum).
    private static int[] LerDuracoes(DisposableNamedOnnxValue saida) => saida.Value switch
    {
        Tensor<float> valores => valores.Select(v => (int)MathF.Round(v)).ToArray(),
        Tensor<long> valores => valores.Select(v => (int)v).ToArray(),
        Tensor<int> valores => valores.ToArray(),
        _ => throw new InvalidOperationException($"Tipo inesperado na saída 'durations': {saida.ElementType}.")
    };

    private static double Arredondar(double segundos) => Math.Round(segundos, 3);

    /// WAV PCM 16 bits mono 24 kHz (cabeçalho RIFF de 44 bytes + amostras, com saturação em ±1).
    private static byte[] MontarWav(float[] amostras)
    {
        var bytesDeDados = amostras.Length * 2;
        var wav = new byte[44 + bytesDeDados];
        var cabecalho = wav.AsSpan();
        "RIFF"u8.CopyTo(cabecalho);
        BinaryPrimitives.WriteInt32LittleEndian(cabecalho[4..], 36 + bytesDeDados);
        "WAVE"u8.CopyTo(cabecalho[8..]);
        "fmt "u8.CopyTo(cabecalho[12..]);
        BinaryPrimitives.WriteInt32LittleEndian(cabecalho[16..], 16);
        BinaryPrimitives.WriteInt16LittleEndian(cabecalho[20..], 1);
        BinaryPrimitives.WriteInt16LittleEndian(cabecalho[22..], 1);
        BinaryPrimitives.WriteInt32LittleEndian(cabecalho[24..], TaxaDeAmostragem);
        BinaryPrimitives.WriteInt32LittleEndian(cabecalho[28..], TaxaDeAmostragem * 2);
        BinaryPrimitives.WriteInt16LittleEndian(cabecalho[32..], 2);
        BinaryPrimitives.WriteInt16LittleEndian(cabecalho[34..], 16);
        "data"u8.CopyTo(cabecalho[36..]);
        BinaryPrimitives.WriteInt32LittleEndian(cabecalho[40..], bytesDeDados);

        for (var i = 0; i < amostras.Length; i++)
        {
            var valor = (short)Math.Round(Math.Clamp(amostras[i], -1f, 1f) * short.MaxValue);
            BinaryPrimitives.WriteInt16LittleEndian(cabecalho[(44 + i * 2)..], valor);
        }

        return wav;
    }
}
