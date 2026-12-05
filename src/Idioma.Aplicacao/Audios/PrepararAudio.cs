using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Personagens;

namespace Idioma.Aplicacao.Audios;

/// Devolve o áudio de uma fala, gerando e guardando na primeira vez.
public sealed class PrepararAudio(IGeradorDeVoz gerador, IArmazenamentoDeAudios armazenamento, IRepositorioDePersonagens personagens)
{
    public const int TamanhoMaximoDoTexto = 300;
    public const double VelocidadeNormal = 1.0;
    public const double VelocidadeLenta = 0.75;

    public async Task<AudioPreparadoDto> Executar(PedidoDeAudioDto pedido, CancellationToken cancelamento = default)
    {
        var texto = pedido.Texto?.Trim() ?? "";
        if (texto.Length == 0 || texto.Length > TamanhoMaximoDoTexto)
        {
            throw new ErroDeValidacao($"O texto deve ter de 1 a {TamanhoMaximoDoTexto} caracteres.");
        }

        var voz = await personagens.ObterVoz(pedido.Personagem ?? "", cancelamento)
            ?? throw new ErroDeValidacao($"O personagem '{pedido.Personagem}' não tem voz.");
        var velocidade = pedido.Lento ? VelocidadeLenta : VelocidadeNormal;
        var hash = CalcularHash(voz, velocidade, texto);

        var guardado = await armazenamento.ObterDados(hash, cancelamento);
        if (guardado is not null)
        {
            return guardado;
        }

        if (!gerador.Pronto)
        {
            throw new VozIndisponivel();
        }

        VozGerada gerada;
        try
        {
            gerada = await gerador.Gerar(texto, voz, velocidade, cancelamento);
        }
        catch (TextoOuVozInvalidos erro)
        {
            throw new ErroDeValidacao(erro.Message);
        }
        catch (VozFalhouNoTexto)
        {
            throw new ErroDeValidacao("A voz não conseguiu gerar áudio para este texto; use a voz do navegador.");
        }

        // Áudio com duração 0 nunca é guardado (ex.: um gerador que não lance TextoOuVozInvalidos
        // mas também não consiga produzir som).
        if (gerada.Duracao <= 0)
        {
            throw new ErroDeValidacao("O texto não gerou nenhum áudio.");
        }

        await armazenamento.Guardar(hash, gerada, cancelamento);
        return new AudioPreparadoDto(hash, gerada.Duracao, gerada.Fonemas);
    }

    /// SHA-256 (hex minúsculo) de voz + velocidade + texto: identifica o áudio no cache.
    public static string CalcularHash(string voz, double velocidade, string texto)
    {
        var chave = $"{voz}|{velocidade.ToString("0.00", CultureInfo.InvariantCulture)}|{texto}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(chave)));
    }
}
