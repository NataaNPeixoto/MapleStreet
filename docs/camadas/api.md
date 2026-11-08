# Camada de API (`Idioma.Api`)

Expõe os casos de uso por HTTP e monta a aplicação.

## Endpoints

| Método e rota | Caso de uso | Resposta |
|---|---|---|
| `GET /api/inicio` | `ObterInicio` | `200` com `InicioDto`; `404` se o usuário atual não existir ou não tiver nível atual |
| `GET /api/temas/{codigo}/proxima-historia` | `ObterProximaHistoria` | `200` com `HistoriaDto`; `404` se o tema não existir ou não tiver história-base |
| `GET /api/historias/{id}` | `ObterHistoria` | `200` com `HistoriaDto`; `404` se a história não existir ou pertencer a outro usuário |
| `POST /api/historias/{id}/tentativas` | `RegistrarTentativa` | `200` com `ResultadoDaTentativaDto`; `400` se as respostas não cobrirem exatamente as interações da história ou alguma resposta for inválida para o seu passo; `404` se a história não existir ou pertencer a outro usuário |
| `GET /api/historico` | `ObterHistorico` | `200` com `HistoricoDto` (sempre; sem tentativas, `temas` vem vazio) |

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
  ]
}
```

`continuar` vem `null` quando não há nenhum tema com história ainda não concluído. `acertoMedio` vem `null` enquanto o tema não tem nenhuma tentativa.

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

A API escuta em `http://localhost:5100` (`Properties/launchSettings.json`).

## Usuário atual

Enquanto não há login, `UsuarioUnico` responde sempre o usuário 1. Quando o login chegar, só essa implementação muda.

## Testes

`tests/Idioma.Testes/Api/` sobe a API inteira com `WebApplicationFactory` (`FabricaDaApi`) contra o banco `IdiomaTestes`, recriado a cada execução.

As classes de teste de API ficam na coleção `Api` (`ColecaoDaApi`, com `[CollectionDefinition("Api")]` e `ICollectionFixture<FabricaDaApi>`): compartilham uma única `FabricaDaApi`, recriam o banco `IdiomaTestes` uma vez e não rodam em paralelo.
