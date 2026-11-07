## O que foi entregue

- Kit de personagens em `web/src/personagens/`: esqueleto SVG comum, as 5 expressões, braços com cinemática inversa, lip sync por visemas estimados, gestos de fala e reações de acerto e erro.
- Fichas dos 6 personagens (Lia, Oliver, Grace, Theo, Priya, Marcus), portadas do protótipo validado no brainstorm.
- Vitrine do elenco em `/vitrine.html`, segunda entrada do Vite.
- Documentação: `docs/camadas/personagens.md`, `docs/guias/criar-um-personagem.md` e atualizações em `front.md`, `README.md` e `CLAUDE.md`.

## Ajustes feitos nas revisões

- Um teste no navegador com o GSAP real encontrou e corrigiu bugs que os testes com dublê não mostram: braço preso depois de reações durante a fala, erro ao destruir o personagem no meio do pulo e gestos de fala acumulados.
- Vitrine: margem lateral, botão de fala desativado durante a demonstração, rótulo acessível com o nome do personagem e botão de expressão acompanhando as reações.

## Testes

- Front: 37 testes (funções puras do kit, as fichas e a classe `Personagem` com happy-dom).
- Backend: sem mudanças (6 testes).
- Revisão final no navegador: os 6 personagens nas 5 expressões, fala e reações, sem erros no console.

## Como testar

1. `npm test --prefix web`.
2. `npm run dev --prefix web` e abrir `http://localhost:5173/vitrine.html`: trocar de personagem, testar as 5 expressões, "Demonstrar fala", "Acertou" e "Errou".

Plano: `docs/planos/2026-11-07-entrega-02-kit-personagens.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
