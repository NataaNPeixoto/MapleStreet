using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Niveis;

public interface IRepositorioDeNiveis
{
    /// Todos os níveis, por `Ordem`, com os temas, os degraus, as participações e o personagem de cada participação.
    Task<IReadOnlyList<Nivel>> ListarComTemas(CancellationToken cancelamento);
}
