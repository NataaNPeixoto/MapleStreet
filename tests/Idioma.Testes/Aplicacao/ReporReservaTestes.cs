using Idioma.Aplicacao.Niveis;
using System.Text.Json.Nodes;
using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Microsoft.Extensions.Logging.Abstractions;

namespace Idioma.Testes.Aplicacao;

public class ReporReservaTestes
{
    private static readonly DateTime Agora = new(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc);

    /// As falas da história-base do café, na ordem, sem repetir texto + falante.
    private static readonly (string Texto, string Voz)[] FalasDoCafe =
    [
        ("Good morning! Welcome to Maple Café.", "am_michael"),
        ("Hi! I'm Lia. I just moved here.", "af_heart"),
        ("Oh, welcome to the neighborhood!", "am_michael"),
        ("What would you like to drink?", "am_michael"),
        ("Hmm... what do you recommend?", "af_heart"),
        ("Try our cinnamon latte. It's very popular!", "am_michael"),
        ("cinnamon latte", "am_michael"),
        ("Sounds great! One cinnamon latte, please.", "af_heart"),
        ("That's four dollars.", "am_michael"),
        ("Here you are.", "af_heart"),
        ("Thank you! Have a nice day, Lia!", "am_michael"),
    ];

    private readonly GeracaoFalsa geracao = new(GerarHistoriaTestes.CriarCafe());
    private readonly VozFalsa voz = new();
    private readonly AudiosFalsos audios = new();
    private readonly TentativasFalsas tentativas = new();
    private readonly UsuariosNoNivel usuarios = new(NiveisDeTeste.A2());

    [Fact]
    public async Task Lugar_de_nivel_nao_alcancado_nao_e_reposto()
    {
        geracao.Temas[0].Nivel = NiveisDeTeste.B1();
        var (caso, gerador) = Criar([]);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(new ResultadoDaReposicao(SituacaoDaReposicao.ForaDoNivel, null, 0, 0), resultado);
        Assert.Empty(gerador.Pedidos);
    }

    private (ReporReserva Caso, GeradorFalso Gerador) Criar(Historia[] existentes, params object[] respostas)
    {
        var gerador = new GeradorFalso(null, respostas);
        var acesso = new AcessoAoNivel(usuarios);
        var gerarHistoria = new GerarHistoria(usuarios, geracao, new PalavrasFalsas(), tentativas, gerador, new RevisorFalso(), new UnidadeDeTrabalhoFalsa(), acesso, new RelogioFixo(Agora), NullLogger<GerarHistoria>.Instance);
        var personagens = new PersonagensFalsos(new Dictionary<string, string?> { ["lia"] = "af_heart", ["marcus"] = "am_michael" });
        var prepararAudio = new PrepararAudio(voz, audios, personagens);
        var caso = new ReporReserva(usuarios, new ObterProgressoDoTema(geracao, tentativas), new HistoriasDaGeracao(geracao, existentes), gerarHistoria, prepararAudio, acesso, NullLogger<ReporReserva>.Instance);
        return (caso, gerador);
    }

    private static Historia GeradaPronta(int degrauId = 1) => new()
    {
        Id = 7, TemaId = 1, DegrauId = degrauId, UsuarioId = 1, Tema = new Tema { Id = 1, Codigo = "cafe" },
        Origem = OrigemDaHistoria.Gerada, Situacao = SituacaoDaHistoria.Pronta, Titulo = "Já pronta",
        Conteudo = HistoriaBaseDoCafe.Json, CriadaEm = Agora.AddDays(-1),
    };

    [Fact]
    public async Task Se_ja_ha_uma_gerada_pronta_nao_gera_outra()
    {
        var (caso, gerador) = Criar([GeradaPronta()]);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(SituacaoDaReposicao.JaHavia, resultado.Situacao);
        Assert.Equal(7, resultado.HistoriaId);
        Assert.Empty(gerador.Pedidos);
        Assert.Empty(geracao.Historias);
    }

    [Fact]
    public async Task Se_ja_ha_uma_gerada_pronta_completa_os_audios_que_faltam()
    {
        var (caso, _) = Criar([GeradaPronta()]);
        await caso.Executar(1, "cafe");
        voz.Pedidos.Clear();

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal((FalasDoCafe.Length, 0), (resultado.AudiosPreparados, resultado.AudiosPendentes));
        Assert.Empty(voz.Pedidos);
    }

    [Fact]
    public async Task Gera_e_sintetiza_todas_as_falas_em_velocidade_normal()
    {
        var (caso, gerador) = Criar([], HistoriaBaseDoCafe.Json);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Single(gerador.Pedidos);
        var historia = Assert.Single(geracao.Historias);
        Assert.Equal((SituacaoDaReposicao.Gerada, (int?)historia.Id), (resultado.Situacao, resultado.HistoriaId));
        Assert.Equal((FalasDoCafe.Length, 0), (resultado.AudiosPreparados, resultado.AudiosPendentes));
        Assert.Equal(FalasDoCafe, voz.Pedidos.Select(p => (p.Texto, p.Voz)));
        Assert.All(voz.Pedidos, p => Assert.Equal(PrepararAudio.VelocidadeNormal, p.Velocidade));
    }

