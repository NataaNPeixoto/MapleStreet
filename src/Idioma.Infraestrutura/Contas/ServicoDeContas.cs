using Idioma.Aplicacao.Contas;
using Microsoft.AspNetCore.Identity;

namespace Idioma.Infraestrutura.Contas;

/// Contas e sessão com o ASP.NET Identity: o `SignInManager` grava e apaga o cookie de sessão
/// (configurado na API) e conta as senhas erradas para o bloqueio.
public sealed class ServicoDeContas(CadastroDeContas cadastro, SignInManager<ContaDeUsuario> sessoes) : IServicoDeContas
{
    public async Task<ContaAberta?> CriarEEntrar(string nomeDeUsuario, string senha, CancellationToken cancelamento)
    {
        var conta = await cadastro.Criar(nomeDeUsuario, senha, cancelamento);
        if (conta is null)
        {
            return null;
        }

        await sessoes.SignInAsync(conta, isPersistent: false);
        return new ContaAberta(conta.UsuarioId, conta.UserName!);
    }

    public async Task<ResultadoDaEntrada> Entrar(string nomeDeUsuario, string senha, bool lembrar, CancellationToken cancelamento)
    {
        var conta = await sessoes.UserManager.FindByNameAsync(nomeDeUsuario);
        if (conta is null)
        {
            return new ResultadoDaEntrada(SituacaoDaEntrada.Incorreta, null);
        }

        var resultado = await sessoes.PasswordSignInAsync(conta, senha, isPersistent: lembrar, lockoutOnFailure: true);
        if (resultado.Succeeded)
        {
            return new ResultadoDaEntrada(SituacaoDaEntrada.Aberta, new ContaAberta(conta.UsuarioId, conta.UserName!));
        }

        return new ResultadoDaEntrada(resultado.IsLockedOut ? SituacaoDaEntrada.Bloqueada : SituacaoDaEntrada.Incorreta, null);
    }

    public Task Sair() => sessoes.SignOutAsync();
}
