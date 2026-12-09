# 018 — Níveis e recuo da ajuda

**Situação:** aceita (2026-12-09), entrega 17 (backend e front, pelo contrato do [plano](../planos/2026-12-08-entrega-17-b1.md)). Especificação: [2026-12-07-progressao-e-niveis.md](../especificacao/2026-12-07-progressao-e-niveis.md) §4.

## Contexto

Até a entrega 16, o nível era só um rótulo: todo usuário ficava no A2, o B1 aparecia como "em breve" e toda história era escrita e validada com as mesmas regras (perguntas em português, escuta de 2 a 5 palavras, 8 a 14 falas). A spec pede que, concluído o A2, o aluno entre no B1 — a **Maple Avenue**, com 4 lugares novos — e que a ajuda diminua com o nível: perguntas em inglês, tradução escondida, escuta da frase inteira, histórias mais longas. Os lugares do A2 precisam continuar jogáveis.

## Decisão

### O nível guarda o bairro e a ajuda

Colunas novas em `Niveis` (seed): `Bairro`, `PerguntasEmIngles`, `TraducaoEscondida`, `DevagarSoDepoisDeOuvir`, `EscutaFraseInteira`, `MinimoDeFalas`, `MaximoDeFalas`.

| | A2 | B1 | B2 (sem lugares) |
|---|---|---|---|
| `Bairro` | Maple Street | Maple Avenue | Maple Heights |
| Perguntas, opções da compreensão e dicas | português | inglês | inglês |
| Tradução dos trechos | ao tocar | escondida | escondida (a spec quer "só no resumo": campo novo na entrega 18) |
| "Devagar" | sempre | sempre | só depois de ouvir |
| Escuta | trecho (2–5 palavras) | frase inteira | frase inteira (a spec quer "fala inteira": campo novo na entrega 18) |
| Falas por história | 8–14 | 10–16 | 10–18 (provisório) |
| Palavras por frase (degraus 1/2/3) | 10/12/14 | 14/16/18 | — |

- `Nivel.RegrasParaHistorias()` devolve o record de domínio `RegrasDaHistoria(PerguntasEmIngles, EscutaFraseInteira, MinimoDeFalas, MaximoDeFalas)`: o **mesmo** objeto vai no `PedidoDeGeracao` (prompt) e no `ContextoDaValidacao` (validador), então prompt e validador nunca divergem. Sem regras, o contexto usa `RegrasDaHistoria.A2` (o comportamento de antes).
- `AjudaDto(PerguntasEmIngles, TraducaoEscondida, DevagarSoDepoisDeOuvir, EscutaFraseInteira)` vai para o front no `GET /api/inicio` (`nivel.ajuda`) e em cada `HistoriaDto` (`ajuda`, do nível **da história**: uma história do A2 rejogada no B1 mantém a ajuda do A2). Booleanos, como pedido no contrato; o B2 acrescenta campos quando chegar.
- A narração continua em português no B1 (a spec só muda perguntas e opções; a narração é o contexto da cena).

### Validador por nível

- **Regra 4** (falas): `MinimoDeFalas`–`MaximoDeFalas` do nível.
- **Regra 9** (escuta): com `EscutaFraseInteira`, o `audio` precisa ser **uma frase inteira** (separada por `.`, `!`, `?`) de uma fala anterior do mesmo falante.
- **Regra 16** (nova, idioma): pergunta das 4 interações, opções da compreensão e dica do completar na língua do nível. Detectar língua de um texto curto é heurístico: `IdiomaDoTexto` conta palavras funcionais de cada língua **fora de aspas** (uma citação em inglês numa pergunta em português não conta) e reprova quando a outra língua ganha. Palavras que existem nas duas (`a`, `as`, `do`, `no`, `for`) ficam de fora; um texto sem nenhuma palavra funcional (ex. "Three nights.") passa.
- **Regra 17** (nova, terceira pessoa em inglês): pergunta e dica sem `you/your/yours/yourself` fora de aspas — o equivalente ao "você" da regra 15 ("What should Lia say?", nunca "What do you think Lia should say?").
- As 18 histórias-base do A2 continuam passando sem mudança.

### Subida de nível

