# 016 — Identidade visual "Mundo vivo" e nome Maple Street

**Situação:** aceita (2026-12-05). Substitui o [ADR 014](014-identidade-visual-rua-ilustrada.md).

## Contexto

A "Rua ilustrada" (ADR 014) deu cara ao app, mas a rua era uma grade de cartões com fachadas pequenas: não parecia um lugar. Na entrega 14 o usuário avaliou um novo protótipo navegável, `prototipos/mundo-vivo.html` (fora do build), em que a Maple Street é uma rua de verdade — céu da hora do dia, camadas de parallax, lojas que abrem, moradores na calçada — e aprovou a direção ("é exatamente isso"). Junto veio o nome do produto: **Maple Street**.

## Decisão

### Nome

Na interface o produto se chama **Maple Street** (títulos das páginas, marca, textos, rodapés). O código, a solução e os projetos continuam `Idioma.*` (ver [ADR 007](007-codigo-em-portugues.md)). A marca é a própria placa verde da esquina com a folha de bordo (`web/src/visual/marca.ts`); o favicon é a folha mostarda sobre o verde da placa.

### Hora do dia

A página inteira muda com a hora: **manhã** (5h–11h29), **tarde** (11h30–16h59), **fim de tarde** (17h–18h59) e **noite**. A hora vive em `html[data-hora]` e troca os tokens de cor de `web/src/visual/base.css` (página, cartão, texto, acento, céu, vidros, luzes das janelas e dos postes, sombras, astro). Ordem de escolha (`visual/hora.ts`, `lerModoDaHora`): `?hora=` na URL, depois a escolha guardada no seletor do topo (`localStorage`, chave `maple-street.hora`), depois o relógio ("automática"). O `RelogioDaRua` refaz a conta a cada minuto.

### Fontes

**Young Serif** (títulos e falas em inglês), **Shrikhand** (placas, marca, números de destaque) e **Schibsted Grotesk** (interface), do Google Fonts, em todas as páginas (Fraunces e Figtree saíram na etapa 2).

### Peças

Botões em pílula com a "costura de toldo" tracejada e sombra sólida (`.botao`, `.botao-ghost`, `.botao-papel`, `.botao-pequeno`); pílulas do topo sobre o céu (`.pilula`, `.sobre-papel .pilula` sobre o papel); cartões (`.cartao`); selos girados (`.selo`, `.selo-concluido`); menus (`.menu`); aviso flutuante (`.aviso-flutuante`); céu (`.ceu-camada`, `.astro`, `.estrelas`, `.nuvem`).

### A rua

- A tela inicial é a cena da rua (`web/src/rua/`) com o **balcão** embaixo: o cartão da loja escolhida (tema, progresso real, voz da loja na hora do dia, "Preparando uma história nova…", botão para `historia.html?tema=<codigo>`, rostos do elenco), o cartão do nível (segmentos por tema, XP, palavras para reforçar) e a obra do próximo nível.
- Ordem: duas casas, as lojas dos temas de duas em duas com uma casa entre os pares, o lote do próximo nível em obra e mais duas casas (`composicao.ts`). Tema desconhecido (um tema futuro do B1) usa a loja genérica (`predios.ts`, `predioGenerico`); a cor e a voz da loja vêm de `lojas.ts`, com a descrição do tema como voz quando não há registro.
- Camadas com parallax só por `transform`: serra distante (0,8), prédios do fundo (0,5), calçada e fachadas, moradores, primeiro plano (−0,12). A escala (`--e`, px por unidade do desenho) sempre deixa a rua um pouco mais larga que a janela, então nunca sobra fundo vazio; setas, arrastar e roda ficam presos às pontas (a seta some na ponta; numa ponta a roda volta a rolar a página) — contas puras em `rolagem.ts`.
- Moradores do **kit real** (`Personagem`), parados diante das lojas (o figurante de cada tema, nunca a protagonista Lia) e das casas (Oliver, Grace, Theo): respiram e piscam; de tempos em tempos um deles, visível, acena, sorri e solta um cumprimento em inglês da hora do dia.
- Tocar numa loja abre o toldo e a porta e troca o cartão do balcão; tocar na obra mostra o próximo nível e um aviso.

### A história e o resumo (etapa 2)

