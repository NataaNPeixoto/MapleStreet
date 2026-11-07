namespace Idioma.Aplicacao.Comum;

/// Grava de uma vez tudo o que os repositórios alteraram.
public interface IUnidadeDeTrabalho
{
    Task Salvar(CancellationToken cancelamento);
}
