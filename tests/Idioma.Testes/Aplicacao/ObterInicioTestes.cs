using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class ObterInicioTestes
{
    private sealed class RepositorioFalso(Usuario? usuario) : IRepositorioDeUsuarios
    {
        public Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento)
            => Task.FromResult(usuario?.Id == usuarioId ? usuario : null);
    }

    private static Usuario CriarUsuarioComDoisTemas()
    {
        var lia = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia" };
        var marcus = new Personagem { Id = 2, Codigo = "marcus", Nome = "Marcus" };
        var ben = new Personagem { Id = 3, Codigo = "garcom", Nome = "Ben", Figurante = true };

        var restaurante = new Tema
        {
            Codigo = "restaurante", Nome = "Restaurante", Descricao = "Jantar fora", MinimoDeHistorias = 3, Ordem = 2,
            Personagens = [new TemaPersonagem { Personagem = ben }, new TemaPersonagem { Personagem = lia, Protagonista = true }]
        };
        var cafe = new Tema
        {
            Codigo = "cafe", Nome = "Café", Descricao = "Pedido no balcão", MinimoDeHistorias = 3, Ordem = 1,
            Personagens = [new TemaPersonagem { Personagem = marcus }, new TemaPersonagem { Personagem = lia, Protagonista = true }]
        };

        return new Usuario
        {
            Id = 1, Nome = "Natan",
            NivelAtual = new Nivel { Codigo = "A2", Nome = "Básico", Temas = [restaurante, cafe] }
        };
    }

    [Fact]
    public async Task Retorna_usuario_nivel_e_temas_na_ordem_do_nivel()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(CriarUsuarioComDoisTemas()));

        var inicio = await obterInicio.Executar(1);

        Assert.NotNull(inicio);
        Assert.Equal("Natan", inicio.Usuario.Nome);
        Assert.Equal("A2", inicio.Nivel.Codigo);
        Assert.Equal(new[] { "cafe", "restaurante" }, inicio.Temas.Select(t => t.Codigo));
    }

    [Fact]
    public async Task Lista_o_protagonista_primeiro_e_depois_os_demais_por_nome()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(CriarUsuarioComDoisTemas()));

        var inicio = await obterInicio.Executar(1);

        Assert.Equal(new[] { "Lia", "Marcus" }, inicio!.Temas[0].Personagens);
        Assert.Equal(new[] { "Lia", "Ben" }, inicio.Temas[1].Personagens);
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_usuario_nao_existe()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(null));

        var inicio = await obterInicio.Executar(99);

        Assert.Null(inicio);
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_usuario_nao_tem_nivel_atual()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(new Usuario { Id = 1, Nome = "Natan" }));

        var inicio = await obterInicio.Executar(1);

        Assert.Null(inicio);
    }
}
