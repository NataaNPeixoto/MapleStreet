using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Inicio;

public sealed class ObterInicio(
    IRepositorioDeUsuarios usuarios,
    IRepositorioDeTentativas tentativas,
    IRepositorioDePalavras palavras,
    IRepositorioDeHistorias historias,
    IRepositorioDeNiveis niveis,
    IEstadoDaReserva estadoDaReserva)
{
    public async Task<InicioDto?> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var usuario = await usuarios.ObterComNivelETemas(usuarioId, cancelamento);
        if (usuario?.NivelAtual is null)
        {
            return null;
        }

        var tentativasDoUsuario = await tentativas.ListarDoUsuario(usuarioId, cancelamento);
        var palavrasDoUsuario = await palavras.ListarDoUsuario(usuarioId, cancelamento);
        // A próxima história de cada tema é do degrau em jogo: a gerada pronta mais antiga do usuário, se houver; senão, a base.
        var geradasProntas = (await historias.ListarGeradasProntas(usuarioId, cancelamento))
            .OrderBy(h => h.CriadaEm).ThenBy(h => h.Id)
            .GroupBy(h => h.DegrauId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First());
        var basesProntas = (await historias.ListarBasesProntas(cancelamento))
            .GroupBy(h => h.DegrauId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.OrderBy(h => h.Id).First());

        var temas = usuario.NivelAtual.Temas
            .OrderBy(tema => tema.Ordem)
            .Select(tema =>
            {
                var progresso = RegrasDeProgresso.CalcularProgressoDoTema(
                    tema.Degraus, tentativasDoUsuario.Where(t => t.Historia?.TemaId == tema.Id));
                var degrauEmJogo = progresso.EmJogo?.Degrau;
                var gerada = degrauEmJogo is null ? null : geradasProntas.GetValueOrDefault(degrauEmJogo.Id);
                var historia = gerada ?? (degrauEmJogo is null ? null : basesProntas.GetValueOrDefault(degrauEmJogo.Id));
                // Com uma gerada pronta, a próxima já é nova: não há o que avisar.
                var preparando = degrauEmJogo is not null && gerada is null && estadoDaReserva.EstaPreparando(usuarioId, tema.Codigo);
                return new TemaNoInicio(tema, progresso, historia, preparando);
            })
            .ToList();

        var seguinte = await niveis.ObterSeguinte(usuario.NivelAtual.Ordem, cancelamento);
        var proximoNivel = seguinte is null
            ? null
            : new ProximoNivelDto(seguinte.Codigo, seguinte.Nome, RegrasDeProgresso.NivelConcluido(temas.Select(t => t.Progresso)));

        return new InicioDto(
            new UsuarioDto(usuario.Nome),
            new NivelDto(usuario.NivelAtual.Codigo, usuario.NivelAtual.Nome, temas.Count(t => t.Progresso.Concluido), temas.Count),
            tentativasDoUsuario.Sum(t => t.XpGanho),
            palavrasDoUsuario.Count(p => p.PrecisaDeReforco),
            EscolherContinuar(temas, tentativasDoUsuario),
            temas.Select(t => new TemaResumoDto(
                t.Tema.Codigo,
                t.Tema.Nome,
                t.Tema.Descricao,
                t.Progresso.Concluido,
                t.Historia is not null,
                Participantes(t.Tema),
                t.Preparando,
                t.Progresso.Degraus.Select(degrau => new DegrauDoTemaDto(
                    degrau.Degrau.Ordem,
                    degrau.Degrau.Nome,
                    degrau.HistoriasConcluidas,
                    degrau.Degrau.MinimoDeHistorias,
                    degrau.AcertoMedio,
                    degrau.Degrau.AcertoMinimo,
                    degrau.Concluido,
                    degrau == t.Progresso.Atual,
                    t.Progresso.Bloqueado(degrau))).ToList(),
                t.Progresso.Atual?.Degrau.Ordem)).ToList(),
            proximoNivel);
    }

    private sealed record TemaNoInicio(Tema Tema, ProgressoDoTema Progresso, Historia? Historia, bool Preparando);

    private static ContinuarDto? EscolherContinuar(List<TemaNoInicio> temas, IReadOnlyList<Tentativa> tentativasDoUsuario)
    {
        var temaDaUltima = tentativasDoUsuario.FirstOrDefault()?.Historia?.TemaId;
        var escolhido = temas.FirstOrDefault(t => t.Tema.Id == temaDaUltima && !t.Progresso.Concluido && t.Historia is not null)
                        ?? temas.FirstOrDefault(t => !t.Progresso.Concluido && t.Historia is not null);

        return escolhido is null
            ? null
            : new ContinuarDto(
                escolhido.Tema.Codigo,
                escolhido.Tema.Nome,
                escolhido.Historia!.Titulo,
                Participantes(escolhido.Tema),
                escolhido.Preparando,
                DegrauResumoDto.De(escolhido.Progresso.EmJogo!.Degrau));
    }

    private static List<PersonagemResumoDto> Participantes(Tema tema)
        => OrdemDoElenco.Ordenar(tema.Personagens)
            .Select(participacao => new PersonagemResumoDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome))
            .ToList();
}
