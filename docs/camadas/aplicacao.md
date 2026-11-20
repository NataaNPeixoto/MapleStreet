# Camada de aplicação (`Idioma.Aplicacao`)

Orquestra os casos de uso. Conhece o domínio e declara, por interfaces, tudo o que precisa do mundo externo.

## Interfaces (implementadas fora desta camada)

| Interface | Para quê | Implementação atual |
|---|---|---|
| `IUsuarioAtual` | Saber quem está usando o app | `UsuarioUnico` na API (sempre o usuário 1) |
| `IRepositorioDeUsuarios` | Carregar o usuário com nível, temas e personagens | `RepositorioDeUsuarios` na Infraestrutura |
| `IRepositorioDeHistorias` | Carregar a história-base de um tema (`ObterBaseDoTema`), uma história por id (`ObterPorId`) e as histórias-base prontas de cada tema (`ListarBasesProntas`), sempre com o tema, as participações e os personagens | `RepositorioDeHistorias` na Infraestrutura |
| `IUnidadeDeTrabalho` | Gravar de uma vez tudo o que os repositórios alteraram (`Salvar`) | O próprio `IdiomaDbContext`, na Infraestrutura |
| `IRepositorioDeTentativas` | Adicionar uma tentativa (`Adicionar`) e listar as do usuário, com a história e o tema de cada uma, da mais recente para a mais antiga (`ListarDoUsuario`) | `RepositorioDeTentativas` na Infraestrutura |
| `IRepositorioDePalavras` | Listar as palavras do usuário com rastreamento (`ListarDoUsuario`) e adicionar uma nova (`Adicionar`) — as alterações são gravadas pela unidade de trabalho | `RepositorioDePalavras` na Infraestrutura |
| `IGeradorDeVoz` | Sintetizar uma fala (texto + voz + velocidade → WAV + fonemas com tempos); `Pronto` diz se o modelo já está carregado | `GeradorDeVozKokoro` na Infraestrutura (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)) |
| `IArmazenamentoDeAudios` | Guardar e ler do cache em disco os áudios gerados, pelo hash do pedido | `ArmazenamentoDeAudiosEmDisco` na Infraestrutura |
| `IRepositorioDePersonagens` | Achar a voz de um personagem pelo código (`ObterVoz`) | `RepositorioDePersonagens` na Infraestrutura |

## Outros tipos da camada

- `ErroDeValidacao` (`Comum/ErroDeValidacao.cs`): exceção para dados enviados que não fazem sentido para a operação (ex.: respostas que não cobrem exatamente as interações da história). A API traduz essa exceção em `400` (ver [api.md](api.md)).
- `TextoOuVozInvalidos` (`Audios/TextoOuVozInvalidos.cs`): o gerador de voz não conseguiu transformar o texto em fala (ex.: só emoji, ou nenhum fonema reconhecido) ou a voz pedida não existe; `PrepararAudio` converte essa exceção em `ErroDeValidacao` (400), para não vazar um tipo da Infraestrutura.
- `VozIndisponivel` (`Audios/VozIndisponivel.cs`): o modelo de voz ainda está sendo baixado ou carregado; a API traduz em `503`.

## Casos de uso

### `ObterInicio`

Monta os dados da tela inicial.

- Entrada: id do usuário.
- Saída: `InicioDto` com o usuário, o nível atual, o XP total (`XpTotal`, soma do `XpGanho` de todas as tentativas do usuário), quantas palavras precisam de reforço (`PalavrasParaReforcar`, via `PalavraDoUsuario.PrecisaDeReforco`), a próxima história sugerida (`Continuar`) e os temas do nível com o progresso de cada um; ou `null` se o usuário não existir ou não tiver nível atual.
- Regras: temas ordenados por `Tema.Ordem`; em cada tema, o protagonista vem primeiro e os demais em ordem alfabética; o progresso de cada tema vem de `RegrasDeProgresso.CalcularProgressoDoTema` (ver [dominio.md](dominio.md)), filtrando as tentativas do usuário pelo tema da história jogada.
- `Continuar`: o tema da tentativa mais recente do usuário, se ainda não concluído e tiver história-base pronta; senão, o primeiro tema (na ordem do nível) que não está concluído e tem história; `null` se não houver nenhum tema assim. Um tema sem história-base pronta (`TemHistoria = false`) nunca é escolhido.

