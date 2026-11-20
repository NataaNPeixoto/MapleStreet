# Entrega 07 — Reserva e reforço: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo (spec §4.3, §7.4):** ao terminar uma história, a próxima do mesmo tema já fica pronta sem espera — gerada em segundo plano, validada, revisada e **com os áudios já sintetizados** — e reforça até 5 palavras que o usuário mais erra.

**Pronto quando (spec §13):** ao terminar uma história, a próxima fica pronta sem espera e reforça os erros.

**Arquitetura:**
- **Aplicação:** `SelecionarPalavrasDeReforco` (regra: até 5 palavras com `PrecisaDeReforco`, ordenadas pela taxa de erro decrescente, depois pela `UltimaVez` mais antiga); `GerarHistoria` passa a usá-las no pedido; caso de uso `ReporReserva(usuarioId, codigoDoTema)` = se o usuário já tem uma gerada Pronta no tema, não faz nada; senão gera e, aprovada, pré-sintetiza os áudios das falas; `IFilaDeReserva` (`Enfileirar(usuarioId, codigoDoTema)`).
- **Infraestrutura:** `ServicoDeReserva : BackgroundService` com um `Channel<PedidoDeReserva>` (fila sequencial, sem duplicar o mesmo usuário+tema já pendente), que cria um escopo de DI por pedido e chama `ReporReserva`. Ao subir, enfileira a reposição dos temas configurados (`Reserva:Temas`, padrão `["cafe"]` — os demais entram com a entrega 08) para o usuário único.
- **Gatilho:** `RegistrarTentativa` (depois de salvar) enfileira a reposição do tema da história jogada.
- **Áudio antecipado:** depois de aprovar a história, `ReporReserva` chama `PrepararAudio` para cada fala (`fala`, `falaSeguinte`, `audio` da escuta) em velocidade normal, com a voz de cada falante. Se a voz não estiver pronta (`VozIndisponivel`), segue sem os áudios (o front gera sob demanda, como hoje).
- **Robustez** (pendências da revisão da 06): `GeracaoIndisponivel` por erro passageiro → o serviço reagenda o pedido com espera crescente (1, 5, 15 min; depois desiste até o próximo gatilho); `GerarHistoria` grava o registro da tentativa também em exceção inesperada antes de repassá-la; cancelamento no desligamento não deixa registro pela metade.
- **Tela inicial:** o cartão "Continuar" mostra o título da história gerada pronta, quando houver.

**Fora do escopo:** novos temas jogáveis (08); notificação ao front quando a reserva fica pronta.

---

### Tarefa 1: Palavras de reforço no pedido (TDD)

- [ ] `src/Idioma.Aplicacao/Geracao/SelecionarPalavrasDeReforco.cs` — função pura `IReadOnlyList<string> Selecionar(IEnumerable<PalavraDoUsuario> palavras, int maximo = 5)` com a regra acima (desempate final pelo termo, para ser determinística). Testes: só entram as que precisam de reforço; ordem por taxa e depois pela mais antiga; no máximo 5; lista vazia.
- [ ] `GerarHistoria` recebe `IRepositorioDePalavras` e preenche `PedidoDeGeracao.PalavrasDeReforco` (testes: o pedido leva as palavras; o validador já exige que ao menos metade apareça). O `MontadorDoPrompt` já as inclui — conferir que diz que são obrigatórias e que devem aparecer no texto em inglês (e preferencialmente como `termo` de uma interação).
- [ ] Commit: "Inclui as palavras mais fracas do usuário no pedido de geração".

### Tarefa 2: Registro robusto da geração

- [ ] `GerarHistoria`: exceção inesperada em uma tentativa (fora `GeracaoIndisponivel` e `OperationCanceledException`) → grava o registro da tentativa com o tipo e a mensagem da exceção, salva e repassa. `OperationCanceledException` → não grava a tentativa em andamento e salva as concluídas com `CancellationToken.None`. Testes com dublês.
- [ ] Commit: "Registra a tentativa de geração também em falha inesperada".

### Tarefa 3: Reposição da reserva com áudio antecipado (TDD)

- [ ] `src/Idioma.Aplicacao/Reserva/ReporReserva.cs` (`Executar(int usuarioId, string codigoDoTema, ct)` → `ResultadoDaReposicao { Situacao: JaHavia | Gerada | Reprovada, HistoriaId?, AudiosPreparados, AudiosPendentes }`): consulta `IRepositorioDeHistorias.ObterGeradaPronta`; se houver, `JaHavia`; senão `GerarHistoria`; aprovada → percorre o conteúdo e chama `PrepararAudio` para cada fala única (texto + falante), contando os preparados; `VozIndisponivel` interrompe a pré-síntese (conta o resto como pendente); `ErroDeValidacao` em uma fala é logado e pulado. `GeracaoIndisponivel` é repassada (o serviço decide reagendar).
- [ ] `IFilaDeReserva` na Aplicação; `RegistrarTentativa` recebe a fila e enfileira o tema depois de salvar (teste com fila falsa).
- [ ] Testes: já havia → não gera; gera e pré-sintetiza todas as falas (incluindo `falaSeguinte` e o `audio` da escuta, sem repetir texto+falante); voz indisponível → aprovada com áudios pendentes; reprovada → sem áudios.
- [ ] Commit: "Adiciona a reposição da reserva com os áudios já sintetizados".

