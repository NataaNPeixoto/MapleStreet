# Camada de API (`Idioma.Api`)

Expõe os casos de uso por HTTP e monta a aplicação.

## Endpoints

Desde a entrega 13 ([ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)), **toda rota exige sessão** (cookie `idioma.sessao`), menos `POST /api/contas`, `POST /api/sessao` e `DELETE /api/sessao`. Sem sessão (ou com um cookie inválido), a resposta é **`401` sem corpo e sem redirecionar** — nunca para uma página de login; o front decide para onde ir. O usuário de cada rota é o da sessão (`IUsuarioAtual`, abaixo).

| Método e rota | Caso de uso | Resposta |
|---|---|---|
| `POST /api/contas` | `CriarConta` | Corpo `{ "nomeDeUsuario", "senha" }`. `201` com `{ "nome" }` (`SessaoDto`, `Location: /api/sessao`) e a sessão já aberta (cookie de sessão do navegador); `400` ValidationProblem (`title: "Dados inválidos."`) com `errors.nomeDeUsuario` e/ou `errors.senha` em português; `409` ProblemDetails `detail: "Esse nome de usuário já está em uso."` (sem diferenciar maiúsculas). A primeira conta herda o usuário 1 (o progresso anterior às contas) |
| `POST /api/sessao` | `Entrar` | Corpo `{ "nomeDeUsuario", "senha", "lembrar" }`. `200` com `{ "nome" }` (o nome como foi cadastrado) e o cookie — persistente por 30 dias com `lembrar: true`, senão de sessão do navegador; `401` ProblemDetails `detail: "Usuário ou senha incorretos."` (também para nome inexistente ou campos vazios); `423` ProblemDetails `detail: "Muitas tentativas. Tente de novo em alguns minutos."` (5 senhas erradas seguidas bloqueiam por 5 minutos, mesmo com a senha certa depois) |
| `GET /api/sessao` | — | `200` com `{ "nome" }` da sessão aberta; `401` sem sessão |
| `DELETE /api/sessao` | — (`IServicoDeContas.Sair`) | `204`, apaga o cookie; também `204` sem sessão |
| `GET /api/inicio[?nivel=CODIGO]` | `ObterInicio` | `200` com `InicioDto`; `404` se o usuário atual não existir, não tiver nível atual ou o código não existir; `403` se `nivel` for um nível ainda não alcançado (desde a entrega 17: sem `nivel`, o atual; com `nivel`, o atual ou um anterior — ver abaixo). Desde 2026-12-05, cada tema e o `continuar` trazem `preparandoHistoria`: sem história gerada pronta e com a reserva preparando uma (na fila, gerando ou esperando nova tentativa — ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)) |
| `PUT /api/conta/protagonista` | `EscolherProtagonista` | Desde a entrega 20 ([ADR 021](../decisoes/021-dois-protagonistas.md)), `ContaController`. Corpo `{ "codigo": "noah" }`. `204` sem corpo (protagonista gravado e pendência tirada; escolher o mesmo também vale); `400` ProblemDetails (`title: "Protagonista inválido."`, `detail: "'x' não é um protagonista; escolha lia ou noah."`) com código vazio, inexistente ou de quem não é protagonista; `404` se o usuário da sessão não existir; `401` sem sessão. Ao trocar, descarta as geradas prontas do outro protagonista e pede a reserva dos lugares do nível atual. O progresso não muda |
| `POST /api/nivel/avancar` | `AvancarNivel` | Desde a entrega 17 ([ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md)). Sem corpo. `200` com `{ "codigo", "nome", "bairro" }` (`NivelAvancadoDto`) e a reserva dos lugares do nível novo pedida; `409` ProblemDetails com `detail` "Conclua todos os lugares do nível atual para avançar." ou "Não há próximo nível disponível ainda."; `404` se o usuário não tiver nível |
| `GET /api/temas/{codigo}/proxima-historia` | `ObterProximaHistoria` | `200` com `HistoriaDto` do **degrau em jogo** (desde a entrega 15: o atual ou, com o lugar concluído, o último — ver [ADR 017](../decisoes/017-degraus-dentro-dos-lugares.md)): a gerada `Pronta` mais antiga do usuário nesse degrau, se houver — ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md) —, senão a história-base do degrau; traz `degrau` (`{ ordem, nome }`) e `tema.totalDeDegraus`; `404` se o tema não existir ou o degrau em jogo não tiver nenhuma história pronta. Desde 2026-12-05, traz `jaJogada` (o usuário já terminou esta história) e `novaEmPreparo` (a reserva está preparando uma nova para o tema); já jogada e sem nada em preparo, **enfileira a reposição do tema** nessa chamada (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)) |
| `GET /api/historias/{id}` | `ObterHistoria` | `200` com `HistoriaDto`; `404` se a história não existir ou pertencer a outro usuário |
| `POST /api/historias/{id}/tentativas` | `RegistrarTentativa` | `200` com `ResultadoDaTentativaDto`; `400` se as respostas não cobrirem exatamente as interações da história ou alguma resposta for inválida para o seu passo; `404` se a história não existir ou pertencer a outro usuário. Desde a entrega 07, também enfileira a reposição da reserva do tema jogado (`IFilaDeReserva.Enfileirar`), em segundo plano — a resposta não espera por isso (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)) |
| `GET /api/historico` | `ObterHistorico` | `200` com `HistoricoDto` (sempre; sem tentativas, `temas` vem vazio); desde a entrega 15, cada jogada traz o `degrau` (`{ ordem, nome }`) |
| `POST /api/audios` | `PrepararAudio` | `200` com `AudioPreparadoDto`; `400` se o texto estiver vazio/>300 caracteres ou o personagem não tiver voz; `503` se a voz ainda não estiver pronta (modelo baixando ou carregando) |
| `GET /api/audios/{hash}` | `ObterArquivoDeAudio` | `200` com o WAV (`audio/wav`, aceita `Range`/`206`, `Cache-Control: public, max-age=31536000, immutable`); `404` se o hash for inválido ou o áudio não existir |
| `POST /api/temas/{codigo}/historias` | `GerarHistoria` | Gera para o degrau em jogo do usuário no tema (desde a entrega 15). `201` com `ResultadoDaGeracaoDto` e `Location: /api/historias/{id}` se uma das até 3 tentativas aprovar; `422` com o mesmo DTO (`sucesso: false`) se as 3 reprovarem; `404` se o tema não existir; `503` se o Gemini estiver indisponível |

