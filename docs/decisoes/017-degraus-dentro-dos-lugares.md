# 017 — Degraus dentro dos lugares

**Situação:** aceita (2026-12-07), entrega 15. Especificação: [2026-12-07-progressao-e-niveis.md](../especificacao/2026-12-07-progressao-e-niveis.md) (seções 2 e 5).

## Contexto

Até a entrega 14, cada lugar da rua (tema) era uma lista de histórias equivalentes: concluía com 3 histórias e 80% de acerto, e toda história gerada recebia as mesmas situações e o mesmo vocabulário do tema. Não havia sensação de subir de dificuldade dentro do A2. A spec de 2026-12-07 divide cada lugar em **3 degraus em sequência**, com metas de linguagem crescentes (café: Pedir → Escolher → Resolver) e frases cada vez mais longas (10 / 12 / 14 palavras no A2).

O banco real do usuário já tinha progresso (tentativas no café, no restaurante e na saúde) e histórias geradas com ids baixos.

## Decisão

- **Entidade `Degrau`** (Domínio) por tema: `Ordem`, `Nome`, `MetaDeLinguagem`, `Situacoes`, `VocabularioAlvo`, `MaximoDePalavrasPorFrase`, `MinimoDeHistorias` (2) e `AcertoMinimo` (0,80). Situações, vocabulário e metas **saem do tema**. Seed com os 12 degraus do A2; o degrau 1 de cada lugar herdou o conteúdo que o tema tinha, enxugado para o foco do degrau.
- **`Historia.DegrauId`** (FK, `Restrict`) ao lado do `TemaId`, que continua: consultas por lugar (situações recentes, registros de geração, histórico) não mudam. Quem cria história preenche os dois com o mesmo lugar.
- **Progresso continua calculado das tentativas** ([ADR 009](009-progresso-calculado-das-tentativas.md)), agora por degrau: cada tentativa conta para o degrau da sua história. **Degrau atual** = o primeiro não concluído; os seguintes ficam bloqueados; **lugar concluído** = todos os degraus; **nível concluído** = todos os lugares.
- **Conclusão "uma vez alcançada, para sempre".** `HistoriasConcluidas` e `AcertoMedio` mostram o estado de hoje (última tentativa de cada história), mas o degrau fica concluído se, depois de alguma tentativa na ordem de `ConcluidaEm`, a regra foi atingida. Sem isso, rejogar mal pelo Histórico uma história de um degrau concluído baixaria a média e rebloquearia o degrau seguinte (e invalidaria a reserva gerada para ele).
- **Degrau em jogo** = o atual ou, com o lugar concluído, o **último**: o lugar continua jogável para prática, com histórias novas do degrau 3. A próxima história, a geração e a reserva usam sempre o degrau em jogo; `degrauAtual` no `GET /api/inicio` é nulo com o lugar concluído.
- **Geração e validação pelo degrau.** O pedido ao Gemini leva "Step N of 3: Nome", a meta de linguagem ("build the story around it"), as situações e o vocabulário do degrau e o limite de palavras; o `ContextoDaValidacao` usa o mesmo limite. As regras do nível A2 deixaram de citar um número fixo de palavras.
- **Reserva por degrau.** A reposição descarta (`Descartada`) as geradas prontas do usuário no lugar que não sejam do degrau em jogo e gera para ele. Mesmo antes do descarte, início e próxima história só olham a gerada do degrau em jogo, então uma reserva velha nunca é oferecida.
- **Resultado da tentativa** diz se ela concluiu o degrau (`degrauConcluido`, `proximoDegrau`) e o lugar (`lugarConcluido`), comparando o progresso antes e depois dela.
- **Migration `AdicionaDegraus` editada à mão:** cria e preenche `Degraus`, liga toda história existente ao degrau 1 do seu tema por SQL, insere as 8 histórias-base novas e só depois tira as colunas de `Temas`. `Tentativas` não é tocada. As histórias-base novas usam **ids 1001 a 1008**: ids 5–12 colidiriam com as geradas que já existiam no banco real.
- **Uma história-base por degrau** (12 no A2), escritas à mão, todas passando no validador com o limite do seu degrau. Uma frase da base do trabalho (degrau 1) perdeu uma palavra para caber em 10, sem mudar os passos (as respostas gravadas guardam o índice do passo).

## Alternativas consideradas

- **Tabela de progresso por degrau:** consulta mais simples, mas duplicaria as tentativas e exigiria sincronizar as duas — o mesmo motivo do ADR 009.
- **Só `DegrauId` na história (sem `TemaId`):** menos redundância, mas obrigaria a reescrever as consultas por tema (situações recentes, registros de geração, histórico, agrupamentos) e a migration de `RegistrosDeGeracao`. Manter os dois é barato; a consistência fica nas poucas linhas que criam histórias.
- **Conclusão recalculada sempre (sem "para sempre"):** fiel ao pé da letra da regra antiga, mas rejogar pelo Histórico poderia rebloquear degraus — comportamento confuso e que invalidaria a reserva.
- **Lugar concluído sem histórias novas:** mais simples, mas o lugar ficaria "morto" para prática; seguir gerando para o último degrau não custa nada a mais.
- **Seed das histórias novas com ids sequenciais (5–12):** colidiria com as histórias geradas do banco real (identidade já em 13).

## Consequências

- O `GET /api/inicio` mudou de forma: os campos de progresso do tema (`minimoDeHistorias`, `acertoMinimo`, `historiasConcluidas`, `acertoMedio`) saíram e foram para `degraus`; o front precisa ler o degrau atual (ver [api.md](../camadas/api.md)).
- Com o progresso que já existia, o café e o restaurante do usuário real entram na entrega 15 com o degrau 1 concluído (3 histórias, ≥ 80%) e o degrau 2 atual; a reserva gerada para o degrau 1 é descartada na primeira reposição.
- A identidade de `Historias` passa a continuar de 1009 depois da seed (inofensivo).
- `RegistrarTentativa` lê as tentativas do usuário antes de gravar (uma consulta a mais por tentativa) para comparar o progresso antes e depois.
- Os lugares novos do A2 (entrega 16) e o B1 (entrega 17) entram só com seed de degraus e histórias-base, sem mudar o modelo.
