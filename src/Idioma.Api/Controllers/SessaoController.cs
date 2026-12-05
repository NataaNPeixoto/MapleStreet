using Idioma.Aplicacao.Contas;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/sessao")]
public sealed class SessaoController(Entrar entrar, IServicoDeContas contas, IUsuarioAtual usuarioAtual) : ControllerBase
{
    /// Entra. `lembrar: true` deixa o cookie gravado por 30 dias; senão, dura até fechar o navegador.
    /// 200 `{ nome }`; 401 usuário ou senha incorretos; 423 bloqueada (5 senhas erradas seguidas, por 5 minutos).
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<SessaoDto>> Abrir(PedidoDeEntradaDto pedido, CancellationToken cancelamento)
    {
        try
        {
            return Ok(await entrar.Executar(pedido, cancelamento));
        }
        catch (EntradaRecusada erro)
        {
            return Problem(title: "Não foi possível entrar.", detail: erro.Message, statusCode: StatusCodes.Status401Unauthorized);
        }
        catch (ContaBloqueada erro)
        {
            return Problem(title: "Conta bloqueada por alguns minutos.", detail: erro.Message, statusCode: StatusCodes.Status423Locked);
        }
    }

    /// A sessão aberta (200 `{ nome }`); sem sessão, 401.
    [HttpGet]
    public SessaoDto Obter() => new(usuarioAtual.Nome);

    /// Sai (apaga o cookie). Responde 204 mesmo sem sessão.
    [HttpDelete]
    [AllowAnonymous]
    public async Task<IActionResult> Fechar()
    {
        await contas.Sair();
        return NoContent();
    }
}
