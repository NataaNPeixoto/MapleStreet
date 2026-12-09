using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Api;

/// Dois protagonistas (entrega 20, ADR 021): a escolha depois do cadastro, a troca pelo menu e a versão da história
/// servida para o protagonista da conta. Cada teste usa uma conta nova (o banco é compartilhado pela coleção).
[Collection("Api")]
public class ProtagonistaApiTestes(FabricaDaApi fabrica) : IAsyncLifetime
{
    /// Tudo certo na história do café (degrau 1), nas duas versões (mesmas respostas).
    private static readonly NovaTentativaDto TudoCertoNoCafe = new(
        new DateTime(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(6, 0, null), new(8, 1, null), new(11, null, "are")]);

    public Task InitializeAsync()
    {
        fabrica.FilaDeReserva.Limpar();
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static async Task<JsonElement> Ler(HttpClient cliente, string rota)
    {
        var resposta = await cliente.GetAsync(rota);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await resposta.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static Task<HttpResponseMessage> Escolher(HttpClient cliente, string? codigo)
        => cliente.PutAsJsonAsync("/api/conta/protagonista", new { codigo });

    private static string[] Codigos(JsonElement personagens) => [.. personagens.EnumerateArray().Select(p => p.GetProperty("codigo").GetString()!)];

    private static string Falantes(JsonElement historia)
        => string.Join(',', historia.GetProperty("conteudo").GetProperty("passos").EnumerateArray()
            .Where(p => p.TryGetProperty("falante", out _))
            .Select(p => p.GetProperty("falante").GetString())
            .Distinct());

    [Fact]
    public async Task Conta_nova_ainda_nao_escolheu_e_comeca_com_a_Lia()
    {
        var (cliente, _) = await fabrica.CriarClienteComNovaConta();

        var inicio = await Ler(cliente, "/api/inicio");

        var usuario = inicio.GetProperty("usuario");
        Assert.False(usuario.GetProperty("escolheuProtagonista").GetBoolean());
        Assert.Equal("lia", usuario.GetProperty("protagonista").GetProperty("codigo").GetString());
        Assert.Equal("Lia", usuario.GetProperty("protagonista").GetProperty("nome").GetString());
        Assert.Equal([("lia", "Lia"), ("noah", "Noah")],
            inicio.GetProperty("protagonistas").EnumerateArray().Select(p => (p.GetProperty("codigo").GetString(), p.GetProperty("nome").GetString())));
        var cafe = inicio.GetProperty("temas").EnumerateArray().First(t => t.GetProperty("codigo").GetString() == "cafe");
        Assert.Equal(["lia", "marcus"], Codigos(cafe.GetProperty("personagens")));
    }

    /// O fluxo da spec: uma conta nova escolhe o Noah, recebe o café do Noah, joga, troca para a Lia pelo menu sem perder
    /// o progresso e recebe a versão da Lia — que conta como a mesma história (já jogada).
    [Fact]
    public async Task Conta_nova_escolhe_o_Noah_joga_o_cafe_dele_e_troca_para_a_Lia_sem_perder_o_progresso()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);

        Assert.Equal(HttpStatusCode.NoContent, (await Escolher(cliente, "noah")).StatusCode);

        var inicio = await Ler(cliente, "/api/inicio");
        Assert.True(inicio.GetProperty("usuario").GetProperty("escolheuProtagonista").GetBoolean());
        Assert.Equal("noah", inicio.GetProperty("usuario").GetProperty("protagonista").GetProperty("codigo").GetString());
        var cafe = inicio.GetProperty("temas").EnumerateArray().First(t => t.GetProperty("codigo").GetString() == "cafe");
        Assert.Equal(["noah", "marcus"], Codigos(cafe.GetProperty("personagens")));
        Assert.Equal(["noah", "marcus"], Codigos(inicio.GetProperty("continuar").GetProperty("personagens")));
        Assert.Equal("O primeiro café na Maple Street", inicio.GetProperty("continuar").GetProperty("tituloDaHistoria").GetString());

        var doNoah = await Ler(cliente, "/api/temas/cafe/proxima-historia");
        Assert.Equal(2001, doNoah.GetProperty("id").GetInt32());
        Assert.Equal("noah", doNoah.GetProperty("protagonista").GetProperty("codigo").GetString());
        Assert.Equal("Noah", doNoah.GetProperty("protagonista").GetProperty("nome").GetString());
        Assert.Equal(["noah", "marcus"], Codigos(doNoah.GetProperty("personagens")));
        Assert.Equal("marcus,noah", Falantes(doNoah));
        var narracao = doNoah.GetProperty("conteudo").GetProperty("passos")[0].GetProperty("texto").GetString();
        Assert.Contains("ele entra", narracao);
        Assert.False(doNoah.GetProperty("jaJogada").GetBoolean());

        var resultado = await cliente.PostAsJsonAsync("/api/historias/2001/tentativas", TudoCertoNoCafe);
        Assert.Equal(HttpStatusCode.OK, resultado.StatusCode);
        var xp = (await Ler(cliente, "/api/inicio")).GetProperty("xpTotal").GetInt32();
        Assert.Equal(30, xp);

        // Troca pelo menu: o progresso é da conta.
        Assert.Equal(HttpStatusCode.NoContent, (await Escolher(cliente, "lia")).StatusCode);

        var depois = await Ler(cliente, "/api/inicio");
        Assert.Equal("lia", depois.GetProperty("usuario").GetProperty("protagonista").GetProperty("codigo").GetString());
        Assert.Equal(xp, depois.GetProperty("xpTotal").GetInt32());
        var degrau1 = depois.GetProperty("temas").EnumerateArray().First(t => t.GetProperty("codigo").GetString() == "cafe")
            .GetProperty("degraus")[0];
        Assert.Equal(1, degrau1.GetProperty("historiasConcluidas").GetInt32());

        var daLia = await Ler(cliente, "/api/temas/cafe/proxima-historia");
        Assert.Equal(1, daLia.GetProperty("id").GetInt32());
        Assert.Equal("lia", daLia.GetProperty("protagonista").GetProperty("codigo").GetString());
        Assert.Equal(["lia", "marcus"], Codigos(daLia.GetProperty("personagens")));
        Assert.True(daLia.GetProperty("jaJogada").GetBoolean());

        // Jogar a versão da Lia não conta como uma segunda história do degrau.
        (await cliente.PostAsJsonAsync("/api/historias/1/tentativas", TudoCertoNoCafe)).EnsureSuccessStatusCode();
        var degrauDepois = (await Ler(cliente, "/api/inicio")).GetProperty("temas").EnumerateArray()
            .First(t => t.GetProperty("codigo").GetString() == "cafe").GetProperty("degraus")[0];
        Assert.Equal((1, false), (degrauDepois.GetProperty("historiasConcluidas").GetInt32(), degrauDepois.GetProperty("concluido").GetBoolean()));

        // O Histórico mantém a versão jogada: rejogar a 2001 devolve o Noah.
        var historico = await Ler(cliente, "/api/historico");
        var jogadas = historico.GetProperty("temas")[0].GetProperty("historias").EnumerateArray().Select(h => h.GetProperty("historiaId").GetInt32()).ToList();
        Assert.Equal([1, 2001], jogadas);
        var rejogada = await Ler(cliente, "/api/historias/2001");
        Assert.Equal("noah", rejogada.GetProperty("protagonista").GetProperty("codigo").GetString());
        Assert.Equal(["noah", "marcus"], Codigos(rejogada.GetProperty("personagens")));
        Assert.True(usuarioId > 1);
    }

