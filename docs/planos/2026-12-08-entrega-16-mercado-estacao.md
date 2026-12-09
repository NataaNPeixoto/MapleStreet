# Entrega 16 — Mercado e Estação no A2: plano de implementação

> **Para agentes:** use superpowers:executing-plans (ou subagent-driven-development) para executar tarefa a tarefa. Passos com caixa (`- [ ]`) para acompanhar.

**Objetivo:** dois lugares novos no A2, jogáveis como os outros — **Mercado** (degraus Encontrar / Quantidades / No caixa) e **Estação** (Passagem / Direções / Atraso), conforme a tabela da spec `docs/especificacao/2026-12-07-progressao-e-niveis.md` §3. Com eles o A2 fica com 6 lugares, 18 degraus e 36 histórias para concluir.

**Arquitetura:** nenhuma mudança de modelo ([ADR 017](../decisoes/017-degraus-dentro-dos-lugares.md) já previu: "os lugares novos do A2 entram só com seed de degraus e histórias-base"). Backend: seed de 2 temas, 2 figurantes, 5 participações, 6 degraus e 6 histórias-base, numa migration gerada pelo `dotnet ef` (só `InsertData`), mais a reserva padrão com os 2 temas. Front: 2 fichas no kit, 2 fachadas na rua, 2 interiores no palco, cupom, cor, nome e voz de cada loja. Tudo que o front sabe de um tema já é registro por código (`lojas.ts`, `predios.ts`, `cenarios.ts`, `resumo.ts`): basta registrar os códigos novos.

**Tecnologias:** ASP.NET Core 10, EF Core 10 + LocalDB, xUnit + `WebApplicationFactory`; Vite + TypeScript (Vitest), SVG à mão.

**Pronto quando:** os 6 lugares do A2 aparecem no `GET /api/inicio`, cada um com 3 degraus e história-base em cada degrau; as 18 histórias-base passam no validador com o limite do seu degrau; o nível A2 só conclui (e o B1 só libera) com os 6 lugares concluídos; a rua mostra as 2 lojas novas (celular e desktop, manhã e noite) e a história e o resumo de cada lugar novo têm interior, cupom e título próprios; `has-pending-model-changes` limpo; `dotnet build` sem avisos, `dotnet test`, `npm test` e `npm run build` verdes; docs das camadas, ADR 017 e README atualizados.

**Fora do escopo:** subida de nível e B1 (entrega 17).

---

## Decisões tomadas neste plano (além da spec)

1. **Elenco.** Mercado: Lia (protagonista), **Grace** (vizinha, 63 anos — faz as compras da semana e mostra o mercado à Lia) e a figurante nova **Rosa**, a caixa (`caixa`, voz `af_bella`). Estação: Lia, **Theo** (neto da Grace, 10 anos — a Lia leva o Theo para passear na cidade) e o figurante novo **Frank**, o bilheteiro (`bilheteiro`, voz `am_fenrir`). As duas vozes são americanas e ainda não usadas (usadas: `af_heart`, `am_adam`, `af_sarah`, `af_sky`, `af_nicole`, `am_michael`, `am_eric`, `am_onyx`, `af_jessica`, `af_kore`). Grace e Theo não tinham lugar até aqui; continuam também como vizinhos na rua.
2. **Ids.** Temas 5 e 6; personagens 11 e 12; degraus 13–15 (mercado) e 16–18 (estação). **Histórias-base 1101 a 1106**, não 1009+: a entrega 15 já está na `main`, e o banco real, ao rodar a 15, passa a gerar histórias a partir de 1009 (a identidade continua do maior id da seed). Começar em 1101 deixa folga para ~90 histórias geradas antes desta migration; depois dela a identidade continua de 1107.
3. **Ordem da rua.** Mercado (Ordem 5) e Estação (Ordem 6) ficam no fim, antes da obra do B1: `casa casa café bistrô casa farmácia estúdio casa mercado estação obra casa casa`. A composição (`comporRua`) já faz isso sozinha; o primeiro plano ganha um poste entre mercado e estação e entre estação e obra.
4. **Inglês americano.** "round-trip" é o termo do degrau Passagem (a spec cita *one-way/return*; *return* é britânico e entra só como observação na meta). "Check out"/"checkout", "cart", "line" (não "queue").
5. **Nomes no front.** Mercado: fachada "Fresh Market", cupom "Compra *feita!*" com carimbo "PAGO", cor oliva. Estação: fachada "STATION" com relógio, cupom "Bilhete *na mão!*" com carimbo "VÁLIDO", cor ameixa. "da Estação" (feminino), "do Mercado".
6. **Reserva padrão.** `OpcoesDaReserva.TemasPadrao` e `Reserva:Temas` do `appsettings.json` passam a listar os 6 lugares.

