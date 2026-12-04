using Idioma.Infraestrutura;
using Idioma.Infraestrutura.Contas;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Infraestrutura;

/// Banco LocalDB próprio (IdiomaTestesContas): a regra da primeira conta precisa de um banco em que o
/// usuário 1 ainda não tem conta, o que nunca acontece no IdiomaTestes da coleção "Api" (a fábrica cria
/// a conta "Natan" ao subir). Criado uma vez pela fixture e limpo antes de cada teste.
public sealed class BancoDasContas : IAsyncLifetime
{
    public const string Conexao = "Server=(localdb)\\MSSQLLocalDB;Database=IdiomaTestesContas;Trusted_Connection=True;TrustServerCertificate=True";

    public ServiceProvider Provedor { get; }

    public BancoDasContas()
    {
        var servicos = new ServiceCollection();
        servicos.AddLogging();
        servicos.AddSingleton(TimeProvider.System);
        servicos.AddDbContext<IdiomaDbContext>(opcoes => opcoes.UseSqlServer(Conexao));
        servicos.AdicionarContas();
        Provedor = servicos.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    public async Task InitializeAsync()
    {
        await using var escopo = Provedor.CreateAsyncScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        await banco.Database.EnsureDeletedAsync();
        await banco.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using (var escopo = Provedor.CreateAsyncScope())
        {
            await escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>().Database.EnsureDeletedAsync();
        }

        await Provedor.DisposeAsync();
    }

    /// Volta ao estado de antes das contas: nenhuma conta, só o usuário 1, chamado "Natan".
    public async Task Limpar()
    {
        await using var escopo = Provedor.CreateAsyncScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        await banco.Contas.ExecuteDeleteAsync();
        await banco.Usuarios.Where(u => u.Id != CadastroDeContas.UsuarioDoProgressoAnterior).ExecuteDeleteAsync();
        await banco.Usuarios.ExecuteUpdateAsync(u => u.SetProperty(x => x.Nome, "Natan"));
    }
}

public sealed class CadastroDeContasTestes(BancoDasContas banco) : IClassFixture<BancoDasContas>, IAsyncLifetime
{
    public Task InitializeAsync() => banco.Limpar();

    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<ContaDeUsuario?> Criar(string nome, string senha = "senha-de-teste")
    {
        await using var escopo = banco.Provedor.CreateAsyncScope();
        return await escopo.ServiceProvider.GetRequiredService<CadastroDeContas>().Criar(nome, senha, CancellationToken.None);
    }

    private async Task<T> Consultar<T>(Func<IdiomaDbContext, Task<T>> consulta)
    {
        await using var escopo = banco.Provedor.CreateAsyncScope();
        return await consulta(escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>());
    }

    [Fact]
    public async Task Primeira_conta_herda_o_usuario_1_com_o_nome_escolhido_e_a_segunda_ganha_um_usuario_novo_no_A2()
    {
        var primeira = await Criar("natan.p");
        var segunda = await Criar("maria");

        Assert.Equal(1, primeira!.UsuarioId);
        Assert.Equal("natan.p", await Consultar(b => b.Usuarios.Where(u => u.Id == 1).Select(u => u.Nome).SingleAsync()));

        Assert.NotEqual(1, segunda!.UsuarioId);
        var novo = await Consultar(b => b.Usuarios.Include(u => u.NivelAtual).SingleAsync(u => u.Id == segunda.UsuarioId));
        Assert.Equal(("maria", "A2"), (novo.Nome, novo.NivelAtual!.Codigo));
        Assert.Equal(2, await Consultar(b => b.Usuarios.CountAsync()));
    }

    [Fact]
    public async Task Nome_ja_usado_com_outra_caixa_e_recusado_sem_criar_usuario()
    {
        await Criar("Natan");

        var repetida = await Criar("NATAN");

        Assert.Null(repetida);
        Assert.Equal(1, await Consultar(b => b.Contas.CountAsync()));
        Assert.Equal(1, await Consultar(b => b.Usuarios.CountAsync()));
    }

    [Fact]
    public async Task Contas_criadas_ao_mesmo_tempo_so_uma_herda_o_usuario_1()
    {
        var nomes = Enumerable.Range(1, 6).Select(i => $"conta{i}").ToArray();

        var contas = await Task.WhenAll(nomes.Select(nome => Task.Run(() => Criar(nome))));

        Assert.All(contas, Assert.NotNull);
        Assert.Single(contas, c => c!.UsuarioId == 1);
        Assert.Equal(nomes.Length, contas.Select(c => c!.UsuarioId).Distinct().Count());
        var herdeira = contas.Single(c => c!.UsuarioId == 1)!.UserName;
        Assert.Equal(herdeira, await Consultar(b => b.Usuarios.Where(u => u.Id == 1).Select(u => u.Nome).SingleAsync()));
    }

    [Fact]
    public async Task Senha_fica_guardada_como_hash_e_a_conta_aceita_bloqueio()
    {
        var conta = await Criar("natan", "minha-senha-secreta");

        var gravada = await Consultar(b => b.Contas.SingleAsync(c => c.Id == conta!.Id));
        Assert.DoesNotContain("minha-senha-secreta", gravada.PasswordHash);
        Assert.True(gravada.LockoutEnabled);
        Assert.Equal("NATAN", gravada.NormalizedUserName);
    }
}
