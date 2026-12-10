using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Api;

/// Degraus de ponta a ponta (spec 2026-12-07, entrega 15). Cada teste usa uma conta nova (independe da ordem)
/// e apaga no fim as histórias geradas que criou, com as tentativas e os registros delas.
[Collection("Api")]
public sealed class DegrausApiTestes(FabricaDaApi fabrica) : IAsyncLifetime
{
    /// Todas certas na história-base do café (e nas geradas a partir dela).
    private static readonly NovaTentativaDto TudoCertoNoCafe = new(
        new DateTime(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(6, 0, null), new(8, 1, null), new(11, null, "are")]);

    private readonly List<int> usuarios = [];

    public Task InitializeAsync()
    {
        fabrica.GeradorDeHistorias.Reiniciar();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var geradas = banco.Historias.Where(h => h.UsuarioId != null && usuarios.Contains(h.UsuarioId.Value)).Select(h => h.Id);
        await banco.RegistrosDeGeracao.Where(r => usuarios.Contains(r.UsuarioId)).ExecuteDeleteAsync();
        await banco.Tentativas.Where(t => geradas.Contains(t.HistoriaId)).ExecuteDeleteAsync();
        await banco.Historias.Where(h => h.UsuarioId != null && usuarios.Contains(h.UsuarioId.Value)).ExecuteDeleteAsync();
    }