---

## Estrutura de arquivos

**Infraestrutura**
- Modificar `Dados/Configuracoes/TemaConfiguracao.cs` (+2 temas), `PersonagemConfiguracao.cs` (+2 figurantes), `TemaPersonagemConfiguracao.cs` (+6 participações), `DegrauConfiguracao.cs` (+6 degraus), `HistoriaConfiguracao.cs` (+6 bases).
- Criar `Dados/HistoriasBase/HistoriaBaseDoMercado.cs`, `HistoriaBaseDoMercadoQuantidades.cs`, `HistoriaBaseDoMercadoCaixa.cs`, `HistoriaBaseDaEstacao.cs`, `HistoriaBaseDaEstacaoDirecoes.cs`, `HistoriaBaseDaEstacaoAtraso.cs`.
- Migration `Dados/Migracoes/*_AdicionaMercadoEEstacao.cs` (gerada; só inserções).
- Modificar `Reserva/OpcoesDaReserva.cs` e `src/Idioma.Api/appsettings.json`.

**Testes:** `Infraestrutura/HistoriasBaseTestes.cs` (18 linhas), `Infraestrutura/ServicoDeReservaTestes.cs` (padrão com 6), `Api/InicioApiTestes.cs` (6 lugares), `Api/DegrausApiTestes.cs` (bases 1101–1106 abrem pelo id; nível só conclui com os 6).

**Front**
- Criar `web/src/personagens/fichas/caixa.ts`, `bilheteiro.ts`; modificar `fichas/index.ts`, `fichas.test.ts`.
- Modificar `web/src/rua/predios.ts` (+`predioMercado`, `predioEstacao`, padrões), `rua/lojas.ts`, `rua/moradores.ts` (falas), `rua/rua.css` (ponteiro do relógio, se animado), `historia/cenarios.ts` (+2 interiores), `historia/historia.css`, `historia/resumo.ts`, `historia/aviso.ts` e `telas/inicio.ts` (feminino "da Estação"), `telas/bem-vindo.ts` (vitrine com 6 lojas).
- Testes: `rua/composicao.test.ts`, `historia/palco.test.ts`, `historia/resumo.test.ts`, `historia/tela.test.ts`.

---

## Tarefa 1 — Testes que falham (backend)

- [ ] `HistoriasBaseTestes`: acrescentar `Mercado = ["lia", "grace", "caixa"]` e `Estacao = ["lia", "theo", "bilheteiro"]` e as 6 linhas (`mercado 1..3`, `estacao 1..3`, limites 10/12/14); título distinto entre as 18.
- [ ] `InicioApiTestes`: os temas em ordem `cafe, restaurante, saude, trabalho, mercado, estacao`; o mercado com `lia, grace, caixa` e a estação com `lia, theo, bilheteiro`.
- [ ] `DegrausApiTestes`: (a) as bases 1101–1106 abrem pelo id com tema e degrau certos; (b) **o nível só conclui com os 6**: conta nova; inserir no banco do teste tentativas 100% em 2 histórias de cada degrau dos 5 primeiros lugares (a base do degrau e uma gerada pronta com o mesmo conteúdo) → `nivel.temasConcluidos = 5`, `totalDeTemas = 6`, `proximoNivel.liberado = false`; concluir o 6º → `6/6` e `liberado = true`.
- [ ] `ServicoDeReservaTestes`: `TemasParaRepor()` padrão com os 6.
- [ ] Rodar: falham por compilação (classes das histórias inexistentes).

## Tarefa 2 — Seed: temas, figurantes, participações e degraus

- [ ] `TemaConfiguracao`: `Id = 5, Codigo = "mercado", Nome = "Mercado", Ordem = 5` e `Id = 6, Codigo = "estacao", Nome = "Estação", Ordem = 6`, com descrição e cenário (texto final no código).
- [ ] `PersonagemConfiguracao`: `Id = 11, caixa, Rosa, af_bella` e `Id = 12, bilheteiro, Frank, am_fenrir`, figurantes, com personalidade e jeito de falar.
- [ ] `TemaPersonagemConfiguracao`: (5,1,prot) (5,3) (5,11) (6,1,prot) (6,4) (6,12).
- [ ] `DegrauConfiguracao`: ids 13–18 com nome, `MetaDeLinguagem`, `Situacoes` (5 por degrau) e `VocabularioAlvo` (10 por degrau), limite 10/12/14 pelo `Novo(...)` que já existe.

