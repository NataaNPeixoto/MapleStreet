# 012 — Reserva em segundo plano com áudio antecipado

**Situação:** aceita (2026-11-20) — desde a entrega 13, a subida repõe os temas de cada usuário com conta, e `Reserva:UsuarioId` saiu (ver [ADR 015](015-contas-com-identity-e-cookie.md))

## Contexto

Desde a entrega 06 ([ADR 011](011-geracao-de-historias-com-gemini.md)), gerar uma história nova era um gatilho manual (`POST /api/temas/{codigo}/historias`), síncrono, podendo levar mais de um minuto. A spec (§4.3, §7.4) sempre previu que, ao terminar uma história, a próxima do mesmo tema já estivesse pronta sem espera — gerada em segundo plano, validada, revisada e **com os áudios já sintetizados** — e reforçando as palavras que o aluno mais erra. Esta entrega implementa isso: `ServicoDeReserva` (Infraestrutura), `ReporReserva` e `SelecionarPalavrasDeReforco` (Aplicação), acionados pelo fim de cada tentativa.

A revisão da entrega 06 também apontou que `GerarHistoria` podia perder o registro de uma tentativa em caso de exceção inesperada ou de cancelamento no meio do laço — corrigido junto, já que o novo serviço em segundo plano depende desses registros para decidir se reagenda um pedido.

## Decisão

### Reforço de palavras

`SelecionarPalavrasDeReforco.Selecionar` (Aplicação, `Geracao/`) é uma função pura: entre as palavras do usuário com `PalavraDoUsuario.PrecisaDeReforco`, ordena pela taxa de erro decrescente (`VezesErrada / VezesVista`), depois pela `UltimaVez` mais antiga e, por fim, pelo termo (desempate determinístico), limitando a 5 (`MaximoPadrao`). `GerarHistoria.Executar` chama essa função e preenche `PedidoDeGeracao.PalavrasDeReforco` antes de montar o prompt; `MontadorDoPrompt` já as listava como obrigatórias desde a entrega anterior ("REINFORCEMENT WORDS ARE REQUIRED... use at least half of them"), e o `ValidadorDeHistoria` (regra 13, Domínio) reprova a história se menos da metade (arredondando para cima) aparecer nas falas em inglês. Cada chamada ao Gemini loga as palavras pedidas (`"palavras de reforço: ..."` ou `"nenhuma"`), para acompanhar o reforço pelo log sem abrir o banco.

### `ReporReserva` (Aplicação, `Reserva/ReporReserva.cs`)

Deixa pronta a próxima história de um tema para um usuário:

1. Se já há uma história gerada `Pronta` (`IRepositorioDeHistorias.ObterGeradaPronta`) — situação `JaHavia` —, não gera nada, mas ainda completa os áudios que faltarem (uma reposição anterior pode ter parado no meio por `VozIndisponivel`).
2. Senão, chama `GerarHistoria`. Reprovada nas 3 tentativas → `Reprovada`, sem áudio. Aprovada → `Gerada`, e segue para a pré-síntese.
3. Pré-síntese: percorre o conteúdo e chama `PrepararAudio` (Aplicação, entrega 05) para cada fala única — `fala`, `falaSeguinte` de `suaVez`/`completar` e o `audio` da `escuta`, sem repetir texto+falante (`FalasDaHistoria`, público, usado também pelos testes). Usa **o mesmo texto e o mesmo falante** que o front pede ao pré-carregar a história (`web/src/historia/motor.ts`), então cai exatamente no mesmo hash de cache: quando o aluno abre a história, o áudio já está lá. Uma fala com `VozIndisponivel` (modelo ainda carregando) interrompe a pré-síntese e conta o resto como pendente — o front sintetiza essas sob demanda, como antes desta entrega; um `ErroDeValidacao` numa fala isolada é só logado e pulado (não impede as demais).

`ResultadoDaReposicao` leva a `Situacao` (`JaHavia`/`Gerada`/`Reprovada`), o id da história e a contagem de áudios preparados/pendentes — tudo que o serviço em segundo plano loga.

### Gatilho: `RegistrarTentativa`

Depois de salvar a tentativa (XP, palavras) e, se a história jogada era uma gerada `Pronta`, marcá-la como `Jogada`, `RegistrarTentativa` chama `IFilaDeReserva.Enfileirar(usuarioId, codigoDoTema)` — nessa ordem, porque a reposição precisa ver a história já marcada como `Jogada` para gerar a próxima em vez de achar que "já havia".

### `ServicoDeReserva` (Infraestrutura, `Reserva/ServicoDeReserva.cs`)

Um único `BackgroundService` que também implementa `IFilaDeReserva`, registrado como singleton nos dois papéis (`AddSingleton<ServicoDeReserva>()`, com `IFilaDeReserva` e `IHostedService` resolvendo para a mesma instância):