### Tarefa 4: Serviço de reserva em segundo plano

- [ ] `src/Idioma.Infraestrutura/Reserva/ServicoDeReserva.cs` (`BackgroundService` + implementa `IFilaDeReserva`, singleton): `Channel.CreateUnbounded`, conjunto de pendentes para não duplicar usuário+tema; por pedido, `IServiceScopeFactory.CreateAsyncScope()` e `ReporReserva`; `GeracaoIndisponivel` → reagenda com espera de 1, 5 e 15 min (contador por usuário+tema; zera em sucesso ou novo gatilho), depois desiste com log de aviso; outras exceções → log de erro e segue para o próximo. Logs Information com o resultado (situação, tempo, áudios).
- [ ] `OpcoesDaReserva` (seção `Reserva`): `Habilitada` (padrão `true`), `Temas` (padrão `["cafe"]`), `AtrasoAoIniciar` (padrão 20 s, para a voz e o banco subirem). Ao iniciar, enfileira cada tema do usuário único (Id 1).
- [ ] `FabricaDaApi`: `Reserva:Habilitada = false` e troca `IFilaDeReserva` por uma fila falsa que só registra (os testes de API existentes não podem disparar geração). Teste de API: jogar a história → a fila falsa recebeu `cafe`.
- [ ] Testes do serviço com dublês (escopo com `ReporReserva` falso ou gerador falso): processa em ordem, não duplica pendentes, reagenda em `GeracaoIndisponivel` (use `TimeProvider` falso para as esperas), segue após exceção.
- [ ] Commit: "Adiciona o serviço de reserva que repõe a próxima história em segundo plano".

### Tarefa 5: Cartão "Continuar" com a história pronta

- [ ] `ObterInicio`: para cada tema, `TemHistoria` considera também a gerada pronta do usuário; o `ContinuarDto.TituloDaHistoria` usa o título da gerada pronta quando houver (senão a base). Repositório: método para listar as geradas prontas do usuário (uma por tema). Testes.
- [ ] Commit: "Mostra a próxima história gerada no cartão Continuar".

### Tarefa 6: Teste real ponta a ponta

- [ ] API em Development (lê a chave do Gemini do user-secrets; nunca imprimir a chave) com banco separado `IdiomaVerificacao07` e pasta de áudios temporária; Vite em porta própria; Edge headless via CDP (scripts em `C:\Users\NATANP~1\AppData\Local\Temp\claude\D--Projetos-ASP--NET-Idioma\05ee3940-e998-4e5e-a49e-cb0a439dee77\scratchpad\verif06\`). Roteiro: subir → em até ~2 min o log mostra a reserva do café pronta, com áudios → a tela inicial mostra o título gerado no "Continuar" → jogar errando 2 interações → ao terminar, a reposição dispara; esperar o log → a nova história pronta leva as palavras erradas (conferir no JSON gravado e no prompt/registro) → jogar a nova: os áudios já estão em cache (POST `/api/audios` responde rápido, sem síntese). Anotar tempos. Limpar tudo ao final (parar processos, apagar banco e pasta).
- [ ] Ajustes encontrados viram commits próprios.

### Tarefa 7: Documentação

- [ ] ADR 012 "Reserva em segundo plano com áudio antecipado" (fila em memória — perdida ao reiniciar, reconstruída ao subir; um único consumidor; reagendamento; temas configurados; consumo de cota do Gemini por história: 2 a 6 chamadas).
- [ ] Spec §4.3/§7.4/§13; camadas (Aplicação: reforço, `ReporReserva`, fila; Infraestrutura: `ServicoDeReserva`, `OpcoesDaReserva`; API: nada novo além do efeito da tentativa; front: nada); guia (como ver a reserva nos logs; como desligar com `Reserva__Habilitada=false`); glossário (Reserva, Palavra de reforço já existe — conferir).
- [ ] Commit: "Documenta a reserva e o reforço".

### Tarefa 8: Verificação final, PR e merge

- [ ] `dotnet build`, `dotnet test`, `npm test --prefix web`, `npm run build --prefix web`; descrição `docs/planos/descricao-pr-entrega-07.md`; push; `gh pr create --base main --title "Entrega 07: reserva e reforço"`; `gh pr merge --merge`.
