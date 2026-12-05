using Idioma.Aplicacao.Reserva;

namespace Idioma.Aplicacao.Contas;

/// Cadastro: valida, cria a conta com a sessão aberta e já pede a reserva dos temas do usuário.
public sealed class CriarConta(IServicoDeContas contas, IFilaDeReserva reserva)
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
        reserva.EnfileirarTodosOsTemas(conta.UsuarioId);
        return new SessaoDto(conta.Nome);
    }
}
