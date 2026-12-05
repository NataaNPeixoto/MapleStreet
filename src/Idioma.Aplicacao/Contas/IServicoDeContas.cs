namespace Idioma.Aplicacao.Contas;

/// Contas e sessão (implementado na Infraestrutura com o ASP.NET Identity e o cookie de sessão).
/// Recebe nome e senha já validados por `RegrasDaConta`.
public interface IServicoDeContas
{
    /// Cria a conta e abre a sessão (não persistente). A primeira conta herda o usuário 1 (o progresso
    /// anterior às contas); as seguintes ganham um usuário novo. Null se o nome de usuário já estiver em uso.
    Task<ContaAberta?> CriarEEntrar(string nomeDeUsuario, string senha, CancellationToken cancelamento);

    /// Confere a senha (contando as erradas para o bloqueio) e, se certa, abre a sessão.
    Task<ResultadoDaEntrada> Entrar(string nomeDeUsuario, string senha, bool lembrar, CancellationToken cancelamento);

    /// Fecha a sessão (apaga o cookie).
    Task Sair();
}