### `ObterProximaHistoria`

Devolve a próxima história de um tema para o aluno jogar.

- Entrada: código do tema.
- Saída: `HistoriaDto` com o tema, os participantes (protagonista primeiro, demais em ordem alfabética) e o `ConteudoDaHistoria` já lido (`SerializacaoDaHistoria.Ler`); `null` se o tema não existir ou não tiver história.
- Regras: nesta entrega, "próxima história" é sempre a história-base do tema (`Origem = Base`, `Situacao = Pronta`); a partir da entrega 07 passa a vir da reserva gerada pela IA, sem mudar o contrato.
- A montagem do `HistoriaDto` está em `MapeamentoDeHistoria.ParaDto` (compartilhada com `ObterHistoria`, abaixo).

### `ObterHistoria`

Devolve uma história pelo id, para o Histórico poder reabri-la (ver [historia.md](historia.md)).

- Entrada: id do usuário, id da história.
- Saída: `HistoriaDto` (mesmo formato de `ObterProximaHistoria`); `null` se a história não existir ou pertencer a outro usuário (`Historia.UsuarioId` não nulo e diferente do usuário atual).

### `RegistrarTentativa`

Registra uma história jogada até o fim: **confere de novo** cada resposta a partir do conteúdo da história (não confia no que o front calculou), calcula o XP e atualiza as palavras do usuário. Ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md).

- Entrada: id do usuário, id da história, `NovaTentativaDto` (`IniciadaEm` e a lista de `RespostaEnviadaDto`, uma por passo de interação da história: `IndiceDoPasso` e `Opcao` ou `Texto`, conforme o tipo do passo).
- Saída: `ResultadoDaTentativaDto` (`Acertos`, `TotalDeInteracoes`, `XpGanho`, `TermosErrados`); `null` se a história não existir ou pertencer a outro usuário.
- Valida (`ValidarRespostas`) que as respostas enviadas cobrem exatamente as interações da história — nem faltando, nem repetidas, nem apontando para um passo que não é interação — e que cada resposta é compatível com o tipo do passo (índice de opção dentro do intervalo de `Opcoes`, ou texto não nulo com até 200 caracteres no "completar"); qualquer divergência lança `ErroDeValidacao`.
- `IniciadaEm` chega do front como ISO 8601 e pode trazer fuso (hora local) ou não; o caso de uso sempre converte para UTC antes de gravar (`EmUtc`): `DateTimeKind.Local` chama `ToUniversalTime()`; sem fuso (`Unspecified`) assume que já está em UTC e só marca o `Kind`. `ConcluidaEm` vem do relógio do servidor (`TimeProvider.GetUtcNow()`, já em UTC; os testes usam um `TimeProvider` falso).
- Atualiza `PalavraDoUsuario` para cada termo do `vocabulario` da história e cada termo de interação: cria quem ainda não existe (com a tradução do vocabulário, se houver), registra uma vista (`RegistrarVista`) e, se o termo errou nessa tentativa, soma um erro (`RegistrarErro`).
- Grava a tentativa e as palavras numa única chamada a `IUnidadeDeTrabalho.Salvar`.
- **Limitação conhecida:** o registro não é idempotente. Se a resposta do `POST /api/historias/{id}/tentativas` se perder no caminho (ex.: queda de conexão), a tela da história mostra o resumo local sem XP e o botão "Tentar de novo" (ver [historia.md](historia.md)), que repete a chamada inteira — isso pode gravar a mesma história jogada em dobro. Não há chave de idempotência nem deduplicação no servidor.

### `ObterHistorico`

Lista as tentativas do usuário agrupadas por tema, para a tela de Histórico.

