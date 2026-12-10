using Idioma.Aplicacao.Audios;
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Geracao;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Microsoft.Extensions.Logging;

namespace Idioma.Aplicacao.Reserva;

/// Deixa pronta a próxima história do tema para o usuário (spec §4.3), sempre do degrau em jogo (spec 2026-12-07 §2.6):
/// descarta a gerada pronta de um degrau já concluído e, se ainda não há uma gerada
/// pronta, gera uma (com as palavras de reforço) e, aprovada, sintetiza de antemão o áudio de cada fala
/// em velocidade normal. Se já há, só completa os áudios que faltarem (os que já existem vêm do cache).
/// Um lugar de nível que o usuário ainda não alcançou não é reposto (`ForaDoNivel`).
/// A reserva é do protagonista da conta (ADR 021): a gerada pronta de outro protagonista também é descartada.
public sealed class ReporReserva(
    IRepositorioDeUsuarios usuarios,
    ObterProgressoDoTema obterProgresso,
    IRepositorioDeHistorias historias,
    GerarHistoria gerarHistoria,
    PrepararAudio prepararAudio,
    AcessoAoNivel acessoAoNivel,
    ILogger<ReporReserva> log)
{
    /// Repassa `GeracaoIndisponivel` (quem chama decide se tenta de novo mais tarde).
    public async Task<ResultadoDaReposicao> Executar(int usuarioId, string codigoDoTema, CancellationToken cancelamento = default)
    {
        var progresso = await obterProgresso.Executar(usuarioId, codigoDoTema, cancelamento);
        var degrau = progresso?.Progresso.EmJogo?.Degrau
                     ?? throw new ErroDeValidacao($"O tema '{codigoDoTema}' não existe ou não tem degraus.");
        if (!await acessoAoNivel.Alcancou(usuarioId, progresso.Tema, cancelamento))
        {
            return new ResultadoDaReposicao(SituacaoDaReposicao.ForaDoNivel, null, 0, 0);
        }

        // A reserva de um degrau já concluído ou de outro protagonista não será mais oferecida: sai do caminho antes de
        // olhar a do degrau em jogo.
        var protagonistaId = (await usuarios.ObterComNivelAtual(usuarioId, cancelamento))?.ProtagonistaId ?? Usuario.ProtagonistaPadraoId;
        var descartadas = await historias.DescartarGeradasProntasForaDe(usuarioId, progresso.Tema.Id, degrau.Id, protagonistaId, cancelamento);
        if (descartadas > 0)
        {
            log.LogInformation("Reserva de '{Tema}' (usuário {UsuarioId}): {Quantidade} história(s) de degrau já concluído ou de outro protagonista descartada(s).",
                codigoDoTema, usuarioId, descartadas);
        }

        var existente = await historias.ObterGeradaPronta(usuarioId, degrau.Id, protagonistaId, cancelamento);
        if (existente is not null)
        {
            var (prontos, pendentes) = await PrepararAudios(existente, cancelamento);
            return new ResultadoDaReposicao(SituacaoDaReposicao.JaHavia, existente.Id, prontos, pendentes);
        }

        var geracao = await gerarHistoria.Executar(usuarioId, codigoDoTema, cancelamento);
        if (!geracao.Sucesso)
        {
            return new ResultadoDaReposicao(SituacaoDaReposicao.Reprovada, null, 0, 0);
        }

        var gerada = await historias.ObterPorId(geracao.HistoriaId!.Value, cancelamento)
                     ?? throw new InvalidOperationException($"A história gerada {geracao.HistoriaId} não foi encontrada.");
        var (preparados, faltando) = await PrepararAudios(gerada, cancelamento);
        return new ResultadoDaReposicao(SituacaoDaReposicao.Gerada, gerada.Id, preparados, faltando);
    }

    /// As mesmas falas que o front pede ao abrir a história (`precarregarAudios`), com o mesmo texto,
    /// para cair no mesmo cache: `fala`, `falaSeguinte` e o `audio` da escuta, sem repetir texto + falante.
    public static IReadOnlyList<PedidoDeAudioDto> FalasDaHistoria(ConteudoDaHistoria conteudo)
        => conteudo.Passos
            .Select(passo => passo switch
            {
                PassoDeFala fala => new PedidoDeAudioDto(TextoDa(fala.Trechos), fala.Falante, false),
                PassoSuaVez suaVez => new PedidoDeAudioDto(TextoDa(suaVez.FalaSeguinte.Trechos), suaVez.FalaSeguinte.Falante, false),
                PassoDeCompletar completar => new PedidoDeAudioDto(TextoDa(completar.FalaSeguinte.Trechos), completar.FalaSeguinte.Falante, false),
                PassoDeEscuta escuta => new PedidoDeAudioDto(escuta.Audio, escuta.Falante, false),
                _ => null,
            })
            .OfType<PedidoDeAudioDto>()
            .DistinctBy(pedido => (pedido.Texto.Trim(), pedido.Personagem))
            .ToList();

    /// Como o `textoDaFala` do front: os trechos em inglês unidos por espaço.
    private static string TextoDa(IReadOnlyList<Trecho> trechos) => string.Join(' ', trechos.Select(trecho => trecho.En));

    private async Task<(int Preparados, int Pendentes)> PrepararAudios(Historia historia, CancellationToken cancelamento)
    {
        var falas = FalasDaHistoria(SerializacaoDaHistoria.Ler(historia.Conteudo));
        var preparados = 0;
        for (var i = 0; i < falas.Count; i++)
        {
            try
            {
                await prepararAudio.Executar(falas[i], cancelamento);
                preparados++;
            }
            catch (VozIndisponivel)
            {
                // A voz ainda está carregando: o resto fica para o front pedir na hora.
                return (preparados, falas.Count - i);
            }
            catch (ErroDeValidacao erro)
            {
                log.LogWarning("Reserva: a fala \"{Texto}\" ({Personagem}) da história {HistoriaId} não gerou áudio: {Erro}",
                    falas[i].Texto, falas[i].Personagem, historia.Id, erro.Message);
            }
        }

        return (preparados, 0);
    }
}
