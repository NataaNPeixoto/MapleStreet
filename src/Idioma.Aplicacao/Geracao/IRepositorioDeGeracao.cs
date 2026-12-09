using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Geracao;

/// O que a geração de histórias lê e grava. As gravações valem no próximo `IUnidadeDeTrabalho.Salvar`.
public interface IRepositorioDeGeracao
{
    void Adicionar(RegistroDeGeracao registro);

    void AdicionarHistoria(Historia historia);

    /// A `situacao` das histórias geradas para o usuário no tema, da mais recente para a mais antiga.
    Task<IReadOnlyList<string>> SituacoesRecentes(int usuarioId, int temaId, int quantidade, CancellationToken cancelamento);

    /// Deve carregar o nível, os degraus, as participações e o personagem de cada participação.
    Task<Tema?> ObterTemaParaGeracao(string codigo, CancellationToken cancelamento);
}