Exemplo de resposta de `/api/inicio`:

```json
{
  "usuario": { "nome": "Natan" },
  "nivel": { "codigo": "A2", "nome": "Básico", "temasConcluidos": 0, "totalDeTemas": 4 },
  "xpTotal": 20,
  "palavrasParaReforcar": 2,
  "continuar": {
    "codigoDoTema": "cafe",
    "nomeDoTema": "Café",
    "tituloDaHistoria": "O primeiro café na Maple Street",
    "personagens": [
      { "codigo": "lia", "nome": "Lia" },
      { "codigo": "marcus", "nome": "Marcus" }
    ],
    "preparandoHistoria": true,
    "degrau": { "ordem": 2, "nome": "Escolher" }
  },
  "temas": [
    {
      "codigo": "cafe", "nome": "Café", "descricao": "Pedidos rápidos e conversa no café da esquina da Maple Street.",
      "concluido": false, "temHistoria": true,
      "personagens": [
        { "codigo": "lia", "nome": "Lia" },
        { "codigo": "marcus", "nome": "Marcus" }
      ],
      "preparandoHistoria": true,
      "degraus": [
        { "ordem": 1, "nome": "Pedir", "historiasConcluidas": 3, "minimoDeHistorias": 2, "acertoMedio": 0.9167, "acertoMinimo": 0.8, "concluido": true, "atual": false, "bloqueado": false },
        { "ordem": 2, "nome": "Escolher", "historiasConcluidas": 0, "minimoDeHistorias": 2, "acertoMedio": null, "acertoMinimo": 0.8, "concluido": false, "atual": true, "bloqueado": false },
        { "ordem": 3, "nome": "Resolver", "historiasConcluidas": 0, "minimoDeHistorias": 2, "acertoMedio": null, "acertoMinimo": 0.8, "concluido": false, "atual": false, "bloqueado": true }
      ],
      "degrauAtual": 2
    }
  ],
  "proximoNivel": { "codigo": "B1", "nome": "Intermediário", "liberado": false }
}
```

