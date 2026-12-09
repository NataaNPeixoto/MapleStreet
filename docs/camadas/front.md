# Front (`web/`)

Aplicação no navegador em **TypeScript + Vite**, sem framework de UI. As telas são funções que recebem dados e devolvem HTML, o que as mantém simples de testar.

Versões: TypeScript 7, Vite 8 e Vitest 5 (travadas pelo `package-lock.json`).

Dependência de execução: GSAP 3, sob a licença "Standard no charge" (gratuita, inclusive para uso comercial; a restrição é não criar ferramentas que concorram com o editor visual de animação da Webflow, o que não se aplica aqui).

## Estrutura

| Pasta/arquivo | Responsabilidade |
|---|---|
| `src/main.ts` | Ponto de entrada da rua (tela inicial): confere a sessão, busca os dados, monta e liga a tela |
| `src/visual/` | **Base visual "Mundo vivo"** ([ADR 016](../decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md)), compartilhada pelas telas: `base.css` (tokens por hora do dia, fontes, botões, pílulas, cartões, menus, céu, aviso, movimento reduzido), `hora.ts` (`RelogioDaRua`, `horaDoRelogio`, `lerModoDaHora`, `HORAS`), `marca.ts` (a placa "Maple Street"), `controles.ts` (pílulas do topo: seletor de hora, atalhos, conta com "Sair" — `montarControles`, `ligarControles`) |
| `src/rua/` | A cena da rua: `predios.ts` (fachadas grandes da Maple Street, loja genérica, obra, casas, miniaturas; `fachadaDoTema` e `fachadaDaObra` para a história), `avenida.ts` (fachadas da Maple Avenue, sobrados de tijolo e o portal do bairro — entrega 17), `heights.ts` (fachadas da Maple Heights e as casas modernas — entrega 18), `pecas.ts` (janelas, floreiras, vieira dos toldos), `composicao.ts` (ordem e posição dos lugares, estilo `rua`/`avenida`/`heights` e `estiloDoNivel`, lote do fim `obra`/`aberto`/`esquina`, primeiro plano), `rolagem.ts` (contas puras da escala e da rolagem), `cena.ts` (`montarCena`, `CenaDaRua`: parallax, setas, arrastar, roda), `moradores.ts` (moradores do kit e os cumprimentos), `lojas.ts` (cor, botão e voz de cada loja; `doLugar` — "do Café", "da Estação"), `rua.css` |
| `src/api/tipos.ts` | Tipos das respostas da API (espelham os DTOs da Aplicação) |
| `src/api/cliente.ts` | Chamadas HTTP à API; sessão (`exigirSessao`, `consultarSessao`, `criarConta`, `entrar`, `sair`), o redirecionamento central no 401 (`SemSessaoErro`), `obterInicio(nivel?)`, `avancarNivel` (200/409 → `ResultadoDoAvanco`) e o 403 de nível não alcançado (`NivelNaoAlcancadoErro`) |
| `src/telas/inicio.ts`, `inicio.css` | A rua: topo com saudação, cena e balcão (`montarTelaInicial`, `ligarTelaInicial`, `montarCartaoDaLoja`, `montarDegraus`, `degrauAtual`, `descreverDegrau`, `descreverProgresso`, `fracaoDoTema`, `juntarNomes`, `montarPreparando`) |
| `src/telas/mudanca.ts` | A mudança de bairro (subida de nível): `montarMudanca`, `tocarMudanca`, `DURACAO_DA_MUDANCA`/`DURACAO_REDUZIDA` (entrega 17) |
| `src/util/degraus.ts` | `rotuloDoDegrau`: "Degrau 2 de 3 · Escolher", o mesmo rótulo no balcão e na barra da história (entrega 15) |
| `src/telas/historico.ts`, `historico.css` | "Seus passeios" (`montarTelaDoHistorico`, `rotuloDoDia`, `horaDaJogada`) |
| `src/telas/bem-vindo.ts`, `bem-vindo.css` | Apresentação pública (`montarApresentacao`, `VIZINHOS`) |
| `src/telas/entrar.ts`, `entrar.css` | Entrar / criar conta: validação (`validarNomeDeUsuario`, `validarSenha`, `MENSAGENS`), marcação (`montarTelaDeEntrada`) e comportamento (`ligarTelaDeEntrada`, com as chamadas à API injetadas) |
| `src/telas/erro.ts` | Página de erro das telas do app (API fora do ar) |
| `src/telas/avatares.ts` | Monta o rosto dos personagens do kit nos `<svg data-avatar>`, com o recorte na escala de cada ficha (`montarAvatares`, `recorteDoRosto`) |
| `src/telas/elenco-animado.ts` | Personagens decorativos do kit (`svg[data-personagem]`) que respiram, piscam e acenam, respeitando `prefers-reduced-motion` (`montarElencoAnimado`) |
| `src/util/icones.ts` | Ícones de interface em SVG (`ICONES`) |
| `src/util/navegar.ts` | `irPara` (troca de página com `location.replace`) e os endereços em `PAGINAS` |
| `src/util/html.ts` | `escaparHtml`: todo texto vindo da API passa por aqui antes de virar HTML |
| `src/personagens/` | Kit de personagens SVG + GSAP (ver [personagens.md](personagens.md)) |
| `vitrine.html`, `src/vitrine.ts`, `src/vitrine.css` | Vitrine do elenco, segunda entrada do Vite (na base `visual/`, com a hora do dia) |
| `src/historia/` | Tela da história: motor, palco com o interior das lojas, voz, interações, resumo e registro da tentativa (ver [historia.md](historia.md)) |
| `historia.html`, `src/historia.ts` | Página da história, terceira entrada do Vite. Abre a próxima história de um tema (`?tema=<codigo>`) ou uma história específica para rejogar (`?id=<id>`) |
| `historico.html`, `src/historico.ts` | Página do histórico, quarta entrada do Vite |
| `bem-vindo.html`, `src/bem-vindo.ts` | Página pública de apresentação (entrada `bemVindo` do Vite) |
| `entrar.html`, `src/entrar.ts` | Página pública de entrar / criar conta (`?modo=cadastro` ou `?modo=entrar`), entrada `entrar` do Vite |
| `public/favicon.svg` | Ícone de todas as páginas: a folha de bordo mostarda sobre o verde da placa |

