# Camada de aplicação (`Idioma.Aplicacao`)

Orquestra os casos de uso. Conhece o domínio e declara, por interfaces, tudo o que precisa do mundo externo.

## Interfaces (implementadas fora desta camada)

| Interface | Para quê | Implementação atual |
|---|---|---|
| `IUsuarioAtual` | Saber quem está usando o app | `UsuarioUnico` na API (sempre o usuário 1) |
| `IRepositorioDeUsuarios` | Carregar o usuário com nível, temas e personagens | `RepositorioDeUsuarios` na Infraestrutura |
| `IRepositorioDeHistorias` | Carregar a história-base de um tema com o tema, as participações e os personagens | `RepositorioDeHistorias` na Infraestrutura |

## Casos de uso

### `ObterInicio`

Monta os dados da tela inicial.

- Entrada: id do usuário.
- Saída: `InicioDto` com o usuário, o nível atual e os temas do nível; ou `null` se o usuário não existir ou não tiver nível atual.
- Regras: temas ordenados por `Tema.Ordem`; em cada tema, o protagonista vem primeiro e os demais em ordem alfabética.

### `ObterProximaHistoria`

Devolve a próxima história de um tema para o aluno jogar.

- Entrada: código do tema.
- Saída: `HistoriaDto` com o tema, os participantes (protagonista primeiro, demais em ordem alfabética) e o `ConteudoDaHistoria` já lido (`SerializacaoDaHistoria.Ler`); `null` se o tema não existir ou não tiver história.
- Regras: nesta entrega, "próxima história" é sempre a história-base do tema (`Origem = Base`, `Situacao = Pronta`); a partir da entrega 07 passa a vir da reserva gerada pela IA, sem mudar o contrato.

## DTOs

Os DTOs (`InicioDto`, `TemaResumoDto`, `HistoriaDto`, `TemaDaHistoriaDto`, `PersonagemDaHistoriaDto`...) são o contrato com a API e o front. Entidades nunca saem desta camada; `HistoriaDto` leva o `ConteudoDaHistoria` do Domínio porque ele já é um modelo de valor, não uma entidade (ver [dominio.md](dominio.md)).

## Registro

`AdicionarAplicacao()` registra os casos de uso no contêiner de injeção de dependência.

## Testes

`tests/Idioma.Testes/Aplicacao/` testa os casos de uso com repositórios falsos, sem banco.
