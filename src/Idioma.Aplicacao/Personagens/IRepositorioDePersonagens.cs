using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Personagens;

public interface IRepositorioDePersonagens
{
    /// Nome da voz do personagem, ou nulo se o personagem não existir ou não tiver voz.
    Task<string?> ObterVoz(string codigo, CancellationToken cancelamento);

    /// Os personagens que são protagonistas em algum tema (a Lia e o Noah), por id.
    Task<IReadOnlyList<Personagem>> ListarProtagonistas(CancellationToken cancelamento);
}