| Lugar | Degrau | Meta (resumo) |
|---|---|---|
| Mercado | 1 Encontrar | *Where is/are…?*, *Is there…?*, *there is/are*, *aisle*, *next to*, *at the back* |
| Mercado | 2 Quantidades | *How much/many…?*, contáveis × incontáveis, *a kilo of*, *a dozen*, *a bag of*, preços |
| Mercado | 3 No caixa | passado simples (*I bought*, *I paid*), *Can I…?*, cartão/dinheiro, recibo, troca |
| Estação | 1 Passagem | horas (*at ten fifteen*, *half past*), *one-way* / *round-trip*, *When is the next train…?* |
| Estação | 2 Direções | imperativo (*turn left*, *go straight*, *take the stairs*), preposições de lugar, *How do I get to…?* |
| Estação | 3 Atraso | passado simples (*we missed*, *it left*), *will* (decisão e previsão), *delayed*, *canceled* |

## Tarefa 3 — As 6 histórias-base

Mesmo formato das 12 atuais: narração em pt-BR; 8 a 14 falas (falas + `falaSeguinte`); as 4 interações, uma de cada tipo, nunca duas seguidas; termina com fala; `escuta.audio` copiado de uma fala anterior do mesmo falante; `suaVez`/`completar` com `falaSeguinte` da Lia; perguntas e dicas em terceira pessoa ("a Lia", "a Grace"), nunca "você"; inglês americano natural do A2, com contrações; cada frase dentro do limite do degrau; os 3 participantes falam; o vocabulário cobre os termos das interações. Personalidades: Grace calma e calorosa, lembra viagens ("When I was…"); Theo frases simples, começa com "Why"/"Can we"; Rosa rápida e simpática, frases de caixa; Frank paciente, repete horários e plataformas.

| Id | Degrau | Título | Situação |
|---|---|---|---|
| 1101 | Mercado 1 · Encontrar | A lista da Grace | Lia ajuda a Grace a achar os itens da lista (ovos, pão, maçãs) |
| 1102 | Mercado 2 · Quantidades | Panquecas para quatro | Lia e Grace compram ingredientes para panquecas: quanto de cada coisa e quanto custa |
| 1103 | Mercado 3 · No caixa | O leite vencido | Lia troca o leite vencido que comprou ontem e paga com cartão |
| 1104 | Estação 1 · Passagem | Dois bilhetes para a cidade | Lia compra bilhetes de ida e volta para ela e o Theo e pergunta o horário |
| 1105 | Estação 2 · Direções | Plataforma dois | Lia e Theo procuram a plataforma e a lanchonete seguindo as instruções do Frank |
| 1106 | Estação 3 · Atraso | O trem atrasado | O trem atrasa; Lia decide com o Theo o que fazer e avisa a Grace |

- [ ] Uma classe estática por história (`Titulo` em pt-BR, `Json`), no padrão de `HistoriaBaseDoCafeEscolher.cs`.
- [ ] `HistoriaConfiguracao`: `Base(1101, temaId: 5, degrauId: 13, …)` … `Base(1106, temaId: 6, degrauId: 18, …)` com data da entrega 16 (2026-12-08).
- [ ] `dotnet test --filter HistoriasBaseTestes` até verde (ajustar só o texto se o validador reclamar).

## Tarefa 4 — Migration e reserva

- [ ] `dotnet ef migrations add AdicionaMercadoEEstacao --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes`. Conferir que só há `InsertData` (Temas, Personagens, TemasPersonagens, Degraus, Historias) e o `Down` com `DeleteData` na ordem inversa; o conteúdo das histórias vem com `\n` (o `ReplaceLineEndings("\n")` do `Base(...)` já cuida).
- [ ] `dotnet ef migrations has-pending-model-changes ...` → "No changes have been made to the model since the last migration."
- [ ] `OpcoesDaReserva.TemasPadrao` e `appsettings.json` (`Reserva:Temas`) com os 6.
- [ ] `dotnet test` verde. Commit.

## Tarefa 5 — Front: fichas dos figurantes

- [ ] `fichas.test.ts`: o elenco termina com `'caixa', 'bilheteiro'`; `obterFicha('caixa')?.nome === 'Rosa'`, `obterFicha('bilheteiro')?.nome === 'Frank'`; paletas próprias (pele e manga distintas de todos).
- [ ] `caixa.ts`: Rosa — pele morena, cabelo preso em coque com mechas, avental verde-oliva do mercado sobre camiseta listrada, crachá. `bilheteiro.ts`: Frank — pele clara rosada, bigode grisalho, quepe e colete de uniforme azul-ameixa com botões dourados. Mesmas camadas do kit (`pernas`, `tronco`, `frenteDoTronco`, `nuca`, `cabeloFrontal`, `sobreRosto`), sem camadas novas.
- [ ] `npm test --prefix web -- fichas` verde. Commit.

