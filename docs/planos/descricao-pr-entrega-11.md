## O que foi entregue

Aplica no app a direção visual **"1 · Rua ilustrada"**, escolhida entre os três protótipos de `prototipos/design-direcoes-visuais.html` ([ADR 014](../decisoes/014-identidade-visual-rua-ilustrada.md)). Só visual: nenhuma mudança na API, no banco ou no comportamento da história.

- **Identidade:** papel `#FBF3E6`, tinta `#2A1F17`, tijolo `#B5402A`, mostarda `#E8A93B`, bistrô `#2F5D50`, farmácia `#1E7767`, estúdio `#3E5578` (tokens em `estilos.css`); Fraunces nos títulos, números e falas + Figtree na interface (Google Fonts); favicon tijolo.
- **Fachadas por tema** (`web/src/telas/fachadas.ts`, no lugar de `aparencia.ts`): MAPLE CAFÉ, Bistro, PHARMACY e STUDIO 5 em SVG inline, com cor e céu de cada tema; tema desconhecido (um tema futuro do B1) cai numa loja genérica; o B1 é um prédio em obra com a faixa EM BREVE.
- **Tela inicial:** placa MAPLE ST., "Olá, Natan! *Bora passear?*", chips (nível, XP, para reforçar), cartão Continuar com a fachada do tema e os avatares, barra do nível segmentada por tema, "A rua do A2" com as lojas e os selos NOVA/CONCLUÍDO, B1 em obra. Desktop em duas colunas (Continuar em destaque com a descrição do tema; nível e B1 na lateral).
- **Navegação:** ícones de casa e relógio; rodapé no celular (compacta no celular deitado), barra do topo com a marca "Idioma" a partir de 900 px.
- **História:** barra mostarda, chip "Devagar" com ícone, palco em cartão, falas em balões (nome dentro, Fraunces, trecho dito em mostarda, botão de ouvir verde), opções em cartões com letra A/B/C (✓ e ✕ depois de verificar), rodapé verde no acerto e tijolo-claro no erro com ícone, resumo com a fachada do tema, números e termos errados em etiquetas. Página de erro com o prédio em obra ("Esta loja não abriu").
- **Histórico:** "Seus passeios pela Maple Street", resumo (histórias, acerto médio, XP), jogadas agrupadas por dia (Hoje, Ontem, "sáb, 7 nov"), cada uma com a fachada, acertos, nota, XP e "Jogar de novo".
- **Vitrine:** ajuste leve (fontes e cores novas pelos tokens).
- **Protótipo** movido para `prototipos/design-direcoes-visuais.html`, fora do build.
- **Adaptações ao protótipo** (só dados reais): sem sino e sem "boa tarde"; sem a lista de palavras para reforçar (só a contagem); histórico agrupado por dia a partir das datas reais, com tema e acertos no lugar dos personagens; sem avatares nos balões.
- Documentação: ADR 014 (direções avaliadas, paleta, fontes, fachadas e como criar a de um tema novo), `docs/camadas/front.md`, `docs/camadas/historia.md`, glossário, README da documentação, spec §13 e plano da entrega.

## Verificação

- Front: 235 testes (novos: `fachadas.test.ts` e casos em `inicio.test.ts`, `historico.test.ts` e `elementos.test.ts`); `npm run build` ok. `src/` e `tests/` intocados.
- Edge headless (Vite próprio na 5187; `*/tentativas*` respondido no próprio navegador, nada gravado no banco; início e histórico também com dados simulados para ver todos os estados):
  - História do café (abertura, fala, interação, acerto, erro, resumo) em 390×844, 360×740, 844×390, 768×1024 e 1366×800, e dos outros 3 temas em 390×844 e 844×390: `scrollHeight == innerHeight` em todos.
  - Tela inicial, histórico (com e sem jogadas), vitrine e página de erro nos mesmos tamanhos: sem rolagem horizontal.

Capturas conferidas:

- **Início, celular 390×844:** placa e saudação, chips, Continuar com a farmácia, segmentos do nível nas cores dos temas, lojas em 2 colunas com NOVA e CONCLUÍDO, barra inferior com a aba Início em tijolo.
- **Início, desktop 1366×800:** barra do topo com a marca, saudação com os chips à direita, Continuar em destaque com a fachada grande, as 4 lojas lado a lado; nível e B1 em obra na lateral.
- **História, interação no celular 390×844 e deitado 844×390:** palco em cartão, balões das falas, opções com letra; deitado, palco à esquerda e histórico + rodapé à direita.
- **Acerto e erro:** rodapé verde com ✓ "Muito bem!"; rodapé tijolo-claro com ✕ e a resposta certa, a certa marcada com ✓ e a escolhida com ✕.
- **Resumo:** fachada do tema, "História concluída!", 3/4 e +25 XP, termos errados em etiquetas.
- **Histórico 390×844:** resumo em três números, jogadas por dia com as fachadas, nota e XP.

## Como testar

1. `http://localhost:5173/` no celular (ou no modo de dispositivo em 390×844) e no desktop.
2. Jogar uma história (`historia.html?tema=cafe`): conferir balões, opções, rodapé de acerto/erro e o resumo; girar para 844×390.
3. `http://localhost:5173/historico.html` depois de jogar.

Plano: `docs/planos/2026-11-22-entrega-11-visual-rua-ilustrada.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
