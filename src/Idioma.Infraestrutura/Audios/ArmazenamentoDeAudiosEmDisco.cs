using System.Text.Json;
using System.Text.RegularExpressions;
using Idioma.Aplicacao.Audios;
using Idioma.Infraestrutura.Voz;
using Microsoft.Extensions.Options;

namespace Idioma.Infraestrutura.Audios;

/// Guarda cada áudio como <pasta>/<2 primeiros do hash>/<hash>.wav + <hash>.json (duração e fonemas).
public sealed partial class ArmazenamentoDeAudiosEmDisco(IOptions<OpcoesDaVoz> opcoes) : IArmazenamentoDeAudios
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly string pasta = opcoes.Value.ResolverPastaDosAudios();

    public async Task<AudioPreparadoDto?> ObterDados(string hash, CancellationToken cancelamento)
    {
        if (!HashValido(hash))
        {
            return null;
        }

        var (wav, json) = Caminhos(hash);
        if (!File.Exists(wav) || !File.Exists(json))
        {
            return null;
        }

        // WAV mudo gravado antes da correção do ADR 010 ("Áudio mudo"): descarta para gerar de novo.
        // Ler o WAV (~100 kB) custa pouco perto da síntese que ele evita.
        if (!VerificacaoDeAudio.WavAudivel(await File.ReadAllBytesAsync(wav, cancelamento)))
        {
            Descartar(json, wav);
            return null;
        }

        await using var arquivo = File.OpenRead(json);
        var dados = await JsonSerializer.DeserializeAsync<DadosDoAudio>(arquivo, Json, cancelamento);
        return dados is null ? null : new AudioPreparadoDto(hash, dados.Duracao, dados.Fonemas);
    }

    public async Task Guardar(string hash, VozGerada voz, CancellationToken cancelamento)
    {
        if (!HashValido(hash))
        {
            throw new ArgumentException($"Hash de áudio inválido: '{hash}'.", nameof(hash));
        }

        var (wav, json) = Caminhos(hash);
        Directory.CreateDirectory(Path.GetDirectoryName(wav)!);

        // WAV antes do JSON: ObterDados só considera o áudio pronto quando os dois existem.
        await GravarAtomicamente(wav, destino => destino.WriteAsync(voz.Wav, cancelamento).AsTask());
        await GravarAtomicamente(json, destino =>
            JsonSerializer.SerializeAsync(destino, new DadosDoAudio(voz.Duracao, voz.Fonemas), Json, cancelamento));
    }

    public string? CaminhoDoArquivo(string hash)
    {
        if (!HashValido(hash))
        {
            return null;
        }

        var (wav, _) = Caminhos(hash);
        return File.Exists(wav) ? wav : null;
    }

    /// Apaga o JSON antes do WAV (sem o JSON o áudio deixa de contar como pronto). Se o WAV estiver
    /// aberto (sendo servido), o Windows recusa: ele fica, e o próximo Guardar o substitui.
    private static void Descartar(string json, string wav)
    {
        foreach (var caminho in new[] { json, wav })
        {
            try
            {
                File.Delete(caminho);
            }
            catch (Exception erro) when (erro is IOException or UnauthorizedAccessException)
            {
                // Mantém; ObterDados já devolve nulo e o áudio é gerado de novo.
            }
        }
    }

    /// Defesa em profundidade: o hash já é validado antes (ex.: ObterArquivoDeAudio), mas este
    /// é o ponto que toca o disco, então valida de novo em vez de confiar no chamador.
    private static bool HashValido(string hash) => !string.IsNullOrEmpty(hash) && RegexDoHash().IsMatch(hash);

    [GeneratedRegex("^[0-9a-f]{64}$")]
    private static partial Regex RegexDoHash();

    private (string Wav, string Json) Caminhos(string hash)
    {
        var subpasta = Path.Combine(pasta, hash[..Math.Min(2, hash.Length)]);
        return (Path.Combine(subpasta, hash + ".wav"), Path.Combine(subpasta, hash + ".json"));
    }

    /// Grava num temporário e move por cima: nunca deixa arquivo pela metade.
    /// Se o destino existe e está aberto (outro pedido igual já gravou e o WAV está sendo servido),
    /// o Windows recusa a troca; o arquivo existente é do mesmo hash, então ele fica.
    private static async Task GravarAtomicamente(string caminho, Func<Stream, Task> escrever)
    {
        var temporario = $"{caminho}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var destino = File.Create(temporario))
            {
                await escrever(destino);
            }

            try
            {
                File.Move(temporario, caminho, overwrite: true);
            }
            catch (Exception erro) when (erro is IOException or UnauthorizedAccessException && File.Exists(caminho))
            {
                // Mantém o arquivo já gravado.
            }
        }
        finally
        {
            File.Delete(temporario);
        }
    }

    private sealed record DadosDoAudio(double Duracao, IReadOnlyList<Fonema> Fonemas);
}