- **Fila em memória:** um `Channel<PedidoDeReserva>` sem limite, com um único consumidor (`SingleReader = true`), mais um `HashSet` de pedidos pendentes para não duplicar o mesmo usuário+tema enquanto ainda não foi atendido. A fila não sobrevive a um reinício da API — é reconstruída ao subir, enfileirando de novo os temas configurados.
- **Um escopo de DI por pedido:** `IServiceScopeFactory.CreateAsyncScope()` resolve um `ReporReserva` scoped para cada pedido, do mesmo jeito que um request HTTP — o `DbContext` e os repositórios não são compartilhados entre pedidos.
- **Ao subir:** espera `AtrasoAoIniciar` (20 s, para o banco e a voz terminarem de subir) e, antes disso, já enfileira a reposição de cada tema de `Reserva:Temas` (lista vazia usa `OpcoesDaReserva.TemasPadrao`, hoje `["cafe"]`) para `Reserva:UsuarioId` (1, o usuário único enquanto não há login).
- **Reagendamento:** `GeracaoIndisponivel` (sem chave, cota do Gemini, erro HTTP, tempo esgotado) reagenda o mesmo pedido com espera crescente — 1, 5 e 15 minutos (`EsperasAposIndisponivel`), contadas por usuário+tema — e desiste até o próximo gatilho depois da terceira. Qualquer gatilho novo (`Enfileirar`, incluindo os da subida) zera essa contagem: um problema passageiro não bloqueia pedidos futuros. Qualquer outra exceção é só logada (`Error`) e a fila segue para o próximo pedido — um bug numa reposição não trava as demais.
- **Desligar:** `Reserva:Habilitada = false` (variável de ambiente `Reserva__Habilitada=false`) faz `Enfileirar` não aceitar pedidos e o `BackgroundService` sair sem subir a fila nem repor nada ao iniciar.

### Tela inicial

`ObterInicio` (Aplicação) passou a listar também as histórias geradas `Pronta` do usuário (`IRepositorioDeHistorias.ListarGeradasProntas`, uma por tema — a mais antiga, mesma regra de `ObterGeradaPronta`) e prefere essa história sobre a história-base tanto para `TemaResumoDto.TemHistoria` quanto para o título do cartão "Continuar" (`ContinuarDto.TituloDaHistoria`). Assim, o aluno vê de antemão o título da história que vai jogar a seguir.

### Estado consultável e aviso na tela inicial (2026-12-05)

**Contexto:** no uso real, a reposição do café falhava (o `gemini-3.8-flash` não respondia em 120 s), a reserva reagendava e, enquanto isso, o aluno abria o tema e caía de novo na história-base já jogada, sem aviso nenhum — e ela não contava para o progresso. O tempo esgotado agora cai no modelo reserva (ver [ADR 011](011-geracao-de-historias-com-gemini.md)), mas a tela também precisa mostrar quando uma história nova ainda está a caminho.

**Decisão:** o `ServicoDeReserva` passou a implementar também `IEstadoDaReserva` (Aplicação): `EstaPreparando(usuarioId, codigoDoTema)` é verdadeiro enquanto o pedido está na fila, sendo atendido ou esperando um reagendamento (1/5/15 min) — o serviço já guardava os pendentes; ganhou o pedido em andamento e os que esperam o reagendamento. `ObterInicio` expõe isso como `PreparandoHistoria` em cada `TemaResumoDto` e no `ContinuarDto` (só quando o tema ainda não tem gerada pronta), e a tela inicial mostra no card da loja (e no cartão "Continuar") um selo discreto "Preparando uma história nova…" com três pontos animados, parados com `prefers-reduced-motion`.

**Alternativas:** guardar o estado no banco (ex. uma situação "Gerando" consultável) — a fila já é em memória e se reconstrói ao subir, então um estado em memória é coerente com ela e não exige migração; consultar `RegistrosDeGeracao` recentes — mostraria falhas antigas, não o que está acontecendo agora.

**Ao abrir um tema cuja próxima história já foi jogada:** `GET /api/temas/{codigo}/proxima-historia` passou a informar `jaJogada` (o usuário já terminou essa história — na prática, a história-base de novo) e `novaEmPreparo` (o estado acima). Se já jogada e nada estiver em preparo — a reserva desistiu depois dos reagendamentos, ou a API reiniciou e a reposição ainda não chegou ao tema —, `ObterProximaHistoria` **enfileira a reposição do tema nessa chamada** (um gatilho a mais, ao lado da tentativa registrada, da subida, da criação da conta e da entrada; zera a contagem de reagendamentos como qualquer `Enfileirar`). A tela da história, aberta pelo tema, avisa antes de começar e oferece "Jogar de novo" ou "Voltar à rua"; aberta pelo Histórico (`?id=`), não avisa. Alternativa descartada: esconder a história-base já jogada até a nova ficar pronta — deixaria o tema sem nada para jogar quando a geração está fora do ar.

