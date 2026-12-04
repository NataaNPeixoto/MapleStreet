namespace Idioma.Aplicacao.Contas;

/// Corpo de `POST /api/contas`. Campos anuláveis: a validação (e as mensagens) é de `RegrasDaConta`.
public sealed record NovaContaDto(string? NomeDeUsuario, string? Senha);

/// Corpo de `POST /api/sessao`. `Lembrar` deixa a sessão gravada no navegador por 30 dias.
public sealed record PedidoDeEntradaDto(string? NomeDeUsuario, string? Senha, bool Lembrar);

/// A sessão aberta: o nome com que a pessoa aparece no app (o nome de usuário como foi cadastrado).
public sealed record SessaoDto(string Nome);

/// Uma conta com a sessão aberta: o usuário do domínio dono do progresso e o nome cadastrado.
public sealed record ContaAberta(int UsuarioId, string Nome);

public enum SituacaoDaEntrada
{
    Aberta,
    Incorreta,
    Bloqueada
}

/// `Conta` só vem preenchida quando a situação é `Aberta`.
public sealed record ResultadoDaEntrada(SituacaoDaEntrada Situacao, ContaAberta? Conta);
