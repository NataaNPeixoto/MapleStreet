## O que foi entregue

- **Rolagem dupla no celular (bug):** `.historico { position: relative }`. Os `<span class="sr-only">` das traduções são absolutos e, sem ancestral posicionado, escapavam da área de rolagem e esticavam o documento — a página inteira rolava além do histórico (no café, na 3ª interação: 1752 px de documento em 360×740 e 1692 px em 390×844). Agora `scrollHeight == innerHeight` em todos os tamanhos.
- **Celular deitado (bug):** `@media (orientation: landscape) and (max-height: 520px)` com grade de duas colunas — palco à esquerda, histórico + rodapé à direita, barra superior compacta (40 px), tudo em `100dvh`. As regras de "tela larga" passam a exigir `min-height: 521px`. Em 844×390 o histórico foi de 38 px para 290 px.
- **Opções no tablet:** uma por linha; três colunas só com opções de até 18 letras (`cabemEmTresColunas`) e caixa da interação ≥ 600 px (container query). Frases longas não quebram mais em duas linhas a 768 px; opções curtas continuam lado a lado no tablet e no desktop.
- **Marcus atrás do balcão:** a altura dos móveis da frente passa a ser `min(<% da altura>, <n>cqw)` (`.palco` com `container-type: inline-size`). Em 360 px o Marcus aparece até o avental; desktop e tablet sem mudança; restaurante, farmácia e estúdio conferidos.
- **"Continuar" da escuta:** verificar uma interação sem fala seguinte com áudio tocando só libera o botão quando nada mais toca (`quandoSilenciar`). Janela de 350 ms e contagem de falas preservadas.
- **Favicon:** `web/public/favicon.svg` (balão de fala roxo `#8E5BB5`) nas quatro páginas; sem 404 de `/favicon.ico`.
- Documentação: `docs/camadas/historia.md` (seção de responsividade), `docs/camadas/front.md`, plano da entrega e linha 10 no roteiro da spec.

## Verificação

- Front: 220 testes (novos: `tela.test.ts`, `estilos.test.ts` e casos em `elementos.test.ts`); `npm run build` ok.
- Edge headless com viewport exato, na 1ª interação dos 4 temas (e na 3ª do café): `scrollHeight == innerHeight` em 1920×1080, 768×1024, 360×740, 390×844, 844×390, 740×360 e 932×430.

| Tamanho | Antes (palco / histórico / rodapé, scrollHeight) | Depois |
|---|---|---|
| 360×740 | 266 / 331 / 87, até 1752 | 266 / 331 / 87, 740 |
| 390×844 | 304 / 397 / 87, até 1692 | 304 / 397 / 87, 844 |
| 768×1024 | 320 / 542 / 74, opções em 2 linhas (70 px) | 320 / 542 / 74, opções em 1 linha (48 px) |
| 844×390 | 190 / 38 / 74, até 1288 | 350 / 290 / 60 (duas colunas), 390 |

## Como testar

1. `http://localhost:5173/historia.html?tema=cafe` no modo de dispositivo do navegador em 390×844: a página não rola, só o histórico.
2. Girar para 844×390: palco à esquerda, histórico e rodapé à direita.
3. 768×1024: as opções da primeira pergunta do café em uma linha cada, sem quebra.

Plano: `docs/planos/2026-11-21-entrega-10-ajustes-front.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
