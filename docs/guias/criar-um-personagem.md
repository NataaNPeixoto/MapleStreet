# Criar um personagem

1. **Conceito.** Gere uma ficha visual (corpo inteiro e as 5 expressões) no Canva, no estilo flat do elenco (ver `conceitos/`).
2. **Ficha.** Crie `web/src/personagens/fichas/<codigo>.ts` exportando uma `FichaDePersonagem`. Comece copiando uma ficha parecida (ex.: `lia.ts`) e troque:
   - `codigo` e `nome` (o código deve ser o mesmo da tabela `Personagens` do banco);
   - as cores de `pele` e `sobrancelha`;
   - `bracos` (ombros mais afastados para personagens largos, `mangaLonga` e `punho` para mangas compridas);
   - as `camadas` de SVG: roupa (`pernas`, `tronco`, `frenteDoTronco`), cabelo (`nuca`, `cabeloFrontal`) e detalhes (`brincos`, `sobRosto` para barba, `sobreRosto` para óculos e bigode). Use `sapatos(cor)` e `CADARCOS` de `comum.ts`.
3. **Medidas.** Respeite a cena de 360 × 570: chão em y = 552, ombros em y = 262, olhos em (152, 172) e (208, 172), boca em torno de (180, 212).
4. **Personalidade.** Se uma expressão precisar ser diferente, use `expressoesProprias` (ex.: a neutra do Oliver).
5. **Elenco.** Adicione a ficha ao `ELENCO` em `fichas/index.ts` e ajuste o teste `fichas.test.ts`.
6. **Conferir.** Rode `npm test --prefix web` e abra `http://localhost:5173/vitrine.html` para ver o personagem nas 5 expressões, falando e reagindo.
