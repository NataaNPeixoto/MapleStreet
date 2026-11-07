# Camada de API (`Idioma.Api`)

Expõe os casos de uso por HTTP e monta a aplicação.

## Endpoints

| Método e rota | Caso de uso | Resposta |
|---|---|---|
| `GET /api/inicio` | `ObterInicio` | `200` com `InicioDto`; `404` se o usuário atual não existir ou não tiver nível atual |
| `GET /api/temas/{codigo}/proxima-historia` | `ObterProximaHistoria` | `200` com `HistoriaDto`; `404` se o tema não existir ou não tiver história-base |

Exemplo de resposta de `/api/inicio`:

```json
{
  "usuario": { "nome": "Natan" },
  "nivel": { "codigo": "A2", "nome": "Básico" },
  "temas": [
    { "codigo": "cafe", "nome": "Café", "descricao": "Pedidos rápidos e conversa no café da esquina da Maple Street.",
      "minimoDeHistorias": 3, "personagens": ["Lia", "Marcus"] }
  ]
}
```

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
