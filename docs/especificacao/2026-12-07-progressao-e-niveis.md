# Progressão dentro do nível, mais conteúdo e próximos níveis

Data: 2026-12-07. Aprovado pelo usuário no levantamento da mesma data. Complementa a especificação inicial (`2026-11-06-especificacao-inicial.md`); onde houver conflito, vale este documento.

## 1. Objetivo

Hoje cada lugar da rua é uma lista de histórias equivalentes: conclui com 3 histórias e 80% de acerto. Não há sensação de subir de dificuldade, e o próximo nível (B1) só aparece como "em breve". Este documento define:

1. **degraus** dentro de cada lugar, com metas de linguagem crescentes;
2. **mais conteúdo no A2** (dois lugares novos);
3. **os próximos níveis** (B1 detalhado, B2 esboçado), com a ajuda diminuindo conforme o nível sobe.

## 2. Degraus

### 2.1 Regras

- Cada lugar (tema) tem **3 degraus em sequência**.
- Um degrau é **concluído** com **2 histórias distintas** jogadas e **acerto médio ≥ 80%** (mesma regra de hoje: última tentativa de cada história).
- Só o **degrau atual** (o primeiro não concluído) recebe histórias. Os degraus seguintes ficam bloqueados; os anteriores continuam rejogáveis pelo Histórico.
- O **lugar é concluído** quando os 3 degraus estão concluídos (6 histórias).
- O **nível é concluído** quando todos os lugares dele estão concluídos.

### 2.2 O que cada degrau define

| Campo | Uso |
|---|---|
| `Ordem` (1–3) e `Nome` curto | Exibição ("Degrau 2 de 3 · Escolher") |
| `MetaDeLinguagem` | Texto enviado ao Gemini: funções comunicativas e estruturas gramaticais do degrau |
| `Situacoes` | Situações possíveis do degrau (uma por linha) |
| `VocabularioAlvo` | Vocabulário do degrau (um por linha) |
| `MaximoDePalavrasPorFrase` | Limite do validador e do prompt para o degrau |
| `MinimoDeHistorias` (2) e `AcertoMinimo` (0,80) | Regra de conclusão |

O tamanho máximo das frases sobe dentro do nível. No A2: **10 / 12 / 14** palavras nos degraus 1 / 2 / 3.

### 2.3 Degraus do A2

| Lugar | 1 | 2 | 3 |
|---|---|---|---|
| **Café** | **Pedir** — pedir e pagar; presente simples, *I'd like*, números e preços | **Escolher** — pedir recomendação, comparar; *would you…?*, comparativos | **Resolver** — pedido trocado, troco errado; passado simples, *Could you…?* |
| **Restaurante** | **Pedir a mesa** — reservar e pedir; *a table for…*, *I'll have…* | **Opinar** — comentar a comida, pedir mais; adjetivos, *too/enough*, *some/any* | **Reclamar e pagar** — prato errado, alergia, conta; passado simples, *Could we…?* |
| **Saúde e farmácia** | **Sintomas** — dizer como se sente; *I have a…*, *It hurts* | **Posologia** — entender doses e horários; *every*, *before/after*, imperativo | **Remarcar e aconselhar** — mudar horário, seguir conselho; *should*, *have to*, passado simples |
| **Trabalho** | **Apresentar-se** — primeiro dia; *to be*, rotina no presente | **Pedir ajuda** — explicar tarefas; presente contínuo, *Can you show me…?* | **Reuniões e prazos** — combinar e relatar; passado simples, *going to*, datas e horas |

### 2.4 Histórias-base

Cada degrau tem **uma história-base escrita à mão**, para nunca faltar história quando o Gemini falhar. As 4 atuais passam a ser do **degrau 1** do seu lugar; entram **8 novas** (degraus 2 e 3 dos 4 lugares). Todas passam no `ValidadorDeHistoria` com o limite do seu degrau.

### 2.5 Dados existentes

- Toda história existente (base e gerada) passa a pertencer ao **degrau 1** do seu tema. As tentativas continuam valendo: o progresso já feito no café conta para o degrau 1.
- `Tema.Situacoes`, `Tema.VocabularioAlvo`, `Tema.MinimoDeHistorias` e `Tema.AcertoMinimo` passam para os degraus e saem do tema. O conteúdo atual do tema vira o do degrau 1.