**Consequências:** logo depois de subir a API, de criar a conta ou de entrar, todos os temas sem gerada pronta aparecem "em preparo" até a reposição de cada um terminar — é verdade (a reserva está gerando), só um pouco mais de selo do que o caso que motivou a mudança. O estado some num reinício, junto com a fila.

### Testes de API

`FabricaDaApi` desliga a reserva (`Reserva:Habilitada = false`) e troca `IFilaDeReserva` e `IEstadoDaReserva` por `FilaDeReservaFalsa` (`tests/Idioma.Testes/Aplicacao/Dubles.cs`), que só anota os pedidos recebidos (e marca o tema como em preparo até o teste chamar `Concluir`) — nenhum teste de API dispara geração em segundo plano nem precisa esperar por ela.

## Alternativas consideradas

- **Fila persistida (banco ou arquivo):** sobreviveria a um reinício sem depender da reposição ao subir, mas é complexidade desnecessária para um único usuário com poucos temas — a reposição ao subir já cobre o caso, com uma pequena espera extra.
- **Um `Channel` por usuário/tema em vez de um `HashSet` de pendentes:** mais peças para o mesmo resultado; o conjunto de pendentes já evita duplicar um pedido enquanto ele espera na fila.
- **Zerar a contagem de reagendamento só em sucesso:** deixaria um gatilho novo (ex. o aluno jogando de novo) esperando o reagendamento antigo terminar antes de tentar; zerar em qualquer `Enfileirar` deixa o pedido mais recente tentar logo.
- **Pré-sintetizar os áudios antes de aprovar a história (durante a geração):** geraria áudio de histórias que podem ser reprovadas, desperdiçando síntese; pré-sintetizar só depois de `Pronta` evita isso.

## Consequências

- **Teste real (2026-11-20):** com a API recém-subida, a reserva do café ficou pronta em ~59 s (20 s de `AtrasoAoIniciar` + ~39 s de geração), com os 12 áudios da história pré-sintetizados. Jogando essa história e errando de propósito "small" e "muffin", a reposição disparada por `RegistrarTentativa` ficou pronta ~65 s depois e a nova história trouxe as duas palavras nas falas (uma delas também como `termo` de uma `escuta` e de uma `suaVez`, com `reforco: true` no vocabulário) — confirmando o reforço ponta a ponta. Jogando a história nova, os áudios já vieram do cache (6–9 ms por `POST /api/audios`, sem síntese). Das 3 reposições observadas, 2 aprovaram na 1ª tentativa; o modelo principal (`gemini-3.8-flash`) respondeu `503` de alta demanda várias vezes e a reserva (`gemini-3.5-flash-lite`) assumiu nessas chamadas; uma 3ª reposição bateu na cota diária (`429` com espera longa) e foi reagendada como previsto — essa observação motivou a Parte 1 desta entrega: até então, um `429` de cota diária desistia direto (`GeracaoIndisponivel`) em vez de tentar o modelo reserva, que tem cota própria (ver [ADR 011](011-geracao-de-historias-com-gemini.md), nota sobre o 429).
- **Consumo de cota:** cada história consome de 2 a 6 chamadas ao Gemini (gerar + revisar por tentativa, até 3 tentativas, mais a eventual chamada ao modelo reserva) — relevante para o limite diário do plano gratuito, somado às chamadas de outras reposições e gerações manuais.
- **Fila em memória:** um reinício da API perde os pedidos pendentes (inclusive os reagendados); são reconstruídos pela reposição automática dos temas configurados ao subir, não pelo que estava na fila antes de parar.
- **Reagendamento pode rodar uma vez a mais do que o necessário:** se a reserva for atendida por outro gatilho enquanto um reagendamento está esperando (1/5/15 min), o pedido reagendado ainda dispara ao fim da espera e simplesmente encontra a história já `Pronta` (`JaHavia`) — sem efeito colateral, só uma chamada a mais ao banco.
- **Pré-síntese disputa a voz com a pré-carga do front:** o `GeradorDeVozKokoro` sintetiza uma fala por vez (ver [ADR 010](010-voz-local-com-kokoro.md)); se a reposição estiver sintetizando quando o aluno abre uma história, a pré-carga do front espera a vez — no pior caso, 1 a 2 segundos extras por fala, nunca bloqueando a tela (o front sempre pode pedir o áudio sob demanda).
- **Registros de "Geração indisponível" repetidos:** sem a chave do Gemini configurada (ex. ambiente novo), todo gatilho de reposição grava um `RegistroDeGeracao` de falha e tenta de novo depois do reagendamento, até desistir — comportamento esperado, mas gera ruído no log e na tabela `RegistrosDeGeracao` enquanto a chave não é configurada.
- O [ADR 011](011-geracao-de-historias-com-gemini.md) continua valendo para o cliente Gemini, o validador e o revisor; esta entrega só muda **quando** `GerarHistoria` é chamada (automaticamente, pelo `ServicoDeReserva`) e acrescenta as palavras de reforço ao pedido.
