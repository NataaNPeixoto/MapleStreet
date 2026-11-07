# 005 — Front em TypeScript com Vite, separado da API

**Situação:** aceita (2026-11-06)

## Contexto
A tela da história é praticamente um jogo: animações, áudio, tooltips e muito estado no navegador.

## Decisão
API ASP.NET Core só com JSON e front separado em TypeScript + Vite, sem framework de UI. Bibliotecas usadas diretamente: GSAP e Floating UI.

## Alternativas consideradas
- **Blazor:** C# de ponta a ponta, mas cada animação, áudio e tooltip passaria por interop C# ↔ JS.
- **MVC/Razor com JS nas páginas:** familiar, mas a tela da história viraria um script grande dentro de uma view.

## Consequências
- As bibliotecas de animação funcionam do jeito para o qual foram feitas.
- O backend fica limpo, só C#.
- Dois processos em desenvolvimento (API e Vite), ligados pelo proxy do Vite.
