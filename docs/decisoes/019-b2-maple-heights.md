# 019 — B2: Maple Heights, narração em inglês e a ajuda do B2

**Situação:** aceita (2026-12-09), entrega 18 — backend e front feitos pelo contrato do [plano](../planos/2026-12-09-entrega-18-b2.md). Especificação: [2026-12-07-progressao-e-niveis.md](../especificacao/2026-12-07-progressao-e-niveis.md) §4.3 e §4.4. Segue o caminho do [ADR 018](018-niveis-e-recuo-da-ajuda.md).

## Contexto

Com a entrega 17, o B1 virou um nível de verdade e o B2 ficou no seed só como "em breve". A spec (§4.4, detalhada em 2026-12-09) pede a **Maple Heights**: 4 lugares de opinião, trabalho e notícias, com a ajuda reduzida mais um passo — **tradução só no resumo**, "Devagar" só depois de ouvir, **escuta da fala inteira** — e, pela primeira vez, a **narração em inglês**. O B2 também não pode ser o último nível visível: o card do próximo nível continua "em breve".

## Decisão

### Três colunas novas no nível

`Niveis` ganha `TraducaoSoNoResumo`, `EscutaFalaInteira` (pedidas na spec) e **`NarracaoEmIngles`**, todas com padrão `false` (A2 e B1 continuam iguais).

| | A2 | B1 | B2 | C1 (sem lugares) |
|---|---|---|---|---|
| `PerguntasEmIngles` | ✗ | ✓ | ✓ | ✓ |
| `TraducaoEscondida` | ✗ | ✓ | ✓ | ✓ |
| `TraducaoSoNoResumo` | ✗ | ✗ | ✓ | ✓ |
| `DevagarSoDepoisDeOuvir` | ✗ | ✗ | ✓ | ✓ |
| `EscutaFraseInteira` | ✗ | ✓ | ✓ | ✓ |
| `EscutaFalaInteira` | ✗ | ✗ | ✓ | ✓ |
| `NarracaoEmIngles` | ✗ | ✗ | ✓ | ✓ |
| Falas por história | 8–14 | 10–16 | 12–18 | 12–18 |
| Palavras por frase (degraus 1/2/3) | 10/12/14 | 14/16/18 | 18/20/22 | — |

- **A narração em inglês é uma coluna**, não uma consequência de outra (ex. "tradução só no resumo ⇒ narração em inglês"): pelo mesmo motivo do ADR 018 (um nível novo é só seed, sem "se B2 então…" no código), e porque o front precisa saber a língua da narração (`lang="en"`). O título (`tituloPt`, o rótulo na rua e no Histórico), a `situacao` e todo `pt` continuam em português.
- **Os campos novos se somam aos do B1, não os substituem.** O B2 liga também `TraducaoEscondida` e `EscutaFraseInteira`: `TraducaoSoNoResumo` é a tradução "ainda mais escondida" (sem o botão "ver tradução") e a fala inteira é "no mínimo uma frase inteira". Assim um front que só conhece os campos do B1 continua correto no B2 (esconde a tradução, opções da escuta em coluna); os campos novos só tiram o botão e ajustam o rótulo. Precedência: `TraducaoSoNoResumo` sobre `TraducaoEscondida`; `EscutaFalaInteira` sobre `EscutaFraseInteira` (no validador e no prompt).
- `RegrasDaHistoria` ganha `EscutaFalaInteira` e `NarracaoEmIngles` (parâmetros opcionais com padrão `false`, compatível com quem já criava as regras do A2/B1); `Nivel.RegrasParaHistorias()` passa os dois. `AjudaDto` ganha `TraducaoSoNoResumo`, `EscutaFalaInteira` e `NarracaoEmIngles` (também com padrão `false`).

### Validador

- **Regra 9, escuta da fala inteira:** com `EscutaFalaInteira`, o `audio` precisa ser **exatamente** o texto de uma fala anterior do mesmo falante — todos os trechos `en` juntos, comparados normalizados (sem maiúsculas, acentos e pontuação), do mesmo jeito que a regra 11 compara a `falaSeguinte` com a opção correta. Vale `fala` e `falaSeguinte`. Uma frase só de uma fala de duas frases reprova com "precisa ser uma fala inteira". A opção correta continua sendo o próprio `audio`.
- **Regra 18 (nova), idioma da narração:** a narração segue a língua do nível pela mesma heurística das perguntas (`IdiomaDoTexto`, fora de aspas) — inglês no B2, português no A2 e no B1 (antes a narração não era conferida; as 30 histórias-base do A2/B1 passam sem mudança). Em inglês, a narração também não pode ter `you/your` fora de aspas (a terceira pessoa da regra 15).
- **Regra 4:** 12 a 18 falas no B2. **Regra 12:** 18/20/22 palavras pelo degrau.

