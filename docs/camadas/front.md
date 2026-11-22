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
| `src/telas/inicio.ts` | Monta a tela inicial em cards (`montarTelaInicial`, `descreverProgresso`) |
| `src/telas/historico.ts` | Monta a tela de Histórico (`montarTelaDoHistorico`) |
| `src/telas/aparencia.ts` | Sigla e cor de cada tema nos cards (`aparenciaDoTema`) |
| `src/telas/avatares.ts` | Monta o rosto dos personagens do kit nos `<svg data-avatar>` da tela inicial (`montarAvatares`) |
| `src/telas/navegacao.ts` | Barra de navegação fixa no rodapé (`montarNavegacao`), comum à tela inicial e ao Histórico |
| `src/util/html.ts` | `escaparHtml`: todo texto vindo da API passa por aqui antes de virar HTML |
| `src/estilos.css` | Estilos e paleta |
| `src/personagens/` | Kit de personagens SVG + GSAP (ver [personagens.md](personagens.md)) |
| `vitrine.html`, `src/vitrine.ts` | Vitrine do elenco, segunda entrada do Vite |
| `src/historia/` | Tela da história: motor, palco, voz, interações, registro da tentativa (ver [historia.md](historia.md)) |
| `historia.html`, `src/historia.ts` | Página da história, terceira entrada do Vite. Abre a próxima história de um tema (`?tema=<codigo>`) ou uma história específica para rejogar (`?id=<id>`) |
| `historico.html`, `src/historico.ts` | Página do Histórico, quarta entrada do Vite |
| `public/favicon.svg` | Ícone das quatro páginas (balão de fala roxo `#8E5BB5`), copiado como está para a raiz do build |

O cartão "Continuar" e os cards de tema com história levam a `historia.html?tema=<codigo>`; o botão "Jogar de novo" do Histórico leva a `historia.html?id=<id>`.

## Desenvolvimento

```powershell
npm install --prefix web   # primeira vez
npm run dev --prefix web   # http://localhost:5173 (e no celular, pelo IP do PC na porta 5173)
npm test --prefix web      # Vitest
npm run build --prefix web # checagem de tipos + build de produção em web/dist
```

O Vite repassa `/api` para `http://localhost:5100`, então a API precisa estar rodando. A porta é fixa (`strictPort: true` no `vite.config.ts`): com a 5173 ocupada, o Vite falha em vez de escolher outra, porque o SpaProxy da API conta com ela.

### No Visual Studio

Desde a entrega 09 ([ADR 013](../decisoes/013-front-na-solucao-e-f5-unico.md)), `web/Idioma.Web.esproj` põe o front na solução `Idioma.slnx` (pasta `web`), só para exibir e editar o código no Solution Explorer — os arquivos continuam onde sempre estiveram. Ele usa o SDK de projetos JavaScript do Visual Studio (`Microsoft.VisualStudio.JavaScript.Sdk/1.0.7204101`, fixado no próprio `.esproj`) com:

| Propriedade | Valor | Por quê |
|---|---|---|
| `ShouldRunBuildScript` | `false` | O build da solução não roda `npm run build` (o build de produção continua manual) |
| `ShouldRunNpmInstall` | `false` | O build/restore não roda `npm install` (quem instala na primeira vez é o `Idioma.Api.csproj`, em Debug) |
| `StartupCommand` | `npm run dev` | Usado só se alguém iniciar o `Idioma.Web` sozinho no VS |
| `DefaultItemExcludes` | `+ dist\**; coverage\**` | Saídas geradas fora do Solution Explorer (`node_modules` e `obj` o SDK já esconde) |

O `.slnx` não marca o `Idioma.Web` para compilar (`dotnet build Idioma.slnx` mostra "não está selecionado para compilação"), então nem o `dotnet build` nem o `dotnet test` da solução tocam no npm. As saídas do SDK (`web/obj/`, `web/bin/`), `web/node_modules/` e `web/dist/` estão no `.gitignore`.

