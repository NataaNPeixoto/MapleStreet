using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Personagens;

namespace Idioma.Testes.Aplicacao;

public class PrepararAudioTestes
{
    private readonly GeradorFalso gerador = new();
    private readonly ArmazenamentoFalso armazenamento = new();
    private readonly PrepararAudio prepararAudio;

    public PrepararAudioTestes()
    {
        var personagens = new PersonagensFalsos(new Dictionary<string, string?>
        {
            ["lia"] = "af_heart",
            ["marcus"] = "am_michael",
            ["mudo"] = null
        });
        prepararAudio = new PrepararAudio(gerador, armazenamento, personagens);
    }

    [Fact]
    public async Task Primeira_vez_gera_guarda_e_devolve_hash_duracao_e_fonemas()
    {
        var audio = await prepararAudio.Executar(new PedidoDeAudioDto("Hi! I'm Lia.", "lia", false));

        Assert.Matches("^[0-9a-f]{64}$", audio.Hash);
        Assert.Equal(1.5, audio.Duracao);
        Assert.Equal([new Fonema("h", 0, 0.1)], audio.Fonemas);
        Assert.Equal(1, gerador.Chamadas);
        Assert.Equal(("Hi! I'm Lia.", "af_heart", 1.0), gerador.UltimoPedido);
        Assert.True(armazenamento.Guardados.ContainsKey(audio.Hash));
    }

    [Fact]
    public async Task Segunda_vez_com_o_mesmo_pedido_usa_o_cache()
    {
        var primeiro = await prepararAudio.Executar(new PedidoDeAudioDto("Hi! I'm Lia.", "lia", false));
        var segundo = await prepararAudio.Executar(new PedidoDeAudioDto("Hi! I'm Lia.", "lia", false));

        Assert.Equal(1, gerador.Chamadas);
        Assert.Equal(primeiro.Hash, segundo.Hash);
        Assert.Equal(primeiro.Fonemas, segundo.Fonemas);
    }

    [Fact]
    public async Task Lento_usa_velocidade_reduzida_e_hash_diferente()
    {
        var normal = await prepararAudio.Executar(new PedidoDeAudioDto("Hi! I'm Lia.", "lia", false));
        var lento = await prepararAudio.Executar(new PedidoDeAudioDto("Hi! I'm Lia.", "lia", true));

        Assert.Equal(0.75, gerador.UltimoPedido.Velocidade);
        Assert.NotEqual(normal.Hash, lento.Hash);
        Assert.Equal(2, gerador.Chamadas);
    }

