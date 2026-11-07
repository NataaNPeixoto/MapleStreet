# Front (`web/`)

Aplicação no navegador em **TypeScript + Vite**, sem framework de UI. As telas são funções que recebem dados e devolvem HTML, o que as mantém simples de testar.

Versões: TypeScript 7, Vite 8 e Vitest 5 (travadas pelo `package-lock.json`).

Dependência de execução: GSAP 3, sob a licença "Standard no charge" (gratuita, inclusive para uso comercial; a restrição é não criar ferramentas que concorram com o editor visual de animação da Webflow, o que não se aplica aqui).

## Estrutura

| Pasta/arquivo | Responsabilidade |
|---|---|
| `src/main.ts` | Ponto de entrada: busca os dados e monta a tela |
| `src/api/tipos.ts` | Tipos das respostas da API (espelham os DTOs da Aplicação) |
| `src/api/cliente.ts` | Chamadas HTTP à API |
| `src/telas/` | Uma função por tela (`montarTelaInicial`) |
| `src/util/html.ts` | `escaparHtml`: todo texto vindo da API passa por aqui antes de virar HTML |
| `src/estilos.css` | Estilos e paleta |
| `src/personagens/` | Kit de personagens SVG + GSAP (ver [personagens.md](personagens.md)) |
| `vitrine.html`, `src/vitrine.ts` | Vitrine do elenco, segunda entrada do Vite |
| `src/historia/` | Tela da história: motor, palco, voz, interações (ver [historia.md](historia.md)) |
| `historia.html`, `src/historia.ts` | Página da história, terceira entrada do Vite |

Os cards da tela inicial levam a `historia.html?tema=<codigo>`.

## Desenvolvimento

```powershell
npm install --prefix web   # primeira vez
npm run dev --prefix web   # http://localhost:5173 (e no celular, pelo IP do PC na porta 5173)
npm test --prefix web      # Vitest
npm run build --prefix web # checagem de tipos + build de produção em web/dist
```

O Vite repassa `/api` para `http://localhost:5100`, então a API precisa estar rodando. A vitrine do elenco fica em `http://localhost:5173/vitrine.html`. Os testes do kit que precisam de DOM usam happy-dom, declarado no topo do arquivo de teste (`// @vitest-environment happy-dom`).

## Segurança

Todo texto vindo da API é escapado com `escaparHtml` antes de entrar no HTML, para que um nome ou descrição nunca vire código na página.

## Tela inicial (provisória)

Mostra o usuário, o nível e um card por tema com descrição e personagens. A versão definitiva, com progresso e o cartão "Continuar", é da entrega 04.
