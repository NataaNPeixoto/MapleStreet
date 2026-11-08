namespace Idioma.Aplicacao.Historias;

public sealed class ObterProximaHistoria(IRepositorioDeHistorias repositorio)
{
    public async Task<HistoriaDto?> Executar(string codigoDoTema, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterBaseDoTema(codigoDoTema, cancelamento);
        return historia?.Tema is null ? null : MapeamentoDeHistoria.ParaDto(historia);
    }
}
