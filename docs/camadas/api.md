# Camada de API (`Idioma.Api`)

Expõe os casos de uso por HTTP e monta a aplicação.

## Endpoints

| Método e rota | Caso de uso | Resposta |
|---|---|---|
| `GET /api/inicio` | `ObterInicio` | `200` com `InicioDto`; `404` se o usuário atual não existir ou não tiver nível atual |
| `GET /api/temas/{codigo}/proxima-historia` | `ObterProximaHistoria` | `200` com `HistoriaDto` (a gerada `Pronta` mais antiga do usuário, se houver — ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md) —, senão a história-base); `404` se o tema não existir ou não tiver nenhuma história pronta |
| `GET /api/historias/{id}` | `ObterHistoria` | `200` com `HistoriaDto`; `404` se a história não existir ou pertencer a outro usuário |
| `POST /api/historias/{id}/tentativas` | `RegistrarTentativa` | `200` com `ResultadoDaTentativaDto`; `400` se as respostas não cobrirem exatamente as interações da história ou alguma resposta for inválida para o seu passo; `404` se a história não existir ou pertencer a outro usuário. Desde a entrega 07, também enfileira a reposição da reserva do tema jogado (`IFilaDeReserva.Enfileirar`), em segundo plano — a resposta não espera por isso (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)) |
| `GET /api/historico` | `ObterHistorico` | `200` com `HistoricoDto` (sempre; sem tentativas, `temas` vem vazio) |
| `POST /api/audios` | `PrepararAudio` | `200` com `AudioPreparadoDto`; `400` se o texto estiver vazio/>300 caracteres ou o personagem não tiver voz; `503` se a voz ainda não estiver pronta (modelo baixando ou carregando) |
| `GET /api/audios/{hash}` | `ObterArquivoDeAudio` | `200` com o WAV (`audio/wav`, aceita `Range`/`206`, `Cache-Control: public, max-age=31536000, immutable`); `404` se o hash for inválido ou o áudio não existir |
| `POST /api/temas/{codigo}/historias` | `GerarHistoria` | `201` com `ResultadoDaGeracaoDto` e `Location: /api/historias/{id}` se uma das até 3 tentativas aprovar; `422` com o mesmo DTO (`sucesso: false`) se as 3 reprovarem; `404` se o tema não existir; `503` se o Gemini estiver indisponível |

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
    ]
  },
  "temas": [
    {
      "codigo": "cafe", "nome": "Café", "descricao": "Pedidos rápidos e conversa no café da esquina da Maple Street.",
      "minimoDeHistorias": 3, "acertoMinimo": 0.8,
      "historiasConcluidas": 1, "acertoMedio": 0.5, "concluido": false, "temHistoria": true,
      "personagens": [
        { "codigo": "lia", "nome": "Lia" },
        { "codigo": "marcus", "nome": "Marcus" }
      ]
    },
    {
      "codigo": "trabalho", "nome": "Trabalho", "descricao": "...",
      "minimoDeHistorias": 3, "acertoMinimo": 0.8,
      "historiasConcluidas": 0, "acertoMedio": null, "concluido": false, "temHistoria": false,
      "personagens": [ { "codigo": "lia", "nome": "Lia" } ]
    }
  ],
  "proximoNivel": { "codigo": "B1", "nome": "Intermediário", "liberado": false }
}
```

`continuar` vem `null` quando não há nenhum tema com história ainda não concluído. `acertoMedio` vem `null` enquanto o tema não tem nenhuma tentativa. `proximoNivel` (desde a entrega 08) vem `null` só no último nível; `liberado` fica verdadeiro quando todos os temas do nível atual estão concluídos — hoje é sempre o B1, sem temas ainda, mostrado na tela inicial como "em breve" (ver [front.md](front.md)).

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
{ "acertos": 2, "totalDeInteracoes": 4, "xpGanho": 20, "termosErrados": ["recommend", "here you are"] }
```

Exemplo de resposta de `GET /api/historico`:

```json
{
  "temas": [
    {
      "codigo": "cafe", "nome": "Café",
      "historias": [
        { "historiaId": 1, "titulo": "O primeiro café na Maple Street", "concluidaEm": "2026-11-07T14:58:12Z",
          "acertos": 2, "totalDeInteracoes": 3, "xpGanho": 20 }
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

`GET /api/historias/{id}` devolve o mesmo formato de `/api/temas/{codigo}/proxima-historia`, pelo id em vez do tema — é o endpoint que o Histórico usa para reabrir uma história já jogada.

Exemplo de resposta de `/api/temas/cafe/proxima-historia` (resumida):

```json
{
  "id": 1,
  "titulo": "O primeiro café na Maple Street",
  "tema": { "codigo": "cafe", "nome": "Café" },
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
  }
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

## Inicialização (`Program.cs`)

1. Registra controllers, OpenAPI, Aplicação, Infraestrutura e o usuário atual (`UsuarioUnico`).
2. Prepara o banco (`PrepararBanco`): aplica migrations se `Banco:AplicarMigracoesAoIniciar` for `true`.
3. Em desenvolvimento, publica o documento OpenAPI (`MapOpenApi`).
4. Mapeia os controllers.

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
| `Reserva:Habilitada` | Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)). Padrão `true`; `false` desliga a reserva em segundo plano inteira (nenhuma geração automática) — usado pelos testes de integração (`FabricaDaApi`) |
| `Reserva:Temas` | Temas cuja reserva é reposta ao subir a API; vazio usa o padrão — desde a entrega 08, os 4 temas do A2 (`["cafe", "restaurante", "saude", "trabalho"]`) |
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

Enquanto não há login, `UsuarioUnico` responde sempre o usuário 1. Quando o login chegar, só essa implementação muda.

## Testes

`tests/Idioma.Testes/Api/` sobe a API inteira com `WebApplicationFactory` (`FabricaDaApi`) contra o banco `IdiomaTestes`, recriado a cada execução.

As classes de teste de API ficam na coleção `Api` (`ColecaoDaApi`, com `[CollectionDefinition("Api")]` e `ICollectionFixture<FabricaDaApi>`): compartilham uma única `FabricaDaApi`, recriam o banco `IdiomaTestes` uma vez e não rodam em paralelo.

`FabricaDaApi` desliga a voz real (`Voz:Habilitada = false`), aponta `Voz:PastaDosAudios` para uma pasta temporária própria (apagada no `Dispose`) e troca `IGeradorDeVoz` por `GeradorDeVozFalso` (`ConfigureTestServices`) — um dublê que conta as chamadas por texto, devolve um WAV mínimo válido e pode ser configurado para lançar uma falha (`Falha`) ou ficar não pronto (`Pronto = false`), sem nunca baixar ou carregar o modelo real.

Desde a entrega 06, `FabricaDaApi` também configura `Gemini:Chave` como string vazia e troca `IGeradorDeHistorias`/`IRevisorDeHistorias` por dublês (`GeradorDeHistoriasFalso`, com uma fila de respostas — por padrão, o JSON da história-base do café com outro título — e `RevisorDeHistoriasFalso`): o Gemini real nunca é chamado nos testes. `GeracaoApiTestes` (coleção `Api`) cobre o endpoint `POST /api/temas/{codigo}/historias`: geração aprovada de primeira (`201`, e a gerada passa a ser a próxima história até ser jogada); 3 respostas inválidas em fila (`422`, a próxima continua a base); tema inexistente (`404`); gerador indisponível (`503`). Ao fim de cada teste, apaga as histórias geradas, as tentativas delas e os registros de geração — eles mudariam a próxima história e as situações recentes dos outros testes.

Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)), `FabricaDaApi` também desliga a reserva em segundo plano (`Reserva:Habilitada = false`) e troca `IFilaDeReserva` por `FilaDeReservaFalsa` (exposta como `FabricaDaApi.FilaDeReserva`), que só anota os pedidos recebidos — nenhum teste de API dispara geração automática nem precisa esperar por ela. `ProgressoApiTestes` confere que jogar uma história enfileira a reposição do tema certo.