- `RegrasDeProgresso.PodeAvancar(lugaresDoAtual, seguinte)`: todos os lugares do nível atual concluídos **e** o seguinte já tem lugares. `NivelAlcancado(doLugar, atual)`: ordem do lugar ≤ ordem do atual.
- `AvancarNivel` (Aplicação) sobe para o nível **imediatamente seguinte** por `Ordem` (não pula), grava com `ExecuteUpdate` condicionado ao nível de origem (dois cliques não sobem dois níveis) e pede a reserva dos lugares do nível novo. `POST /api/nivel/avancar`: `200` com `{ codigo, nome, bairro }`; `409` com "Conclua todos os lugares do nível atual para avançar." ou "Não há próximo nível disponível ainda.".
- `proximoNivel` ganhou `bairro` e `emBreve` (o seguinte ainda sem lugares); `liberado` continua "nível atual concluído". O botão de entrar aparece com `liberado && !emBreve`. Por isso o **B2 entrou no seed sem lugares**: o próximo nível do B1 aparece como "em breve" em vez de `null`.

### Níveis anteriores abertos, seguintes barrados

- `GET /api/inicio?nivel=A2` mostra um nível anterior (`nivel.atual = false`); `niveis` traz o seletor (o atual e os anteriores com lugares, com `concluido`); `nivelAtual` é o código do atual. `proximoNivel`, `xpTotal` e `palavrasParaReforcar` não dependem do nível exibido.
- `AcessoAoNivel` (Aplicação) barra lugares de nível acima do atual em `ObterProximaHistoria`, `ObterHistoria`, `RegistrarTentativa` e `GerarHistoria` (`NivelNaoAlcancado` → **`403`**); `GET /api/inicio?nivel=` de um nível não alcançado também dá `403` (código inexistente, `404`). A reserva não gera para eles (`SituacaoDaReposicao.ForaDoNivel`).

### Reserva do nível atual

`IFilaDeReserva.EnfileirarTodosOsTemas(usuarioId)` virou `EnfileirarTemas(usuarioId, codigos)`: quem chama (criar conta, entrar, avançar de nível e a subida da API) lê os lugares do nível atual (`IRepositorioDeUsuarios.ListarTemasDoNivelAtual`). `Reserva:Temas` passou a ser um **filtro** opcional (vazio = todos os lugares do nível; com códigos, só esses, para poupar cota) e saiu `OpcoesDaReserva.TemasPadrao`; o `appsettings.json` ficou com `"Temas": []`. A reposição pedida por uma tentativa (inclusive num lugar do A2 rejogado no B1) continua valendo para aquele lugar.

### Prompt

`MontadorDoPrompt` monta pelas regras: língua das perguntas/opções/dicas, o formato da escuta (trecho × frase inteira), a quantidade de falas, a terceira pessoa em inglês e o exemplo de formato (a história-base do café no A2; a do hotel, que já segue as regras do B1, no B1). O revisor também confere a língua das perguntas.

### Maple Avenue

Temas 7–10 (`hotel`, `entrevista`, `consulta`, `apartamento`; `Ordem` 7–10, para o Histórico continuar ordenado), degraus 19–30, personagens 13–16 e **histórias-base 1201–1212** (uma centena livre, como no ADR 017). Migration `AdicionaB1`, gerada pelo `dotnet ef` sem edição (colunas novas com o padrão do A2, `UpdateData` dos níveis, inserções).

| Lugar | Elenco | Degraus |
|---|---|---|
| Hotel | Lia, Grace, **Sofia** (recepcionista, `af_aoede`) | Check-in · Reclamar · Passeios |
| Entrevista de emprego | Lia, Marcus, **Mr. Hayes** (diretor de criação, `am_puck`) | Preparar · A entrevista · A proposta |
| Consulta médica | Lia, Priya, **Dana** (enfermeira, `af_nova`) | Sintomas · O que aconteceu · O tratamento |
| Alugar apartamento | Lia, Oliver, **Mr. Russo** (proprietário, `am_liam`) | Visitar · Decidir · O contrato |

### Front (entrega 17, tarefas 11–14)