    private async Task<(HttpClient Cliente, int UsuarioId)> NovaConta()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);
        usuarios.Add(usuarioId);
        return (cliente, usuarioId);
    }

    /// Uma segunda história do degrau 1 do café, gerada (pronta) para o usuário.
    private async Task<int> GeradaNoDegrau1DoCafe(int usuarioId)
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var historia = new Historia
        {
            TemaId = 1, DegrauId = 1, UsuarioId = usuarioId, Origem = OrigemDaHistoria.Gerada, Situacao = SituacaoDaHistoria.Pronta,
            Titulo = "Mais um café", Conteudo = HistoriaBaseDoCafe.Json, CriadaEm = DateTime.UtcNow,
        };
        banco.Historias.Add(historia);
        await banco.SaveChangesAsync();
        return historia.Id;
    }

    private static async Task<ResultadoDaTentativaDto> Jogar(HttpClient cliente, int historiaId)
    {
        var resposta = await cliente.PostAsJsonAsync($"/api/historias/{historiaId}/tentativas", TudoCertoNoCafe);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return (await resposta.Content.ReadFromJsonAsync<ResultadoDaTentativaDto>())!;
    }

    [Fact]
    public async Task Conta_nova_ve_cada_lugar_com_tres_degraus_e_o_primeiro_atual()
    {
        var (cliente, _) = await NovaConta();

        var inicio = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");

        foreach (var tema in inicio.GetProperty("temas").EnumerateArray())
        {
            var degraus = tema.GetProperty("degraus").EnumerateArray().ToList();
            Assert.Equal([1, 2, 3], degraus.Select(d => d.GetProperty("ordem").GetInt32()));
            Assert.Equal([true, false, false], degraus.Select(d => d.GetProperty("atual").GetBoolean()));
            Assert.Equal([false, true, true], degraus.Select(d => d.GetProperty("bloqueado").GetBoolean()));
            Assert.All(degraus, d => Assert.Equal((0, 2, 0.8m), (d.GetProperty("historiasConcluidas").GetInt32(), d.GetProperty("minimoDeHistorias").GetInt32(), d.GetProperty("acertoMinimo").GetDecimal())));
            Assert.Equal(1, tema.GetProperty("degrauAtual").GetInt32());
            Assert.False(tema.TryGetProperty("minimoDeHistorias", out _));
        }

        var cafe = inicio.GetProperty("temas")[0].GetProperty("degraus").EnumerateArray().Select(d => d.GetProperty("nome").GetString());
        Assert.Equal(["Pedir", "Escolher", "Resolver"], cafe);
        Assert.Equal(1, inicio.GetProperty("continuar").GetProperty("degrau").GetProperty("ordem").GetInt32());
    }

    [Fact]
    public async Task Concluir_duas_historias_do_degrau_1_do_cafe_abre_o_degrau_2_e_a_geracao_segue_a_meta_dele()
    {
        var (cliente, usuarioId) = await NovaConta();
        var segunda = await GeradaNoDegrau1DoCafe(usuarioId);

        var primeiro = await Jogar(cliente, 1);
        Assert.Null(primeiro.DegrauConcluido);

        var segundo = await Jogar(cliente, segunda);
        Assert.Equal(new DegrauResumoDto(1, "Pedir"), segundo.DegrauConcluido);
        Assert.Equal(new DegrauResumoDto(2, "Escolher"), segundo.ProximoDegrau);
        Assert.False(segundo.LugarConcluido);

        var inicio = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        var cafe = inicio.GetProperty("temas")[0];
        Assert.Equal(2, cafe.GetProperty("degrauAtual").GetInt32());
        Assert.Equal([true, false, false], cafe.GetProperty("degraus").EnumerateArray().Select(d => d.GetProperty("concluido").GetBoolean()));
        Assert.False(cafe.GetProperty("concluido").GetBoolean());

        var proxima = await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/cafe/proxima-historia");
        Assert.Equal((1001, HistoriaBaseDoCafeEscolher.Titulo), (proxima!.Id, proxima.Titulo));
        Assert.Equal(new DegrauResumoDto(2, "Escolher"), proxima.Degrau);
        Assert.Equal(3, proxima.Tema.TotalDeDegraus);

        var geracao = await cliente.PostAsync("/api/temas/cafe/historias", null);
        Assert.Equal(HttpStatusCode.Created, geracao.StatusCode);
        var pedido = fabrica.GeradorDeHistorias.Pedidos[^1];
        Assert.Equal((2, "Escolher", 12), (pedido.Degrau.Ordem, pedido.Degrau.Nome, pedido.Degrau.MaximoDePalavrasPorFrase));
        Assert.Contains("comparativos", pedido.Degrau.MetaDeLinguagem);
        Assert.Contains("pedir uma recomendação ao Marcus", pedido.Situacoes);

        var gerada = (await geracao.Content.ReadFromJsonAsync<ResultadoDaGeracaoDto>())!.HistoriaId!.Value;
        var historiaGerada = await cliente.GetFromJsonAsync<HistoriaDto>($"/api/historias/{gerada}");
        Assert.Equal(2, historiaGerada!.Degrau.Ordem);
        Assert.Equal(gerada, (await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/cafe/proxima-historia"))!.Id);
    }

    [Fact]
    public async Task Historico_mostra_o_degrau_de_cada_jogada()
    {
        var (cliente, _) = await NovaConta();
        await Jogar(cliente, 1);

        var historico = await cliente.GetFromJsonAsync<HistoricoDto>("/api/historico");

        var jogada = Assert.Single(historico!.Temas.Single(t => t.Codigo == "cafe").Historias);
        Assert.Equal(new DegrauResumoDto(1, "Pedir"), jogada.Degrau);
    }

    [Fact]
    public async Task Historias_base_dos_degraus_2_e_3_abrem_pelo_id_com_o_degrau()
    {
        var (cliente, _) = await NovaConta();

        foreach (var (id, tema, ordem) in new[] { (1001, "cafe", 2), (1002, "cafe", 3), (1004, "restaurante", 3), (1008, "trabalho", 3) })
        {
            var historia = await cliente.GetFromJsonAsync<HistoriaDto>($"/api/historias/{id}");
            Assert.Equal((tema, ordem), (historia!.Tema.Codigo, historia.Degrau.Ordem));
        }
    }

    [Fact]
    public async Task Historias_base_do_mercado_e_da_estacao_abrem_pelo_id_com_o_lugar_e_o_degrau()
    {
        var (cliente, _) = await NovaConta();

        foreach (var (id, tema, ordem) in new[] { (1101, "mercado", 1), (1102, "mercado", 2), (1103, "mercado", 3), (1104, "estacao", 1), (1105, "estacao", 2), (1106, "estacao", 3) })
        {
            var historia = await cliente.GetFromJsonAsync<HistoriaDto>($"/api/historias/{id}");
            Assert.Equal((tema, ordem, 3), (historia!.Tema.Codigo, historia.Degrau.Ordem, historia.Tema.TotalDeDegraus));
        }

        var proxima = await cliente.GetFromJsonAsync<HistoriaDto>("/api/temas/estacao/proxima-historia");
        Assert.Equal((1104, HistoriaBaseDaEstacao.Titulo), (proxima!.Id, proxima.Titulo));
    }

    [Fact]
    public async Task O_nivel_A2_so_conclui_e_libera_o_B1_com_os_seis_lugares_concluidos()
    {
        var (cliente, usuarioId) = await NovaConta();
        int[] lugares = [1, 2, 3, 4, 5, 6];

        foreach (var temaId in lugares[..5])
        {
            await ConcluirLugar(usuarioId, temaId);
        }

        var antes = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        Assert.Equal((5, 6), (antes.GetProperty("nivel").GetProperty("temasConcluidos").GetInt32(), antes.GetProperty("nivel").GetProperty("totalDeTemas").GetInt32()));
        Assert.False(antes.GetProperty("proximoNivel").GetProperty("liberado").GetBoolean());
        Assert.Equal("estacao", antes.GetProperty("continuar").GetProperty("codigoDoTema").GetString());

        await ConcluirLugar(usuarioId, 6);

        var depois = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        Assert.Equal(6, depois.GetProperty("nivel").GetProperty("temasConcluidos").GetInt32());
        Assert.True(depois.GetProperty("proximoNivel").GetProperty("liberado").GetBoolean());
    }

    /// Grava, direto no banco, 2 histórias com tudo certo em cada degrau do lugar: a base do degrau e uma gerada
    /// pronta para o usuário (mesmo conteúdo).
    private async Task ConcluirLugar(int usuarioId, int temaId)
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var bases = await banco.Historias.Where(h => h.TemaId == temaId && h.Origem == OrigemDaHistoria.Base && h.ProtagonistaId == Usuario.ProtagonistaPadraoId).ToListAsync();
        Assert.Equal(3, bases.Count);
        var quando = new DateTime(2026, 12, 8, 9, 0, 0, DateTimeKind.Utc);
        foreach (var historiaBase in bases)
        {
            var gerada = new Historia
            {
                TemaId = temaId, DegrauId = historiaBase.DegrauId, UsuarioId = usuarioId, Origem = OrigemDaHistoria.Gerada,
                Situacao = SituacaoDaHistoria.Pronta, Titulo = $"Outra de {historiaBase.Titulo}", Conteudo = historiaBase.Conteudo, CriadaEm = quando,
            };
            banco.Historias.Add(gerada);
            await banco.SaveChangesAsync();
            foreach (var historiaId in new[] { historiaBase.Id, gerada.Id })
            {
                banco.Tentativas.Add(new Tentativa
                {
                    UsuarioId = usuarioId, HistoriaId = historiaId, IniciadaEm = quando, ConcluidaEm = quando = quando.AddMinutes(1),
                    Acertos = 4, TotalDeInteracoes = 4, XpGanho = 40,
                });
            }
            await banco.SaveChangesAsync();
        }
    }
}
