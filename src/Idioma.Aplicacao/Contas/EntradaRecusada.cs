namespace Idioma.Aplicacao.Contas;

/// Usuário inexistente ou senha errada (sem dizer qual); a API responde 401.
public sealed class EntradaRecusada() : Exception("Usuário ou senha incorretos.");
