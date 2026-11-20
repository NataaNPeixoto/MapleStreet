using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

internal sealed class UsuariosFalsos(Usuario? usuario) : IRepositorioDeUsuarios
{
    public Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult(usuario?.Id == usuarioId ? usuario : null);
}

/// Histórias em memória. `ObterPorId` não filtra pela situação (os testes montam histórias sem situação).
internal sealed class HistoriasFalsas(params Historia[] historias) : IRepositorioDeHistorias
{
    public List<int> MarcadasComoJogadas { get; } = [];

    public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Tema?.Codigo == codigoDoTema && h.Origem == OrigemDaHistoria.Base));

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Id == id));

    public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Historia>>(historias);

    public Task<Historia?> ObterGeradaPronta(int usuarioId, string codigoDoTema, CancellationToken cancelamento)
        => Task.FromResult(historias
            .Where(h => h.Tema?.Codigo == codigoDoTema && h.UsuarioId == usuarioId
                        && h.Origem == OrigemDaHistoria.Gerada && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.CriadaEm)
            .FirstOrDefault());

    public Task MarcarComoJogada(int historiaId, CancellationToken cancelamento)
    {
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

    public Task Salvar(CancellationToken cancelamento)
    {
        VezesSalvo++;
        return Task.CompletedTask;
    }
}

internal sealed class RelogioFixo(DateTime agora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(agora, TimeSpan.Zero);
}
