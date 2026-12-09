using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

/// Um lugar de um nível ainda não alcançado responde `403` em todas as rotas daqui (ADR 018).
[ApiController]
public sealed class HistoriasController(
    ObterProximaHistoria obterProximaHistoria,
    ObterHistoria obterHistoria,
    RegistrarTentativa registrarTentativa,
    GerarHistoria gerarHistoria,
    IUsuarioAtual usuarioAtual) : ControllerBase
{
    /// Gera agora uma história nova com a IA (síncrono: pode levar mais de um minuto).
    /// 201 aprovada; 422 as 3 tentativas reprovadas; 404 tema inexistente; 403 nível não alcançado; 503 IA indisponível.
    [HttpPost("api/temas/{codigo}/historias")]
    public async Task<ActionResult<ResultadoDaGeracaoDto>> Gerar(string codigo, CancellationToken cancelamento)
    {
        ResultadoDaGeracaoDto resultado;
        try
        {
            resultado = await gerarHistoria.Executar(usuarioAtual.Id, codigo, cancelamento);
        }
        catch (ErroDeValidacao erro)
        {
            return Problem(detail: erro.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (NivelNaoAlcancado erro)
        {
            return NivelBloqueado(erro);
        }
        catch (GeracaoIndisponivel erro)
        {
            return Problem(
                title: "A geração de histórias está indisponível agora.",
                detail: erro.Message,
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return resultado.Sucesso
            ? Created($"/api/historias/{resultado.HistoriaId}", resultado)
            : UnprocessableEntity(resultado);
    }

    [HttpGet("api/temas/{codigo}/proxima-historia")]
    public async Task<ActionResult<HistoriaDto>> ObterProxima(string codigo, CancellationToken cancelamento)
    {
        try
        {
            var historia = await obterProximaHistoria.Executar(usuarioAtual.Id, codigo, cancelamento);
            return historia is null ? NotFound() : Ok(historia);
        }
        catch (NivelNaoAlcancado erro)
        {
            return NivelBloqueado(erro);
        }
    }

    [HttpGet("api/historias/{id:int}")]
    public async Task<ActionResult<HistoriaDto>> Obter(int id, CancellationToken cancelamento)
    {
        try
        {
            var historia = await obterHistoria.Executar(usuarioAtual.Id, id, cancelamento);
            return historia is null ? NotFound() : Ok(historia);
        }
        catch (NivelNaoAlcancado erro)
        {
            return NivelBloqueado(erro);
        }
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
        catch (NivelNaoAlcancado erro)
        {
            return NivelBloqueado(erro);
        }
    }

    private ObjectResult NivelBloqueado(NivelNaoAlcancado erro)
        => Problem(detail: erro.Message, statusCode: StatusCodes.Status403Forbidden);
}
