using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Historias;

public interface IRepositorioDeHistorias
{
    /// Deve carregar o tema, as participações e o personagem de cada participação.
    Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento);

    /// Deve carregar o tema, as participações e o personagem de cada participação.
    /// Ignora histórias ainda `Gerando` ou `Descartada`.
    Task<Historia?> ObterPorId(int id, CancellationToken cancelamento);

    /// A história gerada `Pronta` mais antiga do usuário no tema, com o tema, as participações e os personagens.
    Task<Historia?> ObterGeradaPronta(int usuarioId, string codigoDoTema, CancellationToken cancelamento);

    /// Passa a história para `Jogada`, só se ela for `Gerada` e estiver `Pronta` (a história-base nunca muda).
    /// Grava na hora, fora da unidade de trabalho.
    Task MarcarComoJogada(int historiaId, CancellationToken cancelamento);

    /// Histórias-base prontas, com o tema (sem participações).
    Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento);

    /// Para cada tema, a história gerada `Pronta` mais antiga do usuário (a mesma de `ObterGeradaPronta`),
    /// com o tema (sem participações).
    Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento);
}
