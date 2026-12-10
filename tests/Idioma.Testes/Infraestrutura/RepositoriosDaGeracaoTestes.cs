using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Temas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Idioma.Testes.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Testes.Infraestrutura;

/// Usa o banco IdiomaTestes da coleção "Api" e apaga, no fim de cada teste, o que criou
/// (uma história gerada que sobrasse mudaria a próxima história dos outros testes).
[Collection("Api")]
public sealed class RepositoriosDaGeracaoTestes(FabricaDaApi fabrica) : IAsyncLifetime
{
    private const int TemaDoCafe = 1;
    private const int DegrauPedir = 1;
    private const int DegrauEscolher = 2;
    private const int UsuarioPrincipal = 1;
    private static readonly DateTime Ontem = new(2026, 11, 19, 12, 0, 0, DateTimeKind.Utc);

    private readonly List<int> historiasCriadas = [];
    private int? outroUsuario;

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        await banco.RegistrosDeGeracao.Where(r => r.TemaId == TemaDoCafe).ExecuteDeleteAsync();
        await banco.Historias.Where(h => historiasCriadas.Contains(h.Id)).ExecuteDeleteAsync();
        if (outroUsuario is not null)
        {
            await banco.Usuarios.Where(u => u.Id == outroUsuario).ExecuteDeleteAsync();
        }
    }

    private const int Lia = 1;
    private const int Noah = 29;

    private async Task<int> CriarHistoria(
        SituacaoDaHistoria situacao, DateTime criadaEm, string situacaoDoConteudo = "pedir no balcão", int usuario = UsuarioPrincipal,
        int degrau = DegrauPedir, int protagonista = Lia)
    {
        using var escopo = fabrica.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
        var conteudo = SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json) with { Situacao = situacaoDoConteudo };
        var historia = new Historia
        {
            TemaId = TemaDoCafe, DegrauId = degrau, UsuarioId = usuario, ProtagonistaId = protagonista, Origem = OrigemDaHistoria.Gerada, Situacao = situacao,
            Titulo = "Gerada", Conteudo = SerializacaoDaHistoria.Escrever(conteudo), CriadaEm = criadaEm,
        };
        banco.Historias.Add(historia);
        await banco.SaveChangesAsync();
        historiasCriadas.Add(historia.Id);
        return historia.Id;
    }

    private async Task<T> Usar<T>(Func<IServiceProvider, Task<T>> acao)
    {
        using var escopo = fabrica.Services.CreateScope();
        return await acao(escopo.ServiceProvider);
    }

    private static IRepositorioDeHistorias Historias(IServiceProvider servicos) => servicos.GetRequiredService<IRepositorioDeHistorias>();

    private static IRepositorioDeGeracao Geracao(IServiceProvider servicos) => servicos.GetRequiredService<IRepositorioDeGeracao>();

    private async Task<SituacaoDaHistoria> SituacaoDa(int historiaId)
        => await Usar(s => s.GetRequiredService<IdiomaDbContext>().Historias.Where(h => h.Id == historiaId).Select(h => h.Situacao).SingleAsync());

    [Fact]
    public async Task Gerada_pronta_e_a_mais_antiga_do_usuario_no_tema_com_os_participantes()
    {
        using (var escopo = fabrica.Services.CreateScope())
        {
            var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
            var usuario = new Usuario { Nome = "Outro", NivelAtualId = 1, CriadoEm = Ontem };
            banco.Usuarios.Add(usuario);
            await banco.SaveChangesAsync();
            outroUsuario = usuario.Id;
        }

        await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem.AddHours(-3), usuario: outroUsuario.Value);
        await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem.AddHours(-2));
        await CriarHistoria(SituacaoDaHistoria.Gerando, Ontem.AddHours(-2));
        var maisAntiga = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem.AddHours(-1));
        await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem);

        await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem.AddHours(-4), degrau: DegrauEscolher);
        var doNoah = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem.AddHours(-5), protagonista: Noah);

        var historia = await Usar(s => Historias(s).ObterGeradaPronta(UsuarioPrincipal, DegrauPedir, Lia, default));

        Assert.Equal(maisAntiga, historia!.Id);
        Assert.Equal(["lia", "marcus", "noah"], historia.Tema!.Personagens.Select(p => p.Personagem!.Codigo).Order());
        Assert.Equal(("Pedir", 3), (historia.Degrau!.Nome, historia.Tema.Degraus.Count));
        Assert.Equal("lia", historia.Protagonista!.Codigo);
        Assert.Null(await Usar(s => Historias(s).ObterGeradaPronta(UsuarioPrincipal, 4, Lia, default)));
        Assert.Equal(doNoah, (await Usar(s => Historias(s).ObterGeradaPronta(UsuarioPrincipal, DegrauPedir, Noah, default)))!.Id);
    }

    [Fact]
    public async Task Geradas_prontas_do_usuario_vem_todas_da_mais_antiga_para_a_mais_nova_com_o_tema()
    {
        using (var escopo = fabrica.Services.CreateScope())
        {
            var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();
            var usuario = new Usuario { Nome = "Outro", NivelAtualId = 1, CriadoEm = Ontem };
            banco.Usuarios.Add(usuario);
            await banco.SaveChangesAsync();
            outroUsuario = usuario.Id;
        }

        await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem.AddHours(-3), usuario: outroUsuario.Value);
        await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem.AddHours(-2));
        var maisAntiga = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem.AddHours(-1));
        var maisNova = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem, degrau: DegrauEscolher);

        var geradas = await Usar(s => Historias(s).ListarGeradasProntas(UsuarioPrincipal, default));

        Assert.Equal([maisAntiga, maisNova], geradas.Select(h => h.Id));
        Assert.Equal([DegrauPedir, DegrauEscolher], geradas.Select(h => h.DegrauId));
        Assert.All(geradas, h => Assert.Equal("cafe", h.Tema!.Codigo));
        Assert.Empty(await Usar(s => Historias(s).ListarGeradasProntas(outroUsuario.Value + 1, default)));
    }

    [Fact]
    public async Task Descartar_fora_do_degrau_so_muda_as_geradas_prontas_do_usuario_no_tema_em_outro_degrau()
    {
        var doPedir = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem);
        var jogadaDoPedir = await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem);
        var doEscolher = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem, degrau: DegrauEscolher);

        var doEscolherDoNoah = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem, degrau: DegrauEscolher, protagonista: Noah);

        var descartadas = await Usar(s => Historias(s).DescartarGeradasProntasForaDe(UsuarioPrincipal, TemaDoCafe, DegrauEscolher, Lia, default));

        Assert.Equal(2, descartadas);
        Assert.Equal(SituacaoDaHistoria.Descartada, await SituacaoDa(doPedir));
        Assert.Equal(SituacaoDaHistoria.Descartada, await SituacaoDa(doEscolherDoNoah));
        Assert.Equal(SituacaoDaHistoria.Jogada, await SituacaoDa(jogadaDoPedir));
        Assert.Equal(SituacaoDaHistoria.Pronta, await SituacaoDa(doEscolher));
        Assert.Equal(SituacaoDaHistoria.Pronta, await SituacaoDa(1));
        Assert.Equal(0, await Usar(s => Historias(s).DescartarGeradasProntasForaDe(UsuarioPrincipal, 2, 4, Lia, default)));
    }

    [Fact]
    public async Task Descartar_de_outro_protagonista_muda_as_geradas_prontas_do_usuario_em_qualquer_tema()
    {
        var daLia = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem);
        var daLiaNoEscolher = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem, degrau: DegrauEscolher);
        var jogadaDaLia = await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem);
        var doNoah = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem, protagonista: Noah);

        var descartadas = await Usar(s => Historias(s).DescartarGeradasProntasDeOutroProtagonista(UsuarioPrincipal, Noah, default));

        Assert.Equal(2, descartadas);
        Assert.Equal(SituacaoDaHistoria.Descartada, await SituacaoDa(daLia));
        Assert.Equal(SituacaoDaHistoria.Descartada, await SituacaoDa(daLiaNoEscolher));
        Assert.Equal(SituacaoDaHistoria.Jogada, await SituacaoDa(jogadaDaLia));
        Assert.Equal(SituacaoDaHistoria.Pronta, await SituacaoDa(doNoah));
        Assert.Equal(SituacaoDaHistoria.Pronta, await SituacaoDa(2001));
    }

    [Fact]
    public async Task Base_do_degrau_vem_com_o_degrau_e_os_degraus_do_tema()
    {
        var doEscolher = await Usar(s => Historias(s).ObterBaseDoDegrau(DegrauEscolher, Lia, default));

        Assert.Equal((1001, "Escolher", 3), (doEscolher!.Id, doEscolher.Degrau!.Nome, doEscolher.Tema!.Degraus.Count));
        Assert.Equal(["lia", "marcus", "noah"], doEscolher.Tema.Personagens.Select(p => p.Personagem!.Codigo).Order());
        Assert.Equal(1, (await Usar(s => Historias(s).ObterBaseDoDegrau(DegrauPedir, Lia, default)))!.Id);
        Assert.Null(await Usar(s => Historias(s).ObterBaseDoDegrau(999, Lia, default)));
    }

    [Fact]
    public async Task A_base_do_degrau_na_versao_do_Noah_aponta_para_a_da_Lia()
    {
        var doNoah = await Usar(s => Historias(s).ObterBaseDoDegrau(DegrauPedir, Noah, default));
        var escolherDoNoah = await Usar(s => Historias(s).ObterBaseDoDegrau(DegrauEscolher, Noah, default));

        Assert.Equal((2001, 1, "noah"), (doNoah!.Id, doNoah.HistoriaOriginalId, doNoah.Protagonista!.Codigo));
        Assert.Equal((2005, 1001), (escolherDoNoah!.Id, escolherDoNoah.HistoriaOriginalId));
        Assert.Equal(doNoah.Titulo, (await Usar(s => Historias(s).ObterPorId(1, default)))!.Titulo);
        Assert.Contains("\"falante\": \"noah\"", doNoah.Conteudo);
    }

    [Fact]
    public async Task As_bases_prontas_tem_as_duas_versoes_de_cada_degrau()
    {
        var bases = await Usar(s => Historias(s).ListarBasesProntas(default));

        Assert.Equal(84, bases.Count);
        Assert.Equal(42, bases.Count(h => h.ProtagonistaId == Noah));
        Assert.All(bases.Where(h => h.ProtagonistaId == Noah), versao =>
            Assert.Contains(bases, original => original.Id == versao.HistoriaOriginalId && original.DegrauId == versao.DegrauId && original.ProtagonistaId == Lia));
    }

    [Fact]
    public async Task Os_protagonistas_sao_a_Lia_e_o_Noah()
    {
        var protagonistas = await Usar(s => s.GetRequiredService<IRepositorioDePersonagens>().ListarProtagonistas(default));

        Assert.Equal([("lia", "Lia"), ("noah", "Noah")], protagonistas.Select(p => (p.Codigo, p.Nome)));
    }

    [Fact]
    public async Task Tema_com_degraus_vem_com_os_tres_degraus_e_os_participantes()
    {
        var tema = await Usar(s => s.GetRequiredService<IRepositorioDeTemas>().ObterComDegraus("saude", default));

        Assert.Equal([(1, "Sintomas", 10), (2, "Posologia", 12), (3, "Remarcar e aconselhar", 14)],
            tema!.Degraus.OrderBy(d => d.Ordem).Select(d => (d.Ordem, d.Nome, d.MaximoDePalavrasPorFrase)));
        Assert.Equal(4, tema.Personagens.Count);
        Assert.Null(await Usar(s => s.GetRequiredService<IRepositorioDeTemas>().ObterComDegraus("padaria", default)));
    }

    [Fact]
    public async Task Marcar_como_jogada_so_muda_a_gerada_pronta()
    {
        var pronta = await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem);
        var gerando = await CriarHistoria(SituacaoDaHistoria.Gerando, Ontem);

        foreach (var id in new[] { pronta, gerando, 1 })
        {
            await Usar(async s => { await Historias(s).MarcarComoJogada(id, default); return 0; });
        }

        Assert.Equal(SituacaoDaHistoria.Jogada, await SituacaoDa(pronta));
        Assert.Equal(SituacaoDaHistoria.Gerando, await SituacaoDa(gerando));
        Assert.Equal(SituacaoDaHistoria.Pronta, await SituacaoDa(1));
    }

    [Fact]
    public async Task Obter_por_id_ignora_historias_gerando_ou_descartadas()
    {
        var gerando = await CriarHistoria(SituacaoDaHistoria.Gerando, Ontem);
        var descartada = await CriarHistoria(SituacaoDaHistoria.Descartada, Ontem);
        var jogada = await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem);

        Assert.Null(await Usar(s => Historias(s).ObterPorId(gerando, default)));
        Assert.Null(await Usar(s => Historias(s).ObterPorId(descartada, default)));
        Assert.NotNull(await Usar(s => Historias(s).ObterPorId(jogada, default)));
        Assert.NotNull(await Usar(s => Historias(s).ObterPorId(1, default)));
    }

    [Fact]
    public async Task Situacoes_recentes_vem_das_geradas_do_usuario_mais_recentes_primeiro()
    {
        await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem.AddHours(-3), "a mais antiga");
        await CriarHistoria(SituacaoDaHistoria.Jogada, Ontem.AddHours(-2), "pagar");
        await CriarHistoria(SituacaoDaHistoria.Descartada, Ontem.AddHours(-1), "descartada");
        await CriarHistoria(SituacaoDaHistoria.Pronta, Ontem, "pedir um muffin");

        var situacoes = await Usar(s => Geracao(s).SituacoesRecentes(UsuarioPrincipal, TemaDoCafe, 2, default));

        Assert.Equal(["pedir um muffin", "pagar"], situacoes);
    }

    [Fact]
    public async Task Tema_para_geracao_vem_com_o_nivel_os_degraus_e_os_personagens()
    {
        var tema = await Usar(s => Geracao(s).ObterTemaParaGeracao("cafe", default));

        Assert.Equal("A2", tema!.Nivel!.Codigo);
        Assert.Equal(["Pedir", "Escolher", "Resolver"], tema.Degraus.OrderBy(d => d.Ordem).Select(d => d.Nome));
        Assert.Equal(["lia", "noah"], tema.Personagens.Where(p => p.Protagonista).Select(p => p.Personagem!.Codigo).Order());
        Assert.Null(await Usar(s => Geracao(s).ObterTemaParaGeracao("inexistente", default)));
    }

    [Fact]
    public async Task Registro_e_historia_aprovada_sao_gravados_juntos()
    {
        int idDoRegistro;
        using (var escopo = fabrica.Services.CreateScope())
        {
            var geracao = Geracao(escopo.ServiceProvider);
            var historia = new Historia
            {
                TemaId = TemaDoCafe, DegrauId = DegrauPedir, UsuarioId = UsuarioPrincipal, Origem = OrigemDaHistoria.Gerada, Situacao = SituacaoDaHistoria.Pronta,
                Titulo = "Gerada", Conteudo = HistoriaBaseDoCafe.Json, CriadaEm = Ontem,
            };
            var registro = new RegistroDeGeracao
            {
                TemaId = TemaDoCafe, UsuarioId = UsuarioPrincipal, NumeroDaTentativa = 1, Sucesso = true,
                Erros = "Sugestão: x", DuracaoEmMs = 1500, Historia = historia, CriadoEm = Ontem,
            };
            geracao.AdicionarHistoria(historia);
            geracao.Adicionar(registro);
            await escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>().SaveChangesAsync();
            historiasCriadas.Add(historia.Id);
            idDoRegistro = registro.Id;
        }

        var gravado = await Usar(s => s.GetRequiredService<IdiomaDbContext>().RegistrosDeGeracao.AsNoTracking().SingleAsync(r => r.Id == idDoRegistro));
        Assert.Equal((historiasCriadas[0], true, "Sugestão: x", 1500), (gravado.HistoriaId!.Value, gravado.Sucesso, gravado.Erros, gravado.DuracaoEmMs));
    }
}
