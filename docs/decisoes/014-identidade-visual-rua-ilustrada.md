# 014 — Identidade visual "Rua ilustrada"

**Situação:** substituída pelo [ADR 016](016-identidade-visual-mundo-vivo-e-nome-maple-street.md) (2026-12-05); aceita em 2026-11-22. Até a etapa 2 da entrega 14, os tokens deste ADR (`estilos.css`) e as fachadas pequenas (`telas/fachadas.ts`) seguem só na tela da história e na vitrine.

## Contexto

Até a entrega 10 o front usava o visual provisório da entrega 01: fundo bege, roxo `#8E5BB5` como destaque, Nunito em tudo e cada tema identificado por uma sigla em quadradinho colorido ("CAF", "RES"…). Funcionava, mas não tinha cara própria nem conversava com o palco da história, que já era ilustrado (cenários em CSS e o elenco em SVG).

Antes de mexer no código, três direções foram prototipadas lado a lado, com dados realistas, nas mesmas telas (início no celular e no desktop, história numa interação com acerto, histórico) — `prototipos/design-direcoes-visuais.html`, fora do build:

1. **Rua ilustrada:** cada tema é uma fachada da Maple Street; papel quente, tijolo e mostarda; Fraunces + Figtree.
2. **Cartões vívidos:** tema escuro, cartões com degradê por tema e objetos 3D (xícara, cloche, frasco, monitor); Bricolage Grotesque + Onest.
3. **Minimal editorial:** papel claro, régua fina, ícones de traço e tipografia de revista; Instrument Serif + Geist.

## Decisão

O usuário escolheu a **direção 1, "Rua ilustrada"**, aplicada em todas as telas na entrega 11.

- **Paleta** (tokens em `web/src/estilos.css`, usados também por `historia.css` e `vitrine.css`):

  | Token | Cor | Uso |
  |---|---|---|
  | `--papel` | `#FBF3E6` | Fundo das páginas |
  | `--cartao` | `#FFFCF6` | Cartões, balões, opções, barra de navegação |
  | `--tinta` | `#2A1F17` | Texto; chip do nível |
  | `--tijolo` | `#B5402A` | Ação principal (Jogar, Verificar, Continuar), aba ativa, erro |
  | `--mostarda` | `#E8A93B` | Progresso da história, trecho sendo dito, selo NOVA, faixa EM BREVE |
  | `--bistro` | `#2F5D50` | Restaurante; botão de ouvir; nome de quem fala à direita |
  | `--farmacia` | `#1E7767` | Saúde e farmácia |
  | `--estudio` | `#3E5578` | Trabalho |
  | `--acerto` | `#2E7D4F` | Acerto (rodapé verde, selo CONCLUÍDO) |

  O café usa `#C8553D` (um tijolo mais claro, o da listra do toldo). Os tons claros (`--tijolo-suave`, `--mostarda-suave`, `--acerto-suave`, `--trilho`, `--linha`) completam a paleta.
- **Fontes** (Google Fonts, nas quatro páginas): **Fraunces** (serifa macia, com eixo óptico) nos títulos, nos números e nas falas em inglês; **Figtree** na interface. A Nunito saiu.
- **Fachadas por tema** (`web/src/telas/fachadas.ts`): cada tema tem uma fachada em SVG inline (viewBox 160×130), uma **cor** (barra de progresso, segmento do nível, rótulo "Continuar · …") e um **céu** (fundo suave atrás da fachada). As placas são as das lojas da rua: MAPLE CAFÉ, Bistro, PHARMACY e STUDIO 5. A fachada aparece nas lojas da tela inicial, no cartão Continuar, em cada jogada do histórico e no resumo do fim da história.
- **Tema desconhecido:** `aparenciaDoTema` devolve uma **loja genérica** (placa sem texto, toldo mostarda) para um código sem fachada registrada, então um tema novo do B1 aparece na rua mesmo antes de ganhar desenho próprio.
- **Próximo nível:** um prédio **em obra** com a faixa EM BREVE (`montarObra`), bloqueado ou liberado, sempre sem link.
- **Elementos da rua:** placa verde "MAPLE ST." na saudação, chips (nível, XP, palavras para reforçar), barra do nível segmentada por tema, selos NOVA (tema com história e nenhuma jogada) e CONCLUÍDO, barra de navegação com ícones de casa e relógio (no rodapé no celular, no topo a partir de 900 px, com a marca "Idioma").
- **Tela da história:** barra de progresso mostarda, "Devagar" em chip com ícone, palco com bordas arredondadas, falas em balões de conversa (Fraunces, protagonista à esquerda, demais à direita em verde-claro), opções em cartões com letra (A, B, C; ✓ na certa e ✕ na errada depois de verificar), rodapé verde no acerto e tijolo-claro no erro, com ícone; o comportamento e a responsividade da entrega 10 não mudaram.
- **Favicon:** o balão de fala passa a ser tijolo `#B5402A`.