### 2.6 Geração, reserva e próxima história

- O pedido ao Gemini leva a **meta de linguagem, as situações, o vocabulário e o limite de palavras do degrau atual**, além do que já leva hoje (nível, participantes, situações recentes, palavras de reforço).
- O validador usa o `MaximoDePalavrasPorFrase` do degrau.
- A reserva mantém **1 história pronta por lugar, para o degrau atual**. Quando um degrau é concluído, a reserva gerada para ele (se ainda não jogada) é descartada e a reposição gera para o novo degrau.
- `proxima-historia` devolve: a gerada pronta do degrau atual; senão a base do degrau atual; e informa o degrau.

### 2.7 Telas

- **Rua / balcão da loja:** "Degrau 2 de 3 · Escolher", três marcadores (concluído ✓, atual, bloqueado) e o progresso do degrau atual (ex. 1/2 · 85%). O selo "Concluído" do lugar só quando os 3 degraus terminarem.
- **História:** a barra superior mostra o lugar e o degrau.
- **Resumo:** quando a tentativa conclui um degrau, um destaque "Degrau concluído! Próximo: Resolver"; quando conclui o lugar, "Lugar concluído!".
- **Histórico:** cada jogada mostra o degrau.

## 3. Mais conteúdo no A2

Dois lugares novos, temas clássicos do A2, cada um com 3 degraus, fachada na rua, interior no palco, figurante e histórias-base:

| Lugar | 1 | 2 | 3 |
|---|---|---|---|
| **Mercado** | **Encontrar** — onde fica cada coisa; *Where is…?*, *there is/are* | **Quantidades** — *how much/many*, *a kilo of*, preços | **No caixa** — trocar um produto, pagar; passado simples, *Can I…?* |
| **Estação** | **Passagem** — comprar bilhete, horários; horas, *one-way/return* | **Direções** — *turn left*, preposições de lugar | **Atraso** — trem atrasado, mudar de plano; passado simples, *will* |

Com isso o A2 fica com **6 lugares, 18 degraus e 36 histórias** para concluir.

## 4. Próximos níveis

### 4.1 Subida de nível

Quando todos os lugares do nível estão concluídos, o cartão do próximo nível fica "liberado" e o usuário pode **entrar no próximo nível**: `Usuario.NivelAtual` passa a ser o novo. Os lugares de níveis anteriores continuam abertos para rever.

> Feito na entrega 17 (backend e front — convite "A Maple Avenue abriu!", mudança animada e seletor de bairro): `POST /api/nivel/avancar` (sempre o nível imediatamente seguinte; `409` sem os lugares concluídos), `GET /api/inicio?nivel=` para revisitar um nível anterior e o seletor `niveis`; lugares de níveis não alcançados respondem `403`.

### 4.2 B1 — Maple Avenue

Uma nova parte do bairro, com 4 lugares e 3 degraus cada: **hotel/viagem**, **entrevista de emprego**, **consulta médica**, **alugar um apartamento**. Linguagem: *present perfect*, *past continuous*, *will/going to*, condicionais de 1º e 2º tipo, *should/must/have to*. Frases de até **18** palavras; histórias um pouco mais longas, com opinião e narração.

> Feito no backend na entrega 17 (seed e 12 histórias-base 1201–1212):
>
> | Lugar | Elenco | 1 (14 palavras) | 2 (16) | 3 (18) |
> |---|---|---|---|---|
> | Hotel | Lia, Walter (hóspede), Sofia (recepcionista) | Check-in | Reclamar | Passeios |
> | Entrevista de emprego | Lia, Chloe (assistente), Mr. Hayes (entrevistador) | Preparar | A entrevista | A proposta |
> | Consulta médica | Lia, Dr. Bennett (médico), Dana (enfermeira) | Sintomas | O que aconteceu | O tratamento |
> | Alugar apartamento | Lia, Leo (amigo que vai dividir o apartamento), Mr. Russo (proprietário) | Visitar | Decidir | O contrato |
>
> Histórias do B1: de 10 a 16 falas (A2: 8 a 14).
>
> **Nota (entrega 19, [ADR 020](../decisoes/020-elenco-exclusivo-por-lugar.md)):** o elenco ficou exclusivo por lugar — só a Lia aparece em mais de um. Na entrega 17 o B1 reaproveitava a Grace (hotel), o Marcus (entrevista), a Priya (consulta) e o Oliver (apartamento); eles voltaram só para os lugares do A2, e entraram Walter, Chloe, Dr. Bennett e Leo. As histórias-base 1201–1212 foram reescritas com o elenco novo.

