namespace Idioma.Aplicacao.Contas;

/// Regras do nome de usuário e da senha, com as mensagens que a API devolve por campo.
public static class RegrasDaConta
{
    public const string CampoNomeDeUsuario = "nomeDeUsuario";
    public const string CampoSenha = "senha";

    public const int TamanhoMinimoDoNome = 3;
    public const int TamanhoMaximoDoNome = 20;
    public const int TamanhoMinimoDaSenha = 8;
    public const int TamanhoMaximoDaSenha = 100;

    /// Letras sem acento, dígitos, ponto, sublinhado e hífen (também configurado no Identity).
    public const string CaracteresDoNome = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-";

    /// Espaços nas pontas são removidos antes de validar, cadastrar e entrar.
    public static string NormalizarNome(string? nome) => nome?.Trim() ?? "";

    /// Vazio quando nome (já normalizado) e senha são válidos; senão, as mensagens por campo.
    public static Dictionary<string, string[]> Validar(string nome, string? senha)
    {
        var erros = new Dictionary<string, string[]>();

        var erroDoNome = nome.Length == 0 ? "Informe o nome de usuário."
            : nome.Length is < TamanhoMinimoDoNome or > TamanhoMaximoDoNome ? "O nome de usuário deve ter de 3 a 20 caracteres."
            : !nome.All(CaracteresDoNome.Contains) ? "Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_)."
            : null;
        if (erroDoNome is not null)
        {
            erros[CampoNomeDeUsuario] = [erroDoNome];
        }

        var erroDaSenha = string.IsNullOrEmpty(senha) ? "Informe a senha."
            : senha.Length < TamanhoMinimoDaSenha ? "A senha deve ter pelo menos 8 caracteres."
            : senha.Length > TamanhoMaximoDaSenha ? "A senha deve ter no máximo 100 caracteres."
            : null;
        if (erroDaSenha is not null)
        {
            erros[CampoSenha] = [erroDaSenha];
        }

        return erros;
    }
}
