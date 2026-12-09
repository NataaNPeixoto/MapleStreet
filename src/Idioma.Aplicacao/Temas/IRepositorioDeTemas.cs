using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Temas;

public interface IRepositorioDeTemas
{
    /// O tema com o nível, os degraus, as participações e o personagem de cada participação; nulo se não existir.
    Task<Tema?> ObterComDegraus(string codigo, CancellationToken cancelamento);
}
