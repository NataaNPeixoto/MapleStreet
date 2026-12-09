using Idioma.Aplicacao.Niveis;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class AvancarNivelTestes
{
    private readonly TentativasFalsas tentativas = new();
    private readonly FilaDeReservaFalsa reserva = new();
    private readonly NiveisFalsos niveis = new();
    private readonly Nivel a2 = NiveisDeTeste.A2();
    private readonly Nivel b1 = NiveisDeTeste.B1();
    private readonly Tema cafe;
    private readonly UsuariosFalsos usuarios;

    public AvancarNivelTestes()
    {
        cafe = new Tema { Id = 1, Codigo = "cafe", Ordem = 1, Nivel = a2 };
        DegrausDeTeste.Para(cafe, primeiroId: 1);
        a2.Temas = [cafe];
        b1.Temas = [new Tema { Id = 8, Codigo = "entrevista", Ordem = 8, Nivel = b1 }, new Tema { Id = 7, Codigo = "hotel", Ordem = 7, Nivel = b1 }];
        niveis.Todos.AddRange([b1, a2]);
        usuarios = new UsuariosFalsos(new Usuario { Id = 1, Nome = "Natan", NivelAtualId = a2.Id, NivelAtual = a2 });
        usuarios.Niveis.AddRange([a2, b1]);
    }

    private AvancarNivel Criar() => new(usuarios, niveis, tentativas, reserva);

    private void ConcluiuOCafe()
    {
        var id = 100;
        foreach (var degrau in cafe.Degraus)
        {
            for (var i = 0; i < 2; i++, id++)
            {
                tentativas.Todas.Add(new Tentativa
                {
                    UsuarioId = 1, HistoriaId = id, Historia = new Historia { Id = id, TemaId = cafe.Id, DegrauId = degrau.Id },
                    Acertos = 4, TotalDeInteracoes = 4, ConcluidaEm = new DateTime(2026, 12, 9, 10, id - 100, 0),
                });
            }
        }
    }

    [Fact]
    public async Task Com_todos_os_lugares_concluidos_entra_no_nivel_seguinte_e_pede_a_reserva_dos_lugares_dele()
    {
        ConcluiuOCafe();

        var nivel = await Criar().Executar(1);

        Assert.Equal(new NivelAvancadoDto("B1", "Intermediário", "Maple Avenue"), nivel);
        Assert.Equal([(1, a2.Id, b1.Id)], usuarios.Mudancas);
        var pedido = Assert.Single(reserva.TemasRepostos);
        Assert.Equal(1, pedido.UsuarioId);
        Assert.Equal(["hotel", "entrevista"], pedido.Temas);
    }

    [Fact]
    public async Task Com_lugar_por_concluir_e_recusado_sem_mudar_nada()
    {
        var erro = await Assert.ThrowsAsync<AvancoDeNivelRecusado>(() => Criar().Executar(1));

        Assert.Equal(AvancarNivel.NivelIncompleto, erro.Message);
        Assert.Empty(usuarios.Mudancas);
        Assert.Empty(reserva.TemasRepostos);
    }

    [Fact]
    public async Task Nivel_seguinte_sem_lugares_e_recusado()
    {
        ConcluiuOCafe();
        b1.Temas = [];

        var erro = await Assert.ThrowsAsync<AvancoDeNivelRecusado>(() => Criar().Executar(1));

        Assert.Equal(AvancarNivel.SemProximoNivel, erro.Message);
        Assert.Empty(usuarios.Mudancas);
    }

    [Fact]
    public async Task No_ultimo_nivel_e_recusado()
    {
        ConcluiuOCafe();
        niveis.Todos.Remove(b1);

        var erro = await Assert.ThrowsAsync<AvancoDeNivelRecusado>(() => Criar().Executar(1));

        Assert.Equal(AvancarNivel.SemProximoNivel, erro.Message);
    }

    [Fact]
    public async Task So_sobe_um_nivel_e_nao_pula_o_seguinte()
    {
        ConcluiuOCafe();
        var b2 = new Nivel { Id = 3, Codigo = "B2", Ordem = 4, Temas = [new Tema { Codigo = "jornal" }] };
        niveis.Todos.Add(b2);

        var nivel = await Criar().Executar(1);

        Assert.Equal("B1", nivel!.Codigo);
    }

    [Fact]
    public async Task Se_outro_pedido_ja_subiu_o_usuario_e_recusado_sem_pedir_reserva()
    {
        ConcluiuOCafe();
        usuarios.AceitarMudanca = false;

        await Assert.ThrowsAsync<AvancoDeNivelRecusado>(() => Criar().Executar(1));

        Assert.Empty(reserva.TemasRepostos);
    }

    [Fact]
    public async Task Usuario_inexistente_devolve_nulo()
    {
        Assert.Null(await Criar().Executar(99));
    }
}
