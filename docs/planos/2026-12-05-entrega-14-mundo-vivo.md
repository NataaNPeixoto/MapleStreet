# Entrega 14 — Identidade visual "Mundo vivo" e nome Maple Street

Branch `entrega/14-mundo-vivo`. Decisão: [ADR 016](../decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md). Referência aprovada pelo usuário: `prototipos/mundo-vivo.html`.

## Etapa 1 — base visual, rua, histórico, apresentação e entrar (feita)

1. Base compartilhada em `web/src/visual/`: tokens por hora do dia (`base.css`), `RelogioDaRua` (`hora.ts`, relógio + `?hora=` + escolha guardada), marca (`marca.ts`), controles do topo com seletor de hora e conta (`controles.ts`). Contraste AA conferido por cálculo nas quatro horas.
2. A rua em `web/src/rua/`: fachadas grandes (4 lojas, genérica, obra, casas), composição, parallax, rolagem presa às pontas (contas puras em `rolagem.ts`), moradores do kit real com piscar/respirar/aceno/cumprimento, lojas que abrem.
3. Telas: rua com balcão (`telas/inicio.ts`), histórico, apresentação, entrar/criar conta e página de erro, com os dados reais da API e todo o comportamento anterior (sessão, validação, "manter conectado", "Preparando…", B1, links, acessibilidade, movimento reduzido).
4. Nome Maple Street nos títulos, marca, textos e favicon.
5. Testes Vitest (hora, rolagem, composição, moradores, controles, telas) e conferência visual em 360×740, 390×844, 844×390, 768×1024 e 1366×800 nas quatro horas, com API e banco próprios.
6. Documentação: ADR 016 (substitui o 014), `camadas/front.md`, `README.md`, glossário, `CLAUDE.md`.

## Etapa 2 — história e resumo (a fazer)

Levar `historia.html` (palco, falas, interações, rodapé, aviso de rejogar, resumo) para a base `visual/` — fontes, tokens por hora, botões —, seguindo as telas de história e resumo do protótipo, e então aposentar `estilos.css` e `telas/fachadas.ts`.
