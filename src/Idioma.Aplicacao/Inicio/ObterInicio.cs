using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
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
    IRepositorioDeNiveis niveis)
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
        // A próxima história de cada tema: a gerada pronta do usuário, se houver; senão, a história-base.
        var geradasProntas = (await historias.ListarGeradasProntas(usuarioId, cancelamento))
            .GroupBy(h => h.TemaId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First());
        var basesProntas = (await historias.ListarBasesProntas(cancelamento))
            .GroupBy(h => h.TemaId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First());

        var temas = usuario.NivelAtual.Temas
            .OrderBy(tema => tema.Ordem)
            .Select(tema =>
            {
                var progresso = RegrasDeProgresso.CalcularProgressoDoTema(
                    tentativasDoUsuario.Where(t => t.Historia?.TemaId == tema.Id), tema.MinimoDeHistorias, tema.AcertoMinimo);
                return (tema, progresso, historia: geradasProntas.GetValueOrDefault(tema.Id) ?? basesProntas.GetValueOrDefault(tema.Id));
            })
            .ToList();

        var seguinte = await niveis.ObterSeguinte(usuario.NivelAtual.Ordem, cancelamento);
        var proximoNivel = seguinte is null
            ? null
            : new ProximoNivelDto(seguinte.Codigo, seguinte.Nome, temas.Count > 0 && temas.All(t => t.progresso.Concluido));

        return new InicioDto(
            new UsuarioDto(usuario.Nome),
            new NivelDto(usuario.NivelAtual.Codigo, usuario.NivelAtual.Nome, temas.Count(t => t.progresso.Concluido), temas.Count),
            tentativasDoUsuario.Sum(t => t.XpGanho),
            palavrasDoUsuario.Count(p => p.PrecisaDeReforco),
            EscolherContinuar(temas, tentativasDoUsuario),
            temas.Select(t => new TemaResumoDto(
                t.tema.Codigo,
                t.tema.Nome,
                t.tema.Descricao,
                t.tema.MinimoDeHistorias,
                t.tema.AcertoMinimo,
                t.progresso.HistoriasConcluidas,
                t.progresso.AcertoMedio,
                t.progresso.Concluido,
                t.historia is not null,
                Participantes(t.tema))).ToList(),
            proximoNivel);
    }

    private static ContinuarDto? EscolherContinuar(
        List<(Tema tema, ProgressoDoTema progresso, Historia? historia)> temas, IReadOnlyList<Tentativa> tentativasDoUsuario)
    {
        var temaDaUltima = tentativasDoUsuario.FirstOrDefault()?.Historia?.TemaId;
        var escolhido = temas.FirstOrDefault(t => t.tema.Id == temaDaUltima && !t.progresso.Concluido && t.historia is not null);
        if (escolhido.tema is null)
        {
            escolhido = temas.FirstOrDefault(t => !t.progresso.Concluido && t.historia is not null);
        }

        return escolhido.tema is null
            ? null
            : new ContinuarDto(escolhido.tema.Codigo, escolhido.tema.Nome, escolhido.historia!.Titulo, Participantes(escolhido.tema));
    }

    private static List<PersonagemResumoDto> Participantes(Tema tema)
        => tema.Personagens
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Nome)
            .Select(participacao => new PersonagemResumoDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome))
            .ToList();
}
