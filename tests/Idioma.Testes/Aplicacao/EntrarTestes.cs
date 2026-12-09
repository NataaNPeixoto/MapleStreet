using Idioma.Aplicacao.Contas;

namespace Idioma.Testes.Aplicacao;

public class EntrarTestes
{
    private readonly ServicoDeContasFalso contas = new();
    private readonly FilaDeReservaFalsa reserva = new();

    private Entrar Criar() => new(contas, reserva, new UsuariosNoNivel(CriarContaTestes.NivelComLugares()));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Entrada_aberta_devolve_o_nome_gravado_repassa_o_lembrar_e_pede_a_reserva(bool lembrar)
    {
        contas.AoEntrar = new ResultadoDaEntrada(SituacaoDaEntrada.Aberta, new ContaAberta(1, "Natan"));

        var sessao = await Criar().Executar(new PedidoDeEntradaDto(" natan ", "senha-certa", lembrar), CancellationToken.None);

        Assert.Equal(new SessaoDto("Natan"), sessao);
        Assert.Equal([("natan", "senha-certa", lembrar)], contas.Entradas);
        Assert.Equal([1], reserva.UsuariosRepostos);
    }

    [Fact]
    public async Task Senha_incorreta_e_recusada_sem_pedir_reserva()
    {
        contas.AoEntrar = new ResultadoDaEntrada(SituacaoDaEntrada.Incorreta, null);

        await Assert.ThrowsAsync<EntradaRecusada>(() => Criar().Executar(new PedidoDeEntradaDto("natan", "errada", false), CancellationToken.None));

        Assert.Empty(reserva.UsuariosRepostos);
    }

    [Fact]
    public async Task Conta_bloqueada_e_recusada()
    {
        contas.AoEntrar = new ResultadoDaEntrada(SituacaoDaEntrada.Bloqueada, null);

        await Assert.ThrowsAsync<ContaBloqueada>(() => Criar().Executar(new PedidoDeEntradaDto("natan", "qualquer", false), CancellationToken.None));

        Assert.Empty(reserva.UsuariosRepostos);
    }

    [Theory]
    [InlineData(null, "senha")]
    [InlineData(" ", "senha")]
    [InlineData("natan", null)]
    [InlineData("natan", "")]
    public async Task Nome_ou_senha_vazios_sao_recusados_sem_chamar_o_servico(string? nome, string? senha)
    {
        await Assert.ThrowsAsync<EntradaRecusada>(() => Criar().Executar(new PedidoDeEntradaDto(nome, senha, false), CancellationToken.None));

        Assert.Empty(contas.Entradas);
    }
}