### Prompt e revisor

`MontadorDoPrompt` monta pelas regras: a narração (regra 1 da estrutura e "CONTENT": "1 or 2 sentences in clear English… in the third person"), a escuta ("the WHOLE text of ONE earlier fala… never just one sentence of it; choose a line of 1 or 2 sentences"), a terceira pessoa da narração em inglês, a checagem final e o **layout seguro** — o de 11 falas não cabe no mínimo do B2, então com `MinimoDeFalas > 11` o layout tem 16 passos e 13 falas. O exemplo de formato passa a ser a história-base do **jornal, degrau 1 (1301)** quando a narração é em inglês ou a escuta é da fala inteira (hotel no B1, café no A2). O revisor confere a língua da narração do nível.

### Maple Heights

Temas 11–14 (`jornal`, `assembleia`, `escritorio`, `cineclube`; `Ordem` 11–14), personagens 17–20, degraus 31–42 e **histórias-base 1301–1312** (a centena seguinte, como no ADR 017). Migration `AdicionaB2`, gerada pelo `dotnet ef` sem edição (3 `AddColumn` com padrão `false`, `UpdateData` dos níveis, inserções).

| Lugar | Elenco | Degraus |
|---|---|---|
| Redação do jornal | Lia, Theo (coluna das crianças), **Nora** (editora da *Heights Gazette*, `editora`, `af_river`) | Manchetes · Entrevistar · Publicar |
| Associação de moradores | Lia, Mrs. Carter (moradora da Heights), **Mr. Okafor** (presidente, `presidente`, `bm_george`) | Opinar · Argumentar · Chegar a um acordo |
| Escritório | Lia, Oliver (sócio no app de receitas), **Kenji** (gerente de projeto, `gerente`, `am_echo`) | Apresentar · Negociar · Dar feedback |
| Cineclube | Lia, Priya (cinéfila), **Ruby** (programadora do cineclube, `programadora`, `af_alloy`) | Recomendar · Criticar · Discutir o final |

- **Vozes:** das vozes do Kokoro-82M v1.0 em inglês, sobravam só três americanas utilizáveis (`af_river`, `af_alloy`, `am_echo`; `am_santa` é a de Papai Noel). O Mr. Okafor ficou com uma britânica, `bm_george`. O `GeradorDeVozKokoro` fonemiza sempre em `en-us`, então a voz britânica dá o timbre e a pronúncia continua americana — combina com um senhor que morou em Londres, sem mudar o inglês americano das histórias.
- **Histórias-base:** escritas à mão com as estruturas da meta de cada degrau, narração em inglês, 13 falas (12–18), escuta de uma fala inteira curta (1 ou 2 frases) e títulos em português. Todas passam no validador com as regras do B2 (`HistoriasBaseTestes`, agora 42).

### C1 — Maple Park

Entra no seed (Id 4, `Ordem` 5, "Avançado", sem lugares) para o `proximoNivel` do B2 vir `emBreve` em vez de `null` — o mesmo papel que o B2 teve na entrega 17. A ajuda dele repete a do B2 até o C1 ser detalhado; as regras dizem "A definir.". `POST /api/nivel/avancar` no B2 responde `409` "Não há próximo nível disponível ainda.".

### Front (entrega 18, tarefas 9–12)

