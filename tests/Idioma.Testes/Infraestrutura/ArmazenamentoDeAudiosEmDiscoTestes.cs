using Idioma.Aplicacao.Audios;
using Idioma.Infraestrutura.Audios;
using Idioma.Infraestrutura.Voz;
using Microsoft.Extensions.Options;

namespace Idioma.Testes.Infraestrutura;

public sealed class ArmazenamentoDeAudiosEmDiscoTestes : IDisposable
{
    private const string Hash = "ab0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcd";

    private readonly string pasta = Path.Combine(Path.GetTempPath(), "IdiomaTestes-audios-" + Guid.NewGuid().ToString("N"));
    private readonly ArmazenamentoDeAudiosEmDisco armazenamento;

    public ArmazenamentoDeAudiosEmDiscoTestes()
    {
        armazenamento = new ArmazenamentoDeAudiosEmDisco(Options.Create(new OpcoesDaVoz { PastaDosAudios = pasta }));
    }

    public void Dispose()
    {
        if (Directory.Exists(pasta))
        {
            Directory.Delete(pasta, recursive: true);
        }
    }

    [Fact]
    public async Task Guarda_e_le_de_volta_a_duracao_e_os_fonemas()
    {
        var voz = new VozGerada([1, 2, 3, 4], 1.25, [new Fonema("h", 0, 0.1), new Fonema("ˈaɪ", 0.1, 0.4)]);

        await armazenamento.Guardar(Hash, voz, CancellationToken.None);
        var dados = await armazenamento.ObterDados(Hash, CancellationToken.None);

        Assert.NotNull(dados);
        Assert.Equal(Hash, dados.Hash);
        Assert.Equal(1.25, dados.Duracao);
        Assert.Equal(voz.Fonemas, dados.Fonemas);
        Assert.True(File.Exists(Path.Combine(pasta, "ab", Hash + ".wav")));
        Assert.True(File.Exists(Path.Combine(pasta, "ab", Hash + ".json")));
        Assert.Empty(Directory.GetFiles(pasta, "*.tmp", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task Wav_mudo_ja_guardado_e_descartado_ao_ler_para_ser_gerado_de_novo()
    {
        // Áudios mudos gravados antes da correção (modelo fp16 devolvendo NaN): não podem voltar do cache.
        await armazenamento.Guardar(Hash, new VozGerada(VerificacaoDeAudioTestes.WavMudo(), 2.075, [new Fonema("ð", 0, 0.1)]), CancellationToken.None);

        Assert.Null(await armazenamento.ObterDados(Hash, CancellationToken.None));
        Assert.False(File.Exists(Path.Combine(pasta, "ab", Hash + ".wav")));
        Assert.False(File.Exists(Path.Combine(pasta, "ab", Hash + ".json")));
        Assert.Null(armazenamento.CaminhoDoArquivo(Hash));
    }

    [Fact]
    public async Task Wav_com_som_continua_vindo_do_cache()
    {
        await armazenamento.Guardar(Hash, new VozGerada(VerificacaoDeAudioTestes.WavDeTeste(0.5f), 0.1, []), CancellationToken.None);

        Assert.NotNull(await armazenamento.ObterDados(Hash, CancellationToken.None));
        Assert.True(File.Exists(Path.Combine(pasta, "ab", Hash + ".wav")));
    }

    [Fact]
    public async Task Json_em_camel_case()
    {
        await armazenamento.Guardar(Hash, new VozGerada([1], 0.5, [new Fonema("m", 0, 0.2)]), CancellationToken.None);

        var json = await File.ReadAllTextAsync(Path.Combine(pasta, "ab", Hash + ".json"));

        Assert.Contains("\"duracao\":0.5", json);
        Assert.Contains("\"fonemas\":[{\"simbolo\":\"m\",\"inicio\":0,\"fim\":0.2}]", json);
    }

    [Fact]
    public async Task Hash_inexistente_devolve_nulo()
    {
        Assert.Null(await armazenamento.ObterDados(Hash, CancellationToken.None));
        Assert.Null(armazenamento.CaminhoDoArquivo(Hash));
    }

    [Fact]
    public async Task Json_sem_wav_devolve_nulo()
    {
        await armazenamento.Guardar(Hash, new VozGerada([1, 2], 1, []), CancellationToken.None);
        File.Delete(Path.Combine(pasta, "ab", Hash + ".wav"));

        Assert.Null(await armazenamento.ObterDados(Hash, CancellationToken.None));
    }

    [Fact]
    public async Task Caminho_do_arquivo_aponta_para_o_wav_guardado()
    {
        byte[] bytes = [82, 73, 70, 70, 9, 8, 7];
        await armazenamento.Guardar(Hash, new VozGerada(bytes, 1, []), CancellationToken.None);

        var caminho = armazenamento.CaminhoDoArquivo(Hash);

        Assert.NotNull(caminho);
        Assert.True(Path.IsPathRooted(caminho));
        Assert.Equal(bytes, await File.ReadAllBytesAsync(caminho));
    }

    [Fact]
    public async Task Guardar_de_novo_substitui_o_audio()
    {
        await armazenamento.Guardar(Hash, new VozGerada([1], 1, []), CancellationToken.None);
        await armazenamento.Guardar(Hash, new VozGerada([2, 3], 2, []), CancellationToken.None);

        Assert.Equal([2, 3], await File.ReadAllBytesAsync(armazenamento.CaminhoDoArquivo(Hash)!));
        Assert.Equal(2, (await armazenamento.ObterDados(Hash, CancellationToken.None))!.Duracao);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("ABCDEF0123456789abcdef0123456789abcdef0123456789abcdef0123456789")]
    public async Task Guardar_com_hash_invalido_lanca_argument_exception(string hashInvalido)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => armazenamento.Guardar(hashInvalido, new VozGerada([1], 1, []), CancellationToken.None));

        Assert.False(Directory.Exists(pasta));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("ABCDEF0123456789abcdef0123456789abcdef0123456789abcdef0123456789")]
    public async Task ObterDados_com_hash_invalido_devolve_nulo(string hashInvalido)
    {
        Assert.Null(await armazenamento.ObterDados(hashInvalido, CancellationToken.None));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("ABCDEF0123456789abcdef0123456789abcdef0123456789abcdef0123456789")]
    public void CaminhoDoArquivo_com_hash_invalido_devolve_nulo(string hashInvalido)
    {
        Assert.Null(armazenamento.CaminhoDoArquivo(hashInvalido));
    }

    [Fact]
    public async Task Guardar_de_novo_com_o_wav_aberto_mantem_o_existente_sem_erro()
    {
        // Dois pedidos iguais simultâneos: o segundo grava enquanto o WAV do primeiro está sendo servido.
        await armazenamento.Guardar(Hash, new VozGerada([1], 1, []), CancellationToken.None);
        var caminho = armazenamento.CaminhoDoArquivo(Hash)!;

        await using (File.Open(caminho, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            await armazenamento.Guardar(Hash, new VozGerada([1], 1, []), CancellationToken.None);
        }

        Assert.Equal([1], await File.ReadAllBytesAsync(caminho));
        Assert.NotNull(await armazenamento.ObterDados(Hash, CancellationToken.None));
        Assert.Empty(Directory.GetFiles(pasta, "*.tmp", SearchOption.AllDirectories));
    }
}