### 4.3 A ajuda diminui com o nível

| | A2 | B1 | B2 |
|---|---|---|---|
| Perguntas e opções de compreensão | em português | em inglês | em inglês |
| Tradução dos trechos | ao tocar | escondida (botão "ver tradução") | só no resumo |
| "Devagar" | sempre | sempre | só depois de ouvir uma vez |
| Escuta | 2–5 palavras | frase inteira | fala inteira |

> Entrega 17: a ajuda vem do nível (colunas de `Niveis`) e vai ao front como `ajuda` no início e em cada história; o validador e o prompt usam a mesma regra (idioma das perguntas, escuta da frase inteira, quantidade de falas). A narração continua em português no B1. Ver [ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md).
>
> Feito no backend na entrega 18: colunas `TraducaoSoNoResumo`, `EscutaFalaInteira` e `NarracaoEmIngles` (somam-se às do B1; o B2 liga todas), no `ajuda` do início e das histórias; o validador confere a escuta da fala inteira (o `audio` é o texto completo de uma fala anterior do mesmo falante) e a língua da narração (regra 18). Ver [ADR 019](../decisoes/019-b2-maple-heights.md).

### 4.4 B2 — Maple Heights

Detalhado em 2026-12-09, depois do B1 (escolhas pelo recomendado, como no levantamento). A parte alta do bairro, com 4 lugares e 3 degraus cada, todos de **opinião, trabalho e notícias**: o aluno deixa de só resolver situações e passa a **argumentar, relatar e negociar**.

| Lugar (código) | Elenco | 1 | 2 | 3 |
|---|---|---|---|---|
| **Redação do jornal** (`jornal`) | Lia, **Sam** (repórter estagiário), **Nora** (editora, *Heights Gazette*) | **Manchetes** — contar o que aconteceu; voz passiva (presente e passado) | **Entrevistar** — relatar o que alguém disse; *reported speech* | **Publicar** — revisar e decidir a matéria; *past perfect*, conectivos (*however, although*) |
| **Associação de moradores** (`assembleia`) | Lia, **Mrs. Kim** (moradora antiga), **Mr. Okafor** (presidente) | **Opinar** — dar e pedir opinião; *I'd say*, *agree/disagree* | **Argumentar** — defender uma proposta; 2º condicional, *unless* | **Chegar a um acordo** — ceder e decidir; *should have*, 3º condicional |
| **Escritório** (`escritorio`) | Lia, **Ava** (sócia no app de receitas), **Kenji** (gerente de projeto) | **Apresentar** — mostrar resultados; *present perfect continuous* | **Negociar** — prazo, salário, tarefas; *would rather*, pedidos indiretos | **Dar feedback** — elogiar e criticar com tato; modais no passado (*could have*, *might have*) |
| **Cineclube** (`cineclube`) | Lia, **Zoe** (amiga cinéfila), **Ruby** (programadora do cineclube) | **Recomendar** — falar de filmes e livros; orações relativas | **Criticar** — adjetivos *-ed/-ing*, intensificadores | **Discutir o final** — deduzir; *must have*, *can't have* |

> **Nota (entrega 19, [ADR 020](../decisoes/020-elenco-exclusivo-por-lugar.md)):** na entrega 18 o B2 reaproveitava o Theo (jornal), a Mrs. Carter (associação), o Oliver (escritório) e a Priya (cineclube); com o elenco exclusivo por lugar, entraram Sam, Mrs. Kim, Ava e Zoe, e as histórias-base 1301–1312 foram reescritas.

