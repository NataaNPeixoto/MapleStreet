using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Contas;

/// Entrada: confere nome e senha, abre a sessão e pede a reserva dos lugares do nível atual do usuário.
public sealed class Entrar(IServicoDeContas contas, IFilaDeReserva reserva, IRepositorioDeUsuarios usuarios)
{
    public async Task<SessaoDto> Executar(PedidoDeEntradaDto pedido, CancellationToken cancelamento)
    {
        var nome = RegrasDaConta.NormalizarNome(pedido.NomeDeUsuario);
        if (nome.Length == 0 || string.IsNullOrEmpty(pedido.Senha))
        {
            throw new EntradaRecusada();
        }

        var resultado = await contas.Entrar(nome, pedido.Senha, pedido.Lembrar, cancelamento);
        switch (resultado)
        {
            case { Situacao: SituacaoDaEntrada.Aberta, Conta: { } conta }:
                await reserva.EnfileirarTemasDoNivelAtual(usuarios, conta.UsuarioId, cancelamento);
                return new SessaoDto(conta.Nome);
            case { Situacao: SituacaoDaEntrada.Bloqueada }:
                throw new ContaBloqueada();
            default:
                throw new EntradaRecusada();
        }
    }
}
