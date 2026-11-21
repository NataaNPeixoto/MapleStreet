using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Niveis;

public interface IRepositorioDeNiveis
{
    /// O nível de menor `Ordem` acima de `ordem`, sem os temas; nulo se não houver.
    Task<Nivel?> ObterSeguinte(int ordem, CancellationToken cancelamento);
}
