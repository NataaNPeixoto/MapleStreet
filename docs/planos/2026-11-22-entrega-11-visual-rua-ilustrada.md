# Entrega 11 — Identidade visual "Rua ilustrada": plano de implementação

**Objetivo:** aplicar no app real a direção visual "1 · Rua ilustrada", escolhida pelo usuário entre três protótipos (`prototipos/design-direcoes-visuais.html`, aba 1), com fidelidade ao protótipo e usando só os dados que a API devolve.

**Pronto quando:** tela inicial, história, histórico, página de erro e vitrine seguem o protótipo em 390×844, 360×740, 844×390, 768×1024 e 1366×800; a história continua sem rolagem da página (`scrollHeight == innerHeight`) em todos esses tamanhos; nenhum comportamento da história muda; `npm test` e `npm run build` verdes; `src/` (.NET) intocado.

**Fora do escopo:** API e banco; dados que o protótipo tinha e a API não devolve (notificações, saudação por horário, lista das palavras para reforçar, personagens de cada jogada); avatares nos balões das falas; redesenho dos cenários do palco.

---

### Tarefa 1: Registro de fachadas e ícones

- [x] `web/src/telas/fachadas.ts` no lugar de `aparencia.ts`: fachada SVG (160×130), cor e céu dos 4 temas; loja genérica para tema desconhecido; prédio em obra (`montarObra`); `id` único por padrão de listras.
- [x] `web/src/util/icones.ts`: casa, relógio, brilho, reforço, play, certo, x, som, devagar, balão.
- [x] `fachadas.test.ts`: temas conhecidos, tema desconhecido, propriedades do objeto (`toString`), ids únicos, obra.

### Tarefa 2: Tela inicial e navegação

- [x] Tokens da paleta e fontes (Fraunces + Figtree) em `estilos.css` e nas 4 páginas; favicon tijolo.
- [x] Saudação com placa MAPLE ST. e chips; Continuar com a fachada do tema; nível em segmentos por tema; a rua com lojas, selos NOVA/CONCLUÍDO; B1 em obra; desktop em duas colunas.
- [x] Navegação com ícones: rodapé no celular (baixa no celular deitado), topo com a marca a partir de 900 px.
- [x] `inicio.test.ts` atualizado (links, escape, estados, B1, `aria-current`, segmentos, loja genérica).

### Tarefa 3: Histórico

- [x] Título, resumo (histórias, acerto médio, XP), jogadas agrupadas por dia (Hoje/Ontem/data, fuso de Brasília) com fachada, nota e "Jogar de novo".
- [x] `historico.test.ts` com `agora` fixo.

### Tarefa 4: Tela da história (só visual)

- [x] `historia.css` com os tokens; barra, palco em cartão, balões, interação com opções em cartões com letra, rodapé verde/tijolo, resumo com fachada e etiquetas, página de erro com o prédio em obra.
- [x] Mantidos: janela de 350 ms, contagem de falas, "Continuar" só no fim do áudio, pré-carga, tradução por trecho, acessibilidade, regras de responsividade da entrega 10 (`estilos.test.ts` verde).
- [x] `elementos.test.ts`: letra decorativa, opção sem HTML, etiquetas do resumo, fachada no resumo.

### Tarefa 5: Vitrine e protótipo

- [x] Vitrine com as novas fontes e cores (ajuste leve).
- [x] Protótipo movido de `web/public/prototipos/` para `prototipos/design-direcoes-visuais.html` (fora do build).

### Tarefa 6: Conferência visual

- [x] Vite próprio na 5187 com proxy para a API do usuário na 5100; `*/tentativas*` respondido no próprio navegador (CDP Fetch), sem gravar nada no banco; `/api/inicio` e `/api/historico` simulados com dados realistas para ver todos os estados.
- [x] Capturas em 390×844, 360×740, 844×390, 768×1024 e 1366×800: tela inicial, história (abertura, fala, interação, acerto, erro, resumo) e histórico; `scrollHeight == innerHeight` na história em todos.

### Tarefa 7: Documentação

- [x] ADR 014; `docs/camadas/front.md`, `docs/camadas/historia.md`, glossário, README da documentação, spec §13.
