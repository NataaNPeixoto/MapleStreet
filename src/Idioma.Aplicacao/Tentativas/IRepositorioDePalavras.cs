using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Tentativas;

public interface IRepositorioDePalavras
{
    /// Com rastreamento: as alterações são gravadas pela unidade de trabalho.
    Task<List<PalavraDoUsuario>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento);

    void Adicionar(PalavraDoUsuario palavra);
}
