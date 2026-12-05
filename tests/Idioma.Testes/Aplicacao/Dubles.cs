using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

internal sealed class UsuariosFalsos(Usuario? usuario) : IRepositorioDeUsuarios
{
    public Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult(usuario?.Id == usuarioId ? usuario : null);

    public Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<int>>(usuario is null ? [] : [usuario.Id]);
}

internal sealed class NiveisFalsos : IRepositorioDeNiveis
{
    public List<Nivel> Todos { get; } = [];

    public Task<Nivel?> ObterSeguinte(int ordem, CancellationToken cancelamento)
        => Task.FromResult(Todos.Where(n => n.Ordem > ordem).OrderBy(n => n.Ordem).FirstOrDefault());
}

/// Histórias em memória. `ObterPorId` não filtra pela situação (os testes montam histórias sem situação).
internal sealed class HistoriasFalsas(params Historia[] historias) : IRepositorioDeHistorias
{
    public List<int> MarcadasComoJogadas { get; } = [];
    public int ChamadasDeMarcar { get; private set; }

    public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Tema?.Codigo == codigoDoTema && h.Origem == OrigemDaHistoria.Base));

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Id == id));

    public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Historia>>(historias.Where(h => h.Origem == OrigemDaHistoria.Base).ToList());

    public Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Historia>>(historias
            .Where(h => h.UsuarioId == usuarioId && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .GroupBy(h => h.TemaId)
            .Select(grupo => grupo.First())
            .ToList());

    public Task<Historia?> ObterGeradaPronta(int usuarioId, string codigoDoTema, CancellationToken cancelamento)
        => Task.FromResult(historias
            .Where(h => h.Tema?.Codigo == codigoDoTema && h.UsuarioId == usuarioId
                        && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .FirstOrDefault());

    public Task MarcarComoJogada(int historiaId, CancellationToken cancelamento)
    {
        ChamadasDeMarcar++;
        var historia = historias.FirstOrDefault(h => h.Id == historiaId);
        if (historia is { Origem: OrigemDaHistoria.Gerada, Situacao: SituacaoDaHistoria.Pronta })
        {
            historia.Situacao = SituacaoDaHistoria.Jogada;
            MarcadasComoJogadas.Add(historiaId);
        }

        return Task.CompletedTask;
    }
}

internal sealed class TentativasFalsas : IRepositorioDeTentativas
{
    public List<Tentativa> Todas { get; } = [];

    public void Adicionar(Tentativa tentativa) => Todas.Add(tentativa);

    public Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Tentativa>>(Todas.Where(t => t.UsuarioId == usuarioId).OrderByDescending(t => t.ConcluidaEm).ToList());

    public Task<bool> UsuarioJaJogou(int usuarioId, int historiaId, CancellationToken cancelamento)
        => Task.FromResult(Todas.Any(t => t.UsuarioId == usuarioId && t.HistoriaId == historiaId));
}

internal sealed class PalavrasFalsas : IRepositorioDePalavras
{
    public List<PalavraDoUsuario> Todas { get; } = [];

    public Task<List<PalavraDoUsuario>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult(Todas.Where(p => p.UsuarioId == usuarioId).ToList());

    public void Adicionar(PalavraDoUsuario palavra) => Todas.Add(palavra);
}

internal sealed class UnidadeDeTrabalhoFalsa : IUnidadeDeTrabalho
{
    public int VezesSalvo { get; private set; }

    /// Os tokens recebidos em cada `Salvar`, em ordem.
    public List<CancellationToken> Cancelamentos { get; } = [];

    public Task Salvar(CancellationToken cancelamento)
    {
        VezesSalvo++;
        Cancelamentos.Add(cancelamento);
        return Task.CompletedTask;
    }
}

internal sealed class RelogioFixo(DateTime agora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(agora, TimeSpan.Zero);
}

/// Relógio que só anda quando o teste manda (`GetTimestamp` acompanha `GetUtcNow`).
internal sealed class RelogioManual(DateTime agora) : TimeProvider
{
    private DateTime agora = agora;

    public override DateTimeOffset GetUtcNow() => new(agora, TimeSpan.Zero);

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => agora.Ticks;

    public void Avancar(TimeSpan tempo) => agora += tempo;
}

internal sealed class GeracaoFalsa(params Tema[] temas) : IRepositorioDeGeracao
{
    public List<RegistroDeGeracao> Registros { get; } = [];
    public List<Historia> Historias { get; } = [];
    public List<string> Situacoes { get; } = [];

    public void Adicionar(RegistroDeGeracao registro) => Registros.Add(registro);

    /// Dá um id à história, como o banco faria ao salvar.
    public void AdicionarHistoria(Historia historia)
    {
        historia.Id = 100 + Historias.Count;
        Historias.Add(historia);
    }

    public Task<IReadOnlyList<string>> SituacoesRecentes(int usuarioId, int temaId, int quantidade, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<string>>(Situacoes.Take(quantidade).ToList());

    public Task<Tema?> ObterTemaParaGeracao(string codigo, CancellationToken cancelamento)
        => Task.FromResult(temas.FirstOrDefault(t => t.Codigo == codigo));
}

/// Responde com a fila de respostas (um JSON ou uma exceção a lançar) e guarda os pedidos recebidos.
internal sealed class GeradorFalso(Action? aoGerar = null, params object[] respostas) : IGeradorDeHistorias
{
    private readonly Queue<object> fila = new(respostas);

    public List<PedidoDeGeracao> Pedidos { get; } = [];

    public Task<string> Gerar(PedidoDeGeracao pedido, CancellationToken cancelamento)
    {
        Pedidos.Add(pedido);
        aoGerar?.Invoke();
        return fila.Dequeue() switch
        {
            Exception erro => Task.FromException<string>(erro),
            var json => Task.FromResult((string)json),
        };
    }
}

/// Responde com a fila de listas de problemas; sem nada na fila, aprova.
internal sealed class RevisorFalso(params IReadOnlyList<ProblemaDeRevisao>[] respostas) : IRevisorDeHistorias
{
    private readonly Queue<IReadOnlyList<ProblemaDeRevisao>> fila = new(respostas);

    public int Revisoes { get; private set; }

    public Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento)
    {
        Revisoes++;
        return Task.FromResult(fila.TryDequeue(out var problemas) ? problemas : (IReadOnlyList<ProblemaDeRevisao>)[]);
    }
}

/// Fila de reserva que só anota os pedidos (nunca gera nada). Usada também pela `FabricaDaApi`.
/// Também faz o papel do estado da reserva: um pedido enfileirado fica "em preparo" até `Concluir`
/// (ou `Limpar`), como no serviço real; `Preparar` marca um tema sem passar pela fila.
public sealed class FilaDeReservaFalsa : IFilaDeReserva, IEstadoDaReserva
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(int UsuarioId, string CodigoDoTema), bool> emPreparo = new();

    public bool EstaPreparando(int usuarioId, string codigoDoTema) => emPreparo.ContainsKey((usuarioId, codigoDoTema));

    public void Preparar(int usuarioId, string codigoDoTema) => emPreparo[(usuarioId, codigoDoTema)] = true;

    /// A reposição terminou (ou desistiu): o tema deixa de estar em preparo.
    public void Concluir(int usuarioId, string codigoDoTema) => emPreparo.TryRemove((usuarioId, codigoDoTema), out _);

    private readonly System.Collections.Concurrent.ConcurrentQueue<(int UsuarioId, string CodigoDoTema)> pedidos = new();

    public IReadOnlyList<(int UsuarioId, string CodigoDoTema)> Pedidos => pedidos.ToList();

    /// Chamada a cada pedido, antes de anotá-lo (para o teste observar o estado naquele momento).
    public Action? AoEnfileirar { get; set; }

    public void Enfileirar(int usuarioId, string codigoDoTema)
    {
        AoEnfileirar?.Invoke();
        pedidos.Enqueue((usuarioId, codigoDoTema));
        Preparar(usuarioId, codigoDoTema);
    }

    private readonly System.Collections.Concurrent.ConcurrentQueue<int> usuariosRepostos = new();

    /// Os usuários com pedido de reposição de todos os temas (ao criar a conta e ao entrar).
    public IReadOnlyList<int> UsuariosRepostos => usuariosRepostos.ToList();

    public void EnfileirarTodosOsTemas(int usuarioId) => usuariosRepostos.Enqueue(usuarioId);

    public void Limpar()
    {
        pedidos.Clear();
        usuariosRepostos.Clear();
        emPreparo.Clear();
    }
}

/// Contas em memória: anota as chamadas e devolve o que o teste mandar.
internal sealed class ServicoDeContasFalso : IServicoDeContas
{
    public List<(string Nome, string Senha)> Criadas { get; } = [];
    public List<(string Nome, string Senha, bool Lembrar)> Entradas { get; } = [];
    public ContaAberta? AoCriar { get; set; } = new(7, "natan");
    public ResultadoDaEntrada AoEntrar { get; set; } = new(SituacaoDaEntrada.Aberta, new ContaAberta(7, "Natan"));
    public int Saidas { get; private set; }

    public Task<ContaAberta?> CriarEEntrar(string nomeDeUsuario, string senha, CancellationToken cancelamento)
    {
        Criadas.Add((nomeDeUsuario, senha));
        return Task.FromResult(AoCriar);
    }

    public Task<ResultadoDaEntrada> Entrar(string nomeDeUsuario, string senha, bool lembrar, CancellationToken cancelamento)
    {
        Entradas.Add((nomeDeUsuario, senha, lembrar));
        return Task.FromResult(AoEntrar);
    }

    public Task Sair()
    {
        Saidas++;
        return Task.CompletedTask;
    }
}
