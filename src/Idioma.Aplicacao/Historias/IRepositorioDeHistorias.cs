using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Historias;

/// As consultas que devolvem uma história para jogar carregam o degrau, o protagonista, o tema com os degraus,
/// as participações e o personagem de cada participação.
public interface IRepositorioDeHistorias
{
    /// A história-base pronta do degrau na versão do protagonista (a de menor id, se houver mais de uma).
    Task<Historia?> ObterBaseDoDegrau(int degrauId, int protagonistaId, CancellationToken cancelamento);

    /// Ignora histórias ainda `Gerando` ou `Descartada`.
    Task<Historia?> ObterPorId(int id, CancellationToken cancelamento);

    /// A história gerada `Pronta` mais antiga do usuário no degrau, para o protagonista.
    Task<Historia?> ObterGeradaPronta(int usuarioId, int degrauId, int protagonistaId, CancellationToken cancelamento);

    /// Passa a história para `Jogada`, só se ela for `Gerada` e estiver `Pronta` (a história-base nunca muda).
    /// Grava na hora, fora da unidade de trabalho.
    Task MarcarComoJogada(int historiaId, CancellationToken cancelamento);

    /// Passa para `Descartada` as geradas `Pronta` do usuário no tema que não são do degrau ou do protagonista informados
    /// (a reserva de um degrau já concluído ou de outro protagonista). Grava na hora; devolve quantas foram descartadas.
    Task<int> DescartarGeradasProntasForaDe(int usuarioId, int temaId, int degrauId, int protagonistaId, CancellationToken cancelamento);

    /// Passa para `Descartada` as geradas `Pronta` do usuário, em qualquer tema, de outro protagonista (ao trocar de
    /// protagonista). Grava na hora; devolve quantas foram descartadas.
    Task<int> DescartarGeradasProntasDeOutroProtagonista(int usuarioId, int protagonistaId, CancellationToken cancelamento);

    /// Histórias-base prontas (as versões de todos os protagonistas), com o tema (sem participações).
    Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento);

    /// Todas as histórias geradas `Pronta` do usuário, da mais antiga para a mais nova, com o tema (sem participações).
    Task<IReadOnlyList<Historia>> ListarGeradasProntas(int usuarioId, CancellationToken cancelamento);
}
