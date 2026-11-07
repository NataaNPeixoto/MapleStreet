using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Historias;

public interface IRepositorioDeHistorias
{
    /// Deve carregar o tema, as participações e o personagem de cada participação.
    Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento);
}
