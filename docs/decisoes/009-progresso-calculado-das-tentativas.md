# 009 — Progresso calculado das tentativas e conferência das respostas no servidor

**Situação:** aceita (2026-11-07) — desde a entrega 15, o progresso é calculado por degrau, e um degrau concluído continua concluído (ver [ADR 017](017-degraus-dentro-dos-lugares.md))

## Contexto

A partir desta entrega, jogar uma história passa a contar: cada vez que o aluno termina uma história, o app precisa saber quantos acertos teve, quanto XP ganhou, se o tema avançou ou foi concluído e quais palavras devem voltar a aparecer. O front já confere as respostas para dar feedback imediato (`web/src/historia/motor.ts`), mas ele não é fonte de verdade — um valor calculado só no navegador poderia ser manipulado antes de chegar à API.

## Decisão

Não existe uma tabela de progresso própria: o progresso do tema é **calculado das tentativas** a cada consulta (`RegrasDeProgresso.CalcularProgressoDoTema`, Domínio). As regras:

- **Histórias concluídas** de um tema = histórias **distintas** com ao menos uma tentativa; **acerto médio** = média do acerto da **última** tentativa de cada história (reflete o que o usuário sabe hoje), arredondada a 4 casas decimais antes de comparar com o mínimo do tema. Como hoje só existe a história-base, nenhum tema chega a 3 histórias antes da entrega 06 — é esperado.
- **Palavra para reforçar:** já errada ao menos uma vez e com taxa de erro (`VezesErrada / VezesVista`) de pelo menos 25% (`PalavraDoUsuario.PrecisaDeReforco`).
- **Contagem de uma palavra:** cada termo do `vocabulario` da história e cada `termo` de interação conta uma vista por tentativa; um erro na interação soma um erro ao termo.
- **Tema sem história pronta** aparece como "Em breve" e não abre.
- **Próximo nível:** cartão bloqueado "Em breve · conclua os N temas do A2" (o B1 entra na entrega 08).

E, principal decisão de arquitetura: **o servidor confere de novo cada resposta** a partir do conteúdo da história (`VerificadorDeRespostas`, Domínio), com a mesma normalização de texto usada no front (`normalizarResposta`, `web/src/historia/motor.ts`) — minúsculas, acentos removidos (só as marcas combinantes U+0300–U+036F, a mesma faixa do `normalize('NFD')` do front), apóstrofos unificados e símbolos fora de letras/dígitos/apóstrofo/espaço trocados por espaço. O front só dá o feedback imediato; o que vale para XP, progresso e palavras de reforço é sempre a conferência de `RegistrarTentativa` no servidor.

## Alternativas consideradas

- **Tabela de progresso própria:** consulta mais rápida, mas duplicaria o que já está nas tentativas e exigiria manter as duas sincronizadas a cada tentativa, migration e correção.
- **Confiar no `correta` calculado pelo front:** mais simples (um campo a menos para conferir), mas o front não é confiável como fonte de verdade — o aluno poderia alterar a requisição antes de enviá-la.
- **Contar tentativas em vez de histórias distintas:** mais simples, mas infla o progresso — jogar a mesma história três vezes contaria como três histórias concluídas.

## Consequências

- A normalização de texto fica duplicada em C# (`VerificadorDeRespostas.Normalizar`) e TypeScript (`normalizarResposta`); os testes dos dois lados (`VerificadorDeRespostasTestes`, `motor.test.ts`) usam os mesmos casos para não deixar as duas implementações divergirem.
- Com uma única história-base por tema, nenhum tema conclui antes da entrega 06 (quando a reserva de histórias geradas chega).
- `RepositorioDeTentativas.ListarDoUsuario` inclui a história de cada tentativa (para ter o tema), o que carrega também o `Conteudo` (JSON do roteiro) de cada história distinta jogada. Aceitável no uso pessoal, com poucas tentativas; ver [infraestrutura.md](../camadas/infraestrutura.md).
- **Limitação conhecida — gravação sem idempotência:** `POST /api/historias/{id}/tentativas` não tem chave de idempotência nem deduplicação. Se a resposta do `POST` se perder (ex.: queda de conexão), a tela da história mostra o resumo local sem XP e o botão "Tentar de novo", que repete o envio inteiro — isso pode gravar a mesma história jogada em dobro.
- **Limitação conhecida — barra do tema sem refletir a conclusão:** o card do tema calcula a barra de progresso como `historiasConcluidas / minimoDeHistorias` (ver `web/src/telas/inicio.ts`); se o mínimo de histórias já foi atingido mas o acerto médio ainda está abaixo do mínimo exigido, a barra aparece cheia (100%) mesmo com o tema não concluído (`concluido = false`).
