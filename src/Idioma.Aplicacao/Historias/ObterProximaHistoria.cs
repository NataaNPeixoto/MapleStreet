namespace Idioma.Aplicacao.Historias;

/// A próxima história do tema: a gerada para o usuário que ainda não foi jogada ou, se não houver, a história-base.
public sealed class ObterProximaHistoria(IRepositorioDeHistorias repositorio)
{
    public async Task<HistoriaDto?> Executar(int usuarioId, string codigoDoTema, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterGeradaPronta(usuarioId, codigoDoTema, cancelamento)
                       ?? await repositorio.ObterBaseDoTema(codigoDoTema, cancelamento);
        return historia?.Tema is null ? null : MapeamentoDeHistoria.ParaDto(historia);
    }
}
