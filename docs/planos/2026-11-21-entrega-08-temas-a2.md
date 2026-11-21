# Entrega 08 — Temas do A2 completos: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo (spec §13):** Restaurante, Saúde e farmácia e Trabalho jogáveis como o Café — cenário próprio no palco, os quatro figurantes desenhados com o kit, uma história-base escrita à mão por tema e reserva automática em todos os temas. Concluir os 4 temas mostra o B1 como liberado, mas "em breve".

**Pronto quando:** os 4 temas do A2 são jogáveis; concluir os 4 libera o B1 (bloqueado como "em breve").

**Estado atual:** banco já tem os 4 temas, os participantes (restaurante: Lia, Oliver, garçom Ben; saúde: Lia, Priya, farmacêutico Mr. Lee; trabalho: Lia, colega Maya, chefe Mrs. Carter) e as vozes Kokoro de todos. Faltam no front as fichas `garcom`, `farmaceutico`, `colega`, `chefe` (o `Palco` lança erro sem ficha), os cenários e as histórias-base desses temas.

**Fora do escopo:** conteúdo do B1; aba Revisar; deploy.

---

### Tarefa 1: Fichas dos quatro figurantes (front, TDD)

- [ ] Ler `docs/guias/criar-um-personagem.md`, `web/src/personagens/tipos.ts`, `fichas/comum.ts`, `fichas/marcus.ts` e `fichas/priya.ts` (referências de adulto) e `fichas.test.ts`.
- [ ] Criar `fichas/garcom.ts` (Ben, ~25 anos, camisa branca, colete e gravata-borboleta pretos, cabelo curto), `fichas/farmaceutico.ts` (Mr. Lee, ~55 anos, jaleco branco sobre camisa azul, óculos, cabelo grisalho curto), `fichas/colega.ts` (Maya, ~27 anos, cabelo cacheado volumoso, blusa amarela-mostarda, brincos) e `fichas/chefe.ts` (Mrs. Carter, ~50 anos, blazer azul-marinho, cabelo curto grisalho/loiro em corte chanel, óculos). Paleta de pele, cabelo e roupa distintas entre si e do elenco. Mesmo esqueleto e expressões do kit (sem camadas novas se não for preciso; se precisar de óculos/gravata, usar as camadas de acessório que as fichas já suportam — conferir em `tipos.ts`; se não houver, acrescentar uma camada opcional genérica com teste).
- [ ] Registrar no `ELENCO`/`obterFicha` (`fichas/index.ts`). Os testes de `fichas.test.ts` que percorrem o elenco devem cobrir os 10. A vitrine (`/vitrine.html`) passa a listar os 10.
- [ ] Conferir visualmente na vitrine (Edge headless, capturas das 5 expressões de cada novo personagem) e ajustar até ficarem coerentes com o estilo flat do elenco.
- [ ] Commit: "Adiciona as fichas dos quatro figurantes".

### Tarefa 2: Cenários do restaurante, da saúde e do trabalho (front)

- [ ] Em `web/src/historia/cenarios.ts`, acrescentar marcação estática para `restaurante` (parede com quadros, janela noturna, mesa com toalha na frente dos personagens da direita), `saude` (balcão de farmácia com prateleiras de caixinhas coloridas e cruz verde) e `trabalho` (estúdio claro: janela grande, quadro de post-its, mesa com monitor). Estilos em `web/src/historia/historia.css` seguindo o padrão do café: classe `palco-<tema>` para o fundo, elementos `cenario-*` com `position: absolute` e porcentagens, móvel da frente com `z-index: 2` (entre os personagens da direita e o protagonista, como o balcão do café).
- [ ] Com 3 participantes (restaurante, saúde e trabalho têm protagonista + 2), conferir as posições `--posicao` dos dois atores da direita: não podem se sobrepor demais em 390 px nem em 1280 px; ajustar `.ator-direita` se preciso.
- [ ] Teste em `palco.test.ts`: cada tema monta seu cenário (um elemento característico de cada).
- [ ] Commit: "Adiciona os cenários do restaurante, da farmácia e do estúdio".

### Tarefa 3: Histórias-base dos três temas (backend, TDD)

- [ ] Em `src/Idioma.Infraestrutura/Dados/HistoriasBase/`, criar `HistoriaBaseDoRestaurante.cs`, `HistoriaBaseDaSaude.cs`, `HistoriaBaseDoTrabalho.cs` no mesmo formato da do café (`Titulo` em português + `Json` raw string no contrato §7.2). Conteúdo escrito à mão, inglês A2 natural (contrações, frases de atendimento), traduções em português do Brasil, situações:
  - Restaurante: Lia e Oliver jantam; Ben anota o pedido; Oliver comenta a comida; alergia a amendoim; pedir a conta.
  - Saúde: Lia com dor de cabeça e febre leve; Priya orienta; Mr. Lee explica a posologia ("two tablets every six hours").
  - Trabalho: primeiro dia da Lia; Maya mostra a mesa e ajuda com o computador; Mrs. Carter marca uma reunião.
  Cada uma: narração de abertura, 8–14 falas, exatamente 4 interações (uma de cada tipo, nunca seguidas), `falaSeguinte` do protagonista (`lia`), escuta com `audio` dito antes pelo mesmo falante e igual à opção correta, vocabulário com os termos das interações.