- **Frases:** até **18 / 20 / 22** palavras nos degraus 1 / 2 / 3. **Falas por história:** de **12 a 18**.
- **Narração em inglês** no B2 (no B1 ela ficou em português, ADR 018). O título da história continua em português (é o rótulo na rua e no Histórico).
- **Ajuda** (tabela do §4.3): perguntas em inglês; **tradução só no resumo** (nenhum "ver tradução" na história; o resumo mostra as falas traduzidas); "Devagar" **só depois de ouvir** a fala uma vez; escuta da **fala inteira** (o áudio da escuta é uma fala completa anterior, com todas as frases). Dois campos novos no nível: `TraducaoSoNoResumo` e `EscutaFalaInteira`.
- **Rua:** fachadas próprias (redação com letreiro do jornal, salão da associação, prédio de escritórios de vidro, cineclube com marquise de letras), estilo de rua próprio (`heights`: ladeira com vista, prédios mais altos e modernos). Interiores e cupons próprios ("Matéria publicada!", "Assembleia encerrada!", "Reunião encerrada!", "Sessão encerrada!").
- **Subida B1 → B2:** o mesmo mecanismo do B1 (convite, mudança animada, seletor). Para o card do próximo nível continuar "em breve" depois do B2, entra no seed o **C1 — Maple Park**, sem lugares.
- **Histórias-base 1301–1312**, uma por degrau, passando no validador com as regras do B2.

> Feito no backend na entrega 18 ([ADR 019](../decisoes/019-b2-maple-heights.md), [plano](../planos/2026-12-09-entrega-18-b2.md) com o contrato da API): seed do B2 (regras, ajuda, 12–18 falas) e do C1 "Maple Park" sem lugares, temas 11–14, figurantes Nora (`editora`, `af_river`), Mr. Okafor (`presidente`, `bm_george`), Kenji (`gerente`, `am_echo`) e Ruby (`programadora`, `af_alloy`), degraus 31–42 e as 12 histórias-base, com narração em inglês e escuta da fala inteira. A narração em inglês virou a coluna `NarracaoEmIngles` (prompt e validador). Front a fazer.

## 5. Entregas

| # | Entrega | Pronto quando |
|---|---|---|
| 15 | **Degraus**: modelo, progresso e desbloqueio, meta no prompt e no validador, reserva por degrau, telas, 8 histórias-base | Concluir 2 histórias do degrau 1 do café abre o degrau 2, e a próxima história gerada segue a meta do degrau 2 |
| 16 | **Mercado e Estação** no A2 — feita em 2026-12-08 (ver [ADR 017](../decisoes/017-degraus-dentro-dos-lugares.md), "Lugares do A2") | Os 6 lugares do A2 jogáveis, cada um com 3 degraus |
| 17 | **B1**: subida de nível, Maple Avenue, regras do B1, recuo da ajuda — **backend feito em 2026-12-09** (ver [ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md) e o [plano](../planos/2026-12-08-entrega-17-b1.md), com o contrato da API); front a fazer | Concluir o A2 leva ao B1, com perguntas em inglês e tradução escondida |
| 18 | **B2** — Maple Heights (§4.4): 4 lugares, ajuda do B2 (tradução só no resumo, escuta da fala inteira, Devagar depois de ouvir), narração em inglês, C1 "em breve" — **feito em 2026-12-09** (backend e front; ver [ADR 019](../decisoes/019-b2-maple-heights.md) e o [plano](../planos/2026-12-09-entrega-18-b2.md), com o contrato da API) | Concluir o B1 leva ao B2, sem tradução na história e com a escuta de falas inteiras |

## 6. Testes

- Domínio: regras de conclusão por degrau e por lugar; degrau atual; validador com o limite do degrau.
- Aplicação: `ObterInicio` com degraus; `ObterProximaHistoria` por degrau; reserva descartando a história de degrau concluído; geração com a meta do degrau.
- Infraestrutura: migration preservando as tentativas existentes no degrau 1; as 12 histórias-base passam no validador (18 desde a entrega 16, 30 desde a 17, 42 desde a 18).
- Front: marcadores de degrau no balcão, degrau na história, destaque de degrau concluído no resumo.
