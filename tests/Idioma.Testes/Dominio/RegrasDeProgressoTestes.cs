using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Testes.Dominio;

public class RegrasDeProgressoTestes
{
    private static readonly Degrau Pedir = new() { Id = 1, Ordem = 1, Nome = "Pedir", MinimoDeHistorias = 2, AcertoMinimo = 0.8m };
    private static readonly Degrau Escolher = new() { Id = 2, Ordem = 2, Nome = "Escolher", MinimoDeHistorias = 2, AcertoMinimo = 0.8m };
    private static readonly Degrau Resolver = new() { Id = 3, Ordem = 3, Nome = "Resolver", MinimoDeHistorias = 2, AcertoMinimo = 0.8m };
    private static readonly Degrau[] Degraus = [Pedir, Escolher, Resolver];

    private static Tentativa Tentativa(Degrau degrau, int historiaId, int acertos, int total, int dia, int hora = 0)
        => new()
        {
            HistoriaId = historiaId,
            Historia = new Historia { Id = historiaId, DegrauId = degrau.Id },
            Acertos = acertos,
            TotalDeInteracoes = total,
            ConcluidaEm = new DateTime(2026, 11, dia, hora, 0, 0),
        };

    [Theory]
    [InlineData(0, 10)]
    [InlineData(3, 25)]
    [InlineData(4, 30)]
    public void Xp_e_10_pela_historia_mais_5_por_acerto(int acertos, int esperado)
    {
        Assert.Equal(esperado, RegrasDeProgresso.CalcularXp(acertos));
    }

    [Fact]
    public void Sem_tentativas_o_primeiro_degrau_e_o_atual_e_os_outros_ficam_bloqueados()
    {
        var progresso = RegrasDeProgresso.CalcularProgressoDoTema(Degraus, []);

        Assert.Equal([1, 2, 3], progresso.Degraus.Select(d => d.Degrau.Ordem));
        Assert.All(progresso.Degraus, d => Assert.Equal((0, (decimal?)null, false), (d.HistoriasConcluidas, d.AcertoMedio, d.Concluido)));
        Assert.Same(Pedir, progresso.Atual!.Degrau);
        Assert.Equal([false, true, true], progresso.Degraus.Select(progresso.Bloqueado));
        Assert.False(progresso.Concluido);
        Assert.Same(Pedir, progresso.EmJogo!.Degrau);
    }

    [Fact]
    public void Conta_historias_distintas_do_degrau_e_usa_a_ultima_tentativa_de_cada_uma()
    {
        var tentativas = new[] { Tentativa(Pedir, 1, 1, 4, 1), Tentativa(Pedir, 1, 4, 4, 2), Tentativa(Pedir, 2, 2, 4, 3) };

        var degrau = RegrasDeProgresso.CalcularProgressoDoDegrau(Pedir, tentativas);

        Assert.Equal((2, (decimal?)0.75m, false), (degrau.HistoriasConcluidas, degrau.AcertoMedio, degrau.Concluido));
    }

    [Fact]
    public void Concluir_o_degrau_1_faz_do_degrau_2_o_atual()
    {
        var tentativas = new[] { Tentativa(Pedir, 1, 4, 4, 1), Tentativa(Pedir, 2, 3, 4, 2) };

        var progresso = RegrasDeProgresso.CalcularProgressoDoTema(Degraus, tentativas);

        Assert.True(progresso.Degraus[0].Concluido);
        Assert.Equal(0.875m, progresso.Degraus[0].AcertoMedio);
        Assert.Same(Escolher, progresso.Atual!.Degrau);
        Assert.Equal([false, false, true], progresso.Degraus.Select(progresso.Bloqueado));
    }

    [Fact]
    public void Precisa_do_minimo_de_historias_e_do_acerto_minimo()
    {
        Assert.False(RegrasDeProgresso.CalcularProgressoDoDegrau(Pedir, [Tentativa(Pedir, 1, 4, 4, 1)]).Concluido);
        Assert.False(RegrasDeProgresso.CalcularProgressoDoDegrau(Pedir, [Tentativa(Pedir, 1, 4, 4, 1), Tentativa(Pedir, 2, 2, 4, 2)]).Concluido);
    }

