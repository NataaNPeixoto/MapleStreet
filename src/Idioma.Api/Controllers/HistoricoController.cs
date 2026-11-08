using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/historico")]
public sealed class HistoricoController(ObterHistorico obterHistorico, IUsuarioAtual usuarioAtual) : ControllerBase
{
    [HttpGet]
    public Task<HistoricoDto> Obter(CancellationToken cancelamento) => obterHistorico.Executar(usuarioAtual.Id, cancelamento);
}