    [Fact]
    public async Task Trocar_descarta_a_reserva_pronta_do_outro_protagonista_e_pede_a_do_nivel_atual()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);
        int daLia;
        using (var escopo = fabrica.Services.CreateScope())
        {
            var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
            var gerada = new Historia
            {
                TemaId = 1, DegrauId = 1, UsuarioId = usuarioId, ProtagonistaId = 1, Origem = OrigemDaHistoria.Gerada,
                Situacao = SituacaoDaHistoria.Pronta, Titulo = "Reserva da Lia", Conteudo = await banco.Historias.Where(h => h.Id == 1).Select(h => h.Conteudo).SingleAsync(),
                CriadaEm = new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc),
            };
            banco.Historias.Add(gerada);
            await banco.SaveChangesAsync();
            daLia = gerada.Id;
        }

        Assert.Equal(daLia, (await Ler(cliente, "/api/temas/cafe/proxima-historia")).GetProperty("id").GetInt32());
        fabrica.FilaDeReserva.Limpar();

        Assert.Equal(HttpStatusCode.NoContent, (await Escolher(cliente, "noah")).StatusCode);

        using (var escopo = fabrica.Services.CreateScope())
        {
            var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
            Assert.Equal(SituacaoDaHistoria.Descartada, await banco.Historias.Where(h => h.Id == daLia).Select(h => h.Situacao).SingleAsync());
        }

        Assert.Equal(2001, (await Ler(cliente, "/api/temas/cafe/proxima-historia")).GetProperty("id").GetInt32());
        var (usuario, temas) = Assert.Single(fabrica.FilaDeReserva.TemasRepostos);
        Assert.Equal(usuarioId, usuario);
        Assert.Equal(["cafe", "restaurante", "saude", "trabalho", "mercado", "estacao"], temas);
    }

    [Theory]
    [InlineData("marcus")]
    [InlineData("ninguem")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Codigo_que_nao_e_de_protagonista_responde_400_e_nao_muda_nada(string? codigo)
    {
        var (cliente, _) = await fabrica.CriarClienteComNovaConta();

        var resposta = await Escolher(cliente, codigo);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        Assert.Contains("não é um protagonista; escolha lia ou noah.", (await resposta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString());
        var usuario = (await Ler(cliente, "/api/inicio")).GetProperty("usuario");
        Assert.Equal(("lia", false), (usuario.GetProperty("protagonista").GetProperty("codigo").GetString(), usuario.GetProperty("escolheuProtagonista").GetBoolean()));
    }

    [Fact]
    public async Task Sem_sessao_responde_401()
    {
        var resposta = await Escolher(fabrica.CreateClient(), "noah");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Escolher_a_Lia_ao_fechar_a_tela_tira_a_pendencia()
    {
        var (cliente, _) = await fabrica.CriarClienteComNovaConta();

        Assert.Equal(HttpStatusCode.NoContent, (await Escolher(cliente, "lia")).StatusCode);

        var usuario = (await Ler(cliente, "/api/inicio")).GetProperty("usuario");
        Assert.Equal(("lia", true), (usuario.GetProperty("protagonista").GetProperty("codigo").GetString(), usuario.GetProperty("escolheuProtagonista").GetBoolean()));
    }

    [Fact]
    public async Task O_Noah_tem_voz_propria()
    {
        var (cliente, _) = await fabrica.CriarClienteComNovaConta();

        var texto = $"Hi! I'm Noah, from apartment {Random.Shared.Next(100, 999)}.";

        var resposta = await cliente.PostAsJsonAsync("/api/audios", new { texto, personagem = "noah", lento = false });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("am_fenrir+am_puck", fabrica.GeradorDeVoz.VozDe(texto));
    }
}