- **Ajuda:** `Ajuda` ganhou `traducaoSoNoResumo`, `escutaFalaInteira` e `narracaoEmIngles` **opcionais** no tipo; a tela lê tudo por `ajudaCompleta` (`api/ajuda.ts`), que trata os ausentes como `false` (uma resposta antiga continua com a ajuda de sempre). Com a tradução só no resumo a fala fica só em inglês — sem tradução ao tocar e sem o "ver tradução" — e o **resumo ganha "A conversa traduzida"**: as falas ditas, na ordem, com o nome de quem fala, o inglês (`lang="en"`) e o `pt` que já vinha nos trechos (`lang="pt-BR"`), numa lista ordenada com título, numa coluna só. A escuta da fala inteira põe as opções uma por linha e quebrando linha (`.opcoes-falas`, cabe no celular) e o botão diz "Ouvir a fala"; a narração em inglês ganha `lang="en"`; o "Devagar" travado até ouvir (entrega 17) foi conferido numa história do B2. A dica da abertura do B2 diz que a tradução fica para o resumo.
- **Bairro:** estilo de rua `heights` (`estiloDoNivel`, B2): torres de vidro no fundo com vãos que deixam ver a **baía** com a ponte e a cidade baixa (a "vista lá de cima"), casas modernas de concreto e madeira, árvores novas em canteiros e bicicletários. Fachadas da **redação da Heights Gazette** (letreiro no telhado, faixa de notícias), do **salão da associação** (frontão, "RESIDENTS' HALL", quadro de avisos), do **prédio de escritórios de vidro** ("HEIGHTS HUB") e do **cineclube** (placa "CINE", marquise de letras com lâmpadas que piscam). Os figurantes ficam **parados** diante das fachadas — ninguém anda; quem já é vizinho fixo (a Mrs. Carter) fica na casa, e a loja fica com o figurante. No fim da rua, a obra do C1 (Maple Park) "em breve". O convite do B1 concluído leva à Heights pelo mesmo mecanismo; o texto do que muda vem por código do nível; a mudança animada já servia (a placa verde mostra o bairro novo) e passou a trocar a rua antiga pela nova no estilo de cada bairro.
- **Elenco, interiores e cupons:** fichas de Nora, Mr. Okafor, Kenji e Ruby no esqueleto de sempre; interiores da redação, do salão, da sala de reunião envidraçada e da sala do cineclube com a luz da hora; cupons "Matéria publicada!" (CAPA), "Assembleia encerrada!" (VOTO), "Reunião encerrada!" (FEITO) e "Sessão encerrada!" (FIM), com carimbos curtos que não encostam no nome da loja.

## Alternativas consideradas

- **Narração em inglês derivada de `TraducaoSoNoResumo`:** uma coluna a menos, mas amarraria duas decisões de produto diferentes (um futuro nível pode querer narração em inglês com tradução escondida, ou o contrário) e espalharia a regra pelo código.
- **Campos do B2 substituindo os do B1** (B2 com `TraducaoEscondida = false`, `EscutaFraseInteira = false`): mais "puro", mas um front que ainda não conhecesse os campos novos mostraria a tradução ao tocar no B2 — pior que esconder demais. Somar é seguro por padrão.
- **Enum de escuta (`trecho | frase | fala`) no lugar de dois booleanos:** mais expressivo, mas quebraria o contrato de booleanos combinado na entrega 17 e exigiria migrar a coluna `EscutaFraseInteira`.
- **Escuta da fala inteira comparando com "contém todas as frases":** equivalente na prática; a comparação do texto inteiro normalizado é mais simples e é a mesma da regra 11.
- **Conferir a língua da narração só quando ela é em inglês:** evitaria qualquer risco no A2/B1, mas deixaria passar uma narração em inglês no A2 (o Gemini às vezes troca a língua); as 30 histórias-base já passam e a heurística é a mesma das perguntas.
- **Vozes repetidas** (ex. reaproveitar `am_eric` do garçom): o kit ficaria com dois personagens com a mesma voz; a britânica fonemizada em `en-us` foi preferida.

## Consequências

- `AjudaDto` (início e histórias) ganhou 3 campos; nada saiu. O `proximoNivel` do B1 deixou de ser "em breve": com o B1 concluído, o front mostra o convite da Maple Heights pelo mesmo mecanismo do B1 (`liberado && !emBreve`).
- Verificado numa cópia do banco real (2026-12-09): o banco estava na migration `AdicionaContas`; as migrations das entregas 15 a 18 aplicam juntas sem perder tentativas (7), respostas (28), palavras (28), registros de geração (25), usuários nem contas; histórias 13 → 51; níveis A2, B1, B2 e C1 com as colunas novas. Uma conta com o A2 e o B1 concluídos avança duas vezes (A2 → B1 → B2), vê a Maple Heights com a ajuda do B2 e o C1 "em breve", recebe a base 1310 no cineclube, e a terceira tentativa de avançar dá `409`.
- A heurística de língua pode reprovar uma narração boa com muitas palavras da outra língua fora de aspas (ex. nomes próprios em português numa narração em inglês); a mensagem volta ao Gemini, que corrige na tentativa seguinte.
- O front (rua `heights`, fachadas, interiores, fichas dos 4 figurantes, cupons e a ajuda do B2 na história e no resumo) foi feito nas tarefas 9–12 do plano e conferido no navegador (390×844 e 1366×800) com API e banco próprios.