    [Fact]
    public void Degrau_concluido_continua_concluido_depois_de_rejogar_mal_mas_a_media_mostra_a_de_hoje()
    {
        var tentativas = new[] { Tentativa(Pedir, 1, 4, 4, 1), Tentativa(Pedir, 2, 4, 4, 2), Tentativa(Pedir, 1, 0, 4, 3) };

        var progresso = RegrasDeProgresso.CalcularProgressoDoTema(Degraus, tentativas);

        Assert.True(progresso.Degraus[0].Concluido);
        Assert.Equal(0.5m, progresso.Degraus[0].AcertoMedio);
        Assert.Same(Escolher, progresso.Atual!.Degrau);
    }

    [Fact]
    public void A_ordem_das_tentativas_e_a_de_conclusao_e_nao_a_da_lista()
    {
        // Rejogou mal antes de completar a 2ª história: nunca houve um momento com 2 histórias e média ≥ 80%.
        var tentativas = new[] { Tentativa(Pedir, 2, 4, 4, 3), Tentativa(Pedir, 1, 0, 4, 2), Tentativa(Pedir, 1, 4, 4, 1) };

        Assert.False(RegrasDeProgresso.CalcularProgressoDoDegrau(Pedir, tentativas).Concluido);
    }

    [Fact]
    public void Tentativas_de_outro_degrau_nao_contam()
    {
        var tentativas = new[] { Tentativa(Escolher, 5, 4, 4, 1), Tentativa(Escolher, 6, 4, 4, 2) };

        var progresso = RegrasDeProgresso.CalcularProgressoDoTema(Degraus, tentativas);

        Assert.Equal((0, false), (progresso.Degraus[0].HistoriasConcluidas, progresso.Degraus[0].Concluido));
        Assert.True(progresso.Degraus[1].Concluido);
        Assert.Same(Pedir, progresso.Atual!.Degrau);
        Assert.False(progresso.Bloqueado(progresso.Degraus[1]));
    }

    [Fact]
    public void Tres_degraus_concluidos_concluem_o_lugar_e_o_ultimo_fica_em_jogo()
    {
        var tentativas = Degraus.SelectMany((degrau, i) => new[]
        {
            Tentativa(degrau, 10 * degrau.Id, 4, 4, 1 + 2 * i), Tentativa(degrau, 10 * degrau.Id + 1, 4, 4, 2 + 2 * i),
        });

        var progresso = RegrasDeProgresso.CalcularProgressoDoTema([Resolver, Pedir, Escolher], tentativas);

        Assert.True(progresso.Concluido);
        Assert.Null(progresso.Atual);
        Assert.Same(Resolver, progresso.EmJogo!.Degrau);
        Assert.Equal([1, 2, 3], progresso.Degraus.Select(d => d.Degrau.Ordem));
        Assert.All(progresso.Degraus, d => Assert.False(progresso.Bloqueado(d)));
    }

    [Fact]
    public void Tema_sem_degraus_nao_conclui_nem_tem_degrau_em_jogo()
    {
        var progresso = RegrasDeProgresso.CalcularProgressoDoTema([], []);

        Assert.False(progresso.Concluido);
        Assert.Null(progresso.EmJogo);
    }

    [Fact]
    public void Nivel_concluido_exige_ao_menos_um_lugar_e_todos_concluidos()
    {
        var concluido = RegrasDeProgresso.CalcularProgressoDoTema([Pedir], [Tentativa(Pedir, 1, 4, 4, 1), Tentativa(Pedir, 2, 4, 4, 2)]);
        var aberto = RegrasDeProgresso.CalcularProgressoDoTema([Pedir], []);

        Assert.False(RegrasDeProgresso.NivelConcluido([]));
        Assert.False(RegrasDeProgresso.NivelConcluido([concluido, aberto]));
        Assert.True(RegrasDeProgresso.NivelConcluido([concluido, concluido]));
    }

