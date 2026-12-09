using System.Threading.Channels;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Usuarios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Idioma.Infraestrutura.Reserva;

/// Um pedido de reposição: a reserva de um tema para um usuário.
public sealed record PedidoDeReserva(int UsuarioId, string CodigoDoTema);

/// Fila em memória da reserva (spec §4.3): atende um pedido por vez, na ordem, cada um num escopo de DI
/// próprio, chamando `ReporReserva`. Um pedido igual a outro ainda pendente é ignorado.
/// Ao subir, pede a reposição dos lugares do nível atual de cada usuário com conta (a fila não sobrevive a um
/// reinício; é reconstruída assim).
/// `GeracaoIndisponivel` (cota, rede, sem chave) reagenda o pedido com espera crescente (1, 5 e 15 min) e depois
/// desiste até o próximo gatilho; outras falhas são logadas e a fila segue.
/// Também responde `IEstadoDaReserva`: um tema está "em preparo" enquanto o pedido está na fila, sendo
/// atendido ou esperando um reagendamento.
public sealed class ServicoDeReserva(
    IServiceScopeFactory escopos,
    IOptions<OpcoesDaReserva> opcoes,
    TimeProvider relogio,
    ILogger<ServicoDeReserva> log) : BackgroundService, IFilaDeReserva, IEstadoDaReserva
{
    public static readonly IReadOnlyList<TimeSpan> EsperasAposIndisponivel =
        [TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(15)];

    private readonly Channel<PedidoDeReserva> fila = Channel.CreateUnbounded<PedidoDeReserva>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Lock trava = new();
    private readonly HashSet<PedidoDeReserva> pendentes = [];
    private readonly Dictionary<PedidoDeReserva, int> indisponiveisSeguidas = [];
    private readonly HashSet<PedidoDeReserva> aguardandoReagendamento = [];
    private PedidoDeReserva? emAndamento;

    public bool EstaPreparando(int usuarioId, string codigoDoTema)
    {
        if (!opcoes.Value.Habilitada)
        {
            return false;
        }

        var pedido = new PedidoDeReserva(usuarioId, codigoDoTema);
        lock (trava)
        {
            return pendentes.Contains(pedido) || aguardandoReagendamento.Contains(pedido) || emAndamento == pedido;
        }
    }

    /// Gatilho externo (tentativa registrada, subida da API): zera a contagem de reagendamentos do pedido.
    public void Enfileirar(int usuarioId, string codigoDoTema)
    {
        if (!opcoes.Value.Habilitada)
        {
            return;
        }

        var pedido = new PedidoDeReserva(usuarioId, codigoDoTema);
        lock (trava)
        {
            indisponiveisSeguidas.Remove(pedido);
        }

        Colocar(pedido);
    }

    /// Os lugares do nível atual do usuário que passam pelo filtro `Reserva:Temas` (`OpcoesDaReserva.TemasParaRepor`),
    /// na ordem; ao criar a conta, ao entrar, ao subir de nível e ao subir a API.
    public void EnfileirarTemas(int usuarioId, IReadOnlyList<string> codigosDosTemas)
    {
        foreach (var tema in opcoes.Value.TemasParaRepor(codigosDosTemas))
        {
            Enfileirar(usuarioId, tema);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken cancelamento)
    {
        // Libera a subida da API: todo o trabalho segue fora do caminho de inicialização.
        await Task.Yield();

        var configuracao = opcoes.Value;
        if (!configuracao.Habilitada)
        {
            log.LogInformation("Reserva desabilitada (Reserva:Habilitada = false); nenhuma história é gerada em segundo plano.");
            return;
        }

        log.LogInformation("Reserva: repondo os lugares do nível atual de cada usuário com conta (filtro: {Filtro}) daqui a {Segundos:F0} s.",
            configuracao.Temas.Count == 0 ? "nenhum" : string.Join(", ", configuracao.Temas), configuracao.AtrasoAoIniciar.TotalSeconds);

        try
        {
            await Task.Delay(configuracao.AtrasoAoIniciar, relogio, cancelamento);
            await ReporUsuariosComConta(cancelamento);
            await foreach (var pedido in fila.Reader.ReadAllAsync(cancelamento))
            {
                lock (trava)
                {
                    // Sai dos pendentes ao começar: um gatilho durante a reposição volta a entrar na fila.
                    pendentes.Remove(pedido);
                    emAndamento = pedido;
                }

                try
                {
                    await Atender(pedido, cancelamento);
                }
                finally
                {
                    lock (trava)
                    {
                        emAndamento = null;
                    }
                }
            }
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
            // A API está parando; os temas configurados são repostos na próxima subida.
        }
    }

    /// Lido depois da espera inicial (o banco já subiu). Uma falha aqui só é logada: os pedidos das
    /// tentativas e das entradas continuam sendo atendidos.
    private async Task ReporUsuariosComConta(CancellationToken cancelamento)
    {
        var temasDosUsuarios = new List<(int UsuarioId, IReadOnlyList<string> Temas)>();
        try
        {
            await using var escopo = escopos.CreateAsyncScope();
            var repositorio = escopo.ServiceProvider.GetRequiredService<IRepositorioDeUsuarios>();
            foreach (var usuarioId in await repositorio.ListarIdsComConta(cancelamento))
            {
                temasDosUsuarios.Add((usuarioId, await repositorio.ListarTemasDoNivelAtual(usuarioId, cancelamento)));
            }
        }
        catch (Exception erro) when (erro is not OperationCanceledException)
        {
            log.LogError(erro, "Reserva: não foi possível ler os usuários com conta; nada é reposto ao subir.");
            return;
        }

        foreach (var (usuarioId, temas) in temasDosUsuarios)
        {
            EnfileirarTemas(usuarioId, temas);
        }

        log.LogInformation("Reserva: {Quantidade} usuário(s) com conta na fila de reposição.", temasDosUsuarios.Count);
    }

    private void Colocar(PedidoDeReserva pedido)
    {
        lock (trava)
        {
            if (!pendentes.Add(pedido))
            {
                return;
            }
        }

        fila.Writer.TryWrite(pedido);
    }

    private async Task Atender(PedidoDeReserva pedido, CancellationToken cancelamento)
    {
        var inicio = relogio.GetTimestamp();
        try
        {
            await using var escopo = escopos.CreateAsyncScope();
            var reporReserva = escopo.ServiceProvider.GetRequiredService<ReporReserva>();
            var resultado = await reporReserva.Executar(pedido.UsuarioId, pedido.CodigoDoTema, cancelamento);
            lock (trava)
            {
                indisponiveisSeguidas.Remove(pedido);
            }

            log.LogInformation(
                "Reserva de '{Tema}' (usuário {UsuarioId}): {Situacao}, história {HistoriaId}, em {Segundos:F1} s; áudios prontos {AudiosPreparados}, pendentes {AudiosPendentes}.",
                pedido.CodigoDoTema, pedido.UsuarioId, resultado.Situacao, resultado.HistoriaId,
                relogio.GetElapsedTime(inicio).TotalSeconds, resultado.AudiosPreparados, resultado.AudiosPendentes);
        }
        catch (GeracaoIndisponivel erro)
        {
            Reagendar(pedido, erro, cancelamento);
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception erro)
        {
            log.LogError(erro, "Reserva de '{Tema}' (usuário {UsuarioId}) falhou; a fila segue.", pedido.CodigoDoTema, pedido.UsuarioId);
        }
    }

    private void Reagendar(PedidoDeReserva pedido, GeracaoIndisponivel erro, CancellationToken cancelamento)
    {
        int falhas;
        lock (trava)
        {
            falhas = indisponiveisSeguidas.GetValueOrDefault(pedido) + 1;
            if (falhas > EsperasAposIndisponivel.Count)
            {
                indisponiveisSeguidas.Remove(pedido);
            }
            else
            {
                indisponiveisSeguidas[pedido] = falhas;
            }
        }

        if (falhas > EsperasAposIndisponivel.Count)
        {
            log.LogWarning("Reserva de '{Tema}' (usuário {UsuarioId}): geração indisponível ({Erro}); desistindo até o próximo gatilho.",
                pedido.CodigoDoTema, pedido.UsuarioId, erro.Message);
            return;
        }

        var espera = EsperasAposIndisponivel[falhas - 1];
        log.LogWarning("Reserva de '{Tema}' (usuário {UsuarioId}): geração indisponível ({Erro}); nova tentativa em {Minutos:F0} min.",
            pedido.CodigoDoTema, pedido.UsuarioId, erro.Message, espera.TotalMinutes);
        lock (trava)
        {
            aguardandoReagendamento.Add(pedido);
        }

        _ = ColocarDepois(pedido, espera, cancelamento);
    }

    /// Não passa por `Enfileirar`: o reagendamento não zera a contagem de falhas.
    private async Task ColocarDepois(PedidoDeReserva pedido, TimeSpan espera, CancellationToken cancelamento)
    {
        try
        {
            await Task.Delay(espera, relogio, cancelamento);
            Colocar(pedido);
        }
        catch (OperationCanceledException)
        {
            // A API parou antes da hora: o pedido é refeito na próxima subida.
        }
        finally
        {
            // Já voltou para os pendentes (ou a API parou): não está mais só esperando.
            lock (trava)
            {
                aguardandoReagendamento.Remove(pedido);
            }
        }
    }
}
