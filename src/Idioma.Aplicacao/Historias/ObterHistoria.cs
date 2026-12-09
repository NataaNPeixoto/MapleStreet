using Idioma.Aplicacao.Niveis;

namespace Idioma.Aplicacao.Historias;

/// Uma história pelo id, para rejogar pelo Histórico. Histórias de outro usuário não são devolvidas; uma história
/// de um lugar de nível ainda não alcançado lança `NivelNaoAlcancado`.
public sealed class ObterHistoria(IRepositorioDeHistorias repositorio, AcessoAoNivel acessoAoNivel)
{
    public async Task<HistoriaDto?> Executar(int usuarioId, int historiaId, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterPorId(historiaId, cancelamento);
        if (historia?.Tema is null || (historia.UsuarioId is not null && historia.UsuarioId != usuarioId))
        {
            return null;
        }

        await acessoAoNivel.Garantir(usuarioId, historia.Tema, cancelamento);
        return MapeamentoDeHistoria.ParaDto(historia);
    }
}
