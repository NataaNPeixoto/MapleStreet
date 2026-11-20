using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Geracao;

/// `Gravidade` é `erro` (reprova a história) ou `sugestao` (só vai para o registro).
public sealed record ProblemaDeRevisao(string Gravidade, string Descricao)
{
    public const string Erro = "erro";
    public const string Sugestao = "sugestao";
}

/// Segunda leitura da história por outra chamada à IA (spec §7.3).
public interface IRevisorDeHistorias
{
    Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento);
}