**Degraus (desde a entrega 15, ver [ADR 017](../decisoes/017-degraus-dentro-dos-lugares.md)):** cada tema traz `degraus` (na ordem; `atual` = o primeiro não concluído, no máximo um; `bloqueado` = depois do atual e não concluído; `historiasConcluidas`/`acertoMedio` = histórias distintas jogadas no degrau e a média da última tentativa de cada uma, `null` sem tentativas) e `degrauAtual` (a `ordem` do atual; `null` com o lugar concluído). `concluido` do tema é o **lugar** concluído (os 3 degraus). Os campos `minimoDeHistorias`, `acertoMinimo`, `historiasConcluidas` e `acertoMedio` **saíram do tema** (agora por degrau); para "1/2 · 85%", o front usa `degraus.find(d => d.atual)`. `continuar.degrau` é o degrau em jogo do tema sugerido.

**Níveis (desde a entrega 17, ver [ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md)):** a resposta ganhou campos (nada saiu):

```json
{
  "nivel": {
    "codigo": "B1", "nome": "Intermediário", "temasConcluidos": 0, "totalDeTemas": 4,
    "bairro": "Maple Avenue", "atual": true,
    "ajuda": { "perguntasEmIngles": true, "traducaoEscondida": true, "devagarSoDepoisDeOuvir": false, "escutaFraseInteira": true }
  },
  "nivelAtual": "B1",
  "niveis": [
    { "codigo": "A2", "nome": "Básico", "bairro": "Maple Street", "atual": false, "concluido": true },
    { "codigo": "B1", "nome": "Intermediário", "bairro": "Maple Avenue", "atual": true, "concluido": false }
  ],
  "proximoNivel": { "codigo": "B2", "nome": "Intermediário superior", "liberado": false, "bairro": "Maple Heights", "emBreve": true }
}
```

`nivel` é o nível **exibido** (`atual` diz se é o nível atual do usuário); `temas` e `continuar` são dele. `nivelAtual` é o código do nível atual; `niveis` é o seletor de bairro (o atual e os anteriores com lugares). `proximoNivel` é sempre relativo ao nível atual: `liberado` = lugares do nível atual todos concluídos, `emBreve` = o seguinte ainda não tem lugares; o front oferece "entrar" (`POST /api/nivel/avancar`) com `liberado && !emBreve`. `xpTotal` e `palavrasParaReforcar` são da conta inteira. `HistoriaDto` (próxima história e pelo id) ganhou `nivel` (`{ codigo, nome, bairro }`) e `ajuda` — do nível **da história**. Um lugar de nível ainda não alcançado responde **`403`** em `proxima-historia`, `GET /api/historias/{id}`, `POST .../tentativas` e `POST /api/temas/{codigo}/historias`.

| Campo de `ajuda` | A2 | B1 | B2 | Verdadeiro |
|---|---|---|---|---|
| `perguntasEmIngles` | ✗ | ✓ | ✓ | perguntas, opções da compreensão e dicas em inglês (o texto já vem na língua certa) |
| `traducaoEscondida` | ✗ | ✓ | ✓ | tradução atrás de um botão "ver tradução" (falso: ao tocar) |
| `traducaoSoNoResumo` | ✗ | ✗ | ✓ | desde a entrega 18: nenhuma tradução na história, nem o botão; o resumo mostra as falas traduzidas. Vale sobre `traducaoEscondida` |
| `devagarSoDepoisDeOuvir` | ✗ | ✗ | ✓ | "Devagar" só depois de ouvir a fala uma vez |
| `escutaFraseInteira` | ✗ | ✓ | ✓ | escuta da frase inteira (falso: 2–5 palavras) |
| `escutaFalaInteira` | ✗ | ✗ | ✓ | desde a entrega 18: a escuta repete uma fala inteira (1 ou 2 frases). Vale sobre `escutaFraseInteira` |
| `narracaoEmIngles` | ✗ | ✗ | ✓ | desde a entrega 18: a narração vem em inglês (`lang="en"`) |