O botão do cartão da loja (no balcão da rua) leva a `historia.html?tema=<codigo>`; o "Jogar de novo" do histórico leva a `historia.html?id=<id>`. Todas as páginas aceitam `?hora=manha|tarde|entardecer|noite|auto` para conferir uma hora sem esperar por ela.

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

- **Tela da história:** ocupa `100dvh` e só a conversa (e o resumo, por cima dela) rola — a página nunca rola (`documentElement.scrollHeight == innerHeight`). Em pé é uma coluna (barra, palco, conversa, rodapé); no desktop (`(min-width: 900px) and (min-height: 521px)`) e com pouca altura em paisagem (`(orientation: landscape) and (max-height: 520px)`) vira duas colunas, palco à esquerda e conversa + rodapé à direita. Detalhes em [historia.md](historia.md#responsividade-historiacss).
- Conteúdo `position: absolute` dentro de uma área de rolagem precisa de um ancestral posicionado dentro dela (ex.: os `.sr-only` das traduções no `.historico`), senão estica o documento.
- **Rua, histórico, apresentação, entrar e vitrine:** páginas de rolagem normal; a rua rola de lado só dentro da cena (a página nunca rola de lado).
- A entrega 11 (identidade visual) foi conferida em 390×844, 360×740, 844×390, 768×1024 e 1366×800.
- A entrega 15 conferiu, com API e banco próprios, a rua com a escadinha dos degraus (390×844), a barra da história com "Café · Degrau 1 de 3 · Pedir" (390×844) e o resumo (390×844 e 1366×800). O destaque "Degrau concluído!" não pôde ser visto no navegador: sem a reserva (desligada na verificação) o degrau 1 só tem uma história-base e o mínimo é 2 — ele fica coberto pelos testes de `resumo.ts` e `tela.ts`.
- A entrega 17 conferiu, com API (porta 5194) e banco próprios (`Reserva` e `Voz` desligadas) e uma conta com o A2 concluído por inserção direta de tentativas, o convite e o portal com o caminhão (390×844 e 1366×800), a mudança (três quadros da animação), a Maple Avenue de manhã e à noite (390×844 e 1366×800, inclusive rolando a rua até o B2 em obra), o seletor de bairro aberto, o A2 revisitado com a esquina de volta, uma história do hotel (tradução escondida e revelada, escuta da frase inteira, compreensão em inglês) e o resumo "Check-in feito!" (390×844 e 1366×800). A conferência levou a três ajustes: o menu de bairros vazava pela direita no celular (agora centrado sob a barra), a banca de jornal cobria a Grace (ela foi para a primeira casa) e o carimbo "HÓSPEDE" encostava no nome do hotel (carimbos curtos).
- A entrega 14, etapa 2 (história e resumo no "Mundo vivo"), jogou as 4 histórias-base inteiras em 390×844, 844×390 e 1366×800, de manhã e à noite (abertura, fala, cada tipo de interação, acerto, erro, aviso de já jogada e resumo), com uma API e um banco próprios de verificação: `scrollHeight == innerHeight` e sem rolagem horizontal em todos os momentos.
- A entrega 14 ("Mundo vivo", etapa 1) conferiu a rua (inclusive nas duas pontas), o histórico, a apresentação, o entrar e os menus em 360×740, 390×844, 844×390, 768×1024 e 1366×800, nas quatro horas, com uma API e um banco próprios de verificação; sem rolagem horizontal em nenhum. A rua no celular deitado vira duas colunas (cena à esquerda, balcão rolável à direita); no tablet o balcão tem duas colunas e no desktop, três.
- A entrega 16 (Mercado e Estação) conferiu a rua com as 6 lojas e a obra em 390×844 e 1366×800, de manhã e à noite (as duas lojas novas centralizadas e a ponta final da rua: a seta da direita some na ponta, a da esquerda aparece), a história (palco) e o resumo de cada lugar novo, com API (5194, banco `IdiomaVerificacao16`) e Vite (5192) próprios e o Edge headless via CDP. Ajustes que saíram dela: o nome do degrau encolhe um pouco no celular (`clamp(11.5px, 3.1vw, 13.5px)`) para "Quantidades" caber inteiro; o nome da loja no cupom fica longe do carimbo; à noite, os letreiros do mercado e da estação ganham contorno aceso em vez de um véu claro por cima do texto. **Desempenho:** com o CPU 4× mais lento (Edge headless, sem GPU), rolar a rua inteira em 3 s no celular à noite dá ~37 quadros/s com as 6 lojas (3,5 mil nós) contra ~44 com só as 4 antigas (3,1 mil nós); o pior quadro passou de 50 para 67 ms. Aceitável; se pesar num celular real, o primeiro candidato é o `drop-shadow` das luzes (`.predio .luzes`), que repinta em cada fachada.
- A entrega 13 (contas) conferiu a apresentação, o entrar/criar conta (vazio, com erros, carregando) e o menu da conta em 390×844, 360×740, 844×390 e 1366×800, com uma API falsa que simulava o contrato de contas.

## Segurança

Todo texto vindo da API é escapado com `escaparHtml` antes de entrar no HTML, para que um nome ou descrição nunca vire código na página.

## Identidade visual "Mundo vivo"

Desde a entrega 14 ([ADR 016](../decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md)) o produto se chama **Maple Street** na interface, e todas as páginas — rua, histórico, apresentação, entrar, a tela da história com o resumo (etapa 2) e a vitrine — seguem a direção "Mundo vivo" (protótipo aprovado em `prototipos/mundo-vivo.html`, fora do build). O visual anterior (`estilos.css`, as fachadas pequenas de `telas/fachadas.ts`, Fraunces e Figtree) foi aposentado.

### Base visual (`src/visual/`)

- **Importar** `./visual/base.css` no ponto de entrada da página; no `<head>` do HTML, o mesmo `<link>` de fontes de `index.html` (Young Serif, Shrikhand, Schibsted Grotesk) e `data-hora="manha"` no `<html>`.
- **Hora:** `const relogio = new RelogioDaRua().iniciar()` aplica `html[data-hora]` (por `?hora=`, escolha guardada em `localStorage` — chave `maple-street.hora` — ou relógio: manhã 5h–11h29, tarde até 16h59, fim de tarde até 18h59, noite) e reavalia a cada minuto; `relogio.aoMudar((hora, modo) => …)` para o que muda com a hora; `relogio.escolher(modo)` guarda a escolha e tira o `?hora=` da URL.
- **Tokens** (redefinidos por hora): `--pagina`, `--cartao`, `--texto`, `--suave`, `--linha`, `--acento`, `--acento-txt`, `--acento-sombra`, `--acento-forte` (acento usado como texto), `--ok`, `--ok-claro`, `--erro`, `--erro-claro`, `--ceu-texto`, `--ceu-texto-suave`, `--pilula-base`, `--ceu-1`…`--ceu-4`, `--vidro`, `--luzes`, `--postes`, `--filtro`, `--filtro-gente`, `--sombra-skew`, `--sombra-op`, `--distante`, `--fundo`, `--fundo-janela`, `--janela-apagada`, `--astro-*`. Fixos: `--f-titulo`, `--f-placa`, `--f-ui`, `--tinta`, `--papel-claro`, `--placa-verde`, `--mostarda`, `--raio`, `--ease-cine`, `--ease-mola`.
- **Peças:** `.botao` (+ `.seta-circ`, `.botao-ghost`, `.botao-papel`), `.botao-pequeno`, `.pilula` (`.sobre-papel .pilula` fora do céu), `.cartao`, `.olho`/`.olho-pagina`, `.selo`/`.selo-concluido`, `.menu`, `.aviso-flutuante`, `.erro-pagina`, céu (`.ceu-camada.ceu-manha|ceu-tarde|ceu-entardecer|ceu-noite`, `.astro`, `.estrelas`, `.nuvem`), `.sr-only`, e o `prefers-reduced-motion` global.
- **Topo:** `montarMarca(href, rotulo)` e `montarControles({ pagina, nome })` + `ligarControles(raiz, { relogio, aoSair })`.
- **Contraste:** os pares texto/fundo foram conferidos por cálculo nas quatro horas (ADR 016); uma cor nova sobre `--cartao`/`--pagina` precisa de ≥ 4,5:1 nas quatro.

### A rua (tela inicial, `index.html`)

- **Topo sobre o céu:** a marca, o seletor de hora (no celular, só o ícone), o atalho "Passeios" e a conta (inicial; menu com "Conectado como …", "A rua" com `aria-current="page"`, "Seus passeios" e **Sair**). Saudação pela hora com o nome da API ("Bom dia, Natan! *O Marcus já passou o café.*") e o relógio ("Maple Street · 7h40"; "Maple Street · noite" quando a hora foi escolhida).
- **Cena:** casas, as lojas dos temas (fachadas grandes — desde a entrega 16, 6 no A2: café, bistrô, farmácia, estúdio, o mercado "Fresh Market" com toldo listrado oliva e caixotes de frutas na calçada, e a estação com torre do relógio, letreiro "STATION" e placa de trem pendurada; a rua fica `casa casa café bistrô casa farmácia estúdio casa mercado estação obra casa casa`, com postes entre as lojas vizinhas; tema sem fachada própria → loja genérica) e a obra do próximo nível, com parallax, luzes acesas no fim de tarde e à noite e moradores do kit parados na calçada (piscam, respiram; de vez em quando um acena e cumprimenta em inglês). Setas e arrastar/roda presos às pontas; a seta some na ponta. Cada loja é um botão com o degrau e o progresso no nome acessível ("Café, Degrau 2 de 3 · Escolher: 1/2 · 85% de acerto. Mostrar no balcão"; com o lugar concluído, "Trabalho, Os 3 degraus concluídos: Concluído · 92%. …"; com ", preparando uma história nova" quando a reserva prepara uma); no foco pelo teclado aparece a plaquinha ("Café · degrau 2/3", "concluído" ou "em breve").
- **Balcão:** o cartão da loja escolhida (abre no tema sugerido pela API, senão no primeiro com história) — nome e selo (**Nova** num lugar nunca jogado, **Degrau novo** quando um degrau acabou de abrir, **Concluído** só com todos os degraus), título da história sugerida (ou a descrição do tema), a voz da loja na hora do dia, "Preparando uma história nova…" (pontos animados, parados com movimento reduzido), a **escadinha dos degraus** (entrega 15: o título "Degrau 2 de 3 · Escolher" — ou "Os 3 degraus concluídos" — e uma `ol` com um degrau por etapa, subindo da esquerda para a direita: concluído com ✓ e "feito", atual na cor da loja com o número, "agora" e `aria-current="step"`, bloqueado tracejado com cadeado e "fechado"; o estado vai em texto, não só na cor, e cada item tem "Degrau N:" para leitor de tela), o trilho do **degrau atual** (`role="progressbar"`, "Progresso no degrau Escolher", um gomo por história do mínimo), `descreverProgresso` ("Em breve", "Nenhuma ainda", "X/N · Y% de acerto" do degrau atual, "Concluído · Y%" com a média das médias dos degraus), o botão para `historia.html?tema=<codigo>` (sem link quando o tema ainda não tem história) e os rostos do elenco; o cartão do nível (lugares concluídos, segmentos por tema, XP, palavras para reforçar); a obra do próximo nível (bloqueado: "Em breve · conclua os N lugares do A2 e a obra abre."; liberado: "Liberado — em breve…"; sempre sem link). Tocar na obra mostra o próximo nível no cartão e um aviso.

O trilho do balcão é `historiasConcluidas / minimoDeHistorias` do degrau atual (cheio com o lugar concluído). O segmento do lugar na barra do nível (`fracaoDoTema`) soma os degraus, cada um valendo o mesmo (concluído = 1, o atual pela fração das histórias), e só chega a 100% com o lugar concluído; "N de 4 lugares concluídos" vem de `nivel.temasConcluidos` (lugares com todos os degraus). As frações não consideram o acerto médio — ver a limitação conhecida no [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md). Os degraus vêm de `GET /api/inicio` (`temas[].degraus`, `degrauAtual`; ver [ADR 017](../decisoes/017-degraus-dentro-dos-lugares.md)).


### Bairros e subida de nível (entrega 17)

Com o B1 ([ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md)) a rua passa a ter bairros: o A2 é a **Maple Street**, o B1 a **Maple Avenue**. A rua mostra o nível de `GET /api/inicio[?nivel=]` (`main.ts` lê o `?nivel=` da página; um 403/404 volta para `/`).

- **Topo:** o relógio vira "Maple Avenue · B1 · 7h40" (`textoDoRelogio` com o nível), a saudação tem frases por bairro (`montarSaudacao(nome, hora, estilo)`) e, ao lado da marca, a **pílula do nível** (o código numa plaquinha verde e o bairro). Com mais de um bairro em `niveis`, a pílula abre o **seletor de bairro** (`montarSeletorDeBairro`, um `.caixa-menu` como os outros menus do topo: Esc e clique fora fecham): os bairros como links — o atual na raiz `/`, os anteriores em `/?nivel=A2` —, o exibido com `aria-current="page"`, o atual marcado "seu bairro" e os concluídos com ✓. No celular o menu abre centrado sob a barra.
- **Estilo da avenida** (`estiloDoNivel`: B1 → `avenida`): fachadas próprias — **Avenue Hotel** (cantaria, letreiro "HOTEL" no telhado, marquise bordô com lâmpadas, três bandeiras que tremulam, porteiro, tapete vermelho), **Avenue Creative** (agência de vidro e aço, faixa de blocos coloridos, vitrine com instalação geométrica), **clínica** (branca, janelas de vidro fosco, cruz azul que brilha à noite, "CLINIC", rampa) e o **prédio de apartamentos** (tijolo, escada de incêndio, escadinha de entrada, porta 12 e a placa "FOR RENT" balançando) —, sobrados de tijolo no lugar das casas, prédios do fundo mais altos (`montarFundos(largura, true)`), árvores verdes com grade e bancas de jornal na calçada. Moradores: os 4 figurantes novos diante das fachadas, Oliver, Grace, Marcus e Theo na calçada. Lojas com cor, botão ("Entrar no hotel", "Visitar o apartamento"…) e voz por hora em `lojas.ts`; `doLugar` dá "da Entrevista de emprego", "da Consulta médica", "do Apartamento".
- **Lote do fim** (`loteDoInicio`): no bairro atual, o próximo bairro **em obra** (lona "EM BREVE B2") ou, com `proximoNivel.liberado && !emBreve` (`podeMudar`), **aberto** — o portal do bairro (pilares de tijolo com lampiões, placa verde "MAPLE AVENUE", bandeirolas, a avenida em perspectiva) com o caminhão de mudança "Maple Movers"; revisitando um bairro anterior (`nivel.atual = false`), a **esquina** de volta ao bairro atual (o portal sem caminhão), com o cartão "Seu bairro atual" e o link "Voltar para a Maple Avenue". As lojas do bairro revisitado abrem as histórias normalmente.
- **Convite** (`montarConvite`): quando dá para mudar, o terceiro cartão do balcão vira a placa verde "A Maple Avenue abriu!" (bandeirolas, caminhão, o texto do que muda e o botão mostarda **"Mudar para a Maple Avenue"**); no celular e no tablet ele sobe para o topo do balcão, e a câmera da rua começa no portal. Tocar no portal mostra o mesmo convite no cartão da loja.
- **Mudança** (`ligarTelaInicial` com `avancar`/`aoMudar`): um clique só (os botões ficam ocupados, "Chamando o caminhão…") → `POST /api/nivel/avancar`. No 200, `tocarMudanca` cobre a tela (`role="status"`, o resto `inert`): a rua antiga gira para fora e a avenida entra (a câmera "vira a esquina", `rotateY` com perspectiva), o caminhão atravessa a pista, a placa verde do bairro novo cai balançando e o título "Maple Avenue" aparece sobre uma placa translúcida; 3,2 s depois a página recarrega em `/`. Com `prefers-reduced-motion`, só um fade de 1,2 s com o título. No 409 (ou sem rede), os botões voltam e a mensagem da API aparece ao lado do botão (`role="alert"`) e no aviso flutuante.


### Maple Heights (entrega 18, B2)

Com o B2 ([ADR 019](../decisoes/019-b2-maple-heights.md)) entra o terceiro bairro, a **Maple Heights**, pelo mesmo caminho do B1: um estilo de rua, fachadas, lojas e interiores, sem mexer no resto.

- **Estilo `heights`** (`estiloDoNivel`, agora em `rua/composicao.ts` e reexportado por `inicio.ts`: B1 → `avenida`, B2 → `heights`): o bairro alto e moderno. O fundo (`montarFundos(largura, 'heights')`) troca os prédios por **torres de vidro** estreitas (janelas em faixas, antenas ou topos em ponta) com vãos largos entre elas, e a serra distante pela **vista da baía**: a encosta desce até a água (`.agua`), com duas pontes pênseis e a cidade baixa (`.cidade-baixa`) na outra margem — tudo silhueta na cor do distante da hora (`rua.css` pinta também os `rect` da camada distante). As casas viram **casas modernas** (`residencia`: concreto claro, um lado de ripas de madeira, varanda de vidro, telhado reto) e a calçada ganha **árvores novas em canteiros** e **bicicletários** (`arvoreNova`, `bicicletario`).
- **Fachadas** (`heights.ts`): a **redação da Heights Gazette** (cantaria creme, janelas industriais com mesas acesas à noite, letreiro "HEIGHTS / Gazette" no telhado, faixa de notícias "LATEST: BRIDGE CLOSED" que brilha à noite, a rotativa na vitrine, porta verde com "GAZETTE" e os pacotes de jornal), o **salão da associação** (frontão com óculo, ripas amarelas, bandeirolas, placa "RESIDENTS' HALL", janelas em arco, quadro de avisos com "VOTE", porta verde, rampa e floreira), o **prédio de escritórios de vidro** ("HEIGHTS HUB": fachada-cortina azul com montantes, salas acesas com monitores e gente, saguão de vidro com portas que deslizam) e o **cineclube** (fachada vinho art déco, placa vertical "CINE" com lâmpadas, **marquise de letras** "TONIGHT / THE LETTER" com lâmpadas que piscam em ondas — `.lampadas`, paradas com `prefers-reduced-motion` —, cartazes e portas vermelhas). As letras da marquise são redesenhadas por cima da luz da noite, para continuarem legíveis. O letreiro do jornal e a torre ficam baixos o bastante para não passar por trás da saudação, no celular e no desktop.
- **Moradores parados** (até a entrega 19, que trocou isso pelo elenco exclusivo — ver a seção seguinte): os 4 figurantes novos (Nora, Mr. Okafor, Kenji, Ruby) ficavam parados diante das fachadas; Mrs. Carter, Oliver, Priya e Theo na calçada. Ninguém anda. `moradoresDaRua` agora prefere, para a loja, quem **não** é vizinho fixo do bairro: a API manda o elenco da associação como `lia, presidente, chefe`, e sem isso a Mrs. Carter (vizinha) ficaria na porta do salão no lugar do Mr. Okafor.
- **Lojas, saudação e relógio:** cor, botão ("Entrar na redação", "Entrar no salão", "Entrar no escritório", "Entrar no cineclube") e voz por hora em `lojas.ts`; `doLugar` dá "da Redação do jornal" e "da Associação de moradores". A saudação da Heights ("Lá de cima dá pra ver a ponte inteira", "A baía brilha lá embaixo"…) e o relógio "Maple Heights · B2 · 7h40".
- **Lote do fim:** no B2 o `proximoNivel` é o C1 **em breve** — a obra com a lona "EM BREVE C1" (o cartão do balcão diz "Maple Park"). No B1 concluído, o lote `aberto` e o portal levam à Maple Heights pelo mesmo mecanismo do B1.
- **Convite e mudança:** o texto do convite diz o que muda no bairro novo (`NOVIDADES_DO_BAIRRO` por código: no B2, "narração em inglês, a tradução só no resumo e conversas de opinião, trabalho e notícias"). A mudança animada já servia: a placa verde mostra o nome do bairro novo; agora a rua que sai é a do bairro antigo e a que entra é a do novo (`montarMudanca(nivel, reduzido, estiloAntigo)` com `montarFundos` no estilo de cada um; a classe `mudanca-heights` marca o bairro novo).

Testes (Vitest, entrega 18): `cliente.test.ts` (a história do B2 com os campos novos da ajuda e `ajudaCompleta`, em `api/ajuda.ts`, tratando os ausentes como falsos); `composicao.test.ts` (`estiloDoNivel`, as 4 fachadas, letras de no mínimo 20 unidades também nas luzes, porta que abre, casas modernas, obra do C1, a vista da baía só na Heights, árvores novas e bicicletários, figurantes diante das fachadas com a Mrs. Carter na casa); `inicio.test.ts` (estilo, fachadas, relógio, saudação, seletor com três bairros, obra do C1 "Maple Park", lojas do B2, convite e portal da Heights com o B1 concluído e a mudança com a placa e as torres da Heights).

A conferência visual da entrega 18 usou API (porta 5194, banco `IdiomaVerificacao18f`) e Vite (porta 5192, config temporária fora do repositório) próprios, com uma conta com o A2 e o B1 concluídos por inserção direta de tentativas: a mudança B1 → B2 pelo convite, a Maple Heights de dia e à noite, os 4 interiores, uma história do jornal inteira até o resumo e o resumo com a conversa traduzida, em 390×844 e 1366×800 (a janela do navegador não encolhe, então as larguras foram simuladas com `iframe`). Ajustes que saíram dela: o letreiro da Gazette e a torre de escritórios passavam por trás da saudação (foram rebaixados), as letras da marquise sumiam sob a luz da noite (redesenhadas por cima), o logo do "HEIGHTS HUB" cobria a primeira letra, a Mrs. Carter aparecia na porta do salão (preferência pelo figurante), as pilhas de jornal flutuavam na parede da redação, os carimbos "NA CAPA" e "VOTADO" encostavam no nome da loja (viraram "CAPA" e "VOTO") e a conversa traduzida em duas colunas se lia em zigue-zague (uma coluna só).

Testes (Vitest, entrega 17): `cliente.test.ts` (`obterInicio` com `?nivel=` e o 403, `avancarNivel` no 200, no 409 com o `detail`, sem rede e no 401, histórias com 403); `inicio.test.ts` (pílula sem menu com um bairro, seletor com A2/B1 e `aria-current`, abrir e fechar o menu, A2 revisitado com a esquina e as lojas abrindo, o estilo da avenida, lojas do B1, `podeMudar`, o convite e o portal, a mudança com `fetch` falso — clique único, sobreposição, recarga só depois da animação, movimento reduzido — e o 409 devolvendo o botão com a mensagem); `composicao.test.ts` (as 4 fachadas, as letras de no mínimo 20 unidades, sobrados, lote aberto/esquina/obra, árvores verdes e bancas, figurantes diante das fachadas).

### Elenco exclusivo na rua e no palco (entrega 19)

Com o elenco exclusivo por lugar ([ADR 020](../decisoes/020-elenco-exclusivo-por-lugar.md)):

- **Rua da Avenue e da Heights:** `moradoresDaRua` não põe mais vizinhos fixos nesses bairros (eram todos personagens do A2, de outros lugares). Diante de cada loja ficam **os dois personagens do lugar** (o elenco que a API manda, sem a Lia), parados, nas frações 0,24 e 0,76 da fachada — Walter e Sofia no hotel, Chloe e Mr. Hayes na agência, Dr. Bennett e Dana na clínica, Leo e Mr. Russo no prédio, Sam e Nora na redação, Mrs. Kim e Mr. Okafor no salão, Ava e Kenji no escritório, Zoe e Ruby no cineclube. Ninguém anda. A Maple Street (A2) continua igual: o figurante diante de cada loja e Oliver, Grace e Theo diante das casas.
- **Cumprimentos** próprios dos 8 novos em `FALAS` (`moradores.ts`): "Been to Lisbon?" (Walter), "You'll be fine!" (Chloe), "Next patient!" (Dr. Bennett), "Guitar time!" (Leo), "Breaking news!" (Sam), "I'm not convinced!" (Mrs. Kim), "Check the numbers!" (Ava), "Trust me, a classic!" (Zoe)…
- **Textos das lojas** (`lojas.ts`) da Avenue e da Heights citam o elenco novo (ex.: "o Walter conta histórias de viagem para quem espera o check-in", "O Sam, o estagiário, entregou a primeira matéria…"). Na apresentação, o Theo deixou de ser descrito como "estagiário" (agora é o Sam): "neto da Grace, pergunta tudo".
- **Palco pelo elenco da história** (`historia/elenco.ts`, `elencoDaHistoria`, aplicado no construtor da `TelaDaHistoria`): se um `falante` da história não está entre os participantes do tema (uma história guardada antes da troca, ex. gerada no hotel com a Grace), ele entra como convidado — nome da ficha do kit, não protagonista, logo depois da protagonista — e quem não fala nessa história sai do palco. A história continua jogável (próxima, reserva ou Histórico) sem um quarto ator; com todos os falantes no elenco, nada muda. Os interiores continuam certos: o personagem novo fica no meio e o figurante na ponta, junto do balcão.

Testes (Vitest, entrega 19): `fichas.test.ts` (28 fichas, nomes e camadas dos 8 novos), `composicao.test.ts` (na Avenue e na Heights só o elenco de cada lugar, dois por fachada, dentro dela, com cumprimento próprio) e `elenco.test.ts` (convidado do kit, participante calado fora do palco, história sem mudança quando o elenco bate).

### Dois protagonistas (entrega 20, a fazer no front)

O backend da entrega 20 ([ADR 021](../decisoes/021-dois-protagonistas.md)) já serve o protagonista da conta: `GET /api/inicio` traz `usuario.protagonista`, `usuario.escolheuProtagonista` e `protagonistas`; `PUT /api/conta/protagonista` escolhe ou troca; a `HistoriaDto` traz `protagonista` e `personagens` com um protagonista só (contrato no [plano](../planos/2026-12-09-entrega-20-dois-protagonistas.md)). Ficam para o front (tarefas 10–15 do plano): a ficha do Noah, a tela "Quem vai se mudar para a Maple Street?" depois do cadastro, "Trocar de protagonista" no menu da conta, a rua, o palco, o resumo e os textos pelo protagonista (sem "Lia" fixo) e a apresentação com os dois.

### Histórico (`historico.html`)

"Seus passeios": topo sobre o papel (marca, hora, atalho "Rua", conta com "Seus passeios" em `aria-current`), o "caderninho" com o placar (histórias, % de acerto somando acertos e interações, XP ganho) e as jogadas de todos os temas, da mais recente para a mais antiga, agrupadas por dia (`rotuloDoDia`: "Hoje", "Ontem", "sáb, 7 nov" ou "07/11/2025", no fuso `America/Sao_Paulo`). Cada jogada: miniatura da fachada, título, "{tema} · 9h05", a etiqueta do degrau na cor da loja ("DEGRAU 2 | Escolher", entrega 15), bolinhas de acerto/erro (`role="img"`, "3 de 4 certas"), nota, XP e **Jogar de novo** (`historia.html?id=<id>`). Sem jogadas, um convite para escolher uma loja na rua.

### Apresentação (`bem-vindo.html`)

A rua viva (decorativa, com as lojas do A2 — seis desde a entrega 16 (`TEMAS_DA_VITRINE`) —, a obra e os vizinhos) ocupa a primeira tela, com "Inglês se aprende *de conversa em conversa.*", **Criar conta** (`/entrar.html?modo=cadastro`) e **Já moro aqui · Entrar** (`?modo=entrar`); "Como a rua funciona" em três passos ilustrados; "Quem você vai encontrar" (rostos do kit); o convite "Tem uma casa vaga *com o seu nome.*". Quem já tem sessão vai direto para a rua.

### Entrar / criar conta (`entrar.html`)

O céu e os prédios da hora, a calçada e, no desktop, a frase ("A porta tá encostada. *É só dizer quem é.*" / "Bem-vindo à vizinhança. *A chave é sua.*") e a Lia de pé na calçada, acenando. A ficha (sempre papel claro, contraste fixo) tem as abas Entrar/Criar conta (`role="tablist"`; setas, Home e End trocam a aba e o `?modo=`), um formulário por aba e o selo "MAPLE ST. correio". O comportamento é o da entrega 13:

- Cada aba é um `<form novalidate>`: **Nome de usuário** (`autocomplete="username"`) e **Senha** (`new-password`/`current-password`) com o botão de mostrar/ocultar (`aria-pressed`); no entrar, **Manter conectado neste aparelho** (vai como `lembrar`).
- **Regras** (as mesmas da API), em `MENSAGENS`: nome de 3 a 20 caracteres (letras sem acento, números, `.`, `_`, `-`), senha de 8 a 100. No entrar só se exige o campo preenchido.
- **Quando valida:** ao sair do campo (se algo foi digitado) e ao enviar; enquanto digita, só atualiza um erro já exibido. No cadastro, a dica da senha ganha um ✓ verde ao chegar a 8 caracteres.
- **Erros:** o do campo abaixo dele (`aria-invalid` + `aria-describedby`); os gerais no aviso `role="alert"` do formulário. 400 → cada mensagem no seu campo (chaves comparadas sem caixa); 401, 409 e 423 → o `detail` no aviso; falha de rede → mensagem padrão. Foco no primeiro campo errado; no 409 volta ao nome (selecionado); no 401/423 a senha é limpa e recebe o foco.
- **Carregando:** "Abrindo a porta…" / "Pintando seu nome na caixa…" (`aria-busy`, `aria-disabled` — não `disabled`, para não perder o foco); um segundo envio é ignorado. Com sucesso, vai para `/`.

`ligarTelaDeEntrada` recebe `criarConta`, `entrar` e `aoConcluir` por parâmetro, o que permite testá-la com dublês.

### Proteção das páginas do app

`index.html`, `historia.html` e `historico.html` chamam `exigirSessao()` (`GET /api/sessao`) junto com a busca dos dados. Um **401** em qualquer rota protegida (`chamar()` no `cliente.ts`) manda para `/bem-vindo.html` (`irPara`, com `location.replace`) e rejeita com `SemSessaoErro`, que as páginas ignoram. As páginas públicas usam `consultarSessao()`, que não redireciona: quem já tem sessão vai direto para `/`. O 401 de `POST /api/sessao` (senha errada) é erro do formulário.

### Sair

No menu da conta (rua e histórico): abre no botão da inicial (`aria-expanded`/`aria-controls`), fecha com Esc (devolvendo o foco) ou clique fora; **Sair** chama `DELETE /api/sessao` uma vez só ("Saindo…") e vai para `/bem-vindo.html` (mesmo se a chamada falhar).

### História e resumo (`historia.html`)

O palco é o interior da loja do tema (café, bistrô, farmácia, estúdio; loja genérica para um tema futuro), com a janela mostrando o céu da hora e as luminárias acesas no fim de tarde e à noite; falas em balões com karaokê, interações como balões de fala com carimbo "certo!"/"quase!", bandeja verde/vermelha e "Devagar". O resumo "Conta fechada!" é um cupom da loja com as interações certas e a revisar, o XP do servidor, o cartão fidelidade de grãos (XP total da conta) e "Pra levar no bolso". Detalhes em [historia.md](historia.md).

## Páginas de erro

Se a API falhar, a rua e o histórico mostram a página `.erro-pagina` (`telas/erro.ts`: marca, título, mensagem escapada e "Tentar de novo"); a história mostra a mesma `.erro-pagina` com o lote em obra, "Esta loja não abriu", a mensagem e "Voltar pra rua".
