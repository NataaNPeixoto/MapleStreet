namespace Idioma.Aplicacao.Geracao;

/// Sem chave configurada, cota esgotada ou serviço fora do ar.
public sealed class GeracaoIndisponivel(string mensagem) : Exception(mensagem);
