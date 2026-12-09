using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;

namespace Idioma.Aplicacao.Historias;

/// A próxima história do tema, sempre do degrau em jogo (o atual ou, com o lugar concluído, o último):
/// a gerada para o usuário nesse degrau que ainda não foi jogada ou, se não houver, a história-base do degrau.
/// Diz também se o usuário já a jogou (`JaJogada`) e se a reserva está preparando uma nova (`NovaEmPreparo`).
/// Já jogada e sem nada em preparo (ex. a reserva desistiu depois de reagendar), pede a reposição do tema.
/// Um lugar de nível ainda não alcançado lança `NivelNaoAlcancado`.
public sealed class ObterProximaHistoria(
    ObterProgressoDoTema obterProgresso,
    IRepositorioDeHistorias repositorio,
    IRepositorioDeTentativas tentativas,
    IEstadoDaReserva estadoDaReserva,
    IFilaDeReserva filaDeReserva,
    AcessoAoNivel acessoAoNivel)
{
    public async Task<HistoriaDto?> Executar(int usuarioId, string codigoDoTema, CancellationToken cancelamento = default)
    {
        var progresso = await obterProgresso.Executar(usuarioId, codigoDoTema, cancelamento);
        var degrau = progresso?.Progresso.EmJogo?.Degrau;
        if (degrau is null)
        {
            return null;
        }

        await acessoAoNivel.Garantir(usuarioId, progresso!.Tema, cancelamento);

        var historia = await repositorio.ObterGeradaPronta(usuarioId, degrau.Id, cancelamento)
                       ?? await repositorio.ObterBaseDoDegrau(degrau.Id, cancelamento);
        if (historia?.Tema is null)
        {
            return null;
        }

        var jaJogada = await tentativas.UsuarioJaJogou(usuarioId, historia.Id, cancelamento);
        var novaEmPreparo = estadoDaReserva.EstaPreparando(usuarioId, historia.Tema.Codigo);
        if (jaJogada && !novaEmPreparo)
        {
            filaDeReserva.Enfileirar(usuarioId, historia.Tema.Codigo);
            // Com a reserva desligada, o pedido é ignorado e continua sem nada em preparo.
            novaEmPreparo = estadoDaReserva.EstaPreparando(usuarioId, historia.Tema.Codigo);
        }

        return MapeamentoDeHistoria.ParaDto(historia) with { JaJogada = jaJogada, NovaEmPreparo = novaEmPreparo };
    }
}