    [Fact]
    public async Task Hash_depende_da_voz_e_do_texto_e_ignora_espacos_nas_pontas()
    {
        var lia = await prepararAudio.Executar(new PedidoDeAudioDto("Hello.", "lia", false));
        var marcus = await prepararAudio.Executar(new PedidoDeAudioDto("Hello.", "marcus", false));
        var outroTexto = await prepararAudio.Executar(new PedidoDeAudioDto("Hello!", "lia", false));
        var comEspacos = await prepararAudio.Executar(new PedidoDeAudioDto("  Hello.  ", "lia", false));

        Assert.NotEqual(lia.Hash, marcus.Hash);
        Assert.NotEqual(lia.Hash, outroTexto.Hash);
        Assert.Equal(lia.Hash, comEspacos.Hash);
        Assert.Equal("Hello.", gerador.Textos[0]);
        Assert.Equal(3, gerador.Chamadas);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Texto_vazio_e_invalido(string? texto)
    {
        await Assert.ThrowsAsync<ErroDeValidacao>(() => prepararAudio.Executar(new PedidoDeAudioDto(texto!, "lia", false)));
        Assert.Equal(0, gerador.Chamadas);
    }

    [Fact]
    public async Task Texto_com_mais_de_300_caracteres_e_invalido()
    {
        await Assert.ThrowsAsync<ErroDeValidacao>(() => prepararAudio.Executar(new PedidoDeAudioDto(new string('a', 301), "lia", false)));

        var noLimite = await prepararAudio.Executar(new PedidoDeAudioDto(new string('a', 300), "lia", false));
        Assert.NotNull(noLimite);
    }

    [Theory]
    [InlineData("mudo")]
    [InlineData("ninguem")]
    [InlineData("")]
    public async Task Personagem_sem_voz_ou_inexistente_e_invalido(string personagem)
    {
        await Assert.ThrowsAsync<ErroDeValidacao>(() => prepararAudio.Executar(new PedidoDeAudioDto("Hello.", personagem, false)));
        Assert.Equal(0, gerador.Chamadas);
    }

    [Fact]
    public async Task Gerador_nao_pronto_e_audio_fora_do_cache_lanca_voz_indisponivel()
    {
        gerador.Pronto = false;

        await Assert.ThrowsAsync<VozIndisponivel>(() => prepararAudio.Executar(new PedidoDeAudioDto("Hello.", "lia", false)));
        Assert.Equal(0, gerador.Chamadas);
    }

    [Fact]
    public async Task Audio_em_cache_e_devolvido_mesmo_sem_o_gerador_pronto()
    {
        var gerado = await prepararAudio.Executar(new PedidoDeAudioDto("Hello.", "lia", false));
        gerador.Pronto = false;

        var doCache = await prepararAudio.Executar(new PedidoDeAudioDto("Hello.", "lia", false));

        Assert.Equal(gerado.Hash, doCache.Hash);
        Assert.Equal(1, gerador.Chamadas);
    }

    [Fact]
    public async Task Gerador_que_nao_processa_o_texto_vira_erro_de_validacao_sem_gravar_nada()
    {
        gerador.FalhaCom = new TextoOuVozInvalidos("o texto só tem emoji.");

        var erro = await Assert.ThrowsAsync<ErroDeValidacao>(() => prepararAudio.Executar(new PedidoDeAudioDto("😀😀😀", "lia", false)));

        Assert.Equal("o texto só tem emoji.", erro.Message);
        Assert.Empty(armazenamento.Guardados);
    }

    [Fact]
    public async Task Voz_que_falha_no_texto_vira_erro_de_validacao_sem_gravar_nada()
    {
        // Ex.: o modelo devolveu áudio mudo (NaN) para esta frase. Não é 503 (VozIndisponivel), que
        // pausaria a pré-carga do front e a pré-síntese da reserva: só esta fala cai na voz do navegador.
        gerador.FalhaCom = new VozFalhouNoTexto("saiu mudo");

        var erro = await Assert.ThrowsAsync<ErroDeValidacao>(() => prepararAudio.Executar(new PedidoDeAudioDto("That's four dollars.", "marcus", false)));

        Assert.Contains("não conseguiu gerar", erro.Message);
        Assert.Empty(armazenamento.Guardados);
    }

    [Fact]
    public async Task Audio_com_duracao_zero_vira_erro_de_validacao_sem_gravar_nada()
    {
        gerador.DuracaoAoGerar = 0;

        await Assert.ThrowsAsync<ErroDeValidacao>(() => prepararAudio.Executar(new PedidoDeAudioDto("Hello.", "lia", false)));

        Assert.Empty(armazenamento.Guardados);
    }

    private sealed class GeradorFalso : IGeradorDeVoz
    {
        public bool Pronto { get; set; } = true;
        public int Chamadas { get; private set; }
        public List<string> Textos { get; } = [];
        public (string Texto, string Voz, double Velocidade) UltimoPedido { get; private set; }
        public Exception? FalhaCom { get; set; }
        public double DuracaoAoGerar { get; set; } = 1.5;

        public Task<VozGerada> Gerar(string texto, string voz, double velocidade, CancellationToken cancelamento)
        {
            Chamadas++;
            Textos.Add(texto);
            UltimoPedido = (texto, voz, velocidade);
            if (FalhaCom is not null)
            {
                throw FalhaCom;
            }

            return Task.FromResult(new VozGerada([1, 2, 3], DuracaoAoGerar, [new Fonema("h", 0, 0.1)]));
        }
    }

    private sealed class ArmazenamentoFalso : IArmazenamentoDeAudios
    {
        public Dictionary<string, VozGerada> Guardados { get; } = [];

        public Task<AudioPreparadoDto?> ObterDados(string hash, CancellationToken cancelamento)
            => Task.FromResult(Guardados.TryGetValue(hash, out var voz) ? new AudioPreparadoDto(hash, voz.Duracao, voz.Fonemas) : null);

        public Task Guardar(string hash, VozGerada voz, CancellationToken cancelamento)
        {
            Guardados[hash] = voz;
            return Task.CompletedTask;
        }

        public string? CaminhoDoArquivo(string hash) => null;
    }

    private sealed class PersonagensFalsos(Dictionary<string, string?> vozes) : IRepositorioDePersonagens
    {
        public Task<string?> ObterVoz(string codigo, CancellationToken cancelamento)
            => Task.FromResult(vozes.GetValueOrDefault(codigo));

        public Task<IReadOnlyList<Idioma.Dominio.Entidades.Personagem>> ListarProtagonistas(CancellationToken cancelamento) => throw new NotSupportedException();
    }
}