    [Fact]
    public async Task Nao_repete_a_mesma_fala_do_mesmo_falante()
    {
        var json = JsonNode.Parse(HistoriaBaseDoCafe.Json)!;
        var passos = json["passos"]!.AsArray();
        var ultima = passos[^1]!;
        passos.Add(ultima.DeepClone());
        var daLia = ultima.DeepClone();
        daLia["falante"] = "lia";
        passos.Add(daLia);
        var (caso, _) = Criar([], json.ToJsonString());

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(SituacaoDaReposicao.Gerada, resultado.Situacao);
        Assert.Equal(FalasDoCafe.Length + 1, resultado.AudiosPreparados);
        Assert.Equal(FalasDoCafe.Length + 1, voz.Pedidos.Count);
        Assert.Equal(("Thank you! Have a nice day, Lia!", "af_heart"), (voz.Pedidos[^1].Texto, voz.Pedidos[^1].Voz));
    }

    [Fact]
    public async Task Voz_indisponivel_aprova_a_historia_com_os_audios_pendentes()
    {
        voz.ProntoAte = 3;
        var (caso, _) = Criar([], HistoriaBaseDoCafe.Json);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(SituacaoDaReposicao.Gerada, resultado.Situacao);
        Assert.Single(geracao.Historias);
        Assert.Equal((3, FalasDoCafe.Length - 3), (resultado.AudiosPreparados, resultado.AudiosPendentes));
        Assert.Equal(3, voz.Pedidos.Count);
    }

    [Fact]
    public async Task Fala_que_nao_gera_audio_e_pulada()
    {
        voz.FalharCom = "Hi! I'm Lia. I just moved here.";
        var (caso, _) = Criar([], HistoriaBaseDoCafe.Json);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal((FalasDoCafe.Length - 1, 0), (resultado.AudiosPreparados, resultado.AudiosPendentes));
        Assert.Equal(FalasDoCafe.Length, voz.Pedidos.Count);
    }

