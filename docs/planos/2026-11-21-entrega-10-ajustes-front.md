# Entrega 10 — Ajustes de responsividade do front: plano de implementação

**Objetivo:** corrigir os problemas encontrados testando a tela da história e a tela inicial em desktop 1920, tablet 768×1024, celular 360×740 e 390×844 e celular deitado 844×390.

**Pronto quando:** `documentElement.scrollHeight == innerHeight` na história em 360×740, 390×844, 768×1024, 1920×1080, 844×390, 740×360 e 932×430; no celular deitado o histórico tem altura útil; `npm test` e `npm run build` verdes.

**Fora do escopo:** mudanças na API; novo layout da tela inicial (ela já não tinha problema).

---

### Tarefa 1: Rolagem dupla no celular (bug)

- [x] `.historico { position: relative }`: os `.sr-only` das traduções (absolutos) passam a ficar contidos na área de rolagem.
- [x] `estilos.test.ts` lendo `historia.css?raw` (Vitest com `css.include` para esse arquivo) e conferência no navegador do `scrollHeight` em todos os tamanhos.

### Tarefa 2: Celular deitado (bug)

- [x] `@media (orientation: landscape) and (max-height: 520px)`: grade de duas colunas (palco | histórico + rodapé), barra compacta, tudo em `100dvh`.
- [x] Regras de tela larga passam a exigir `min-height: 521px`.
- [x] Conferir 844×390, 740×360 e 932×430 nos 4 temas.

### Tarefa 3: Opções no tablet

- [x] Uma opção por linha; três colunas só com opções de até 18 letras (`cabemEmTresColunas`) e caixa da interação ≥ 600 px (container query). Testes em `elementos.test.ts`.

### Tarefa 4: Marcus atrás do balcão no celular

- [x] Altura dos móveis da frente limitada também pela largura do palco (`min(%, cqw)`, `.palco` com `container-type: inline-size`); conferir os 4 palcos em 360, 390, 768 e desktop.

### Tarefa 5: "Continuar" da escuta

- [x] Ao verificar sem fala seguinte, o botão espera `quandoSilenciar()`. `tela.test.ts` com dublês.

### Tarefa 6: Favicon

- [x] `web/public/favicon.svg` (balão de fala roxo) referenciado nas 4 páginas.

### Tarefa 7: Documentação

- [x] `docs/camadas/historia.md` (responsividade, móveis, opções, testes), `docs/camadas/front.md` (responsividade, favicon), spec §13.
