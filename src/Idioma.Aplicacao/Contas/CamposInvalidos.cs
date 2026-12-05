namespace Idioma.Aplicacao.Contas;

/// Nome de usuário ou senha fora das regras; a API responde 400 com as mensagens por campo.
public sealed class CamposInvalidos(IReadOnlyDictionary<string, string[]> erros) : Exception("Dados da conta inválidos.")
{
    public IReadOnlyDictionary<string, string[]> Erros { get; } = erros;
}