    [Fact]
    public async Task Reprovada_nao_sintetiza_nada()
    {
        var reprovado = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json) with { Titulo = "" });
        var (caso, _) = Criar([], reprovado, reprovado, reprovado);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(new ResultadoDaReposicao(SituacaoDaReposicao.Reprovada, null, 0, 0), resultado);
        Assert.Empty(voz.Pedidos);
    }

    [Fact]
    public async Task Geracao_indisponivel_e_repassada()
    {
        var (caso, _) = Criar([], new GeracaoIndisponivel("Cota esgotada."));

        await Assert.ThrowsAsync<GeracaoIndisponivel>(() => caso.Executar(1, "cafe"));

        Assert.Empty(voz.Pedidos);
    }

    private void ConcluiuODegrau1()
    {
        foreach (var id in new[] { 50, 51 })
        {
            tentativas.Todas.Add(new Tentativa
            {
                UsuarioId = 1, HistoriaId = id, Historia = new Historia { Id = id, TemaId = 1, DegrauId = 1 },
                Acertos = 4, TotalDeInteracoes = 4, ConcluidaEm = Agora.AddMinutes(id),
            });
        }
    }

    [Fact]
    public async Task Descarta_a_reserva_do_degrau_concluido_e_gera_para_o_seguinte()
    {
        ConcluiuODegrau1();
        var doDegrau1 = GeradaPronta(degrauId: 1);
        var (caso, gerador) = Criar([doDegrau1], HistoriaBaseDoCafe.Json);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(SituacaoDaHistoria.Descartada, doDegrau1.Situacao);
        Assert.Equal(SituacaoDaReposicao.Gerada, resultado.Situacao);
        Assert.Equal(2, Assert.Single(gerador.Pedidos).Degrau.Ordem);
        Assert.Equal(2, Assert.Single(geracao.Historias).DegrauId);
    }

    /// ADR 021: a gerada pronta de outro protagonista (ex. uma geração que terminou depois da troca) sai do caminho e a
    /// reserva gera para o protagonista da conta (aqui, a Lia).
    [Fact]
    public async Task Descarta_a_reserva_de_outro_protagonista_e_gera_para_o_da_conta()
    {
        var doNoah = GeradaPronta();
        doNoah.ProtagonistaId = 29;
        var (caso, gerador) = Criar([doNoah], HistoriaBaseDoCafe.Json);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal(SituacaoDaHistoria.Descartada, doNoah.Situacao);
        Assert.Equal(SituacaoDaReposicao.Gerada, resultado.Situacao);
        Assert.Equal("lia", Assert.Single(gerador.Pedidos).Participantes.Single(p => p.Protagonista).Codigo);
        Assert.Equal(1, Assert.Single(geracao.Historias).ProtagonistaId);
    }

    [Fact]
    public async Task Mantem_a_reserva_do_degrau_em_jogo()
    {
        ConcluiuODegrau1();
        var doDegrau2 = GeradaPronta(degrauId: 2);
        var (caso, gerador) = Criar([doDegrau2]);

        var resultado = await caso.Executar(1, "cafe");

        Assert.Equal((SituacaoDaReposicao.JaHavia, (int?)7), (resultado.Situacao, resultado.HistoriaId));
        Assert.Equal(SituacaoDaHistoria.Pronta, doDegrau2.Situacao);
        Assert.Empty(gerador.Pedidos);
    }

    [Fact]
    public async Task Tema_inexistente_e_erro_de_validacao()
    {
        var (caso, _) = Criar([]);

        await Assert.ThrowsAsync<ErroDeValidacao>(() => caso.Executar(1, "padaria"));
    }

    /// Histórias já existentes mais as que a geração (falsa) salvar.
    private sealed class HistoriasDaGeracao(GeracaoFalsa geracao, Historia[] existentes) : IRepositorioDeHistorias
    {
        private IEnumerable<Historia> Todas => existentes.Concat(geracao.Historias);

        public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
            => Task.FromResult(Todas.FirstOrDefault(h => h.Id == id));

        public Task<Historia?> ObterGeradaPronta(int usuarioId, int degrauId, int protagonistaId, CancellationToken cancelamento)
            => Task.FromResult(existentes.FirstOrDefault(h => h.UsuarioId == usuarioId && h.DegrauId == degrauId && h.ProtagonistaId == protagonistaId
                                                              && h is { Origem: OrigemDaHistoria.Gerada, Situacao: SituacaoDaHistoria.Pronta }));

        public Task<int> DescartarGeradasProntasForaDe(int usuarioId, int temaId, int degrauId, int protagonistaId, CancellationToken cancelamento)
        {
            var descartar = existentes
                .Where(h => h.UsuarioId == usuarioId && h.TemaId == temaId && (h.DegrauId != degrauId || h.ProtagonistaId != protagonistaId)
                            && h is { Origem: OrigemDaHistoria.Gerada, Situacao: SituacaoDaHistoria.Pronta })
                .ToList();
            descartar.ForEach(h => h.Situacao = SituacaoDaHistoria.Descartada);
            return Task.FromResult(descartar.Count);
        }

        public Task<Historia?> ObterBaseDoDegrau(int degrauId, int protagonistaId, CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<int> DescartarGeradasProntasDeOutroProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento)
            => throw new NotSupportedException();

        public Task MarcarComoJogada(int historiaId, CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento) => throw new NotSupportedException();

        public Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento) => throw new NotSupportedException();
    }

    /// Fica "pronta" só nas primeiras `ProntoAte` sínteses; `FalharCom` faz um texto não gerar áudio.
    private sealed class VozFalsa : IGeradorDeVoz
    {
        public List<(string Texto, string Voz, double Velocidade)> Pedidos { get; } = [];
        public int ProntoAte { get; set; } = int.MaxValue;
        public string? FalharCom { get; set; }

        public bool Pronto => Pedidos.Count < ProntoAte;

        public Task<VozGerada> Gerar(string texto, string voz, double velocidade, CancellationToken cancelamento)
        {
            Pedidos.Add((texto, voz, velocidade));
            return texto == FalharCom
                ? throw new TextoOuVozInvalidos("Sem fonemas.")
                : Task.FromResult(new VozGerada([1, 2, 3], 1.0, []));
        }
    }

    private sealed class AudiosFalsos : IArmazenamentoDeAudios
    {
        private readonly Dictionary<string, VozGerada> guardados = [];

        public Task<AudioPreparadoDto?> ObterDados(string hash, CancellationToken cancelamento)
            => Task.FromResult(guardados.TryGetValue(hash, out var voz) ? new AudioPreparadoDto(hash, voz.Duracao, voz.Fonemas) : null);

        public Task Guardar(string hash, VozGerada voz, CancellationToken cancelamento)
        {
            guardados[hash] = voz;
            return Task.CompletedTask;
        }

        public string? CaminhoDoArquivo(string hash) => null;
    }

    private sealed class PersonagensFalsos(Dictionary<string, string?> vozes) : IRepositorioDePersonagens
    {
        public Task<string?> ObterVoz(string codigo, CancellationToken cancelamento) => Task.FromResult(vozes.GetValueOrDefault(codigo));

        public Task<IReadOnlyList<Personagem>> ListarProtagonistas(CancellationToken cancelamento) => throw new NotSupportedException();
    }
}
