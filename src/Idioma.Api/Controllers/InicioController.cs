using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/inicio")]
public sealed class InicioController(ObterInicio obterInicio, IUsuarioAtual usuarioAtual) : ControllerBase
{
    /// `nivel` (opcional): o código de um nível já alcançado para revisitar; sem ele, o nível atual.
    /// `404` se o usuário não tiver nível ou o código não existir; `403` se o nível ainda não foi alcançado.
    [HttpGet]
    public async Task<ActionResult<InicioDto>> Obter([FromQuery] string? nivel, CancellationToken cancelamento)
    {
        try
        {
            var inicio = await obterInicio.Executar(usuarioAtual.Id, nivel, cancelamento);
            return inicio is null ? NotFound() : Ok(inicio);
        }
        catch (NivelNaoAlcancado erro)
        {
            return Problem(detail: erro.Message, statusCode: StatusCodes.Status403Forbidden);
        }
    }
}
