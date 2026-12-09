namespace Idioma.Aplicacao.Reserva;

public enum SituacaoDaReposicao
{
    /// O usuário já tinha uma história gerada pronta no tema; nenhuma foi gerada.
    JaHavia,
    /// Uma história nova foi gerada e aprovada.
    Gerada,
    /// As tentativas de geração foram todas reprovadas; a reserva continua vazia.
    Reprovada,
    /// O lugar é de um nível que o usuário ainda não alcançou: nada é gerado.
    ForaDoNivel,
}

/// `AudiosPreparados`: falas com áudio pronto no cache (geradas agora ou já existentes).
/// `AudiosPendentes`: falas que ficaram sem áudio porque a voz não estava pronta (o front gera sob demanda).
/// Falas que não geram áudio nenhum (texto inválido para a voz) não entram em nenhum dos dois.
public sealed record ResultadoDaReposicao(SituacaoDaReposicao Situacao, int? HistoriaId, int AudiosPreparados, int AudiosPendentes);