Os campos do B2 se somam aos do B1 ([ADR 019](../decisoes/019-b2-maple-heights.md)): um front que só conheça os do B1 continua correto no B2.

`continuar` vem `null` quando não há nenhum tema com história ainda não concluído. `proximoNivel` (desde a entrega 08) vem `null` só no último nível; `liberado` fica verdadeiro quando todos os lugares do nível atual estão concluídos — desde a entrega 18, o "em breve" é o C1 (Maple Park, sem lugares), próximo nível do B2; no A2 e no B1 o seguinte já tem lugares (ver [front.md](front.md)). No B2, `POST /api/nivel/avancar` responde `409` "Não há próximo nível disponível ainda.".

Exemplo de corpo de `POST /api/historias/1/tentativas` e da resposta (os índices são os passos de interação da história-base do café — compreensão, sua vez, escuta e completar, na ordem em que aparecem no roteiro):

```json
// corpo (NovaTentativaDto): uma RespostaEnviadaDto por passo de interação da história
{
  "iniciadaEm": "2026-11-07T12:00:00Z",
  "respostas": [
    { "indiceDoPasso": 4, "opcao": 0, "texto": null },
    { "indiceDoPasso": 6, "opcao": 1, "texto": null },
    { "indiceDoPasso": 8, "opcao": 1, "texto": null },
    { "indiceDoPasso": 11, "opcao": null, "texto": "is" }
  ]
}
```

```json
// resposta 200 (ResultadoDaTentativaDto): a resposta do passo 6 (sua vez) errou e a do 11 (completar, "is" não é aceita) também
{
  "acertos": 2, "totalDeInteracoes": 4, "xpGanho": 20, "termosErrados": ["recommend", "here you are"],
  "degrauConcluido": null, "proximoDegrau": null, "lugarConcluido": false
}
```

Desde a entrega 15: `degrauConcluido` (`{ ordem, nome }`) vem preenchido só na tentativa que concluiu o degrau da história (não estava concluído antes e está depois); `proximoDegrau`, o seguinte (nulo se não concluiu degrau ou se era o último); `lugarConcluido`, verdadeiro só na tentativa que conclui o último degrau que faltava no lugar. Ex.: a 2ª história boa do degrau 1 do café devolve `"degrauConcluido": { "ordem": 1, "nome": "Pedir" }, "proximoDegrau": { "ordem": 2, "nome": "Escolher" }, "lugarConcluido": false`.

Exemplo de resposta de `GET /api/historico`:

```json
{
  "temas": [
    {
      "codigo": "cafe", "nome": "Café",
      "historias": [
        { "historiaId": 1, "titulo": "O primeiro café na Maple Street", "concluidaEm": "2026-11-07T14:58:12Z",
          "acertos": 2, "totalDeInteracoes": 3, "xpGanho": 20, "degrau": { "ordem": 1, "nome": "Pedir" } }
      ]
    }
  ]
}
```

`concluidaEm` sempre vem em UTC, com `Z` no final (ver [aplicacao.md](aplicacao.md)); o front formata essa data no fuso `America/Sao_Paulo` (ver [front.md](front.md)).

Exemplo de corpo de `POST /api/audios` e da resposta (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [infraestrutura.md](infraestrutura.md)):

```json
// corpo (PedidoDeAudioDto)
{ "texto": "Hi! I'm Lia. I just moved here.", "personagem": "lia", "lento": false }
```

```json
// resposta 200 (AudioPreparadoDto): fonemas em IPA (fonemizador Misaki), início/fim em segundos
{
  "hash": "9f2b7a1c...64 caracteres hex",
  "duracao": 2.02,
  "fonemas": [
    { "simbolo": "h", "inicio": 0.0, "fim": 0.08 },
    { "simbolo": "aɪ", "inicio": 0.08, "fim": 0.22 }
  ]
}
```

