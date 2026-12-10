using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Temas;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

/// Um usuário em memória (com o nível atual montado pelo teste). `MudarNivelAtual` anota a mudança e, se o teste
/// deu os níveis (`Niveis`), troca o nível atual do usuário.
internal sealed class UsuariosFalsos(Usuario? usuario) : IRepositorioDeUsuarios
{
    /// Um usuário 1 no nível dado (para os casos de uso que conferem se o lugar já foi alcançado).
    public static UsuariosFalsos NoNivel(Nivel nivel, int usuarioId = 1)
        => new(new Usuario { Id = usuarioId, Nome = "Natan", NivelAtualId = nivel.Id, NivelAtual = nivel });

    public List<(int UsuarioId, int De, int Para)> Mudancas { get; } = [];

    public List<Nivel> Niveis { get; } = [];

    /// Falso simula outro pedido que já subiu o usuário.
    public bool AceitarMudanca { get; set; } = true;

    public Task<Usuario?> ObterComNivelAtual(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult(usuario?.Id == usuarioId ? usuario : null);

    public Task<IReadOnlyList<string>> ListarTemasDoNivelAtual(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<string>>(usuario?.Id == usuarioId && usuario.NivelAtual is not null
            ? usuario.NivelAtual.Temas.OrderBy(t => t.Ordem).Select(t => t.Codigo).ToList()
            : []);

    public Task<bool> MudarNivelAtual(int usuarioId, int deNivelId, int paraNivelId, CancellationToken cancelamento)
    {
        if (!AceitarMudanca || usuario?.Id != usuarioId)
        {
            return Task.FromResult(false);
        }

        Mudancas.Add((usuarioId, deNivelId, paraNivelId));
        usuario.NivelAtualId = paraNivelId;
        usuario.NivelAtual = Niveis.FirstOrDefault(n => n.Id == paraNivelId) ?? usuario.NivelAtual;
        return Task.FromResult(true);
    }

    public Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<int>>(usuario is null ? [] : [usuario.Id]);

    /// Os pedidos de troca de protagonista (usuário, protagonista), na ordem.
    public List<(int UsuarioId, int ProtagonistaId)> Protagonistas { get; } = [];

    public Task<bool> MudarProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento)
    {
        if (usuario?.Id != usuarioId)
        {
            return Task.FromResult(false);
        }

        Protagonistas.Add((usuarioId, protagonistaId));
        usuario.ProtagonistaId = protagonistaId;
        usuario.EscolhaDeProtagonistaPendente = false;
        return Task.FromResult(true);
    }
}

/// Personagens em memória: os protagonistas dados (e nenhuma voz).
internal sealed class PersonagensFalsos(params Personagem[] protagonistas) : IRepositorioDePersonagens
{
    public Task<string?> ObterVoz(string codigo, CancellationToken cancelamento) => Task.FromResult<string?>(null);

    public Task<IReadOnlyList<Personagem>> ListarProtagonistas(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Personagem>>(protagonistas.OrderBy(p => p.Id).ToList());
}

/// Qualquer usuário está no nível dado (para os casos de uso que só conferem se o lugar já foi alcançado).
internal sealed class UsuariosNoNivel(Nivel nivel) : IRepositorioDeUsuarios
{
    public Nivel Nivel { get; set; } = nivel;

    /// O protagonista de todos os usuários (a Lia, por padrão).
    public int ProtagonistaId { get; set; } = Usuario.ProtagonistaPadraoId;

    public Task<Usuario?> ObterComNivelAtual(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<Usuario?>(new Usuario { Id = usuarioId, Nome = "Natan", NivelAtualId = Nivel.Id, NivelAtual = Nivel, ProtagonistaId = ProtagonistaId });

    public Task<IReadOnlyList<string>> ListarTemasDoNivelAtual(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<string>>(Nivel.Temas.OrderBy(t => t.Ordem).Select(t => t.Codigo).ToList());

    public Task<bool> MudarNivelAtual(int usuarioId, int deNivelId, int paraNivelId, CancellationToken cancelamento) => throw new NotSupportedException();

    public Task<IReadOnlyList<int>> ListarIdsComConta(CancellationToken cancelamento) => Task.FromResult<IReadOnlyList<int>>([]);

    public Task<bool> MudarProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento) => throw new NotSupportedException();
}

internal sealed class NiveisFalsos : IRepositorioDeNiveis
{
    public List<Nivel> Todos { get; } = [];