Quem sobe o Vite no F5 é o `Idioma.Api` (SpaProxy, ver [api.md](api.md#f5-unico-spaproxy)); o `Idioma.Web` não precisa ser projeto de inicialização. O `npm run dev --prefix web` manual continua funcionando — se o Vite já estiver no ar quando a API subir, o SpaProxy só redireciona para ele. A vitrine do elenco fica em `http://localhost:5173/vitrine.html`. Os testes do kit que precisam de DOM usam happy-dom, declarado no topo do arquivo de teste (`// @vitest-environment happy-dom`).

## Responsividade

Tamanhos de referência conferidos a cada mudança de layout (Edge headless com viewport exato): desktop 1920×1080, tablet 768×1024, celular 360×740 e 390×844, celular deitado 844×390, 740×360 e 932×430.

- **Tela da história:** ocupa `100dvh` e só o histórico rola — a página nunca rola (`documentElement.scrollHeight == innerHeight`). Em pé é uma coluna (barra, palco, histórico, rodapé); com pouca altura em paisagem (`(orientation: landscape) and (max-height: 520px)`) vira duas colunas, palco à esquerda e histórico + rodapé à direita. As regras de "tela larga" usam `(min-width: 720px) and (min-height: 521px)`, para não valerem no celular deitado. Detalhes em [historia.md](historia.md#responsividade-historiacss).
- Conteúdo `position: absolute` dentro de uma área de rolagem precisa de um ancestral posicionado dentro dela (ex.: os `.sr-only` das traduções no `.historico`), senão estica o documento.
- **Tela inicial, Histórico e vitrine:** páginas de rolagem normal; sem rolagem horizontal em nenhum dos tamanhos.

## Segurança

Todo texto vindo da API é escapado com `escaparHtml` antes de entrar no HTML, para que um nome ou descrição nunca vire código na página.

## Tela inicial

Layout definitivo em cards (opção B validada no brainstorm, `prototipos/inicio-opcoes.html`): no celular ocupa a tela; no desktop, coluna central de até 720px com a grade de temas em 2 colunas ou mais, conforme o espaço.

- **Cabeçalho:** selo do nível, nome do usuário, XP total e quantas palavras precisam de reforço.
- **Cartão "Continuar":** a próxima história sugerida (`continuar` do `InicioDto`), com os avatares dos personagens montados pelo kit; só aparece quando a API devolve um tema sugerido. A legenda junta os nomes dos personagens com `juntarNomes` (`inicio.ts`) — "Lia", "Lia e Marcus" ou, com três ou mais, "Lia, Maya e Mrs. Carter" (vírgulas e "e" antes do último).
- **Progresso do nível:** barra com quantos temas (de todos do nível) já foram concluídos.
- **Cards de tema:** um por tema do nível, na ordem de `Tema.Ordem`. Cada card mostra a sigla/cor do tema (`aparenciaDoTema`), uma barra de progresso e o texto de `descreverProgresso` — "Em breve" (sem história-base ainda), "Nenhuma ainda" (tem história, zero tentativas), "X/N · Y% de acerto" (em andamento) ou "Concluído · Y%". Só os temas com história (`temHistoria`) são links; os demais ficam com `aria-disabled`.
- **Próximo nível** (`proximoNivel` do `InicioDto`; desde a entrega 08, `montarProximoNivel` em `inicio.ts`): card sempre sem link (`aria-disabled`), com dois estados — bloqueado, "B1 · Intermediário — em breve · conclua os 4 temas do A2", ou liberado (todos os temas do nível atual concluídos), "B1 · Intermediário liberado — em breve". O B1 ainda não tem conteúdo nenhum nos dois casos. Não aparece quando o nível atual já é o último (`proximoNivel` nulo).
- **Barra de navegação:** fixa no rodapé, com as abas Início e Histórico (`montarNavegacao`).

A barra de progresso de um card de tema é `historiasConcluidas / minimoDeHistorias` (ou 1 quando `concluido`), sem considerar o acerto médio — ver a limitação conhecida no [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md): com o mínimo de histórias atingido e acerto abaixo do mínimo, a barra aparece cheia sem o tema estar de fato concluído.

Os avatares (`montarAvatares`, `src/telas/avatares.ts`) recortam o rosto do kit de personagens no viewBox do SVG (`RECORTE_DO_ROSTO`, hoje `'95 40 170 170'`) e são montados depois que a tela inicial já está no DOM — o kit mede o SVG renderizado (ver [personagens.md](personagens.md)).

## Histórico

`historico.html` lista, por tema, cada história já jogada (data no fuso `America/Sao_Paulo`, acertos e XP ganho) com um botão "Jogar de novo" que abre `historia.html?id=<id>`. Sem nenhuma tentativa, convida a escolher um tema no início.