O WAV correspondente fica em `GET /api/audios/9f2b7a1c.../` — mesmo hash da resposta acima. Uma segunda chamada com o mesmo texto, personagem e velocidade devolve do cache, sem gerar de novo.

`GET /api/historias/{id}` devolve o mesmo formato de `/api/temas/{codigo}/proxima-historia`, pelo id em vez do tema — é o endpoint que o Histórico usa para reabrir uma história já jogada. Por ele, `jaJogada` e `novaEmPreparo` vêm sempre `false` (rejogar pelo Histórico é escolha explícita, sem aviso).

Exemplo de resposta de `/api/temas/cafe/proxima-historia` (resumida):

```json
{
  "id": 1,
  "titulo": "O primeiro café na Maple Street",
  "tema": { "codigo": "cafe", "nome": "Café", "totalDeDegraus": 3 },
  "degrau": { "ordem": 1, "nome": "Pedir" },
  "personagens": [
    { "codigo": "lia", "nome": "Lia", "protagonista": true },
    { "codigo": "marcus", "nome": "Marcus", "protagonista": false }
  ],
  "conteudo": {
    "titulo": "A first coffee on Maple Street",
    "tituloPt": "O primeiro café na Maple Street",
    "situacao": "perguntar uma recomendação",
    "passos": [
      { "tipo": "narracao", "texto": "Lia acabou de se mudar para a Maple Street..." },
      { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [ { "en": "Good morning!", "pt": "Bom dia!" } ] }
    ],
    "vocabulario": [ { "en": "neighborhood", "pt": "bairro", "reforco": false } ]
  },
  "jaJogada": true,
  "novaEmPreparo": true
}
```

Exemplo de `POST /api/temas/cafe/historias` (sem corpo; síncrono, pode levar mais de um minuto — gatilho manual até a entrega 07, ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)):

```json
// resposta 201 (ResultadoDaGeracaoDto), com Location: /api/historias/7
{ "sucesso": true, "historiaId": 7, "tentativas": 1, "erros": [] }
```

```json
// resposta 422: as 3 tentativas reprovaram (resultado.sucesso = false); a próxima história do tema continua sendo a base
{
  "sucesso": false, "historiaId": null, "tentativas": 3,
  "erros": [
    "Tentativa 1: JSON inválido: ...",
    "Tentativa 2: Passo 3: a história tem 2 interações; precisa de exatamente 4 interações, uma de cada tipo.",
    "Tentativa 3: Revisor: a tradução de \"here you are\" em \"pt\" está errada."
  ]
}
```

```json
// resposta 503 (ProblemDetails): o Gemini não respondeu (sem chave, cota, erro HTTP ou tempo esgotado)
{ "title": "A geração de histórias está indisponível agora.", "status": 503, "detail": "O Gemini respondeu 402: Your prepayment credits are depleted." }
```

Em desenvolvimento, o documento OpenAPI fica em `http://localhost:5100/openapi/v1.json`.

### Dois protagonistas (entrega 20, [ADR 021](../decisoes/021-dois-protagonistas.md))

- `GET /api/inicio`: `usuario` ganhou `protagonista` (`{ codigo, nome }`, o da conta — a Lia se nunca escolheu) e `escolheuProtagonista` (`false` só numa conta criada a partir da entrega 20 que ainda não escolheu: o front mostra "Quem vai se mudar para a Maple Street?"); entrou `protagonistas` (`[{ codigo, nome }]`, as opções, por id: Lia e Noah). Os `personagens` de cada tema e do `continuar` trazem o protagonista **da conta** e o elenco do lugar — nunca os dois protagonistas.
- `HistoriaDto` (próxima história e por id): ganhou `protagonista` (`{ codigo, nome }`, o **desta** história); `personagens` traz só ele entre os protagonistas. A próxima história vem na versão do protagonista da conta (a base 2001 é o café do Noah); pelo id, a versão jogada. `jaJogada` vale também quando a outra versão da mesma história-base foi jogada.
- `POST /api/audios` com `personagem: "noah"` usa a voz misturada `am_fenrir+am_puck`.
- Testes: `ProtagonistaApiTestes` — conta nova sem escolha e com a Lia; o fluxo da spec (escolhe o Noah, recebe e joga a 2001, troca para a Lia sem perder XP nem o degrau, recebe a 1 como já jogada, jogar a 1 não soma uma segunda história no degrau, o Histórico reabre a 2001 com o Noah); a troca descarta a reserva da Lia e repõe os 6 lugares do A2; `400` para `marcus`, `ninguem`, vazio e nulo; `401` sem sessão; escolher a Lia tira a pendência; a voz do Noah.