    public Task<IReadOnlyList<Nivel>> ListarComTemas(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Nivel>>(Todos.OrderBy(n => n.Ordem).ToList());
}

/// Níveis de teste: o A2 (ordem 2, ajuda de sempre), o B1 (ordem 3, perguntas em inglês) e o B2 (ordem 4), como no seed.
internal static class NiveisDeTeste
{
    public static Nivel A2() => new() { Id = 1, Codigo = "A2", Nome = "Básico", Ordem = 2, Bairro = "Maple Street" };

    public static Nivel B1() => new()
    {
        Id = 2, Codigo = "B1", Nome = "Intermediário", Ordem = 3, Bairro = "Maple Avenue",
        PerguntasEmIngles = true, TraducaoEscondida = true, EscutaFraseInteira = true, MinimoDeFalas = 10, MaximoDeFalas = 16,
    };

    /// O B2 (ordem 4): toda a ajuda reduzida, narração em inglês e de 12 a 18 falas, como no seed.
    public static Nivel B2() => new()
    {
        Id = 3, Codigo = "B2", Nome = "Intermediário superior", Ordem = 4, Bairro = "Maple Heights",
        PerguntasEmIngles = true, TraducaoEscondida = true, DevagarSoDepoisDeOuvir = true, EscutaFraseInteira = true,
        TraducaoSoNoResumo = true, EscutaFalaInteira = true, NarracaoEmIngles = true, MinimoDeFalas = 12, MaximoDeFalas = 18,
    };
}

/// Histórias em memória. `ObterPorId` não filtra pela situação (os testes montam histórias sem situação).
internal sealed class HistoriasFalsas(params Historia[] historias) : IRepositorioDeHistorias
{
    public IReadOnlyList<Historia> Todas => historias;
    public List<int> MarcadasComoJogadas { get; } = [];
    public int ChamadasDeMarcar { get; private set; }

    public Task<Historia?> ObterBaseDoDegrau(int degrauId, int protagonistaId, CancellationToken cancelamento)
        => Task.FromResult(historias
            .Where(h => h.DegrauId == degrauId && h.ProtagonistaId == protagonistaId && h.Origem == OrigemDaHistoria.Base)
            .OrderBy(h => h.Id)
            .FirstOrDefault());

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Id == id));

    public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Historia>>(historias.Where(h => h.Origem == OrigemDaHistoria.Base).ToList());