### Adaptações ao protótipo

O protótipo tinha dados de exemplo que a API não devolve; o app real mostra só o que existe:

- Sem sino de notificações e sem "boa tarde" (não há notificações nem saudação por horário). O "Bora passear?" é texto fixo.
- Sem a caixa de palavras para reforçar com a lista (a API só devolve a quantidade, que fica no chip).
- No desktop, a descrição no cartão Continuar é a `descricao` do tema da história sugerida.
- No histórico, a API agrupa as jogadas por tema; a tela junta tudo, ordena da mais recente para a mais antiga e agrupa por dia (Hoje, Ontem, "sáb, 7 nov", no fuso de Brasília). O resumo (histórias, acerto médio, XP) é calculado das jogadas listadas. No lugar dos personagens de cada jogada (que a API não devolve), a linha mostra o tema e os acertos, e um "Jogar de novo".
- Os avatares nos balões das falas não foram feitos: cada balão montaria um personagem do kit (SVG + GSAP), caro demais para o histórico inteiro. O nome de quem fala fica dentro do balão.

## Alternativas consideradas

- **Cartões vívidos:** bonito e moderno, mas o tema escuro brigava com o palco claro da história, e os objetos 3D por tema eram mais trabalhosos de manter que as fachadas.
- **Minimal editorial:** o mais fácil de manter, mas frio para um app de prática diária; os ícones de traço perdiam a ligação com o elenco ilustrado.
- **Manter o visual da entrega 01:** sem custo, mas sem identidade.

## Consequências

- Cada tema novo pede uma fachada nova (é parte da graça, segundo o protótipo); até lá, a loja genérica cobre.
- As fachadas são SVG em string, no próprio TypeScript: nenhum arquivo de imagem nem requisição extra; cada uma usa um padrão de listras com `id` único por desenho (`listras-N`), porque a página pode ter várias.
- O protótipo fica em `prototipos/` na raiz do repositório, como os anteriores, e não vai para o build.

## Como criar a fachada de um tema novo

1. Desenhe a fachada num viewBox **160×130**, com a calçada (`CALCADA`) na base (y 122–130) e o prédio entre x 10 e 150; use o `toldo(id, clara, escura)` se a loja tiver toldo listrado. Mantenha o traço flat e as cores da paleta.
2. Acrescente em `web/src/telas/fachadas.ts` uma constante `AparenciaDoTema` com `cor` (forte o bastante para a barra sobre o fundo `--trilho`), `ceu` (tom bem claro da mesma família) e `desenho`, e registre-a em `FACHADAS` com o **código do tema** no banco (ex.: `aeroporto: AEROPORTO`).
3. Rode `npm test --prefix web` (o teste de fachadas confere que as cores dos temas registrados são distintas) e confira a tela inicial, o histórico e o resumo da história no navegador.
4. O cenário do palco da história é outra coisa: fica em `web/src/historia/cenarios.ts` e `historia.css` (ver [historia.md](../camadas/historia.md#cenários-cenariosts-e-historiacss)).