## Inicialização (`Program.cs`)

1. Registra controllers, OpenAPI, Aplicação e Infraestrutura (que inclui o Identity, ver [infraestrutura.md](infraestrutura.md)).
2. Registra a sessão ([ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)): `AddHttpContextAccessor`; `AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies()` (só o cookie da aplicação é usado, sem login externo nem 2FA, mas os quatro esquemas do Identity ficam registrados: quando o carimbo de segurança não confere — cookie de outro banco, senha trocada — o Identity também encerra os cookies externo e de 2FA, e sem eles a API respondia `500` em toda rota em vez de `401`); `ConfigureApplicationCookie` com nome `idioma.sessao`, `HttpOnly`, `SameSite=Strict`, `SecurePolicy = SameAsRequest` (o app roda em HTTP no computador e pela rede local; com HTTPS o cookie sai `Secure`), `ExpireTimeSpan` de 30 dias com expiração deslizante e os eventos `OnRedirectToLogin`/`OnRedirectToAccessDenied` trocados por `401`/`403` sem redirecionar; `AddAuthorization`; e o usuário atual (`UsuarioDaSessao`, *scoped*).
3. Prepara o banco (`PrepararBanco`): aplica migrations se `Banco:AplicarMigracoesAoIniciar` for `true`.
4. Em desenvolvimento, publica o documento OpenAPI (`MapOpenApi`, sem exigir sessão).
5. `UseAuthentication`, `UseAuthorization` e `MapControllers().RequireAuthorization()`: todo controller exige usuário autenticado; `ContasController` e as ações `POST`/`DELETE` do `SessaoController` são `[AllowAnonymous]`.

## Configuração (`appsettings.json`)

| Chave | Uso |
|---|---|
| `ConnectionStrings:Idioma` | Banco da aplicação (LocalDB) |
| `Banco:AplicarMigracoesAoIniciar` | Aplica migrations pendentes ao subir |
| `Banco:RecriarAoIniciar` | Apaga e recria o banco ao subir. Só é aceito no ambiente `Testes` (os testes de integração); em qualquer outro ambiente a API não sobe. |
| `Voz:UrlDoModelo` | De onde baixar o modelo Kokoro, se ainda não existir localmente |
| `Voz:CaminhoDoModelo` | Caminho do `.onnx`; vazio = `%LOCALAPPDATA%\Idioma\modelos\<nome do arquivo de UrlDoModelo>` |
| `Voz:PastaDosAudios` | Pasta do cache de áudio; vazio = `%LOCALAPPDATA%\Idioma\audios` |
| `Voz:Habilitada` | Falso desliga a voz (não baixa nem carrega o modelo); usado pelos testes de integração (`FabricaDaApi`) |
| `Gemini:Chave` | Chave da API do Gemini. **Nunca** no `appsettings.json`: só no user-secrets do projeto da API (ver [guias/configurar-ambiente.md](../guias/configurar-ambiente.md)) |
| `Gemini:Modelo` | Modelo usado para gerar e revisar histórias (`gemini-3.8-flash`) |
| `Gemini:ModeloReserva` | Modelo usado quando o principal responde `500`/`502`/`503`/`504` (`gemini-3.5-flash-lite`); vazio desliga a reserva |
| `Gemini:IntervaloMinimoEntreChamadas` | Espera mínima entre o início de duas chamadas ao Gemini (7 s — limite por minuto do plano gratuito) |
| `Gemini:TempoLimite` | Tempo máximo de uma chamada ao Gemini (2 min); passou disso, a geração fica indisponível (`503`) |
| `Gemini:TempoLimiteDoPrincipal` | Tempo máximo de uma chamada ao `Gemini:Modelo` quando há `ModeloReserva` (45 s); passou disso, a mesma chamada vai uma vez para a reserva, com o `TempoLimite` normal |
| `Reserva:Habilitada` | Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)). Padrão `true`; `false` desliga a reserva em segundo plano inteira (nenhuma geração automática) — usado pelos testes de integração (`FabricaDaApi`) |
| `Reserva:Temas` | Desde a entrega 17, um **filtro** opcional dos lugares repostos ao subir a API, ao criar a conta, ao entrar e ao subir de nível: vazio (padrão) = todos os lugares do nível atual de cada usuário; com códigos, só esses (para poupar cota). Até a entrega 16 era a lista fixa dos lugares do A2 |
| `Reserva:AtrasoAoIniciar` | Espera antes de atender o primeiro pedido de reserva ao subir (padrão 20 s), para o banco e a voz terminarem de subir |