- Entrada: id do usuário.
- Saída: `HistoricoDto` com um `HistoricoDoTemaDto` por tema que tem ao menos uma tentativa, na ordem do nível (`Tema.Ordem`); dentro de cada tema, as jogadas (`HistoriaJogadaDto`) da mais recente para a mais antiga.
- Agrupa pelo id do tema (`Historia.Tema.Id`), não pelo objeto `Tema`: como as tentativas vêm sem rastreamento (`AsNoTracking`, ver [infraestrutura.md](infraestrutura.md)), cada uma pode trazer uma instância diferente do mesmo tema, e agrupar pela referência do objeto as separaria em grupos diferentes.
- `ConcluidaEm` sai marcada como UTC (`DateTime.SpecifyKind(..., DateTimeKind.Utc)`): o EF Core devolve a coluna como `DateTime` sem `Kind` definido; sem marcar, o JSON saía sem o `Z` e o navegador podia interpretar a data como hora local, trocando o dia à noite. Regra geral do projeto: **datas saem da API em UTC com `Z`**; o front formata no fuso `America/Sao_Paulo` (ver [front.md](front.md)).

### `PrepararAudio` e `ObterArquivoDeAudio` (`Audios/`)

Preparam o áudio de uma fala, com cache por hash (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [infraestrutura.md](infraestrutura.md)).

- `PrepararAudio.Executar(PedidoDeAudioDto)`: o texto é aparado (`Trim`) e precisa ter de 1 a 300 caracteres (`TamanhoMaximoDoTexto`), senão `ErroDeValidacao`; a voz vem de `IRepositorioDePersonagens.ObterVoz` pelo código do personagem (personagem inexistente ou sem voz também lança `ErroDeValidacao`); a velocidade é `1.0` (`VelocidadeNormal`) ou `0.75` (`VelocidadeLenta`, quando `Lento`). O hash (`CalcularHash`, público, usado também pelos testes) é o SHA-256, em hexadecimal minúsculo, de `voz|velocidade(0.00)|texto`. Se já houver um áudio guardado com esse hash, devolve direto do cache — mesmo que o gerador não esteja pronto. Senão, exige `gerador.Pronto` (senão `VozIndisponivel`, 503), gera, guarda (`IArmazenamentoDeAudios.Guardar`) e devolve. Um `TextoOuVozInvalidos` do gerador vira `ErroDeValidacao`; uma duração zero também (texto sem nenhum som reconhecível).
- `ObterArquivoDeAudio.Executar(hash)`: valida o formato do hash (`^[0-9a-f]{64}$`) antes de perguntar ao armazenamento; hash mal formado ou inexistente devolvem `null` (a API responde `404`).

### `MapeamentoDeHistoria` (interno, `Historias/MapeamentoDeHistoria.cs`)

Função compartilhada por `ObterProximaHistoria` e `ObterHistoria` que monta o `HistoriaDto` a partir de uma `Historia` com o tema carregado (participações e personagens); lança `InvalidOperationException` se o tema não vier carregado.

## DTOs

Os DTOs (`InicioDto`, `TemaResumoDto`, `ContinuarDto`, `PersonagemResumoDto`, `HistoriaDto`, `TemaDaHistoriaDto`, `PersonagemDaHistoriaDto`, `NovaTentativaDto`, `RespostaEnviadaDto`, `ResultadoDaTentativaDto`, `HistoricoDto`, `HistoricoDoTemaDto`, `HistoriaJogadaDto`...) são o contrato com a API e o front. Entidades nunca saem desta camada; `HistoriaDto` leva o `ConteudoDaHistoria` do Domínio porque ele já é um modelo de valor, não uma entidade (ver [dominio.md](dominio.md)).

## Registro

`AdicionarAplicacao()` registra os casos de uso no contêiner de injeção de dependência e um `TimeProvider.System` como singleton (usado por `RegistrarTentativa` para saber a hora atual; os testes substituem por um `TimeProvider` falso).

## Testes

`tests/Idioma.Testes/Aplicacao/` testa os casos de uso com repositórios falsos, sem banco.
