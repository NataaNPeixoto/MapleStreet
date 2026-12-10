using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Api;

/// Subida do A2 para o B1 (entrega 17, ADR 018) e do B1 para o B2 (entrega 18, ADR 019) de ponta a ponta. Cada teste usa uma conta nova (independe da ordem)
/// e apaga no fim as histórias geradas que criou, com as tentativas delas.
[Collection("Api")]
public sealed class NivelApiTestes(FabricaDaApi fabrica) : IAsyncLifetime
{
    /// Todas certas na história-base do degrau 1 do hotel (1201): compreensão, sua vez, escuta e completar.
    private static readonly NovaTentativaDto TudoCertoNoHotel = new(
        new DateTime(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(7, 0, null), new(10, 0, null), new(13, null, "key card")]);

    private static readonly string[] LugaresDoB1 = ["hotel", "entrevista", "consulta", "apartamento"];

    private static readonly string[] LugaresDoB2 = ["jornal", "assembleia", "escritorio", "cineclube"];

    private readonly List<int> usuarios = [];

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var geradas = banco.Historias.Where(h => h.UsuarioId != null && usuarios.Contains(h.UsuarioId.Value)).Select(h => h.Id);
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

    [Fact]
    public async Task Com_o_A2_incompleto_nao_avanca_e_os_lugares_do_B1_ficam_barrados()
    {
        var (cliente, _) = await NovaConta();

        var avancar = await cliente.PostAsync("/api/nivel/avancar", null);
        Assert.Equal(HttpStatusCode.Conflict, avancar.StatusCode);
        Assert.Equal(AvancarNivel.NivelIncompleto, (await avancar.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);

        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/temas/hotel/proxima-historia")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/historias/1201")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.PostAsJsonAsync("/api/historias/1201/tentativas", TudoCertoNoHotel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.PostAsync("/api/temas/hotel/historias", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/inicio?nivel=B1")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync("/api/inicio?nivel=Z9")).StatusCode);

        var inicio = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        Assert.Equal("A2", inicio.GetProperty("nivelAtual").GetString());
        Assert.Equal("Maple Street", inicio.GetProperty("nivel").GetProperty("bairro").GetString());
        Assert.False(inicio.GetProperty("nivel").GetProperty("ajuda").GetProperty("perguntasEmIngles").GetBoolean());
        var proximo = inicio.GetProperty("proximoNivel");
        Assert.Equal(("B1", "Maple Avenue", false, false),
            (proximo.GetProperty("codigo").GetString(), proximo.GetProperty("bairro").GetString(), proximo.GetProperty("liberado").GetBoolean(), proximo.GetProperty("emBreve").GetBoolean()));
    }

    [Fact]
    public async Task Concluir_o_A2_e_avancar_leva_a_Maple_Avenue_e_o_A2_continua_aberto()
    {
        var (cliente, usuarioId) = await NovaConta();
        foreach (var temaId in new[] { 1, 2, 3, 4, 5, 6 })
        {
            await ConcluirLugar(usuarioId, temaId);
        }

        var antes = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        Assert.True(antes.GetProperty("proximoNivel").GetProperty("liberado").GetBoolean());
        Assert.False(antes.GetProperty("proximoNivel").GetProperty("emBreve").GetBoolean());

        var avancar = await cliente.PostAsync("/api/nivel/avancar", null);
        Assert.Equal(HttpStatusCode.OK, avancar.StatusCode);
        Assert.Equal(new NivelAvancadoDto("B1", "Intermediário", "Maple Avenue"), await avancar.Content.ReadFromJsonAsync<NivelAvancadoDto>());
        Assert.Contains(fabrica.FilaDeReserva.TemasRepostos, pedido => pedido.UsuarioId == usuarioId && pedido.Temas.SequenceEqual(LugaresDoB1));

        // A Maple Avenue: 4 lugares com 3 degraus cada, ajuda do B1 e o seletor com os dois bairros.
        var inicio = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        var nivel = inicio.GetProperty("nivel");
        Assert.Equal(("B1", "Maple Avenue", true, 0, 4),
            (nivel.GetProperty("codigo").GetString(), nivel.GetProperty("bairro").GetString(), nivel.GetProperty("atual").GetBoolean(),
             nivel.GetProperty("temasConcluidos").GetInt32(), nivel.GetProperty("totalDeTemas").GetInt32()));
        var ajuda = nivel.GetProperty("ajuda");
        Assert.Equal((true, true, false, true),
            (ajuda.GetProperty("perguntasEmIngles").GetBoolean(), ajuda.GetProperty("traducaoEscondida").GetBoolean(),
             ajuda.GetProperty("devagarSoDepoisDeOuvir").GetBoolean(), ajuda.GetProperty("escutaFraseInteira").GetBoolean()));
        Assert.Equal("B1", inicio.GetProperty("nivelAtual").GetString());
        Assert.Equal(LugaresDoB1, inicio.GetProperty("temas").EnumerateArray().Select(t => t.GetProperty("codigo").GetString()));
        Assert.All(inicio.GetProperty("temas").EnumerateArray(), tema =>
        {
            Assert.Equal(3, tema.GetProperty("degraus").GetArrayLength());
            Assert.True(tema.GetProperty("temHistoria").GetBoolean());
        });
        Assert.Equal(["A2:Maple Street:False:True", "B1:Maple Avenue:True:False"],
            inicio.GetProperty("niveis").EnumerateArray().Select(n =>
                $"{n.GetProperty("codigo").GetString()}:{n.GetProperty("bairro").GetString()}:{n.GetProperty("atual").GetBoolean()}:{n.GetProperty("concluido").GetBoolean()}"));
        // O B2 já tem lugares (entrega 18): não está "em breve", só ainda não liberado.
        var proximo = inicio.GetProperty("proximoNivel");
        Assert.Equal(("B2", "Maple Heights", false, false),
            (proximo.GetProperty("codigo").GetString(), proximo.GetProperty("bairro").GetString(), proximo.GetProperty("liberado").GetBoolean(), proximo.GetProperty("emBreve").GetBoolean()));
        Assert.Equal("hotel", inicio.GetProperty("continuar").GetProperty("codigoDoTema").GetString());

        // A história do hotel: a base 1201, com perguntas em inglês e a ajuda do B1.
        var historia = await cliente.GetFromJsonAsync<JsonElement>("/api/temas/hotel/proxima-historia");
        Assert.Equal(1201, historia.GetProperty("id").GetInt32());
        Assert.Equal("Maple Avenue", historia.GetProperty("nivel").GetProperty("bairro").GetString());
        Assert.True(historia.GetProperty("ajuda").GetProperty("traducaoEscondida").GetBoolean());
        Assert.Equal(["lia", "hospede", "recepcionista"], historia.GetProperty("personagens").EnumerateArray().Select(p => p.GetProperty("codigo").GetString()));
        var registro = await cliente.PostAsJsonAsync("/api/historias/1201/tentativas", TudoCertoNoHotel);
        Assert.Equal(4, (await registro.Content.ReadFromJsonAsync<ResultadoDaTentativaDto>())!.Acertos);

        // O A2 continua aberto para rever, com a ajuda dele.
        var a2 = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio?nivel=A2");
        Assert.Equal(("A2", false, 6), (a2.GetProperty("nivel").GetProperty("codigo").GetString(), a2.GetProperty("nivel").GetProperty("atual").GetBoolean(),
            a2.GetProperty("temas").GetArrayLength()));
        var cafe = await cliente.GetFromJsonAsync<JsonElement>("/api/temas/cafe/proxima-historia");
        Assert.False(cafe.GetProperty("ajuda").GetProperty("perguntasEmIngles").GetBoolean());

        // Do B1 incompleto não se sobe para o B2; os lugares do B2 continuam barrados.
        var deNovo = await cliente.PostAsync("/api/nivel/avancar", null);
        Assert.Equal(HttpStatusCode.Conflict, deNovo.StatusCode);
        Assert.Equal(AvancarNivel.NivelIncompleto, (await deNovo.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/temas/jornal/proxima-historia")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/historias/1301")).StatusCode);
    }

    [Fact]
    public async Task Concluir_o_B1_e_avancar_leva_a_Maple_Heights_com_a_ajuda_do_B2_e_o_C1_em_breve()
    {
        var (cliente, usuarioId) = await NovaConta();
        foreach (var temaId in new[] { 1, 2, 3, 4, 5, 6 })
        {
            await ConcluirLugar(usuarioId, temaId);
        }

        Assert.Equal(HttpStatusCode.OK, (await cliente.PostAsync("/api/nivel/avancar", null)).StatusCode);
        foreach (var temaId in new[] { 7, 8, 9, 10 })
        {
            await ConcluirLugar(usuarioId, temaId);
        }

        var noB1 = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        var convite = noB1.GetProperty("proximoNivel");
        Assert.Equal(("B2", "Maple Heights", true, false),
            (convite.GetProperty("codigo").GetString(), convite.GetProperty("bairro").GetString(), convite.GetProperty("liberado").GetBoolean(), convite.GetProperty("emBreve").GetBoolean()));

        var avancar = await cliente.PostAsync("/api/nivel/avancar", null);
        Assert.Equal(HttpStatusCode.OK, avancar.StatusCode);
        Assert.Equal(new NivelAvancadoDto("B2", "Intermediário superior", "Maple Heights"), await avancar.Content.ReadFromJsonAsync<NivelAvancadoDto>());
        Assert.Contains(fabrica.FilaDeReserva.TemasRepostos, pedido => pedido.UsuarioId == usuarioId && pedido.Temas.SequenceEqual(LugaresDoB2));

        // A Maple Heights: 4 lugares com 3 degraus cada, a ajuda do B2, o seletor com os três bairros e o C1 em breve.
        var inicio = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");
        var nivel = inicio.GetProperty("nivel");
        Assert.Equal(("B2", "Maple Heights", true, 0, 4),
            (nivel.GetProperty("codigo").GetString(), nivel.GetProperty("bairro").GetString(), nivel.GetProperty("atual").GetBoolean(),
             nivel.GetProperty("temasConcluidos").GetInt32(), nivel.GetProperty("totalDeTemas").GetInt32()));
        AssertAjudaDoB2(nivel.GetProperty("ajuda"));
        Assert.Equal("B2", inicio.GetProperty("nivelAtual").GetString());
        Assert.Equal(LugaresDoB2, inicio.GetProperty("temas").EnumerateArray().Select(t => t.GetProperty("codigo").GetString()));
        Assert.All(inicio.GetProperty("temas").EnumerateArray(), tema =>
        {
            Assert.Equal(3, tema.GetProperty("degraus").GetArrayLength());
            Assert.True(tema.GetProperty("temHistoria").GetBoolean());
        });
        Assert.Equal(["A2:True", "B1:True", "B2:False"],
            inicio.GetProperty("niveis").EnumerateArray().Select(n => $"{n.GetProperty("codigo").GetString()}:{n.GetProperty("concluido").GetBoolean()}"));
        var proximo = inicio.GetProperty("proximoNivel");
        Assert.Equal(("C1", "Maple Park", false, true),
            (proximo.GetProperty("codigo").GetString(), proximo.GetProperty("bairro").GetString(), proximo.GetProperty("liberado").GetBoolean(), proximo.GetProperty("emBreve").GetBoolean()));

        // A história do jornal: a base 1301, com a ajuda do B2, narração em inglês e o elenco da redação.
        var historia = await cliente.GetFromJsonAsync<JsonElement>("/api/temas/jornal/proxima-historia");
        Assert.Equal(1301, historia.GetProperty("id").GetInt32());
        Assert.Equal("Maple Heights", historia.GetProperty("nivel").GetProperty("bairro").GetString());
        AssertAjudaDoB2(historia.GetProperty("ajuda"));
        Assert.Equal(["lia", "estagiario", "editora"], historia.GetProperty("personagens").EnumerateArray().Select(p => p.GetProperty("codigo").GetString()));
        Assert.StartsWith("It's Monday morning", historia.GetProperty("conteudo").GetProperty("passos")[0].GetProperty("texto").GetString());

        // O B1 continua aberto, com a ajuda dele.
        var hotel = await cliente.GetFromJsonAsync<JsonElement>("/api/temas/hotel/proxima-historia");
        Assert.False(hotel.GetProperty("ajuda").GetProperty("traducaoSoNoResumo").GetBoolean());

        // Do B2 não se pula para o C1 (sem lugares ainda).
        var deNovo = await cliente.PostAsync("/api/nivel/avancar", null);
        Assert.Equal(HttpStatusCode.Conflict, deNovo.StatusCode);
        Assert.Equal(AvancarNivel.SemProximoNivel, (await deNovo.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);
    }

    private static void AssertAjudaDoB2(JsonElement ajuda)
    {
        string[] campos = ["perguntasEmIngles", "traducaoEscondida", "devagarSoDepoisDeOuvir", "escutaFraseInteira", "traducaoSoNoResumo", "escutaFalaInteira", "narracaoEmIngles"];
        Assert.All(campos, campo => Assert.True(ajuda.GetProperty(campo).GetBoolean(), campo));
    }

    /// Grava, direto no banco, 2 histórias com tudo certo em cada degrau do lugar: a base do degrau e uma gerada
    /// pronta para o usuário (mesmo conteúdo).
    private async Task ConcluirLugar(int usuarioId, int temaId)
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var bases = await banco.Historias.Where(h => h.TemaId == temaId && h.Origem == OrigemDaHistoria.Base && h.ProtagonistaId == Usuario.ProtagonistaPadraoId).ToListAsync();
        Assert.Equal(3, bases.Count);
        var quando = new DateTime(2026, 12, 9, 9, 0, 0, DateTimeKind.Utc);
        foreach (var historiaBase in bases)
        {
            var gerada = new Historia
            {
                TemaId = temaId, DegrauId = historiaBase.DegrauId, UsuarioId = usuarioId, Origem = OrigemDaHistoria.Gerada,
                Situacao = SituacaoDaHistoria.Jogada, Titulo = $"Outra de {historiaBase.Titulo}", Conteudo = historiaBase.Conteudo, CriadaEm = quando,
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
