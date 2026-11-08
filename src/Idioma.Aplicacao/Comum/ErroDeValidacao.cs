namespace Idioma.Aplicacao.Comum;

/// Dados enviados que não fazem sentido para a operação; a API responde 400.
public sealed class ErroDeValidacao(string mensagem) : Exception(mensagem);
