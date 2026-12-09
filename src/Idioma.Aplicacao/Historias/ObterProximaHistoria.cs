using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Historias;

/// A próxima história do tema, sempre do degrau em jogo (o atual ou, com o lugar concluído, o último):
/// a gerada para o usuário nesse degrau que ainda não foi jogada ou, se não houver, a história-base do degrau.
/// Diz também se o usuário já a jogou (`JaJogada`) e se a reserva está preparando uma nova (`NovaEmPreparo`).
/// Já jogada e sem nada em preparo (ex. a reserva desistiu depois de reagendar), pede a reposição do tema.
/// Um lugar de nível ainda não alcançado lança `NivelNaoAlcancado`.
/// A história é a do protagonista da conta (a versão dele da base, ou a gerada para ele; ADR 021); "já jogada" vale
/// também para a outra versão da mesma história-base.
public sealed class ObterProximaHistoria(
    IRepositorioDeUsuarios usuarios,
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

        var protagonistaId = (await usuarios.ObterComNivelAtual(usuarioId, cancelamento))?.ProtagonistaId ?? Usuario.ProtagonistaPadraoId;
        var historia = await repositorio.ObterGeradaPronta(usuarioId, degrau.Id, protagonistaId, cancelamento)
                       ?? await repositorio.ObterBaseDoDegrau(degrau.Id, protagonistaId, cancelamento);
        if (historia?.Tema is null)
        {
            return null;
        }

        var jaJogada = await tentativas.UsuarioJaJogou(usuarioId, RegrasDeProgresso.ChaveDa(historia), cancelamento);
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
