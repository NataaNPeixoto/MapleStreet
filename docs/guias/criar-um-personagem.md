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

## Exemplo: um figurante

Um figurante (personagem de apoio de um tema, ver [glossario.md](../glossario.md)) é criado do mesmo jeito, só muda o lugar: o código precisa bater com o papel dele na tabela `Personagens` (`garcom`, `farmaceutico`, `colega`, `chefe`), e ele também entra no `ELENCO` — a vitrine e o Palco não distinguem fixo de figurante, só o front sabe (`OrdemDoElenco` na Aplicação sempre coloca os figurantes por último, ver [aplicacao.md](../camadas/aplicacao.md)).

`fichas/farmaceutico.ts` (Mr. Lee, entrega 08) reaproveita camadas de acessório que já existiam no tipo `CamadasDaFicha`, em vez de criar uma nova: óculos na camada `sobreRosto` (já usada para esse fim por outros personagens) e rugas de testa na camada `sobRosto` (até então só usada para barba). Antes de acrescentar uma camada nova em `tipos.ts`, confira se o acessório que falta não cabe numa camada existente.
