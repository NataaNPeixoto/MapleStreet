using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

public sealed class ObterProximaHistoria(IRepositorioDeHistorias repositorio)
{
    public async Task<HistoriaDto?> Executar(string codigoDoTema, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterBaseDoTema(codigoDoTema, cancelamento);
        if (historia?.Tema is null)
        {
            return null;
        }

        var personagens = historia.Tema.Personagens
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Nome)
            .Select(participacao => new PersonagemDaHistoriaDto(
                participacao.Personagem!.Codigo,
                participacao.Personagem.Nome,
                participacao.Protagonista))
            .ToList();

        return new HistoriaDto(
            historia.Id,
            historia.Titulo,
            new TemaDaHistoriaDto(historia.Tema.Codigo, historia.Tema.Nome),
            personagens,
            SerializacaoDaHistoria.Ler(historia.Conteudo));
    }
}
