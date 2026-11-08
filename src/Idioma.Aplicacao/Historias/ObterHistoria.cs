namespace Idioma.Aplicacao.Historias;

/// Uma história pelo id, para rejogar pelo Histórico. Histórias de outro usuário não são devolvidas.
public sealed class ObterHistoria(IRepositorioDeHistorias repositorio)
{
    public async Task<HistoriaDto?> Executar(int usuarioId, int historiaId, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterPorId(historiaId, cancelamento);
        if (historia?.Tema is null || (historia.UsuarioId is not null && historia.UsuarioId != usuarioId))
        {
            return null;
        }

        return MapeamentoDeHistoria.ParaDto(historia);
    }
}