- **Bairros na rua:** a pílula do nível ao lado da marca vira o **seletor de bairro** quando há mais de um (links para `/` e `/?nivel=A2`, o exibido com `aria-current`, o atual como "seu bairro", os concluídos com ✓); o relógio diz "Maple Avenue · B1 · 7h40" e a saudação muda por bairro. O estilo da rua vem do nível (`B1` → `avenida`: sobrados de tijolo, prédios do fundo mais altos, árvores verdes e bancas) — um bairro novo no front é um estilo, fachadas, lojas e interiores, sem mexer no resto.
- **Lote do fim com três estados:** `obra` (o próximo nível ainda fechado ou sem lugares, "EM BREVE"), `aberto` (dá para mudar: o portal do bairro com o caminhão de mudança) e `esquina` (revisitando um bairro anterior: o portal de volta ao atual). Isso substitui o "Entrar na Maple Avenue" do plano por um **convite** no balcão ("A Maple Avenue abriu!", botão "Mudar para a Maple Avenue"), que sobe para o topo do balcão no celular.
- **Mudança animada:** depois do `200` de `POST /api/nivel/avancar`, uma cena de 3,2 s (a câmera vira a esquina, o caminhão atravessa, a placa verde do bairro novo cai) e a rua recarrega em `/`; com `prefers-reduced-motion`, um fade de 1,2 s. O `409` volta como mensagem ao lado do botão (`role="alert"`). A recarga (em vez de remontar a rua no lugar) mantém uma fonte só da verdade: o `GET /api/inicio` do nível novo.
- **Recuo da ajuda na história:** `traducaoEscondida` tira a tradução dos trechos (sem foco nem `aria-describedby`) e põe um botão "ver tradução" por fala (`aria-expanded`), escolhido em vez de um botão global para o aluno pedir ajuda só na frase difícil; `devagarSoDepoisDeOuvir` deixa o "Devagar" `aria-disabled` até cada fala (ou o áudio da escuta) tocar uma vez na velocidade normal — pronto para o B2, desligado no B1; `perguntasEmIngles` só acrescenta `lang="en"` (o texto já vem na língua certa); `escutaFraseInteira` põe as opções da escuta sempre uma por linha.
- **Elenco e interiores:** fichas de Sofia, Mr. Hayes, Dana e Mr. Russo no mesmo esqueleto, sem camada nova; interiores da recepção do hotel, da sala de reunião da agência, do consultório e da sala vazia do apartamento, com o móvel da frente pelo papel de cada um; cupons próprios ("Check-in feito!", "Entrevista encerrada!", "Consulta encerrada!", "Contrato assinado!").

## Alternativas consideradas

- **Ajuda como enum de texto** (`traducao: "aoTocar" | "escondida" | "soNoResumo"`): cobriria o B2 sem campos novos, mas o contrato combinado com o front foi de booleanos; acrescentar dois campos na entrega 18 é barato.
- **Ajuda em código (por código do nível) em vez de colunas:** sem migration, mas espalharia "se B1 então…" pelo prompt, validador e DTOs; com colunas, um nível novo é só seed.
- **Detectar a língua por biblioteca:** pesado para textos de 5–15 palavras e para dois idiomas conhecidos; a heurística de palavras funcionais é previsível e testável. Risco aceito: um texto curto e ambíguo passa (o revisor ainda confere a língua).
- **Narração em inglês no B1:** mais imersivo, mas a spec não pede e a narração é a âncora do contexto; fica para o B2.
- **`null` como próximo nível do B1:** o front esconderia a obra; com o B2 no seed sem lugares, a rua continua mostrando "em breve".
- **Repor também os lugares dos níveis anteriores ao subir/entrar:** gastaria cota com lugares que o aluno talvez nunca revisite; eles são repostos quando o aluno joga neles.

## Consequências

- `GET /api/inicio` e `HistoriaDto` ganharam campos (compatível: nada saiu). `IRepositorioDeUsuarios.ObterComNivelETemas` e `IRepositorioDeNiveis.ObterSeguinte` foram substituídos por `ObterComNivelAtual` e `ListarComTemas`.
- O banco real do usuário (verificado numa cópia em 2026-12-09) estava na migration `AdicionaContas`: as migrations das entregas 15, 16 e 17 aplicam juntas sem perder tentativas, respostas, palavras, registros nem contas (histórias: 13 → 39). Um usuário com o A2 concluído avança para o B1 e recebe as 4 bases do degrau 1.
- O front recebeu o seletor de bairro, o convite e a mudança animada, a Maple Avenue (4 lojas, 4 figurantes, interiores e cupons) e o recuo da ajuda (ver "Front" acima e [front.md](../camadas/front.md), [historia.md](../camadas/historia.md)).
- A heurística de língua pode reprovar uma história boa que cite muito a outra língua fora de aspas; nesse caso a mensagem volta ao Gemini, que corrige na tentativa seguinte.
