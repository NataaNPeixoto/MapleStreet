using Idioma.Aplicacao.Tentativas;

using Idioma.Aplicacao.Progresso;

namespace Idioma.Aplicacao.Historico;

public sealed class ObterHistorico(IRepositorioDeTentativas tentativas)
{
    public async Task<HistoricoDto> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var doUsuario = await tentativas.ListarDoUsuario(usuarioId, cancelamento);
        var temas = doUsuario
            .Where(t => t.Historia?.Tema is not null && t.Historia.Degrau is not null)
            // Agrupa pelo Id do tema, e não pelo próprio Tema: com AsNoTracking, cada Tentativa pode
            // trazer uma instância diferente do mesmo Tema, e agrupar por referência as separaria.
            .GroupBy(t => t.Historia!.Tema!.Id)
            .OrderBy(grupo => grupo.First().Historia!.Tema!.Ordem)
            .Select(grupo => new HistoricoDoTemaDto(
                grupo.First().Historia!.Tema!.Codigo,
                grupo.First().Historia!.Tema!.Nome,
                grupo.OrderByDescending(t => t.ConcluidaEm)
                    // Gravada em UTC, mas o banco a devolve sem Kind: marcada como UTC, o JSON sai com "Z"
                    // e o navegador não a confunde com hora local (o que trocaria o dia à noite).
                    .Select(t => new HistoriaJogadaDto(
                        t.HistoriaId, t.Historia!.Titulo, DateTime.SpecifyKind(t.ConcluidaEm, DateTimeKind.Utc),
                        t.Acertos, t.TotalDeInteracoes, t.XpGanho, DegrauResumoDto.De(t.Historia!.Degrau!)))
                    .ToList()))
            .ToList();
        return new HistoricoDto(temas);
    }
}
