# Camada de aplicação (`Idioma.Aplicacao`)

Orquestra os casos de uso. Conhece o domínio e declara, por interfaces, tudo o que precisa do mundo externo.

## Interfaces (implementadas fora desta camada)

| Interface | Para quê | Implementação atual |
|---|---|---|
| `IUsuarioAtual` | Saber quem está usando o app | `UsuarioUnico` na API (sempre o usuário 1) |
| `IRepositorioDeUsuarios` | Carregar o usuário com nível, temas e personagens | `RepositorioDeUsuarios` na Infraestrutura |

## Casos de uso

### `ObterInicio`

Monta os dados da tela inicial.

- Entrada: id do usuário.
- Saída: `InicioDto` com o usuário, o nível atual e os temas do nível; ou `null` se o usuário não existir ou não tiver nível atual.
- Regras: temas ordenados por `Tema.Ordem`; em cada tema, o protagonista vem primeiro e os demais em ordem alfabética.

## DTOs

Os DTOs (`InicioDto`, `TemaResumoDto`...) são o contrato com a API e o front. Entidades nunca saem desta camada.

## Registro

`AdicionarAplicacao()` registra os casos de uso no contêiner de injeção de dependência.

## Testes

`tests/Idioma.Testes/Aplicacao/` testa os casos de uso com repositórios falsos, sem banco.
