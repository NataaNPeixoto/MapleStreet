using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/inicio")]
public sealed class InicioController(ObterInicio obterInicio, IUsuarioAtual usuarioAtual) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<InicioDto>> Obter(CancellationToken cancelamento)
    {
        var inicio = await obterInicio.Executar(usuarioAtual.Id, cancelamento);
        return inicio is null ? NotFound() : Ok(inicio);
    }
}