    public Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Historia>>(historias
            .Where(h => h.UsuarioId == usuarioId && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .ToList());

    public Task<Historia?> ObterGeradaPronta(int usuarioId, int degrauId, int protagonistaId, CancellationToken cancelamento)
        => Task.FromResult(historias
            .Where(h => h.DegrauId == degrauId && h.UsuarioId == usuarioId && h.ProtagonistaId == protagonistaId
                        && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .FirstOrDefault());

    public Task<int> DescartarGeradasProntasDeOutroProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento)
    {
        var descartar = historias
            .Where(h => h.UsuarioId == usuarioId && h.ProtagonistaId != protagonistaId
                        && h is { Origem: OrigemDaHistoria.Gerada, Situacao: SituacaoDaHistoria.Pronta })
            .ToList();
        descartar.ForEach(h => h.Situacao = SituacaoDaHistoria.Descartada);
        return Task.FromResult(descartar.Count);
    }

    public Task<int> DescartarGeradasProntasForaDe(int usuarioId, int temaId, int degrauId, int protagonistaId, CancellationToken cancelamento)
    {
        var descartar = historias
            .Where(h => h.UsuarioId == usuarioId && h.TemaId == temaId && (h.DegrauId != degrauId || h.ProtagonistaId != protagonistaId)
                        && h is { Origem: OrigemDaHistoria.Gerada, Situacao: SituacaoDaHistoria.Pronta })
            .ToList();
        descartar.ForEach(h => h.Situacao = SituacaoDaHistoria.Descartada);
        return Task.FromResult(descartar.Count);
    }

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

/// Temas em memória (devem vir com os degraus e as participações montados pelo teste).
internal sealed class TemasFalsos(params Tema[] temas) : IRepositorioDeTemas
{
    public Task<Tema?> ObterComDegraus(string codigo, CancellationToken cancelamento)
        => Task.FromResult(temas.FirstOrDefault(t => t.Codigo == codigo));
}

/// Três degraus (ordem 1 a 3) para um tema de teste, com ids `primeiroId`, `primeiroId + 1` e `primeiroId + 2`,
/// mínimo de 2 histórias, 80% e limites 10/12/14. Já ficam ligados ao tema (`Tema.Degraus` e `Degrau.Tema`).
internal static class DegrausDeTeste
{
    public static readonly string[] Nomes = ["Pedir", "Escolher", "Resolver"];

    public static List<Degrau> Para(Tema tema, int primeiroId)
    {
        tema.Degraus = Enumerable.Range(0, 3).Select(i => new Degrau
        {
            Id = primeiroId + i, TemaId = tema.Id, Tema = tema, Ordem = i + 1, Nome = Nomes[i],
            MetaDeLinguagem = $"meta do degrau {i + 1}", Situacoes = $"situação {i + 1}a\nsituação {i + 1}b",
            VocabularioAlvo = $"palavra {i + 1}", MaximoDePalavrasPorFrase = 10 + 2 * i,
        }).ToList();
        return tema.Degraus;
    }
}

internal sealed class TentativasFalsas : IRepositorioDeTentativas
{
    public List<Tentativa> Todas { get; } = [];

    public void Adicionar(Tentativa tentativa) => Todas.Add(tentativa);

    public Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Tentativa>>(Todas.Where(t => t.UsuarioId == usuarioId).OrderByDescending(t => t.ConcluidaEm).ToList());

    public Task<bool> UsuarioJaJogou(int usuarioId, int chaveDaHistoria, CancellationToken cancelamento)
        => Task.FromResult(Todas.Any(t => t.UsuarioId == usuarioId && Idioma.Dominio.Progresso.RegrasDeProgresso.ChaveDa(t) == chaveDaHistoria));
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

/// Também responde `IRepositorioDeTemas` com os mesmos temas.
internal sealed class GeracaoFalsa(params Tema[] temas) : IRepositorioDeGeracao, IRepositorioDeTemas
{
    public List<RegistroDeGeracao> Registros { get; } = [];
    public List<Historia> Historias { get; } = [];
    public List<string> Situacoes { get; } = [];
    public IReadOnlyList<Tema> Temas => temas;

    public void Adicionar(RegistroDeGeracao registro) => Registros.Add(registro);

    /// Dá um id à história, como o banco faria ao salvar.
    public void AdicionarHistoria(Historia historia)
    {
        historia.Id = 100 + Historias.Count;
        Historias.Add(historia);
    }

    public Task<IReadOnlyList<string>> SituacoesRecentes(int usuarioId, int temaId, int quantidade, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<string>>(Situacoes.Take(quantidade).ToList());

    public Task<Tema?> ObterComDegraus(string codigo, CancellationToken cancelamento) => ObterTemaParaGeracao(codigo, cancelamento);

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

    private readonly System.Collections.Concurrent.ConcurrentQueue<(int UsuarioId, IReadOnlyList<string> Temas)> temasRepostos = new();

    /// Os usuários com pedido de reposição dos lugares do nível (ao criar a conta, ao entrar e ao subir de nível).
    public IReadOnlyList<int> UsuariosRepostos => usuariosRepostos.ToList();

    /// Os lugares pedidos em cada `EnfileirarTemas`, na ordem.
    public IReadOnlyList<(int UsuarioId, IReadOnlyList<string> Temas)> TemasRepostos => temasRepostos.ToList();

    public void EnfileirarTemas(int usuarioId, IReadOnlyList<string> codigosDosTemas)
    {
        usuariosRepostos.Enqueue(usuarioId);
        temasRepostos.Enqueue((usuarioId, codigosDosTemas));
    }

    public void Limpar()
    {
        pedidos.Clear();
        usuariosRepostos.Clear();
        temasRepostos.Clear();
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
