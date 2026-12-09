using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/nivel")]
public sealed class NivelController(AvancarNivel avancarNivel, IUsuarioAtual usuarioAtual) : ControllerBase
{
    /// Entra no próximo nível. `200` com o nível novo; `409` se os lugares do nível atual não estiverem todos
    /// concluídos ou se não houver próximo nível com lugares; `404` se o usuário não tiver nível.
    [HttpPost("avancar")]
    public async Task<ActionResult<NivelAvancadoDto>> Avancar(CancellationToken cancelamento)
    {
        try
        {
            var nivel = await avancarNivel.Executar(usuarioAtual.Id, cancelamento);
            return nivel is null ? NotFound() : Ok(nivel);
        }
        catch (AvancoDeNivelRecusado erro)
        {
            return Problem(detail: erro.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
