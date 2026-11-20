using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
public sealed class HistoriasController(
    ObterProximaHistoria obterProximaHistoria,
    ObterHistoria obterHistoria,
    RegistrarTentativa registrarTentativa,
    IUsuarioAtual usuarioAtual) : ControllerBase
{
    [HttpGet("api/temas/{codigo}/proxima-historia")]
    public async Task<ActionResult<HistoriaDto>> ObterProxima(string codigo, CancellationToken cancelamento)
    {
        var historia = await obterProximaHistoria.Executar(usuarioAtual.Id, codigo, cancelamento);
        return historia is null ? NotFound() : Ok(historia);
    }

    [HttpGet("api/historias/{id:int}")]
    public async Task<ActionResult<HistoriaDto>> Obter(int id, CancellationToken cancelamento)
    {
        var historia = await obterHistoria.Executar(usuarioAtual.Id, id, cancelamento);
        return historia is null ? NotFound() : Ok(historia);
    }

    [HttpPost("api/historias/{id:int}/tentativas")]
    public async Task<ActionResult<ResultadoDaTentativaDto>> Registrar(int id, NovaTentativaDto nova, CancellationToken cancelamento)
    {
        try
        {
            var resultado = await registrarTentativa.Executar(usuarioAtual.Id, id, nova, cancelamento);
            return resultado is null ? NotFound() : Ok(resultado);
        }
        catch (ErroDeValidacao erro)
        {
            return ValidationProblem(detail: erro.Message);
        }
    }
}