## Tarefa 6 — Front: fachadas, lojas e moradores

- [ ] `composicao.test.ts`: com os 6 temas, a ordem fica `casa casa tema tema casa tema tema casa tema tema obra casa casa`; `temPredioProprio('mercado')` e `('estacao')` verdadeiros; um poste entre mercado e estação.
- [ ] `predios.ts`: `predioMercado()` (tijolo claro, letreiro "Fresh Market", toldo listrado verde e creme, vitrine, porta e **caixotes de frutas** na calçada; luz nas janelas e no letreiro) e `predioEstacao()` (frontão de pedra com **relógio grande** — ponteiros em `<g>` próprios —, letreiro "STATION", **placa de trem** pendurada, arcos de vidro e portas que deslizam). Padrões novos em `montarDefinicoesDaRua()` com prefixo `ms-`. Letras ≥ 20 unidades.
- [ ] `lojas.ts`: `mercado` (cor oliva, "Entrar no mercado", voz por hora) e `estacao` (cor ameixa, "Entrar na estação"), cor do texto com contraste AA sobre o cartão claro.
- [ ] `moradores.ts`: falas de `caixa` e `bilheteiro` por hora.
- [ ] `aviso.ts` e `inicio.ts`: "da Estação" (feminino) — `inicio.ts` passa a usar `doTema` de `aviso.ts` em vez da cópia.
- [ ] `bem-vindo.ts`: vitrine com os 6 lugares e os figurantes novos.
- [ ] Testes e build. Commit.

## Tarefa 7 — Front: interiores e resumo

- [ ] `palco.test.ts`: `cenarioDoTema('mercado')` → `palco-mercado` com `.peca-prateleiras-mercado` e o móvel `.cenario-caixa` na frente da ponta (Rosa); `estacao` → `palco-estacao` com `.peca-quadro-horarios` e o `.cenario-guiche` na frente do Frank.
- [ ] `cenarios.ts`: Mercado — parede creme, corredor de prateleiras com frutas, latas e caixas, placa de corredor ("AISLE 3"), luminária; móvel da frente = **caixa** (esteira e registradora) na frente da Rosa. Estação — parede de azulejo, janela em arco para a plataforma com o céu da hora, **quadro de horários** (forma, sem texto pequeno), relógio de parede; móvel da frente = **guichê** (balcão com vidro) na frente do Frank.
- [ ] `historia.css`: posições das peças em `cqw`/`cqh` como os outros palcos.
- [ ] `resumo.test.ts`/`resumo.ts`: `mercado` → `{ loja: 'Fresh Market', titulo: ['Compra', 'feita!'], carimbo: 'PAGO' }`; `estacao` → `{ loja: 'Maple St. Station', titulo: ['Bilhete', 'na mão!'], carimbo: 'VÁLIDO' }`.
- [ ] Testes e build. Commit.

## Tarefa 8 — Conferência visual (memória curta: uma coisa por vez)

Sem tocar nas portas 5100/5173.
- [ ] `dotnet publish`/`build -o <scratchpad>\e16\api` e subir a API em `http://localhost:5194` com `ConnectionStrings__Idioma=...Database=IdiomaVerificacao16`, `Reserva__Habilitada=false`, `Voz__Habilitada=false`, `Banco__AplicarMigracoesAoIniciar=true`.
- [ ] Vite próprio na porta 5192 com um config alternativo (no scratchpad) que aponta `/api` para 5194.
- [ ] Edge/Chrome headless com CDP: criar conta, capturar a rua centrada no mercado e na estação em 390×844 e 1366×800, manhã e noite (`html[data-hora]`), a história de cada lugar novo (palco) e o resumo de cada um. Olhar cada captura e ajustar.
- [ ] Parar API, Vite e navegador; `DROP DATABASE IdiomaVerificacao16`; apagar as pastas temporárias.

## Tarefa 9 — Documentação

- [ ] `docs/camadas/dominio.md`, `infraestrutura.md` (seed: 6 temas, 18 degraus, 18 bases, ids 1101–1106), `front.md` (lojas novas, setas com 6 lojas), `historia.md` (interiores e cupons), `personagens.md` (Rosa e Frank).
- [ ] ADR 017: seção "Lugares do A2" com mercado e estação, ids 1101+ e elenco.
- [ ] `README.md` e spec §5 (entrega 16 feita).

---

## Comandos de verificação

```powershell
dotnet build                      # sem avisos
dotnet test                       # requer LocalDB
dotnet ef migrations has-pending-model-changes --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api
npm test --prefix web
npm run build --prefix web
```

Se o `bin` estiver travado pela API aberta no Visual Studio: `dotnet build -o <pasta temporária>` / `dotnet test -o ...`.