- [ ] `HistoriaConfiguracao.HasData`: Ids 2, 3, 4 (temas 2, 3, 4), `Origem = Base`, `Situacao = Pronta`, `Conteudo = ...Json.ReplaceLineEndings("\n")` (obrigatório — ver `docs/camadas/infraestrutura.md`). Migration `AdicionaHistoriasBaseDosTemas`; `has-pending-model-changes` limpo; conferir no arquivo gerado que só há `InsertData` das três.
- [ ] Testes (`HistoriasBaseTestes`, substituindo/estendendo `HistoriaBaseDoCafeTestes`): as 4 histórias-base passam no `ValidadorDeHistoria` com os participantes reais do tema e protagonista `lia` (erro = lista vazia); cada uma é lida pela serialização estrita.
- [ ] Commit: "Adiciona as histórias-base do restaurante, da saúde e do trabalho".

### Tarefa 4: Reserva em todos os temas e B1 "em breve"

- [ ] `Reserva:Temas` padrão passa a ser os 4 temas (`TemasPadrao` e appsettings). A fila é sequencial: ao subir, as 4 reservas são geradas uma de cada vez (respeita a cota). Conferir o efeito no teste do serviço.
- [ ] Nível B1 no seed (`NivelConfiguracao`: Id 2, Código `B1`, Nome `Intermediário`, Ordem 2, Regras curtas) sem temas; migration (pode ser a mesma da Tarefa 3 se feita junto — então ajustar o nome).
- [ ] `InicioDto` ganha `ProximoNivel` (`{ codigo, nome, liberado }` ou nulo): o nível seguinte por `Ordem`; `liberado` = todos os temas do nível atual concluídos. Repositório/consulta mínima. Testes de `ObterInicio`.
- [ ] Front: tipos e `montarTelaInicial` — o cartão do próximo nível mostra "B1 · Intermediário — em breve · conclua os 4 temas do A2" quando não liberado e "B1 · Intermediário liberado — em breve" quando liberado; sem link em ambos. Testes em `inicio.test.ts`.
- [ ] Commit: "Prepara a reserva de todos os temas e mostra o B1 como em breve".

### Tarefa 5: Verificação no navegador

- [ ] API em Development com banco separado `IdiomaVerificacao08`, pasta de áudios temporária e `Reserva__Habilitada=false` (para não gastar a cota do Gemini; a reserva já foi testada na 07); Vite em porta própria; Edge headless via CDP (scripts em `C:\Users\NATANP~1\AppData\Local\Temp\claude\D--Projetos-ASP--NET-Idioma\05ee3940-e998-4e5e-a49e-cb0a439dee77\scratchpad\verif07\`). Jogar as histórias-base de Restaurante, Saúde e Trabalho do início ao fim em 1280×800 e 390×844, com a voz Kokoro (modelo em `%LOCALAPPDATA%\Idioma\modelos\`): palco com 3 personagens sem sobreposição ruim, cenário certo, figurantes falando com boca sincronizada, sem erros no console. Capturas no scratchpad (`verif08\`). Tela inicial com os 4 temas jogáveis.
- [ ] Opcional, se a cota permitir: uma geração real (`POST /api/temas/restaurante/historias`) para ver se o Gemini lida com 3 participantes; registrar o resultado.
- [ ] Limpar tudo ao final (processos, banco, pastas).

### Tarefa 6: Documentação

- [ ] Spec §2/§4.1/§13 (MVP completo), §15 (fundos de cenário feitos em CSS, sem Canva); `docs/camadas/personagens.md` (10 fichas, figurantes), `historia.md` (cenários por tema, 3 participantes no palco), `infraestrutura.md` (histórias-base dos 4 temas, B1 no seed), `aplicacao.md`/`api.md` (`ProximoNivel`), `front.md` (cartão do próximo nível), guia de criar personagem (exemplo de figurante), README (MVP concluído). Confirmar nomes com Grep.
- [ ] Commit: "Documenta os temas do A2 completos".

### Tarefa 7: Verificação final, PR e merge

- [ ] `dotnet build`, `dotnet test`, `npm test --prefix web`, `npm run build --prefix web`; descrição `docs/planos/descricao-pr-entrega-08.md`; push; `gh pr create --base main --title "Entrega 08: temas do A2 completos"`; `gh pr merge --merge`.
