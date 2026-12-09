using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Contas;

/// Cadastro: valida, cria a conta com a sessão aberta e já pede a reserva dos lugares do nível atual do usuário.
public sealed class CriarConta(IServicoDeContas contas, IFilaDeReserva reserva, IRepositorioDeUsuarios usuarios)
{
    public async Task<SessaoDto> Executar(NovaContaDto nova, CancellationToken cancelamento)
    {
        var nome = RegrasDaConta.NormalizarNome(nova.NomeDeUsuario);
        var erros = RegrasDaConta.Validar(nome, nova.Senha);
        if (erros.Count > 0)
        {
            throw new CamposInvalidos(erros);
        }

        var conta = await contas.CriarEEntrar(nome, nova.Senha!, cancelamento) ?? throw new NomeDeUsuarioEmUso();
        await reserva.EnfileirarTemasDoNivelAtual(usuarios, conta.UsuarioId, cancelamento);
        return new SessaoDto(conta.Nome);
    }
}
