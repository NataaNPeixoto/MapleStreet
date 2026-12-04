namespace Idioma.Aplicacao.Contas;

/// Bloqueio depois de senhas erradas seguidas; a API responde 423.
public sealed class ContaBloqueada() : Exception("Muitas tentativas. Tente de novo em alguns minutos.");