- **Palco = interior da loja**, no estilo do protótipo (que só tinha o café): café, bistrô, farmácia e estúdio desenhados em peças SVG soltas, posicionadas em unidades do palco (`cqw`/`cqh`), e uma loja genérica para temas futuros (`historia/cenarios.ts`). A janela mostra o céu da hora (tokens `--ceu-1…4`, sol/lua, estrelas, a silhueta da rua com janelas acesas); o interior ganha o filtro da hora (`--interior`) e as luminárias acendem (`--lampadas`). Os atores continuam sendo o kit real (`Palco`, `Personagem`), com o móvel da frente só na frente de quem ele serve.
- **Conversa:** balões com contorno de tinta (protagonista amarelo à esquerda, os demais verdes à direita), karaokê amarelo no trecho dito, narração entre "~"; interações em cartão, opções como balões de fala, carimbo "certo!"/"quase!"; bandeja verde ("Muito bem!") ou vermelha ("Quase!" e a resposta certa) com o `.botao` da base.
- **Desktop:** palco à esquerda e conversa + bandeja à direita (como no protótipo), a partir de 900 px de largura e mais de 520 px de altura; o celular deitado mantém as duas colunas da entrega 10.
- **Resumo "Conta fechada!"** por cima da tela, com o céu da hora: título e loja por tema (Maple Café, Bistro, Pharmacy, Studio 5), a dupla do kit acenando, o cupom (falas ouvidas, cada interação "✓ certo"/"✕ revisar", acertos, total de XP, carimbo), o **cartão fidelidade** (um grão a cada 10 XP, dez por cartão, pelo XP total da conta lido de `GET /api/inicio`; sem ele, só o XP da história), "Pra levar no bolso" (o vocabulário da história, com os termos errados marcados), "Voltar pra rua" e "Pedir de novo" (a mesma história por `?id=`). Só dados reais: nada de "gorjeta" ou itens inventados do protótipo.
- O comportamento é o mesmo das entregas anteriores (motor, voz Kokoro com boca e fallback, pré-carga, janela de 350 ms, tradução por trecho, Devagar, aviso de já jogada, registro com "Tentar de novo", página sem rolagem).

### Textos

pt-BR, na terceira pessoa quando falam dos moradores ("O Marcus já passou o café"); "você" é sempre o aluno e nunca aparece misturado com "a Lia" no mesmo texto.

### Contraste

Conferido por cálculo (luminância relativa WCAG 2.x), não a olho, para as quatro horas: texto e texto suave sobre a página e o cartão, texto do botão sobre o acento, acento de destaque sobre cartão e página, acerto e erro, texto do céu sobre o topo e o meio do degradê do céu e sobre a pílula (todos ≥ 4,5:1; o menor é 4,81, texto suave do céu da tarde). Para isso o céu da tarde e do fim de tarde ficou um pouco mais escuro que no protótipo e a pílula ganhou a base `--pilula-base` (escura no fim de tarde). Faixas das lojas sobre o cartão (6,5 a 8,6), ficha de entrar (≥ 5,5), plaquinha e balões passam também. O "em" grande e colorido do herói e da frase de entrar é texto grande (≥ 24 px): mínimo 3:1, e o menor é 3,74.

### Correções sobre o protótipo

- A Lia da tela de entrar (desktop) fica de pé na calçada (o envelope termina exatamente na borda da calçada).
- A frase pequena da placa do Bistro saiu; nenhum texto das fachadas é menor que 20 unidades do desenho (teste em `composicao.test.ts`). Cardápio do cavalete, "OPEN" e "soup/pasta" viraram formas.
- No celular em pé, o sol/lua fica num canto à direita, fora do título; no topo da rua a hora mostra só o ícone.
- Sem hidrante no primeiro plano (no parallax ele passava na frente das pernas dos moradores).

## Alternativas consideradas

- **Manter a Rua ilustrada (ADR 014):** sem custo, mas a rua continuaria uma grade de cartões.
- **Tema claro/escuro pelo sistema em vez da hora do dia:** mais simples, mas perde o que mais encantou no protótipo (a mesma rua de manhã e à noite).
- **Cópias do SVG dos personagens na rua (como no protótipo):** mais leve, mas duplicaria o kit; os moradores usam o `Personagem` real.

## Consequências

- Etapa 2 da entrega 14 (feita): a tela da história, o resumo e a vitrine passaram para a base `visual/`; `estilos.css` e as fachadas pequenas de `telas/fachadas.ts` foram removidos.
- Cada tema novo pede uma fachada grande em `rua/predios.ts`, um registro em `rua/lojas.ts`, um interior em `historia/cenarios.ts` e um cupom em `historia/resumo.ts` (`CUPONS`); até lá, a loja genérica cobre os três.

## Como criar a loja de um tema novo

1. Desenhe a fachada em `web/src/rua/predios.ts` num viewBox `w × 560` (chão em y = 560), usando os padrões `ms-*` de `montarDefinicoesDaRua()`; marque `class="vidro"` nos vidros (mudam com a hora), `toldo`, `porta` ou `porta-desliza e|d`, `vao` e `claridade` para a loja abrir, e devolva as luzes da noite em `luz`. Texto com no mínimo 20 unidades.
2. Registre a fachada em `PREDIOS_DOS_TEMAS` (código do tema no banco) e a loja em `LOJAS` (`rua/lojas.ts`): cor, cor do texto da faixa (≥ 4,5:1 sobre `#FFF8F2`), "Entrar no/na …" e a voz das quatro horas.
3. Desenhe o interior em `web/src/historia/cenarios.ts` (peças `peca-*` dentro de `.interior`, janela com `ceuDaJanela`, móvel da frente `cenario-movel`) e posicione as peças em `historia.css` com `cqw`/`cqh`; registre o cupom em `CUPONS` (`historia/resumo.ts`).
4. `npm test --prefix web` e confira a rua e a história nas quatro horas (`?hora=`).
