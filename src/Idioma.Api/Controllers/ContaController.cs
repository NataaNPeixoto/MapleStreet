using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

/// O protagonista escolhido, no corpo de `PUT /api/conta/protagonista`.
public sealed record EscolhaDeProtagonistaDto(string? Codigo);

/// A conta da sessão aberta (exige sessão, como as demais rotas fora de `ContasController` e `SessaoController`).
[ApiController]
[Route("api/conta")]
public sealed class ContaController(EscolherProtagonista escolherProtagonista, IUsuarioAtual usuarioAtual) : ControllerBase
{
    /// Escolhe ou troca o protagonista (ADR 021). `204` gravado; `400` código que não é de protagonista;
    /// `404` se o usuário da sessão não existir.
    [HttpPut("protagonista")]
    public async Task<IActionResult> EscolherProtagonista(EscolhaDeProtagonistaDto escolha, CancellationToken cancelamento)
    {
        try
        {
            return await escolherProtagonista.Executar(usuarioAtual.Id, escolha.Codigo, cancelamento) ? NoContent() : NotFound();
        }
        catch (ErroDeValidacao erro)
        {
            return Problem(title: "Protagonista inválido.", detail: erro.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
