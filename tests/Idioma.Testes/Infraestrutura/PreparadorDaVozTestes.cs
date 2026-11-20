using System.Reflection;
using Idioma.Infraestrutura.Voz;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Idioma.Testes.Infraestrutura;

/// Testes do preparador do modelo de voz. Nunca baixa nem carrega o modelo real: o download é
/// simulado com fluxos em memória (sem rede) e a falha de carregamento usa um arquivo inválido.
public sealed class PreparadorDaVozTestes : IDisposable
{
    private readonly string pasta = Path.Combine(Path.GetTempPath(), "IdiomaTestes-voz-" + Guid.NewGuid().ToString("N"));
    private readonly TimeSpan timeoutSemProgressoOriginal = PreparadorDaVoz.TimeoutSemProgresso;

    public void Dispose()
    {
        PreparadorDaVoz.TimeoutSemProgresso = timeoutSemProgressoOriginal;
        if (Directory.Exists(pasta))
        {
            Directory.Delete(pasta, recursive: true);
        }
    }

    [Fact]
    public async Task Fluxo_mais_curto_que_o_total_declarado_lanca_e_nao_deixa_baixando()
    {
        var preparador = CriarPreparador(out _);
        var temporario = CaminhoTemporario();
        using var origem = new MemoryStream([1, 2, 3, 4, 5]);
        using var semProgresso = new CancellationTokenSource(TimeSpan.FromMinutes(2));

        var erro = await Assert.ThrowsAsync<IOException>(
            () => preparador.CopiarComRelogioDeInatividade(origem, temporario, total: 1000, semProgresso, CancellationToken.None));

        Assert.Contains("incompleto", erro.Message);
        Assert.Contains("5", erro.Message);
        Assert.Contains("1000", erro.Message);
    }

    [Fact]
    public async Task Fluxo_do_tamanho_declarado_nao_lanca()
    {
        var preparador = CriarPreparador(out _);
        var temporario = CaminhoTemporario();
        using var origem = new MemoryStream([1, 2, 3, 4, 5]);
        using var semProgresso = new CancellationTokenSource(TimeSpan.FromMinutes(2));

        await preparador.CopiarComRelogioDeInatividade(origem, temporario, total: 5, semProgresso, CancellationToken.None);

        Assert.Equal(new byte[] { 1, 2, 3, 4, 5 }, await File.ReadAllBytesAsync(temporario));
    }

    [Fact]
    public async Task Sem_total_declarado_nao_lanca_mesmo_que_o_fluxo_termine_cedo()
    {
        var preparador = CriarPreparador(out _);
        var temporario = CaminhoTemporario();
        using var origem = new MemoryStream([1, 2, 3]);
        using var semProgresso = new CancellationTokenSource(TimeSpan.FromMinutes(2));

        await preparador.CopiarComRelogioDeInatividade(origem, temporario, total: null, semProgresso, CancellationToken.None);

        Assert.Equal(new byte[] { 1, 2, 3 }, await File.ReadAllBytesAsync(temporario));
    }

    [Fact]
    public async Task Fluxo_travado_estoura_o_relogio_de_inatividade()
    {
        // Encurta a inatividade para o teste não esperar os 2 min reais de produção.
        PreparadorDaVoz.TimeoutSemProgresso = TimeSpan.FromMilliseconds(100);
        var preparador = CriarPreparador(out _);
        var temporario = CaminhoTemporario();
        using var origem = new FluxoTravadoAposPrimeiroByte();
        using var semProgresso = new CancellationTokenSource(PreparadorDaVoz.TimeoutSemProgresso);

        // Em produção o token passado ao fluxo é o vinculado (externo + semProgresso): aqui, como
        // não há cancelamento externo, é só o do semProgresso mesmo (é ele quem deve estourar).
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => preparador.CopiarComRelogioDeInatividade(origem, temporario, total: 1_000_000, semProgresso, semProgresso.Token));

        Assert.True(semProgresso.IsCancellationRequested);
    }

    [Fact]
    public async Task Baixar_modelo_com_url_vazia_nao_cria_baixando()
    {
        var preparador = CriarPreparador(out _);
        var caminho = Path.Combine(pasta, "modelo.onnx");

        await Assert.ThrowsAsync<InvalidOperationException>(() => preparador.BaixarModelo("", caminho, CancellationToken.None));

        Assert.False(File.Exists(caminho + ".baixando"));
    }

    [Fact]
    public async Task Falha_ao_carregar_o_modelo_loga_o_caminho_e_a_dica_de_apagar()
    {
        Directory.CreateDirectory(pasta);
        var caminhoInvalido = Path.Combine(pasta, "modelo-invalido.onnx");
        await File.WriteAllTextAsync(caminhoInvalido, "isto não é um modelo ONNX válido");
        var preparador = CriarPreparador(out var log, caminhoDoModelo: caminhoInvalido);

        await ExecutarExecuteAsync(preparador, CancellationToken.None);

        var erro = Assert.Single(log.Registros, r => r.Nivel == LogLevel.Error);
        Assert.Contains(caminhoInvalido, erro.Mensagem);
        Assert.Contains("apague", erro.Mensagem, StringComparison.OrdinalIgnoreCase);
    }

    private PreparadorDaVoz CriarPreparador(out LoggerFalso log, string? caminhoDoModelo = null)
    {
        log = new LoggerFalso();
        var opcoes = Options.Create(new OpcoesDaVoz { Habilitada = true, CaminhoDoModelo = caminhoDoModelo ?? "" });
        return new PreparadorDaVoz(new GeradorDeVozKokoro(), opcoes, log);
    }

    private string CaminhoTemporario()
    {
        Directory.CreateDirectory(pasta);
        return Path.Combine(pasta, Guid.NewGuid().ToString("N") + ".baixando");
    }

    private static Task ExecutarExecuteAsync(PreparadorDaVoz preparador, CancellationToken cancelamento)
    {
        var metodo = typeof(PreparadorDaVoz).GetMethod("ExecuteAsync", BindingFlags.NonPublic | BindingFlags.Instance)!;
        return (Task)metodo.Invoke(preparador, [cancelamento])!;
    }

    /// Devolve alguns bytes na primeira leitura e depois nunca mais completa (até ser cancelado):
    /// simula uma conexão que parou de mandar dados.
    private sealed class FluxoTravadoAposPrimeiroByte : Stream
    {
        private bool primeiraLeitura = true;

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (primeiraLeitura)
            {
                primeiraLeitura = false;
                buffer.Span[0] = 1;
                return 1;
            }

            await Task.Delay(Timeout.Infinite, cancellationToken);
            return 0;
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    private sealed class LoggerFalso : ILogger<PreparadorDaVoz>
    {
        public List<(LogLevel Nivel, string Mensagem, Exception? Excecao)> Registros { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Registros.Add((logLevel, formatter(state, exception), exception));
    }
}
