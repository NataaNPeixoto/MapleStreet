using Idioma.Aplicacao.Contas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[AllowAnonymous]
public sealed class ContasController(CriarConta criarConta) : ControllerBase
{
    /// Cria a conta e já abre a sessão (cookie de sessão do navegador).
    /// 201 `{ nome }`; 400 com as mensagens por campo; 409 nome de usuário em uso.
    [HttpPost("api/contas")]
    public async Task<ActionResult<SessaoDto>> Criar(NovaContaDto nova, CancellationToken cancelamento)
    {
        try
        {
            return Created("/api/sessao", await criarConta.Executar(nova, cancelamento));
        }
        catch (CamposInvalidos erro)
        {
            foreach (var (campo, mensagens) in erro.Erros)
            {
                foreach (var mensagem in mensagens)
                {
                    ModelState.AddModelError(campo, mensagem);
                }
            }

            return ValidationProblem(title: "Dados inválidos.", modelStateDictionary: ModelState);
        }
        catch (NomeDeUsuarioEmUso erro)
        {
            return Problem(title: "Nome de usuário em uso.", detail: erro.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