A API escuta em `http://localhost:5100` (`Properties/launchSettings.json`).

`appsettings.Development.json` sobe o log de `Microsoft.AspNetCore.SpaProxy` para `Information` (o resto de `Microsoft.AspNetCore` continua em `Warning`), para o console mostrar quando o Vite foi iniciado.

## F5 único (SpaProxy)

Desde a entrega 09 ([ADR 013](../decisoes/013-front-na-solucao-e-f5-unico.md)), o F5 no `Idioma.Api` (ou `dotnet run --project src/Idioma.Api`) sobe também o Vite do `web/`, com o pacote `Microsoft.AspNetCore.SpaProxy` (10.0.14), como no modelo "React and ASP.NET Core" do Visual Studio. Nenhuma linha no `Program.cs`:

- **`Idioma.Api.csproj`:** `SpaRoot` = `..\..\web\`, `SpaProxyServerUrl` = `http://localhost:5173`, `SpaProxyLaunchCommand` = `npm run dev`. O pacote gera um `spa.proxy.json` na saída do build com esses valores. O alvo `GarantirDependenciasDoFront` roda `npm install` em `web/` antes do build, **só em Debug e só se faltar `web/node_modules`** (e avisa se o Node.js não estiver instalado).
- **`launchSettings.json`, perfil `http`:** `launchBrowser: true` e `ASPNETCORE_HOSTINGSTARTUPASSEMBLIES=Microsoft.AspNetCore.SpaProxy`, ao lado de `ASPNETCORE_ENVIRONMENT=Development`. É essa variável que carrega o SpaProxy — ela só existe nesse perfil de desenvolvimento.
- **Ao subir:** o SpaProxy confere se já há algo respondendo em `http://localhost:5173`; se não houver, roda `npm run dev` em `web/`. Um pedido a `http://localhost:5100/` mostra "Launching the SPA proxy..." até o Vite responder e então redireciona (`302`) para `http://localhost:5173/`. O front continua falando com a API pelo proxy `/api` do Vite. Ao parar a API, o SpaProxy encerra o Vite que ele mesmo iniciou (`KeepRunning` = `false`).
- **Fora do desenvolvimento:** sem a variável `ASPNETCORE_HOSTINGSTARTUPASSEMBLIES` o SpaProxy não é carregado, mesmo com o `spa.proxy.json` na pasta de saída.
- **Testes:** a `FabricaDaApi` não lê o `launchSettings.json` e usa o ambiente `Testes`, então não carrega o SpaProxy nem sobe o Vite (conferido: `dotnet test` não inicia nenhum processo `node`).

## Usuário atual

Desde a entrega 13 ([ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)), `UsuarioDaSessao` (`Usuarios/UsuarioDaSessao.cs`, no lugar de `UsuarioUnico`, que respondia sempre o usuário 1) lê o usuário das claims do cookie, via `IHttpContextAccessor`: `Id` da claim `idioma.usuario` (o `Usuario` do domínio, gravada pela `FabricaDeClaimsDaConta` da Infraestrutura) e `Nome` do nome de usuário (`ClaimTypes.Name`). Só é usado em rotas que exigem sessão — sem ela, a requisição já parou com `401`.

