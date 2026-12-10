using Idioma.Dominio.Entidades;
using Idioma.Infraestrutura.Dados;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Contas;

/// Cria contas. Regra da primeira conta: enquanto o usuário 1 (o progresso de antes das contas) não tem
/// conta, a nova conta o herda e o renomeia para o nome de usuário escolhido; depois disso, cada conta ganha
/// um usuário novo, no nível inicial (A2), sem progresso. Toda conta nova (inclusive a que herda) nasce com a escolha do
/// protagonista pendente (ADR 021): o front mostra a tela de escolha logo depois do cadastro.
/// Atomicidade: conta e usuário (novo ou renomeado) são gravados num único `SaveChanges` (uma transação).
/// Se duas contas tentarem herdar ao mesmo tempo, o índice único em `Contas.UsuarioId` recusa a segunda,
/// que então é criada com um usuário novo.
public sealed class CadastroDeContas(IdiomaDbContext banco, UserManager<ContaDeUsuario> contas, TimeProvider relogio)
{
    public const int UsuarioDoProgressoAnterior = 1;
    public const string CodigoDoNivelInicial = "A2";

    /// Null quando o nome de usuário já está em uso (sem diferenciar maiúsculas).
    public async Task<ContaDeUsuario?> Criar(string nomeDeUsuario, string senha, CancellationToken cancelamento)
    {
        if (await PodeHerdar(cancelamento))
        {
            var herdando = await TentarCriar(nomeDeUsuario, senha, herdar: true, cancelamento);
            if (herdando.Conta is not null || herdando.NomeEmUso)
            {
                return herdando.Conta;
            }
        }

        return (await TentarCriar(nomeDeUsuario, senha, herdar: false, cancelamento)).Conta;
    }

    private Task<bool> PodeHerdar(CancellationToken cancelamento)
        => banco.Usuarios.AnyAsync(
            u => u.Id == UsuarioDoProgressoAnterior && !banco.Contas.Any(c => c.UsuarioId == UsuarioDoProgressoAnterior),
            cancelamento);

    /// `(null, false)` só quando `herdar` perdeu a corrida para outra conta.
    private async Task<(ContaDeUsuario? Conta, bool NomeEmUso)> TentarCriar(
        string nomeDeUsuario, string senha, bool herdar, CancellationToken cancelamento)
    {
        var conta = new ContaDeUsuario { UserName = nomeDeUsuario };
        if (herdar)
        {
            var usuario = await banco.Usuarios.SingleAsync(u => u.Id == UsuarioDoProgressoAnterior, cancelamento);
            usuario.Nome = nomeDeUsuario;
            usuario.EscolhaDeProtagonistaPendente = true;
            conta.Usuario = usuario;
        }
        else
        {
            var nivelInicial = await banco.Niveis.Where(n => n.Codigo == CodigoDoNivelInicial).Select(n => n.Id).SingleAsync(cancelamento);
            conta.Usuario = new Usuario
            {
                Nome = nomeDeUsuario, NivelAtualId = nivelInicial, CriadoEm = relogio.GetUtcNow().UtcDateTime,
                EscolhaDeProtagonistaPendente = true,
            };
        }

        try
        {
            var resultado = await contas.CreateAsync(conta, senha);
            if (resultado.Succeeded)
            {
                return (conta, false);
            }

            banco.ChangeTracker.Clear();
            if (resultado.Errors.Any(erro => erro.Code == nameof(IdentityErrorDescriber.DuplicateUserName)))
            {
                return (null, true);
            }

            throw new InvalidOperationException(
                "O Identity recusou a conta: " + string.Join("; ", resultado.Errors.Select(erro => $"{erro.Code}: {erro.Description}")));
        }
        catch (DbUpdateException)
        {
            // Outra conta gravou antes: com o mesmo nome (índice único do nome normalizado) ou herdando o
            // usuário 1 (índice único em UsuarioId). Nada desta tentativa foi gravado.
            banco.ChangeTracker.Clear();
            if (await contas.FindByNameAsync(nomeDeUsuario) is not null)
            {
                return (null, true);
            }

            if (herdar)
            {
                return (null, false);
            }

            throw;
        }
    }
}
