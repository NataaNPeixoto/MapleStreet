# Entrega 19 — Elenco exclusivo por lugar — plano de implementação

> **Para agentes:** use superpowers:executing-plans (ou subagent-driven-development) para executar tarefa a tarefa. Passos com caixa (`- [ ]`) para acompanhar. Backend primeiro (tarefas 1–5), front depois (tarefas 6–8), documentação e verificação no fim (tarefas 9–10).

**Objetivo:** nenhum personagem, além da protagonista Lia, participa de mais de um lugar. Decisão do usuário (2026-12-09): *"Não deve haver personagem que atua em dois estabelecimentos. Devemos ter personagens exclusivos para cada caso."* Os personagens do A2 ficam nos lugares deles; os 8 papéis que repetiam personagens do A2 no B1 e no B2 passam para 8 personagens novos, cada um num lugar só.

**Arquitetura:** só seed e conteúdo — o elenco de um lugar já é a lista de participações do tema (`TemasPersonagens`), e o prompt, o schema do Gemini, o validador e o front já leem o elenco de lá. Entram 8 personagens (Ids 21–28), trocam 8 participações, os cenários dos temas 7–14 e duas situações de degrau citam os nomes novos, e as 24 histórias-base do B1 e do B2 (1201–1212 e 1301–1312) são reescritas com o elenco novo. A migration `ElencoExclusivo` sai do `dotnet ef`, sem edição. No front: 8 fichas novas no kit, a rua da Avenue e da Heights mostra diante de cada loja só o elenco dela, e os textos que citavam os nomes antigos mudam.

**Tecnologias:** ASP.NET Core 10, EF Core 10 + LocalDB, xUnit; Vite + TypeScript (Vitest).

**Pronto quando:** um teste garante que nenhum personagem além da protagonista participa de mais de um tema; as 42 histórias-base passam no validador com o elenco novo; a migration aplica numa cópia do banco real sem perder nada; a rua da Avenue e da Heights não mostra ninguém de outro lugar; `dotnet test` e `npm test`/`npm run build` verdes; ADR 020, docs das camadas, spec e README atualizados.

**Fora do escopo:** a rua do A2 (Maple Street) — os personagens do A2 continuam nos lugares deles e nas casas da rua; mudar personalidades ou vozes dos personagens do A2.

---

## Decisões tomadas neste plano

1. **Lia é a exceção:** protagonista em todos os temas. Qualquer outro personagem participa de **um tema só** (teste no seed).
2. **Os 8 personagens novos** (vozes do Kokoro-82M v1.0 conferidas na pasta `voices` do KokoroSharp 0.8.4 e ainda não usadas no seed; as britânicas são fonemizadas em `en-us`, como o `bm_george` do ADR 019):

| Lugar (tema) | Sai | Entra (Id · código · nome · voz) | Papel |
|---|---|---|---|
| hotel (7) | Grace | 21 · `hospede` · Walter · `am_santa` | hóspede idoso que já viajou o mundo todo (o lado "viajante experiente" da Grace) |
| entrevista (8) | Marcus | 22 · `assistente` · Chloe · `bf_alice` | assistente da agência, recebe e prepara os candidatos |
| consulta (9) | Priya | 23 · `medico` · Dr. Bennett · `bm_daniel` | médico da clínica |
| apartamento (10) | Oliver | 24 · `inquilino` · Leo · `bm_fable` | amigo que vai dividir o apartamento com a Lia (músico) |
| jornal (11) | Theo | 25 · `estagiario` · Sam · `bm_lewis` | repórter estagiário, jovem |
| assembleia (12) | Mrs. Carter | 26 · `moradora` · Mrs. Kim · `bf_isabella` | moradora antiga da Heights |
| escritorio (13) | Oliver | 27 · `socia` · Ava · `bf_emma` | sócia da Lia no app de receitas |
| cineclube (14) | Priya | 28 · `cinefila` · Zoe · `bf_lily` | amiga cinéfila da Lia |

