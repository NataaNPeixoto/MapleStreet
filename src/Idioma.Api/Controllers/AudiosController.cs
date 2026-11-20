using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
public sealed class AudiosController(PrepararAudio prepararAudio, ObterArquivoDeAudio obterArquivo) : ControllerBase
{
    /// Prepara (ou devolve do cache) o áudio de uma fala: hash do WAV, duração e fonemas com tempos.
    [HttpPost("api/audios")]
    public async Task<ActionResult<AudioPreparadoDto>> Preparar(PedidoDeAudioDto pedido, CancellationToken cancelamento)
    {
        try
        {
            return Ok(await prepararAudio.Executar(pedido, cancelamento));
        }
        catch (ErroDeValidacao erro)
        {
            return ValidationProblem(detail: erro.Message);
        }
        catch (VozIndisponivel erro)
        {
            return Problem(detail: erro.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }

    /// O WAV de um áudio preparado; o conteúdo nunca muda para o mesmo hash.
    [HttpGet("api/audios/{hash}")]
    public IActionResult Obter(string hash)
    {
        var caminho = obterArquivo.Executar(hash);
        if (caminho is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        return PhysicalFile(caminho, "audio/wav", enableRangeProcessing: true);
    }
}
