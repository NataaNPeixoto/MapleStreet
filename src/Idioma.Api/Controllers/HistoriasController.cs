using Idioma.Aplicacao.Historias;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
public sealed class HistoriasController(ObterProximaHistoria obterProximaHistoria) : ControllerBase
{
    [HttpGet("api/temas/{codigo}/proxima-historia")]
    public async Task<ActionResult<HistoriaDto>> ObterProxima(string codigo, CancellationToken cancelamento)
    {
        var historia = await obterProximaHistoria.Executar(codigo, cancelamento);
        return historia is null ? NotFound() : Ok(historia);
    }
}