3. **Os novos não são figurantes** (`Figurante = false`), como os personagens que eles substituem: a `OrdemDoElenco` (protagonista, não figurantes, figurantes) continua pondo o figurante do lugar (Sofia, Mr. Hayes, Dana…) na ponta, junto do móvel de atendimento do interior, e o personagem novo no meio.
4. **Os personagens do A2 não mudam** (código, nome, personalidade, voz); só deixam de participar dos temas 7–14.
5. **Histórias guardadas com um `falante` que saiu do tema:** o front monta o palco pelo elenco **da história**: um falante que não está entre os participantes do tema entra como convidado (nome e ficha do kit, não protagonista) e um participante que não fala nessa história fica fora do palco. Assim uma história antiga continua jogável (próxima história, reserva ou Histórico) sem quarto ator no palco, e as histórias novas (base e geradas, cujo `falante` só aceita o elenco atual) ficam iguais. O banco real nunca chegou ao B1, então não deve haver nenhuma (conferido na tarefa 10).
6. **Rua da Avenue e da Heights:** sem vizinhos fixos (todos eram personagens do A2); diante de cada loja ficam os dois personagens do lugar (o novo e o figurante), parados. A rua do A2 continua igual.

---

## Tarefa 1: plano e ADR 020
- [ ] Este plano e `docs/decisoes/020-elenco-exclusivo-por-lugar.md`; commit.

## Tarefa 2: regra do elenco exclusivo (TDD)
- [ ] Teste `ElencoDosTemasTestes` (lê o seed do modelo do EF, sem banco): a protagonista é a Lia em todos os temas; nenhum outro personagem participa de mais de um tema; todo personagem participa de algum tema. Falha antes do seed.
- [ ] `HistoriasBaseTestes`: participantes do B1/B2 com os códigos novos + teste de que os participantes de cada tema batem com o seed.

## Tarefa 3: seed
- [ ] `PersonagemConfiguracao`: Ids 21–28 (personalidade, jeito de falar, voz).
- [ ] `TemaPersonagemConfiguracao`: troca das 8 participações.
- [ ] `TemaConfiguracao`: cenários dos temas 7–14 com o elenco novo.
- [ ] `DegrauConfiguracao`: "discutir prós e contras com o Leo" (29) e "responder às perguntas do médico" (26).

## Tarefa 4: histórias-base 1201–1212 e 1301–1312
- [ ] Trocar `falante`, nomes, narração, perguntas e dicas; ajustar o conteúdo ao papel novo (Walter viajante, Chloe ensaia a candidata, Dr. Bennett atende, Leo divide o apartamento, Sam estagiário, Mrs. Kim moradora antiga, Ava sócia, Zoe cinéfila). Inglês do nível, títulos em português, terceira pessoa. `HistoriasBaseTestes` verde.

## Tarefa 5: prompt, revisor e migration
- [ ] Conferir que o elenco do prompt e do schema vem das participações do tema; ajustar o que estiver fixo com nomes antigos.
- [ ] `dotnet ef migrations add ElencoExclusivo` (sem edição); `has-pending-model-changes` limpo; `dotnet test`.

## Tarefa 6: fichas do kit
- [ ] 8 fichas novas no esqueleto de sempre, nome, pele e manga próprios (teste do kit); todas na vitrine.

## Tarefa 7: rua e textos
- [ ] `moradoresDaRua`: Avenue e Heights sem vizinhos fixos; cada loja com os próprios personagens, parados; cumprimentos dos 8.
- [ ] Textos das lojas por hora e descrições que citavam Grace, Oliver, Priya, Marcus, Theo e Mrs. Carter fora do A2.

## Tarefa 8: palco pelo elenco da história
- [ ] `elencoDaHistoria` (front): convidados do kit para falantes fora do tema; participantes que não falam saem do palco. Testes no Vitest.

## Tarefa 9: documentação
- [ ] `docs/camadas/personagens.md`, demais camadas afetadas, spec 2026-12-07 (tabelas de elenco do B1 e do B2, com nota), `docs/README.md`.

## Tarefa 10: verificação
- [ ] `dotnet test -o "$TEMP/idioma-t19"`, `npm test --prefix web`, `npm run build --prefix web`.
- [ ] Cópia do banco real (`IdiomaCopia19`, backup COPY_ONLY): API na porta 5197 com `--no-launch-profile`; migration aplicada sem perder dados; nenhuma história gerada dos temas 7–14 com falante fora do elenco; apagar a cópia e o `.bak`.
