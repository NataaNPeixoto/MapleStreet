using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Niveis;
using Idioma.Aplicacao.Personagens;
using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Inicio;

/// A tela inicial: o nível exibido (o atual ou um anterior, para revisitar), os lugares dele com os degraus, o seletor
/// de bairro e o próximo nível. Um nível acima do atual lança `NivelNaoAlcancado`.
public sealed class ObterInicio(
    IRepositorioDeUsuarios usuarios,
    IRepositorioDeTentativas tentativas,
    IRepositorioDePalavras palavras,
    IRepositorioDeHistorias historias,
    IRepositorioDeNiveis niveis,
    IRepositorioDePersonagens personagens,
    IEstadoDaReserva estadoDaReserva)
{
    /// `codigoDoNivel` nulo = o nível atual. Nulo se o usuário não existir, não tiver nível ou o código não existir.
    public async Task<InicioDto?> Executar(int usuarioId, string? codigoDoNivel = null, CancellationToken cancelamento = default)
    {
        var usuario = await usuarios.ObterComNivelAtual(usuarioId, cancelamento);
        if (usuario?.NivelAtual is null)
        {
            return null;
        }

        var todos = await niveis.ListarComTemas(cancelamento);
        var atual = todos.FirstOrDefault(nivel => nivel.Id == usuario.NivelAtual.Id);
        var exibido = codigoDoNivel is null
            ? atual
            : todos.FirstOrDefault(nivel => string.Equals(nivel.Codigo, codigoDoNivel.Trim(), StringComparison.OrdinalIgnoreCase));
        if (atual is null || exibido is null)
        {
            return null;
        }

        if (!RegrasDeProgresso.NivelAlcancado(exibido, atual))
        {
            throw new NivelNaoAlcancado(exibido.Codigo);
        }

        var tentativasDoUsuario = await tentativas.ListarDoUsuario(usuarioId, cancelamento);
        var palavrasDoUsuario = await palavras.ListarDoUsuario(usuarioId, cancelamento);
        // A próxima história de cada tema é do degrau em jogo e do protagonista da conta: a gerada pronta mais antiga do
        // usuário, se houver; senão, a versão da base desse protagonista.
        var protagonistaId = usuario.ProtagonistaId;
        var geradasProntas = (await historias.ListarGeradasProntas(usuarioId, cancelamento))
            .Where(h => h.ProtagonistaId == protagonistaId)
            .OrderBy(h => h.CriadaEm).ThenBy(h => h.Id)
            .GroupBy(h => h.DegrauId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First());
        var basesProntas = (await historias.ListarBasesProntas(cancelamento))
            .Where(h => h.ProtagonistaId == protagonistaId)
            .GroupBy(h => h.DegrauId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.OrderBy(h => h.Id).First());

        var temas = ProgressoDosLugares.Do(exibido, tentativasDoUsuario)
            .Select(lugar =>
            {
                var degrauEmJogo = lugar.Progresso.EmJogo?.Degrau;
                var gerada = degrauEmJogo is null ? null : geradasProntas.GetValueOrDefault(degrauEmJogo.Id);
                var historia = gerada ?? (degrauEmJogo is null ? null : basesProntas.GetValueOrDefault(degrauEmJogo.Id));
                // Com uma gerada pronta, a próxima já é nova: não há o que avisar.
                var preparando = degrauEmJogo is not null && gerada is null && estadoDaReserva.EstaPreparando(usuarioId, lugar.Tema.Codigo);
                return new TemaNoInicio(lugar.Tema, lugar.Progresso, historia, preparando);
            })
            .ToList();

        var seletor = todos
            .Where(nivel => nivel.Ordem <= atual.Ordem && nivel.Temas.Count > 0)
            .Select(nivel => new NivelDoSeletorDto(
                nivel.Codigo, nivel.Nome, nivel.Bairro, nivel.Id == atual.Id,
                RegrasDeProgresso.NivelConcluido(ProgressoDosLugares.Do(nivel, tentativasDoUsuario).Select(lugar => lugar.Progresso))))
            .ToList();

        var seguinte = todos.Where(nivel => nivel.Ordem > atual.Ordem).MinBy(nivel => nivel.Ordem);
        var proximoNivel = seguinte is null
            ? null
            : new ProximoNivelDto(
                seguinte.Codigo,
                seguinte.Nome,
                RegrasDeProgresso.NivelConcluido(ProgressoDosLugares.Do(atual, tentativasDoUsuario).Select(lugar => lugar.Progresso)),
                seguinte.Bairro,
                EmBreve: seguinte.Temas.Count == 0);

        var protagonistas = await personagens.ListarProtagonistas(cancelamento);
        var protagonista = usuario.Protagonista ?? protagonistas.FirstOrDefault(p => p.Id == protagonistaId);

        return new InicioDto(
            new UsuarioDto(
                usuario.Nome,
                new ProtagonistaDto(protagonista?.Codigo ?? "", protagonista?.Nome ?? ""),
                !usuario.EscolhaDeProtagonistaPendente),
            new NivelDto(exibido.Codigo, exibido.Nome, temas.Count(t => t.Progresso.Concluido), temas.Count, exibido.Bairro, exibido.Id == atual.Id, AjudaDto.De(exibido)),
            tentativasDoUsuario.Sum(t => t.XpGanho),
            palavrasDoUsuario.Count(p => p.PrecisaDeReforco),
            EscolherContinuar(temas, tentativasDoUsuario, protagonistaId),
            temas.Select(t => new TemaResumoDto(
                t.Tema.Codigo,
                t.Tema.Nome,
                t.Tema.Descricao,
                t.Progresso.Concluido,
                t.Historia is not null,
                Participantes(t.Tema, protagonistaId),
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
            proximoNivel,
            atual.Codigo,
            seletor,
            protagonistas.Select(p => new ProtagonistaDto(p.Codigo, p.Nome)).ToList());
    }

    private sealed record TemaNoInicio(Tema Tema, ProgressoDoTema Progresso, Historia? Historia, bool Preparando);

    private static ContinuarDto? EscolherContinuar(List<TemaNoInicio> temas, IReadOnlyList<Tentativa> tentativasDoUsuario, int protagonistaId)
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
                Participantes(escolhido.Tema, protagonistaId),
                escolhido.Preparando,
                DegrauResumoDto.De(escolhido.Progresso.EmJogo!.Degrau));
    }

    private static List<PersonagemResumoDto> Participantes(Tema tema, int protagonistaId)
        => OrdemDoElenco.ComProtagonista(tema.Personagens, protagonistaId)
            .Select(participacao => new PersonagemResumoDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome))
            .ToList();
}
