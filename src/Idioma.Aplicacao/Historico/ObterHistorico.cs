using Idioma.Aplicacao.Tentativas;

namespace Idioma.Aplicacao.Historico;

public sealed class ObterHistorico(IRepositorioDeTentativas tentativas)
{
    public async Task<HistoricoDto> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var doUsuario = await tentativas.ListarDoUsuario(usuarioId, cancelamento);
        var temas = doUsuario
            .Where(t => t.Historia?.Tema is not null)
            // Agrupa pelo Id do tema, e não pelo próprio Tema: com AsNoTracking, cada Tentativa pode
            // trazer uma instância diferente do mesmo Tema, e agrupar por referência as separaria.
            .GroupBy(t => t.Historia!.Tema!.Id)
            .OrderBy(grupo => grupo.First().Historia!.Tema!.Ordem)
            .Select(grupo => new HistoricoDoTemaDto(
                grupo.First().Historia!.Tema!.Codigo,
                grupo.First().Historia!.Tema!.Nome,
                grupo.OrderByDescending(t => t.ConcluidaEm)
                    .Select(t => new HistoriaJogadaDto(t.HistoriaId, t.Historia!.Titulo, t.ConcluidaEm, t.Acertos, t.TotalDeInteracoes, t.XpGanho))
                    .ToList()))
            .ToList();
        return new HistoricoDto(temas);
    }
}
