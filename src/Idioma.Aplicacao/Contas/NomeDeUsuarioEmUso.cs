namespace Idioma.Aplicacao.Contas;

/// A API responde 409.
public sealed class NomeDeUsuarioEmUso() : Exception("Esse nome de usuário já está em uso.");