O cookie é cifrado pelo Data Protection padrão do ASP.NET Core (no Windows, chaves no perfil do usuário), então a sessão sobrevive a reinícios da API. A proteção contra CSRF é o `SameSite=Strict`: o front fala com a API pela mesma origem (o proxy `/api` do Vite).

## Testes

`tests/Idioma.Testes/Api/` sobe a API inteira com `WebApplicationFactory` (`FabricaDaApi`) contra o banco `IdiomaTestes`, recriado a cada execução.

Desde a entrega 13, `FabricaDaApi` sobrescreve `CreateHost` para criar a conta **"Natan"** (`CadastroDeContas`, senha `SenhaDoNatan`) logo depois de subir — sempre a primeira conta, então herda o usuário 1 em qualquer ordem dos testes. Como toda rota exige sessão, os testes usam `CriarClienteDoNatan()` (um `HttpClient` que entrou com `POST /api/sessao` e guarda o cookie) ou `CriarClienteComNovaConta()` (cadastra um nome único, `NomeUnico()`, e devolve o cliente com a sessão dela). `ContasApiTestes` e `SessaoApiTestes` cobrem o contrato inteiro: cadastro `201`/`400`/`409` (inclusive em outra caixa), a herança do usuário 1 e a conta seguinte com usuário próprio (XP 0), entrar `200` (nome gravado, mesmo digitado em outra caixa) / `401` / `423` na 5.ª senha errada, sair (`204`, inclusive sem sessão), `401` sem `Location` em cada rota protegida, com cookie adulterado e com cookie cujo carimbo de segurança não confere mais (o validador usa `RelogioDoCarimbo`, um relógio adiantável da fábrica), e os atributos do cookie (`httponly`, `samesite=strict`, sem `secure` em HTTP, `expires` em ~30 dias só com `lembrar`; o cadastro abre sessão do navegador). Cadastro e entrada pedem a reserva de todos os temas (`FilaDeReservaFalsa.UsuariosRepostos`).

As classes de teste de API ficam na coleção `Api` (`ColecaoDaApi`, com `[CollectionDefinition("Api")]` e `ICollectionFixture<FabricaDaApi>`): compartilham uma única `FabricaDaApi`, recriam o banco `IdiomaTestes` uma vez e não rodam em paralelo.

`FabricaDaApi` desliga a voz real (`Voz:Habilitada = false`), aponta `Voz:PastaDosAudios` para uma pasta temporária própria (apagada no `Dispose`) e troca `IGeradorDeVoz` por `GeradorDeVozFalso` (`ConfigureTestServices`) — um dublê que conta as chamadas por texto, devolve um WAV mínimo válido e pode ser configurado para lançar uma falha (`Falha`) ou ficar não pronto (`Pronto = false`), sem nunca baixar ou carregar o modelo real.

Desde a entrega 06, `FabricaDaApi` também configura `Gemini:Chave` como string vazia e troca `IGeradorDeHistorias`/`IRevisorDeHistorias` por dublês (`GeradorDeHistoriasFalso`, com uma fila de respostas — por padrão, o JSON da história-base do café com outro título — e `RevisorDeHistoriasFalso`): o Gemini real nunca é chamado nos testes. `GeracaoApiTestes` (coleção `Api`) cobre o endpoint `POST /api/temas/{codigo}/historias`: geração aprovada de primeira (`201`, e a gerada passa a ser a próxima história até ser jogada); 3 respostas inválidas em fila (`422`, a próxima continua a base); tema inexistente (`404`); gerador indisponível (`503`). Ao fim de cada teste, apaga as histórias geradas, as tentativas delas e os registros de geração — eles mudariam a próxima história e as situações recentes dos outros testes.

Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)), `FabricaDaApi` também desliga a reserva em segundo plano (`Reserva:Habilitada = false`) e troca `IFilaDeReserva` por `FilaDeReservaFalsa` (exposta como `FabricaDaApi.FilaDeReserva`), que só anota os pedidos recebidos — nenhum teste de API dispara geração automática nem precisa esperar por ela. `ProgressoApiTestes` confere que jogar uma história enfileira a reposição do tema certo.