    [Fact]
    public void Niveis_anteriores_e_o_atual_estao_alcancados_os_seguintes_nao()
    {
        var a2 = new Nivel { Ordem = 2 };
        var b1 = new Nivel { Ordem = 3 };

        Assert.True(RegrasDeProgresso.NivelAlcancado(a2, b1));
        Assert.True(RegrasDeProgresso.NivelAlcancado(b1, b1));
        Assert.False(RegrasDeProgresso.NivelAlcancado(b1, a2));
    }

    [Fact]
    public void So_avanca_com_o_nivel_atual_concluido_e_um_seguinte_com_lugares()
    {
        var concluido = RegrasDeProgresso.CalcularProgressoDoTema([Pedir], [Tentativa(Pedir, 1, 4, 4, 1), Tentativa(Pedir, 2, 4, 4, 2)]);
        var aberto = RegrasDeProgresso.CalcularProgressoDoTema([Pedir], []);
        var comLugares = new Nivel { Ordem = 3, Temas = [new Tema()] };
        var semLugares = new Nivel { Ordem = 4 };

        Assert.True(RegrasDeProgresso.PodeAvancar([concluido, concluido], comLugares));
        Assert.False(RegrasDeProgresso.PodeAvancar([concluido, aberto], comLugares));
        Assert.False(RegrasDeProgresso.PodeAvancar([concluido], semLugares));
        Assert.False(RegrasDeProgresso.PodeAvancar([concluido], null));
    }

    // Entrega 20 (ADR 021): a versão do Noah de uma história-base conta como a mesma história que a da Lia.
    private static Tentativa TentativaNaVersao(Degrau degrau, int historiaId, int? originalId, int acertos, int total, int dia)
    {
        var tentativa = Tentativa(degrau, historiaId, acertos, total, dia);
        tentativa.Historia!.HistoriaOriginalId = originalId;
        return tentativa;
    }

    [Fact]
    public void As_duas_versoes_de_uma_historia_base_contam_como_uma_historia_so()
    {
        // A base 1 (Lia) e a versão 2001 do Noah: a mesma história, jogada duas vezes.
        var tentativas = new[] { TentativaNaVersao(Pedir, 1, null, 4, 4, 1), TentativaNaVersao(Pedir, 2001, 1, 4, 4, 2) };

        var degrau = RegrasDeProgresso.CalcularProgressoDoDegrau(Pedir, tentativas);

        Assert.Equal((1, (decimal?)1m, false), (degrau.HistoriasConcluidas, degrau.AcertoMedio, degrau.Concluido));
    }

    [Fact]
    public void Uma_versao_do_Noah_e_outra_historia_da_Lia_concluem_o_degrau()
    {
        var tentativas = new[] { TentativaNaVersao(Pedir, 2001, 1, 4, 4, 1), TentativaNaVersao(Pedir, 7, null, 3, 4, 2) };

        var degrau = RegrasDeProgresso.CalcularProgressoDoDegrau(Pedir, tentativas);

        Assert.Equal((2, true), (degrau.HistoriasConcluidas, degrau.Concluido));
    }

    [Fact]
    public void A_chave_da_historia_e_a_original_ou_o_proprio_id()
    {
        Assert.Equal(1, RegrasDeProgresso.ChaveDa(new Historia { Id = 2001, HistoriaOriginalId = 1 }));
        Assert.Equal(7, RegrasDeProgresso.ChaveDa(new Historia { Id = 7 }));
        Assert.Equal(1, RegrasDeProgresso.ChaveDa(TentativaNaVersao(Pedir, 2001, 1, 1, 1, 1)));
        Assert.Equal(9, RegrasDeProgresso.ChaveDa(new Tentativa { HistoriaId = 9 }));
    }
}

