using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class SelecionarPalavrasDeReforcoTestes
{
    private static PalavraDoUsuario Palavra(string termo, int vista, int errada, int dia = 1)
        => new() { UsuarioId = 1, Termo = termo, VezesVista = vista, VezesErrada = errada, UltimaVez = new DateTime(2026, 11, dia) };

    [Fact]
    public void So_entram_as_que_precisam_de_reforco()
    {
        var selecionadas = SelecionarPalavrasDeReforco.Selecionar(
        [
            Palavra("latte", vista: 4, errada: 0),
            Palavra("receipt", vista: 4, errada: 1),
            Palavra("muffin", vista: 5, errada: 1),
        ]);

        Assert.Equal(["receipt"], selecionadas);
    }

    [Fact]
    public void Ordena_pela_taxa_de_erro_depois_pela_mais_antiga_e_pelo_termo()
    {
        var selecionadas = SelecionarPalavrasDeReforco.Selecionar(
        [
            Palavra("change", vista: 2, errada: 1, dia: 9),
            Palavra("receipt", vista: 1, errada: 1, dia: 5),
            Palavra("to go", vista: 2, errada: 1, dia: 3),
            Palavra("for here", vista: 4, errada: 2, dia: 3),
        ]);

        Assert.Equal(["receipt", "for here", "to go", "change"], selecionadas);
    }

    [Fact]
    public void Devolve_no_maximo_cinco()
    {
        var palavras = Enumerable.Range(1, 8).Select(i => Palavra($"termo{i}", vista: 10, errada: i)).ToList();

        var selecionadas = SelecionarPalavrasDeReforco.Selecionar(palavras);

        Assert.Equal(["termo8", "termo7", "termo6", "termo5", "termo4"], selecionadas);
    }

    [Fact]
    public void Respeita_o_maximo_pedido()
    {
        var selecionadas = SelecionarPalavrasDeReforco.Selecionar([Palavra("a", 1, 1), Palavra("b", 1, 1)], maximo: 1);

        Assert.Equal(["a"], selecionadas);
    }

    [Fact]
    public void Sem_palavras_devolve_lista_vazia()
    {
        Assert.Empty(SelecionarPalavrasDeReforco.Selecionar([]));
    }
}
