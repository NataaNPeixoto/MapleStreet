using Idioma.Aplicacao.Contas;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class CriarContaTestes
{
    private readonly ServicoDeContasFalso contas = new();
    private readonly FilaDeReservaFalsa reserva = new();

    private readonly UsuariosNoNivel usuarios = new(NivelComLugares());

    private CriarConta Criar() => new(contas, reserva, usuarios);

    /// O A2 com dois lugares (fora de ordem, para conferir a ordem do pedido).
    internal static Nivel NivelComLugares()
    {
        var nivel = NiveisDeTeste.A2();
        nivel.Temas = [new Tema { Codigo = "trabalho", Ordem = 4 }, new Tema { Codigo = "cafe", Ordem = 1 }];
        return nivel;
    }

    [Fact]
    public async Task Conta_valida_e_criada_com_o_nome_sem_espacos_e_pede_a_reserva_do_usuario()
    {
        contas.AoCriar = new ContaAberta(7, "natan.p");

        var sessao = await Criar().Executar(new NovaContaDto("  natan.p ", "12345678"), CancellationToken.None);

        Assert.Equal(new SessaoDto("natan.p"), sessao);
        Assert.Equal([("natan.p", "12345678")], contas.Criadas);
        Assert.Equal([7], reserva.UsuariosRepostos);
        Assert.Equal(["cafe", "trabalho"], Assert.Single(reserva.TemasRepostos).Temas);
    }

    [Theory]
    [InlineData(null, "Informe o nome de usuário.")]
    [InlineData("", "Informe o nome de usuário.")]
    [InlineData("   ", "Informe o nome de usuário.")]
    [InlineData("ab", "O nome de usuário deve ter de 3 a 20 caracteres.")]
    [InlineData("abcdefghijklmnopqrstu", "O nome de usuário deve ter de 3 a 20 caracteres.")]
    [InlineData("joão", "Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_).")]
    [InlineData("com espaco", "Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_).")]
    [InlineData("a/b", "Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_).")]
    public async Task Nome_de_usuario_invalido_e_recusado_sem_chamar_o_servico(string? nome, string mensagem)
    {
        var erro = await Assert.ThrowsAsync<CamposInvalidos>(() => Criar().Executar(new NovaContaDto(nome, "12345678"), CancellationToken.None));

        Assert.Equal([mensagem], erro.Erros["nomeDeUsuario"]);
        Assert.False(erro.Erros.ContainsKey("senha"));
        Assert.Empty(contas.Criadas);
        Assert.Empty(reserva.UsuariosRepostos);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("a.b_c-D9")]
    [InlineData("abcdefghijklmnopqrst")]
    public async Task Nomes_nos_limites_sao_aceitos(string nome)
    {
        await Criar().Executar(new NovaContaDto(nome, "12345678"), CancellationToken.None);

        Assert.Equal(nome, Assert.Single(contas.Criadas).Nome);
    }

    [Theory]
    [InlineData(null, "Informe a senha.")]
    [InlineData("", "Informe a senha.")]
    [InlineData("1234567", "A senha deve ter de 8 a 100 caracteres.")]
    public async Task Senha_invalida_e_recusada(string? senha, string mensagem)
    {
        var erro = await Assert.ThrowsAsync<CamposInvalidos>(() => Criar().Executar(new NovaContaDto("natan", senha), CancellationToken.None));

        Assert.Equal([mensagem], erro.Erros["senha"]);
        Assert.Empty(contas.Criadas);
    }

    [Fact]
    public async Task Senha_tem_de_8_a_100_caracteres()
    {
        var longa = await Assert.ThrowsAsync<CamposInvalidos>(() => Criar().Executar(new NovaContaDto("natan", new string('a', 101)), CancellationToken.None));
        await Criar().Executar(new NovaContaDto("natan", new string('a', 100)), CancellationToken.None);

        Assert.Equal(["A senha deve ter de 8 a 100 caracteres."], longa.Erros["senha"]);
        Assert.Single(contas.Criadas);
    }

    [Fact]
    public async Task Nome_e_senha_invalidos_juntos_trazem_os_dois_erros()
    {
        var erro = await Assert.ThrowsAsync<CamposInvalidos>(() => Criar().Executar(new NovaContaDto("a", "1"), CancellationToken.None));

        Assert.Equal(["nomeDeUsuario", "senha"], erro.Erros.Keys.Order());
    }

    [Fact]
    public async Task Nome_em_uso_e_recusado_sem_pedir_reserva()
    {
        contas.AoCriar = null;

        await Assert.ThrowsAsync<NomeDeUsuarioEmUso>(() => Criar().Executar(new NovaContaDto("natan", "12345678"), CancellationToken.None));

        Assert.Empty(reserva.UsuariosRepostos);
    }
}
