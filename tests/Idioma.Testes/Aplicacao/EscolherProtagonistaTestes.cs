using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Personagens;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

public class EscolherProtagonistaTestes
{
    private static readonly Personagem Lia = new() { Id = 1, Codigo = "lia", Nome = "Lia", Genero = Genero.Feminino };
    private static readonly Personagem Noah = new() { Id = 29, Codigo = "noah", Nome = "Noah", Genero = Genero.Masculino };

    private static (EscolherProtagonista Caso, UsuariosFalsos Usuarios, HistoriasFalsas Historias, FilaDeReservaFalsa Fila, Usuario Usuario) Criar(
        params Historia[] historias)
    {
        var nivel = NiveisDeTeste.A2();
        nivel.Temas = [new Tema { Id = 1, Codigo = "cafe", Ordem = 1, NivelId = nivel.Id }, new Tema { Id = 2, Codigo = "restaurante", Ordem = 2, NivelId = nivel.Id }];
        var usuario = new Usuario { Id = 1, Nome = "Natan", NivelAtualId = nivel.Id, NivelAtual = nivel, EscolhaDeProtagonistaPendente = true };
        var usuarios = new UsuariosFalsos(usuario);
        var repositorio = new HistoriasFalsas(historias);
        var fila = new FilaDeReservaFalsa();
        return (new EscolherProtagonista(new PersonagensFalsos(Lia, Noah), usuarios, repositorio, fila), usuarios, repositorio, fila, usuario);
    }

    private static Historia GeradaPronta(int id, int protagonistaId, int temaId = 1) => new()
    {
        Id = id, TemaId = temaId, DegrauId = 1, UsuarioId = 1, ProtagonistaId = protagonistaId,
        Origem = OrigemDaHistoria.Gerada, Situacao = SituacaoDaHistoria.Pronta,
    };

    [Fact]
    public void Escolher_o_Noah_grava_o_protagonista_e_tira_a_pendencia()
    {
        var (caso, _, _, _, usuario) = Criar();

        Assert.True(caso.Executar(1, "noah").GetAwaiter().GetResult());

        Assert.Equal((29, false), (usuario.ProtagonistaId, usuario.EscolhaDeProtagonistaPendente));
    }

    [Theory]
    [InlineData(" Noah ")]
    [InlineData("NOAH")]
    public void O_codigo_ignora_espacos_e_maiusculas(string codigo)
    {
        var (caso, _, _, _, usuario) = Criar();

        Assert.True(caso.Executar(1, codigo).GetAwaiter().GetResult());

        Assert.Equal(29, usuario.ProtagonistaId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("marcus")]
    [InlineData("ninguem")]
    [InlineData(null)]
    public async Task Codigo_que_nao_e_de_protagonista_e_recusado(string? codigo)
    {
        var (caso, usuarios, _, fila, usuario) = Criar();

        var erro = await Assert.ThrowsAsync<ErroDeValidacao>(() => caso.Executar(1, codigo));

        Assert.EndsWith("não é um protagonista; escolha lia ou noah.", erro.Message);
        Assert.Equal((1, true), (usuario.ProtagonistaId, usuario.EscolhaDeProtagonistaPendente));
        Assert.Empty(usuarios.Protagonistas);
        Assert.Empty(fila.TemasRepostos);
    }

    [Fact]
    public async Task Trocar_descarta_a_reserva_pronta_do_outro_protagonista_e_repoe_os_lugares_do_nivel()
    {
        var daLia = GeradaPronta(100, protagonistaId: 1);
        var outraDaLia = GeradaPronta(101, protagonistaId: 1, temaId: 2);
        var doNoah = GeradaPronta(102, protagonistaId: 29);
        var (caso, _, _, fila, _) = Criar(daLia, outraDaLia, doNoah);

        await caso.Executar(1, "noah");

        Assert.Equal(SituacaoDaHistoria.Descartada, daLia.Situacao);
        Assert.Equal(SituacaoDaHistoria.Descartada, outraDaLia.Situacao);
        Assert.Equal(SituacaoDaHistoria.Pronta, doNoah.Situacao);
        var (usuarioId, temas) = Assert.Single(fila.TemasRepostos);
        Assert.Equal(1, usuarioId);
        Assert.Equal(["cafe", "restaurante"], temas);
    }

    [Fact]
    public async Task Escolher_o_mesmo_protagonista_so_tira_a_pendencia_sem_repor_a_reserva()
    {
        var daLia = GeradaPronta(100, protagonistaId: 1);
        var (caso, _, _, fila, usuario) = Criar(daLia);

        await caso.Executar(1, "lia");

        Assert.Equal((1, false), (usuario.ProtagonistaId, usuario.EscolhaDeProtagonistaPendente));
        Assert.Equal(SituacaoDaHistoria.Pronta, daLia.Situacao);
        Assert.Empty(fila.TemasRepostos);
    }

    [Fact]
    public async Task Usuario_inexistente_devolve_falso()
    {
        var (caso, _, _, fila, _) = Criar();

        Assert.False(await caso.Executar(99, "noah"));
        Assert.Empty(fila.TemasRepostos);
    }
}
