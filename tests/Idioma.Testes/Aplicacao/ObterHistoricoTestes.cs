using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Progresso;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class ObterHistoricoTestes
{
    private static Tentativa Jogada(int temaId, string codigo, int ordem, int historiaId, int dia, int acertos)
        => new()
        {
            UsuarioId = 1,
            HistoriaId = historiaId,
            Historia = new Historia
            {
                Id = historiaId, TemaId = temaId, Titulo = $"História {historiaId}", Tema = new Tema { Id = temaId, Codigo = codigo, Nome = codigo, Ordem = ordem },
                DegrauId = 10 * temaId + historiaId % 3, Degrau = new Degrau { Ordem = 1 + historiaId % 3, Nome = $"Degrau {1 + historiaId % 3}" },
            },
            ConcluidaEm = new DateTime(2026, 11, dia),
            Acertos = acertos,
            TotalDeInteracoes = 4,
            XpGanho = 10 + 5 * acertos,
        };

    [Fact]
    public async Task Agrupa_por_tema_na_ordem_do_nivel_com_a_mais_recente_primeiro()
    {
        var tentativas = new TentativasFalsas();
        tentativas.Todas.AddRange([Jogada(2, "trabalho", 2, 9, 3, 2), Jogada(1, "cafe", 1, 1, 1, 3), Jogada(1, "cafe", 1, 1, 5, 4)]);

        var historico = await new ObterHistorico(tentativas).Executar(1);

        Assert.Equal(["cafe", "trabalho"], historico.Temas.Select(t => t.Codigo));
        Assert.Equal([4, 3], historico.Temas[0].Historias.Select(h => h.Acertos));
    }

    [Fact]
    public async Task Marca_a_data_de_conclusao_como_UTC()
    {
        // O banco devolve DateTime sem Kind; sem a marca, o JSON sai sem "Z" e o navegador lê como hora local.
        var tentativas = new TentativasFalsas();
        var tentativa = Jogada(1, "cafe", 1, 1, 8, 3);
        tentativa.ConcluidaEm = new DateTime(2026, 11, 8, 1, 30, 0, DateTimeKind.Unspecified);
        tentativas.Todas.Add(tentativa);

        var jogada = (await new ObterHistorico(tentativas).Executar(1)).Temas[0].Historias[0];

        Assert.Equal(DateTimeKind.Utc, jogada.ConcluidaEm.Kind);
        Assert.Equal(new DateTime(2026, 11, 8, 1, 30, 0), jogada.ConcluidaEm);
    }

    [Fact]
    public async Task Sem_tentativas_o_historico_e_vazio()
    {
        Assert.Empty((await new ObterHistorico(new TentativasFalsas()).Executar(1)).Temas);
    }

    [Fact]
    public async Task Cada_jogada_traz_o_degrau_da_historia()
    {
        var tentativas = new TentativasFalsas();
        tentativas.Todas.AddRange([Jogada(1, "cafe", 1, 1, 1, 3), Jogada(1, "cafe", 1, 2, 2, 4)]);

        var historico = await new ObterHistorico(tentativas).Executar(1);

        Assert.Equal([new DegrauResumoDto(3, "Degrau 3"), new DegrauResumoDto(2, "Degrau 2")], historico.Temas[0].Historias.Select(h => h.Degrau));
    }
}
