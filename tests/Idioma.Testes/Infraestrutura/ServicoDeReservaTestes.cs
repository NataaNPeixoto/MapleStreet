using System.Collections.Concurrent;
using Idioma.Aplicacao;
using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Temas;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Idioma.Infraestrutura.Reserva;
using Idioma.Testes.Aplicacao;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace Idioma.Testes.Infraestrutura;

/// O serviço roda de verdade (fila, escopos, `ReporReserva` e `GerarHistoria` reais), com o gerador de
/// histórias, os repositórios e a voz trocados por dublês. As esperas usam um relógio falso.
public sealed class ServicoDeReservaTestes : IAsyncDisposable
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(10);

    private readonly RelogioComTimers relogio = new();
    private readonly GeradorRoteirizado gerador = new();
    private readonly GeracaoFalsa geracao;
    private readonly UsuariosComConta usuarios = new() { Ids = [1] };
    private readonly ServiceProvider provedor;
    private ServicoDeReserva? servico;

    public ServicoDeReservaTestes()
    {
        var trabalho = GerarHistoriaTestes.CriarCafe();
        trabalho.Id = 2;
        trabalho.Codigo = "trabalho";
        trabalho.Nome = "Trabalho";
        DegrausDeTeste.Para(trabalho, primeiroId: 4);
        geracao = new GeracaoFalsa(GerarHistoriaTestes.CriarCafe(), trabalho);

        var servicos = new ServiceCollection();
        servicos.AddSingleton<TimeProvider>(relogio);
        servicos.AdicionarAplicacao();
        servicos.AddLogging();
        servicos.AddSingleton<IRepositorioDeGeracao>(geracao);
        servicos.AddSingleton<IRepositorioDeTemas>(geracao);
        servicos.AddSingleton<IRepositorioDeTentativas>(new TentativasFalsas());
        servicos.AddSingleton<IRepositorioDeHistorias>(new HistoriasDaGeracao(geracao));
        servicos.AddSingleton<IRepositorioDePalavras>(new PalavrasFalsas());
        servicos.AddSingleton<IUnidadeDeTrabalho>(new UnidadeDeTrabalhoFalsa());
        servicos.AddSingleton<IGeradorDeHistorias>(gerador);
        servicos.AddSingleton<IRevisorDeHistorias>(new RevisorFalso());
        servicos.AddSingleton<IGeradorDeVoz>(new VozNaoPronta());
        servicos.AddSingleton<IArmazenamentoDeAudios>(new SemAudios());
        servicos.AddSingleton<IRepositorioDePersonagens>(new PersonagensComVoz());
        servicos.AddSingleton<IRepositorioDeUsuarios>(usuarios);
        provedor = servicos.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    /// `temas` são os lugares do nível atual de cada usuário (lidos do repositório); `filtro` é o `Reserva:Temas`.
    private async Task<ServicoDeReserva> Iniciar(params string[] temas) => await IniciarComFiltro(temas, []);

    private async Task<ServicoDeReserva> IniciarComFiltro(string[] temas, string[] filtro)
    {
        usuarios.TemasDoNivel = temas;
        var opcoes = new OpcoesDaReserva { AtrasoAoIniciar = TimeSpan.Zero, Temas = [.. filtro] };
        servico = new ServicoDeReserva(provedor.GetRequiredService<IServiceScopeFactory>(), Options.Create(opcoes), relogio, NullLogger<ServicoDeReserva>.Instance);
        await servico.StartAsync(CancellationToken.None);
        return servico;
    }

    public async ValueTask DisposeAsync()
    {
        gerador.Liberar();
        if (servico is not null)
        {
            await servico.StopAsync(CancellationToken.None);
            servico.Dispose();
        }

        await provedor.DisposeAsync();
    }

    [Fact]
    public async Task Ao_iniciar_repoe_os_temas_configurados_e_atende_os_pedidos_em_ordem()
    {
        var reserva = await Iniciar("cafe", "trabalho");
        await Esperar(() => geracao.Historias.Count == 2);

        reserva.Enfileirar(1, "cafe");
        await Esperar(() => geracao.Historias.Count == 3);

        Assert.Equal(["Café", "Trabalho", "Café"], gerador.Temas);
        Assert.Equal([1, 2, 1], geracao.Historias.Select(h => h.TemaId));
        Assert.All(geracao.Historias, h => Assert.Equal(1, h.UsuarioId));
    }

    [Fact]
    public async Task Ao_iniciar_repoe_os_temas_de_cada_usuario_com_conta()
    {
        usuarios.Ids = [1, 2];

        await Iniciar("cafe", "trabalho");
        await Esperar(() => geracao.Historias.Count == 4);

        Assert.Equal([(1, 1), (1, 2), (2, 1), (2, 2)], geracao.Historias.Select(h => (h.UsuarioId!.Value, h.TemaId)));
    }

    [Fact]
    public async Task Sem_contas_nao_repoe_nada_ao_iniciar_mas_atende_os_pedidos()
    {
        usuarios.Ids = [];

        var reserva = await Iniciar("cafe");
        await Task.Delay(200);
        Assert.Empty(gerador.Temas);

        reserva.Enfileirar(1, "cafe");
        await Esperar(() => geracao.Historias.Count == 1);
    }

    [Fact]
    public async Task Ao_iniciar_o_filtro_configurado_limita_os_lugares_do_nivel()
    {
        await IniciarComFiltro(["cafe", "trabalho"], ["trabalho", "mercado"]);
        await Esperar(() => geracao.Historias.Count == 1);
        await Task.Delay(200);

        Assert.Equal([2], geracao.Historias.Select(h => h.TemaId));
    }

    [Fact]
    public async Task Enfileirar_os_temas_do_nivel_repoe_cada_um_na_ordem()
    {
        usuarios.Ids = [];
        var reserva = await Iniciar("cafe", "trabalho");

        reserva.EnfileirarTemas(3, ["cafe", "trabalho"]);
        await Esperar(() => geracao.Historias.Count == 2);

        Assert.Equal([(3, 1), (3, 2)], geracao.Historias.Select(h => (h.UsuarioId!.Value, h.TemaId)));
    }

    [Fact]
    public async Task Falha_ao_ler_as_contas_e_logada_e_a_fila_segue()
    {
        usuarios.Falha = new InvalidOperationException("Banco fora do ar.");

        var reserva = await Iniciar("cafe");
        reserva.Enfileirar(2, "cafe");
        await Esperar(() => geracao.Historias.Count == 1);

        Assert.Equal(2, Assert.Single(geracao.Historias).UsuarioId);
    }

    [Fact]
    public async Task Pedido_igual_a_um_pendente_e_ignorado()
    {
        gerador.Segurar();
        var reserva = await Iniciar("cafe");
        await Esperar(() => gerador.Temas.Count == 1);

        reserva.Enfileirar(1, "trabalho");
        reserva.Enfileirar(1, "trabalho");
        reserva.Enfileirar(2, "trabalho");
        reserva.Enfileirar(1, "trabalho");
        gerador.Liberar();
        await Esperar(() => geracao.Historias.Count == 3);
        await Task.Delay(100);

        Assert.Equal(["Café", "Trabalho", "Trabalho"], gerador.Temas);
        Assert.Equal([1, 1, 2], geracao.Historias.Select(h => h.UsuarioId!.Value));
    }

    [Fact]
    public async Task Geracao_indisponivel_reagenda_com_espera_crescente_e_depois_desiste()
    {
        gerador.Falha = new GeracaoIndisponivel("Cota esgotada.");
        await Iniciar("cafe");

        await Esperar(() => gerador.Temas.Count == 1);
        foreach (var (espera, chamadas) in new[] { (1, 2), (5, 3), (15, 4) })
        {
            await Esperar(() => relogio.TimersCriados == chamadas - 1);
            relogio.Advance(TimeSpan.FromMinutes(espera) - TimeSpan.FromSeconds(1));
            await Task.Delay(100);
            Assert.Equal(chamadas - 1, gerador.Temas.Count);

            relogio.Advance(TimeSpan.FromSeconds(1));
            await Esperar(() => gerador.Temas.Count == chamadas);
        }

        relogio.Advance(TimeSpan.FromHours(2));
        await Task.Delay(100);
        Assert.Equal(4, gerador.Temas.Count);
        Assert.Equal(3, relogio.TimersCriados);
        Assert.Empty(geracao.Historias);
    }

    [Fact]
    public async Task Novo_gatilho_zera_a_contagem_de_reagendamentos()
    {
        gerador.Falha = new GeracaoIndisponivel("Cota esgotada.");
        var reserva = await Iniciar("cafe");
        await Esperar(() => relogio.TimersCriados == 1);
        relogio.Advance(TimeSpan.FromMinutes(1));
        await Esperar(() => relogio.TimersCriados == 2);

        reserva.Enfileirar(1, "cafe");
        await Esperar(() => gerador.Temas.Count == 3);
        await Esperar(() => relogio.TimersCriados == 3);

        // Depois do gatilho, a próxima espera volta a ser de 1 minuto (não de 15).
        gerador.Falha = null;
        relogio.Advance(TimeSpan.FromMinutes(1));
        await Esperar(() => geracao.Historias.Count >= 1);
    }

    [Fact]
    public async Task Outra_falha_e_logada_e_a_fila_segue()
    {
        gerador.FalharNoTema = ("Café", new HttpRequestException("Conexão recusada."));
        await Iniciar("cafe", "trabalho");

        await Esperar(() => geracao.Historias.Count == 1);

        Assert.Equal(["Café", "Trabalho"], gerador.Temas);
        Assert.Equal(2, Assert.Single(geracao.Historias).TemaId);
        Assert.Equal(0, relogio.TimersCriados);
    }

    [Fact]
    public async Task Desabilitada_nao_repoe_nada_e_ignora_os_pedidos()
    {
        var opcoes = new OpcoesDaReserva { Habilitada = false, AtrasoAoIniciar = TimeSpan.Zero, Temas = ["cafe"] };
        servico = new ServicoDeReserva(provedor.GetRequiredService<IServiceScopeFactory>(), Options.Create(opcoes), relogio, NullLogger<ServicoDeReserva>.Instance);
        await servico.StartAsync(CancellationToken.None);

        servico.Enfileirar(1, "cafe");
        await Task.Delay(200);

        Assert.Empty(gerador.Temas);
    }

    [Fact]
    public async Task Estado_mostra_o_tema_em_preparo_na_fila_e_em_andamento_e_some_ao_terminar()
    {
        gerador.Segurar();
        var reserva = await Iniciar("cafe");
        await Esperar(() => gerador.Temas.Count == 1);

        reserva.Enfileirar(1, "trabalho");

        Assert.True(reserva.EstaPreparando(1, "cafe"));
        Assert.True(reserva.EstaPreparando(1, "trabalho"));
        Assert.False(reserva.EstaPreparando(2, "cafe"));
        Assert.False(reserva.EstaPreparando(1, "saude"));

        gerador.Liberar();
        await Esperar(() => geracao.Historias.Count == 2);
        await Esperar(() => !reserva.EstaPreparando(1, "cafe") && !reserva.EstaPreparando(1, "trabalho"));
    }

    [Fact]
    public async Task Estado_continua_em_preparo_durante_o_reagendamento_e_sai_quando_desiste()
    {
        gerador.Falha = new GeracaoIndisponivel("Cota esgotada.");
        var reserva = await Iniciar("cafe");

        await Esperar(() => relogio.TimersCriados == 1);
        Assert.True(reserva.EstaPreparando(1, "cafe"));

        foreach (var (espera, timers) in new[] { (1, 2), (5, 3) })
        {
            relogio.Advance(TimeSpan.FromMinutes(espera));
            await Esperar(() => relogio.TimersCriados == timers);
            Assert.True(reserva.EstaPreparando(1, "cafe"));
        }

        relogio.Advance(TimeSpan.FromMinutes(15));
        await Esperar(() => gerador.Temas.Count == 4);
        await Esperar(() => !reserva.EstaPreparando(1, "cafe"));
    }

    [Fact]
    public async Task Desabilitada_nunca_esta_preparando()
    {
        var opcoes = new OpcoesDaReserva { Habilitada = false, AtrasoAoIniciar = TimeSpan.Zero, Temas = ["cafe"] };
        servico = new ServicoDeReserva(provedor.GetRequiredService<IServiceScopeFactory>(), Options.Create(opcoes), relogio, NullLogger<ServicoDeReserva>.Instance);
        await servico.StartAsync(CancellationToken.None);

        servico.Enfileirar(1, "cafe");

        Assert.False(servico.EstaPreparando(1, "cafe"));
    }

    [Fact]
    public void Sem_filtro_repoe_todos_os_lugares_do_nivel_e_com_filtro_so_os_listados()
    {
        string[] doNivel = ["hotel", "entrevista", "consulta", "apartamento"];

        Assert.Equal(doNivel, new OpcoesDaReserva().TemasParaRepor(doNivel));
        Assert.Equal(["entrevista", "apartamento"], new OpcoesDaReserva { Temas = ["apartamento", " entrevista ", "cafe", ""] }.TemasParaRepor(doNivel));
    }

    private static async Task Esperar(Func<bool> condicao)
    {
        var limite = DateTime.UtcNow + Limite;
        while (!condicao())
        {
            if (DateTime.UtcNow > limite)
            {
                throw new TimeoutException("A condição esperada não aconteceu a tempo.");
            }

            await Task.Delay(10);
        }
    }

    /// Relógio falso que conta os timers criados (cada `Task.Delay` com espera cria um).
    private sealed class RelogioComTimers : FakeTimeProvider
    {
        private int timersCriados;

        public RelogioComTimers() : base(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero))
        {
        }

        public int TimersCriados => Volatile.Read(ref timersCriados);

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            var timer = base.CreateTimer(callback, state, dueTime, period);
            Interlocked.Increment(ref timersCriados);
            return timer;
        }
    }

    /// Devolve a história-base do café (aprovada) e anota o nome do tema de cada pedido.
    private sealed class GeradorRoteirizado : IGeradorDeHistorias
    {
        private TaskCompletionSource portao = Liberado();
        private readonly ConcurrentQueue<string> temas = new();

        public IReadOnlyList<string> Temas => temas.ToList();
        public Exception? Falha { get; set; }
        public (string Tema, Exception Erro)? FalharNoTema { get; set; }

        public void Segurar() => portao = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Liberar() => portao.TrySetResult();

        public async Task<string> Gerar(PedidoDeGeracao pedido, CancellationToken cancelamento)
        {
            temas.Enqueue(pedido.Tema);
            await portao.Task.WaitAsync(cancelamento);
            if (Falha is not null)
            {
                throw Falha;
            }

            if (FalharNoTema is { } falha && falha.Tema == pedido.Tema)
            {
                throw falha.Erro;
            }

            return HistoriaBaseDoCafe.Json;
        }

        private static TaskCompletionSource Liberado()
        {
            var liberado = new TaskCompletionSource();
            liberado.SetResult();
            return liberado;
        }
    }

    /// Nunca há gerada pronta (cada pedido gera); `ObterPorId` acha as que a geração salvou.
    private sealed class HistoriasDaGeracao(GeracaoFalsa geracao) : IRepositorioDeHistorias
    {
        public Task<Historia?> ObterGeradaPronta(int usuarioId, int degrauId, int protagonistaId, CancellationToken cancelamento)
            => Task.FromResult<Historia?>(null);

        public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
            => Task.FromResult(geracao.Historias.FirstOrDefault(h => h.Id == id));

        public Task<Historia?> ObterBaseDoDegrau(int degrauId, int protagonistaId, CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<int> DescartarGeradasProntasForaDe(int usuarioId, int temaId, int degrauId, int protagonistaId, CancellationToken cancelamento)
            => Task.FromResult(0);

        public Task<int> DescartarGeradasProntasDeOutroProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento)
            => Task.FromResult(0);

        public Task MarcarComoJogada(int historiaId, CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento) => throw new NotSupportedException();
    }

    /// Os usuários com conta, lidos pela reserva ao subir.
    /// Todos no A2, com os lugares `TemasDoNivel` (os temas da geração falsa vêm sem ordem de nível, então estão alcançados).
    private sealed class UsuariosComConta : IRepositorioDeUsuarios
    {
        public IReadOnlyList<int> Ids { get; set; } = [];
        public IReadOnlyList<string> TemasDoNivel { get; set; } = [];
        public Exception? Falha { get; set; }

        public Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento)
            => Falha is null ? Task.FromResult(Ids) : Task.FromException<IReadOnlyList<int>>(Falha);

        public Task<IReadOnlyList<string>> ListarTemasDoNivelAtual(int usuarioId, CancellationToken cancelamento) => Task.FromResult(TemasDoNivel);

        public Task<Usuario?> ObterComNivelAtual(int usuarioId, CancellationToken cancelamento)
            => Task.FromResult<Usuario?>(new Usuario { Id = usuarioId, NivelAtual = NiveisDeTeste.A2() });

        public Task<bool> MudarNivelAtual(int usuarioId, int deNivelId, int paraNivelId, CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<bool> MudarProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento) => throw new NotSupportedException();
    }

    private sealed class VozNaoPronta : IGeradorDeVoz
    {
        public bool Pronto => false;

        public Task<VozGerada> Gerar(string texto, string voz, double velocidade, CancellationToken cancelamento) => throw new NotSupportedException();
    }

    private sealed class SemAudios : IArmazenamentoDeAudios
    {
        public Task<AudioPreparadoDto?> ObterDados(string hash, CancellationToken cancelamento) => Task.FromResult<AudioPreparadoDto?>(null);

        public Task Guardar(string hash, VozGerada voz, CancellationToken cancelamento) => throw new NotSupportedException();

        public string? CaminhoDoArquivo(string hash) => null;
    }

    private sealed class PersonagensComVoz : IRepositorioDePersonagens
    {
        public Task<string?> ObterVoz(string codigo, CancellationToken cancelamento) => Task.FromResult<string?>("af_heart");

        public Task<IReadOnlyList<Personagem>> ListarProtagonistas(CancellationToken cancelamento) => throw new NotSupportedException();
    }
}
