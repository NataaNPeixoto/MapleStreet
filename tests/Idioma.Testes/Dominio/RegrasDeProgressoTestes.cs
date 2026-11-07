using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Testes.Dominio;

public class RegrasDeProgressoTestes
{
    private static Tentativa Tentativa(int historiaId, int acertos, int total, int dia)
        => new() { HistoriaId = historiaId, Acertos = acertos, TotalDeInteracoes = total, ConcluidaEm = new DateTime(2026, 11, dia) };

    [Theory]
    [InlineData(0, 10)]
    [InlineData(3, 25)]
    [InlineData(4, 30)]
    public void Xp_e_10_pela_historia_mais_5_por_acerto(int acertos, int esperado)
    {
        Assert.Equal(esperado, RegrasDeProgresso.CalcularXp(acertos));
    }

    [Fact]
    public void Sem_tentativas_nao_ha_progresso()
    {
        var progresso = RegrasDeProgresso.CalcularProgressoDoTema([], 3, 0.8m);

        Assert.Equal(new ProgressoDoTema(0, null, false), progresso);
    }

    [Fact]
    public void Conta_historias_distintas_e_usa_a_ultima_tentativa_de_cada_uma()
    {
        var tentativas = new[] { Tentativa(1, 1, 4, 1), Tentativa(1, 4, 4, 2), Tentativa(2, 2, 4, 3) };

        var progresso = RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 3, 0.8m);

        Assert.Equal(2, progresso.HistoriasConcluidas);
        Assert.Equal(0.75m, progresso.AcertoMedio);
        Assert.False(progresso.Concluido);
    }

    [Fact]
    public void Conclui_com_o_minimo_de_historias_e_acerto_suficiente()
    {
        var tentativas = new[] { Tentativa(1, 4, 4, 1), Tentativa(2, 3, 4, 2), Tentativa(3, 4, 4, 3) };

        Assert.True(RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 3, 0.8m).Concluido);
        Assert.False(RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 4, 0.8m).Concluido);
        Assert.False(RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 3, 0.95m).Concluido);
    }
}
