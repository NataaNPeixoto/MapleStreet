# 020 — Elenco exclusivo por lugar

**Situação:** aceita (2026-12-09), entrega 19 — [plano](../planos/2026-12-09-entrega-19-elenco-exclusivo.md). Ajusta o elenco do B1 ([ADR 018](018-niveis-e-recuo-da-ajuda.md)) e do B2 ([ADR 019](019-b2-maple-heights.md)).

## Contexto

Nas entregas 17 e 18, cada lugar do B1 e do B2 ganhou um figurante novo, mas o outro papel de cada lugar reaproveitou um personagem do A2: a Grace ia ao hotel, o Marcus entregava café na agência, a Priya atendia na clínica e ia ao cineclube, o Oliver alugava o apartamento e era sócio no escritório, o Theo escrevia no jornal e a Mrs. Carter ia à assembleia. O mesmo personagem aparecia em dois ou três estabelecimentos, e a rua da Avenue e da Heights mostrava vizinhos do A2 diante das casas. O usuário decidiu: *"Não deve haver personagem que atua em dois estabelecimentos. Devemos ter personagens exclusivos para cada caso."*

## Decisão

- **Regra:** a protagonista (Lia) participa de todos os temas; **qualquer outro personagem participa de um tema só**. (Desde a entrega 20, [ADR 021](021-dois-protagonistas.md): os **dois protagonistas**, Lia e Noah, participam de todos.) Um teste no seed (`ElencoDosTemasTestes`) garante a regra para os níveis futuros.
- **Os personagens do A2 ficam nos lugares deles** (café, restaurante, saúde, trabalho, mercado, estação), sem mudar nada.
- **8 personagens novos** (Ids 21–28) assumem os papéis repetidos no B1 e no B2:

| Lugar (tema) | Sai | Entra (código · nome · voz) | Papel |
|---|---|---|---|
| hotel (7) | Grace | `hospede` · Walter · `am_santa` | hóspede idoso que já viajou o mundo todo |
| entrevista (8) | Marcus | `assistente` · Chloe · `bf_alice` | assistente da agência, recebe e prepara os candidatos |
| consulta (9) | Priya | `medico` · Dr. Bennett · `bm_daniel` | médico da clínica |
| apartamento (10) | Oliver | `inquilino` · Leo · `bm_fable` | amigo que vai dividir o apartamento com a Lia |
| jornal (11) | Theo | `estagiario` · Sam · `bm_lewis` | repórter estagiário, jovem |
| assembleia (12) | Mrs. Carter | `moradora` · Mrs. Kim · `bf_isabella` | moradora antiga da Heights |
| escritorio (13) | Oliver | `socia` · Ava · `bf_emma` | sócia da Lia no app de receitas |
| cineclube (14) | Priya | `cinefila` · Zoe · `bf_lily` | amiga cinéfila da Lia |

- **Vozes:** as 8 existem no Kokoro-82M v1.0 (pasta `voices` do KokoroSharp 0.8.4) e nenhuma estava em uso. Só sobrava uma americana (`am_santa`, a do Papai Noel — que combina com um senhor de 70 e poucos anos); as outras sete são britânicas e, como o `bm_george` do ADR 019, são fonemizadas em `en-us` pelo `GeradorDeVozKokoro`: muda o timbre, a pronúncia continua americana. Com elas, os 28 personagens têm 28 vozes diferentes; sobram só vozes de outras línguas.
- **Não figurantes:** os novos têm `Figurante = false`, como os personagens que substituem; a `OrdemDoElenco` continua pondo o figurante do lugar na ponta (junto do balcão do interior) e o personagem novo no meio.
- **Conteúdo:** os cenários dos temas 7–14, duas situações de degrau e as 24 histórias-base do B1 e do B2 (1201–1212, 1301–1312) foram reescritos com o elenco novo, ajustando o conteúdo ao papel (o Walter é o viajante experiente; o Sam é estagiário, não criança; a Ava é a sócia do app de receitas). Migration `ElencoExclusivo`, gerada pelo `dotnet ef` sem edição.
- **Prompt e revisor:** já montavam o elenco a partir das participações do tema (`PedidoDeGeracao.Participantes`, schema com `enum` dos códigos); nada fixo citava os personagens trocados, só o exemplo de formato (as histórias-base 1201 e 1301, reescritas).
- **Histórias guardadas com um falante que saiu do tema:** o front monta o palco pelo **elenco da história** (`elencoDaHistoria`): um `falante` que não está entre os participantes do tema entra como convidado (nome da ficha do kit, não protagonista), e um participante que não fala nessa história fica fora do palco. A história antiga continua jogável (próxima, reserva ou Histórico) com o elenco com que foi escrita e sem um quarto ator no palco. O banco real não tinha nenhuma (nunca chegou ao B1).
- **Rua:** na Maple Avenue e na Maple Heights não há mais vizinhos fixos (eram todos personagens do A2); diante de cada loja ficam os dois personagens do lugar, parados. A rua do A2 continua igual.

## Alternativas consideradas

- **Só trocar os nomes nas histórias** (ex. "Grace" → "Walter" sem mexer no resto): mais rápido, mas o conteúdo ficaria incoerente (um estagiário com coluna infantil, um amigo que "sempre cozinha para o prédio").
- **Descartar no backend as histórias com falante fora do elenco:** mais "limpo" para a reserva, mas exigiria repositório e casos de uso novos e não resolveria o Histórico (uma história já jogada não pode sumir). Montar o palco pelo elenco da história resolve os três caminhos num lugar só, sem mudar a API.
- **Mandar na API o elenco da história** (participantes + falantes): o front já tem a ficha e o nome de todo personagem do kit; consultar o banco a cada história só para esse caso raro não compensa.
- **Vozes repetidas** em vez das britânicas: dois personagens com a mesma voz confundiriam quem escuta.

## Consequências

- O elenco de cada lugar fica exclusivo e o teste impede um nível futuro de repetir personagem sem querer.
- O kit passa de 20 para 28 fichas; a vitrine mostra todas.
- A rua da Avenue e da Heights ficou com as casas sem vizinhos; quem anima a calçada é o elenco de cada loja (dois por fachada).
- Histórias geradas antes desta entrega nos temas 7–14 (se houver) continuam jogáveis com o personagem antigo como convidado; as novas já saem com o elenco novo.
