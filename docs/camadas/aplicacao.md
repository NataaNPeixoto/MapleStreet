# Camada de aplicação (`Idioma.Aplicacao`)

Orquestra os casos de uso. Conhece o domínio e declara, por interfaces, tudo o que precisa do mundo externo.

## Interfaces (implementadas fora desta camada)

| Interface | Para quê | Implementação atual |
|---|---|---|
| `IUsuarioAtual` | Saber quem está usando o app: `Id` do usuário e `Nome` (nome de usuário) da sessão aberta | `UsuarioDaSessao` na API (lê as claims do cookie; desde a entrega 13 — antes, `UsuarioUnico`, sempre o usuário 1) |
| `IServicoDeContas` | Contas e sessão (desde a entrega 13, ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)): `CriarEEntrar` (cria a conta — a primeira herda o usuário 1 — e abre a sessão; `null` se o nome estiver em uso), `Entrar` (confere a senha, conta as erradas para o bloqueio e abre a sessão; devolve `ResultadoDaEntrada` com `SituacaoDaEntrada` `Aberta`/`Incorreta`/`Bloqueada`) e `Sair` | `ServicoDeContas` na Infraestrutura (ASP.NET Identity); `ServicoDeContasFalso` nos testes |
| `IRepositorioDeUsuarios` | Carregar o usuário com nível, temas e personagens; listar os usuários com conta (`ListarIdsComConta`, desde a entrega 13, usado pela reserva ao subir) | `RepositorioDeUsuarios` na Infraestrutura |
| `IRepositorioDeNiveis` | Achar o nível seguinte por `Ordem` (`ObterSeguinte`, sem os temas; nulo se não houver — desde a entrega 08) | `RepositorioDeNiveis` na Infraestrutura; `NiveisFalsos` nos testes |
| `IRepositorioDeHistorias` | Carregar a história-base de um tema (`ObterBaseDoTema`), uma história por id (`ObterPorId`), a história gerada `Pronta` mais antiga do usuário num tema (`ObterGeradaPronta`), as histórias-base prontas de cada tema (`ListarBasesProntas`) e, desde a entrega 07, as histórias geradas `Pronta` de cada tema do usuário (`ListarGeradasProntas`), sempre com o tema, as participações e os personagens; marcar uma história gerada como jogada (`MarcarComoJogada`) | `RepositorioDeHistorias` na Infraestrutura |
| `IFilaDeReserva` | Enfileirar a reposição da reserva de um tema para um usuário (`Enfileirar`), ou de todos os temas configurados (`EnfileirarTodosOsTemas`, desde a entrega 13: ao criar a conta e ao entrar), sem esperar o resultado (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)) | `ServicoDeReserva` na Infraestrutura; `FilaDeReservaFalsa` nos testes (só anota os pedidos) |
| `IEstadoDaReserva` | Saber se a reposição de um tema está em preparo para o usuário (`EstaPreparando`: na fila, sendo atendida ou esperando um reagendamento; falso com a reserva desligada ou depois que ela desistiu) — desde 2026-12-05, para a tela avisar "Preparando uma história nova…" (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)) | `ServicoDeReserva` na Infraestrutura (a mesma instância da fila); `FilaDeReservaFalsa` nos testes (um pedido enfileirado fica em preparo até `Concluir`; `Preparar` marca sem enfileirar) |
| `IUnidadeDeTrabalho` | Gravar de uma vez tudo o que os repositórios alteraram (`Salvar`) | O próprio `IdiomaDbContext`, na Infraestrutura |
| `IRepositorioDeTentativas` | Adicionar uma tentativa (`Adicionar`), listar as do usuário, com a história e o tema de cada uma, da mais recente para a mais antiga (`ListarDoUsuario`), e saber se o usuário já terminou uma história (`UsuarioJaJogou`, desde 2026-12-05) | `RepositorioDeTentativas` na Infraestrutura |
| `IRepositorioDePalavras` | Listar as palavras do usuário com rastreamento (`ListarDoUsuario`) e adicionar uma nova (`Adicionar`) — as alterações são gravadas pela unidade de trabalho | `RepositorioDePalavras` na Infraestrutura |
| `IGeradorDeVoz` | Sintetizar uma fala (texto + voz + velocidade → WAV + fonemas com tempos); `Pronto` diz se o modelo já está carregado | `GeradorDeVozKokoro` na Infraestrutura (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)) |
| `IArmazenamentoDeAudios` | Guardar e ler do cache em disco os áudios gerados, pelo hash do pedido | `ArmazenamentoDeAudiosEmDisco` na Infraestrutura |
| `IRepositorioDePersonagens` | Achar a voz de um personagem pelo código (`ObterVoz`) | `RepositorioDePersonagens` na Infraestrutura |
| `IGeradorDeHistorias` | Pedir ao Gemini o JSON de uma história nova (`Gerar`), no schema da spec §7.2 | `GeradorDeHistoriasGemini` na Infraestrutura (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)) |
| `IRevisorDeHistorias` | Segunda chamada ao Gemini que revisa uma história já validada (`Revisar`) e devolve problemas com gravidade `erro`/`sugestao` | `RevisorDeHistoriasGemini` na Infraestrutura |
| `IRepositorioDeGeracao` | Gravar cada tentativa de geração (`Adicionar`) e a história aprovada (`AdicionarHistoria`); consultar as situações recentes do usuário no tema (`SituacoesRecentes`) e o tema com tudo que a geração precisa (`ObterTemaParaGeracao`) | `RepositorioDeGeracao` na Infraestrutura |

## Outros tipos da camada

- `ErroDeValidacao` (`Comum/ErroDeValidacao.cs`): exceção para dados enviados que não fazem sentido para a operação (ex.: respostas que não cobrem exatamente as interações da história). A API traduz essa exceção em `400` (ver [api.md](api.md)).
- `TextoOuVozInvalidos` (`Audios/TextoOuVozInvalidos.cs`): o gerador de voz não conseguiu transformar o texto em fala (ex.: só emoji, ou nenhum fonema reconhecido) ou a voz pedida não existe; `PrepararAudio` converte essa exceção em `ErroDeValidacao` (400), para não vazar um tipo da Infraestrutura.
- `VozIndisponivel` (`Audios/VozIndisponivel.cs`): o modelo de voz ainda está sendo baixado ou carregado; a API traduz em `503`.
- `VozFalhouNoTexto` (`Audios/VozFalhouNoTexto.cs`): o gerador rodou, mas o áudio saiu mudo para aquele texto (ex.: o modelo devolveu NaN — ver "Áudio mudo" no [ADR 010](../decisoes/010-voz-local-com-kokoro.md)); `PrepararAudio` converte em `ErroDeValidacao` (400) **sem guardar nada**. Não vira `503` de propósito: o `503` pausa a pré-carga do front e interrompe a pré-síntese da reserva, enquanto aqui só esta fala cai na voz do navegador.
- `CamposInvalidos`, `NomeDeUsuarioEmUso`, `EntradaRecusada` e `ContaBloqueada` (`Contas/`, desde a entrega 13): recusas do cadastro e da entrada; a API traduz em `400` (com as mensagens por campo), `409`, `401` e `423`. As mensagens (`Message`) são as que o front mostra.
- `GeracaoIndisponivel` (`Geracao/GeracaoIndisponivel.cs`): o Gemini não respondeu (sem chave configurada, cota esgotada, erro HTTP incluindo `402`/`4xx`/`5xx`, ou tempo esgotado); a API traduz em `503` (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)). Também é o sinal que o `ServicoDeReserva` usa para decidir se reagenda uma reposição (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)).

## Casos de uso

### `CriarConta` e `Entrar` (`Contas/`, desde a entrega 13)

Ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md).

- **`RegrasDaConta`:** `NormalizarNome` tira os espaços das pontas; `Validar(nome, senha)` devolve as mensagens por campo (chaves `nomeDeUsuario` e `senha`, as mesmas do JSON): nome vazio ("Informe o nome de usuário."), fora de 3 a 20 caracteres ("O nome de usuário deve ter de 3 a 20 caracteres.") ou com caractere fora de `CaracteresDoNome` — letras sem acento, dígitos, `.`, `_`, `-` ("Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_)."); senha vazia ("Informe a senha."), com menos de 8 ("A senha deve ter de 8 a 100 caracteres.") ou mais de 100 caracteres ("A senha deve ter de 8 a 100 caracteres."). Sem exigência de símbolo, maiúscula ou dígito.
- **`CriarConta.Executar(NovaContaDto)`:** normaliza e valida (erros → `CamposInvalidos`, com `Erros` por campo; a API responde 400); chama `IServicoDeContas.CriarEEntrar` (`null` → `NomeDeUsuarioEmUso`, 409); pede `IFilaDeReserva.EnfileirarTodosOsTemas` do usuário da conta e devolve `SessaoDto(Nome)`.
- **`Entrar.Executar(PedidoDeEntradaDto)`:** nome (normalizado) ou senha vazios → `EntradaRecusada` (401) sem chamar o serviço; senão `IServicoDeContas.Entrar` com o `Lembrar`: `Aberta` → pede a reserva de todos os temas e devolve `SessaoDto` com o nome **como foi cadastrado** (entrar como "NATAN" devolve "Natan"); `Incorreta` → `EntradaRecusada`; `Bloqueada` → `ContaBloqueada` (423).

### `ObterInicio`

Monta os dados da tela inicial.

- Entrada: id do usuário.
- Saída: `InicioDto` com o usuário, o nível atual, o XP total (`XpTotal`, soma do `XpGanho` de todas as tentativas do usuário), quantas palavras precisam de reforço (`PalavrasParaReforcar`, via `PalavraDoUsuario.PrecisaDeReforco`), a próxima história sugerida (`Continuar`), os temas do nível com o progresso de cada um e, desde a entrega 08, o próximo nível (`ProximoNivel`); ou `null` se o usuário não existir ou não tiver nível atual.
- Regras: temas ordenados por `Tema.Ordem`; em cada tema, os participantes seguem `OrdemDoElenco.Ordenar` (abaixo); o progresso de cada tema vem de `RegrasDeProgresso.CalcularProgressoDoTema` (ver [dominio.md](dominio.md)), filtrando as tentativas do usuário pelo tema da história jogada.
- **`ProximoNivel`** (desde a entrega 08): `IRepositorioDeNiveis.ObterSeguinte(usuario.NivelAtual.Ordem)` acha o nível de `Ordem` imediatamente maior (`null` no último nível, então `ProximoNivel` também fica `null`); `Liberado` é verdadeiro quando o nível atual tem ao menos um tema e todos estão concluídos (`ProgressoDoTema.Concluido`). O B1 entra no seed sem temas (ver [infraestrutura.md](infraestrutura.md)), então hoje aparece sempre como próximo nível do A2, bloqueado até os 4 temas serem concluídos.
- **A próxima história de cada tema** (desde a entrega 07, ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)): a história gerada `Pronta` mais antiga do usuário (`IRepositorioDeHistorias.ListarGeradasProntas`), se houver; senão a história-base (`ListarBasesProntas`). `TemaResumoDto.TemHistoria` e o título de `Continuar` usam essa mesma preferência.
- `Continuar`: o tema da tentativa mais recente do usuário, se ainda não concluído e tiver história (gerada ou base); senão, o primeiro tema (na ordem do nível) que não está concluído e tem história; `null` se não houver nenhum tema assim. Um tema sem história pronta nenhuma (`TemHistoria = false`) nunca é escolhido. `ContinuarDto.TituloDaHistoria` é o título da história gerada pronta, quando houver — senão o da história-base.
- **`PreparandoHistoria`** (desde 2026-12-05, em `TemaResumoDto` e em `ContinuarDto`): verdadeiro quando o tema **não** tem história gerada pronta e `IEstadoDaReserva.EstaPreparando(usuario, tema)` diz que a reserva está preparando uma (na fila, gerando ou esperando um reagendamento). Com uma gerada pronta, a próxima história já é nova e não há o que avisar. O `ContinuarDto` repete o valor do tema sugerido.

### `ObterProximaHistoria`

Devolve a próxima história de um tema para o aluno jogar.

- Entrada: id do usuário, código do tema.
- Saída: `HistoriaDto` com o tema, os participantes (protagonista primeiro, demais em ordem alfabética) e o `ConteudoDaHistoria` já lido (`SerializacaoDaHistoria.Ler`); `null` se o tema não existir ou não tiver história.
- Regras (desde a entrega 06, ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)): prefere a história **gerada** `Pronta` mais antiga do usuário naquele tema (`IRepositorioDeHistorias.ObterGeradaPronta`); se não houver nenhuma, cai para a história-base (`ObterBaseDoTema`, `Origem = Base`, `Situacao = Pronta`). Até a entrega 07 (sem o `ServicoDeReserva` automático), a única forma de existir uma história gerada é chamar `POST /api/temas/{codigo}/historias` manualmente.
- **`JaJogada` e `NovaEmPreparo`** (desde 2026-12-05, ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)): `JaJogada` diz se o usuário já terminou a história devolvida (`IRepositorioDeTentativas.UsuarioJaJogou` — na prática, a história-base de novo, porque uma gerada jogada sai da reserva); `NovaEmPreparo`, se a reserva está preparando uma nova para o tema (`IEstadoDaReserva.EstaPreparando`). Se já jogada e **nada** estiver em preparo (ex. a reserva desistiu depois dos reagendamentos), enfileira a reposição do tema (`IFilaDeReserva.Enfileirar`) nessa mesma chamada e consulta o estado de novo — com a reserva desligada, o pedido é ignorado e `NovaEmPreparo` continua falso. O front usa os dois campos para avisar antes de começar (ver [historia.md](historia.md)).
- A montagem do `HistoriaDto` está em `MapeamentoDeHistoria.ParaDto` (compartilhada com `ObterHistoria`, abaixo); `ObterHistoria` (pelo id, o Histórico) deixa `JaJogada` e `NovaEmPreparo` falsos: rejogar por lá é escolha explícita.

### `SelecionarPalavrasDeReforco` (`Geracao/SelecionarPalavrasDeReforco.cs`)

Função pura (`static`) que escolhe quais palavras do usuário a próxima história deve reforçar (spec §4.3, ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)): entre as com `PalavraDoUsuario.PrecisaDeReforco`, ordena pela taxa de erro decrescente (`VezesErrada / VezesVista`), depois pela `UltimaVez` mais antiga e, por fim, pelo termo (desempate determinístico); `Selecionar(palavras, maximo = 5)` corta no máximo.

### `GerarHistoria` (`Geracao/GerarHistoria.cs`)

Gera uma história nova com o Gemini "com trilhos" (spec §7). Ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md) para as decisões de arquitetura e [ADR 012](../decisoes/012-reserva-em-segundo-plano.md) para o reforço e o registro robusto (abaixo).

- Entrada: id do usuário, código do tema.
- Saída: `ResultadoDaGeracaoDto` (`Sucesso`, `HistoriaId` quando aprovada, `Tentativas`, `Erros` das tentativas reprovadas, cada erro prefixado com `"Tentativa N: "`).
- Lança `ErroDeValidacao` se o tema não existir; `GeracaoIndisponivel` se o Gemini não responder (sem chave, cota, erro HTTP ou tempo esgotado) — nesse caso não há novas tentativas, mas o registro daquela tentativa é gravado antes de relançar. Uma exceção inesperada (fora `GeracaoIndisponivel` e `OperationCanceledException`) também grava o registro da tentativa — com o tipo e a mensagem da exceção (`"Erro inesperado (TipoDaExcecao): mensagem"`) — antes de repassá-la; o cancelamento pelo chamador (`OperationCanceledException`) **não** grava a tentativa em andamento (ficaria pela metade), mas salva as tentativas já concluídas, com `CancellationToken.None` (o token do pedido já está cancelado).
- Monta o `PedidoDeGeracao` a partir do tema (nível e suas regras, cenário, situações e vocabulário-alvo como linhas dos campos do tema, participantes com a ficha de cada um e quem é o protagonista), das últimas situações geradas para o usuário naquele tema (`IRepositorioDeGeracao.SituacoesRecentes`, para não repetir) e das palavras de reforço do usuário (`IRepositorioDePalavras.ListarDoUsuario` + `SelecionarPalavrasDeReforco.Selecionar`, acima). Cada chamada loga as palavras pedidas (`"palavras de reforço: ..."` ou `"nenhuma"`).
- Até `MaximoDeTentativas` (3) vezes: `IGeradorDeHistorias.Gerar` → `SerializacaoDaHistoria.Ler` (um `JsonException` vira o erro "JSON inválido: …") → `ValidadorDeHistoria.Validar` (Domínio, inclui a regra 13 de reforço) → `IRevisorDeHistorias.Revisar` (só erros de gravidade `erro` reprovam). Cada tentativa, aprovada ou não, vira um `RegistroDeGeracao` (com a duração em milissegundos, via `TimeProvider.GetTimestamp`/`GetElapsedTime`); os erros de uma tentativa reprovada voltam no pedido da tentativa seguinte (`PedidoDeGeracao.ErrosDaTentativaAnterior`).
- A tentativa aprovada vira uma `Historia` nova (`Origem = Gerada`, `Situacao = Pronta`, `UsuarioId` do aluno, `Titulo` = `tituloPt`), salva junto com o registro na mesma chamada a `IUnidadeDeTrabalho.Salvar`. Se as 3 tentativas falharem, nada é salvo como história: o resultado vem com `Sucesso = false` e a história-base continua sendo a próxima história do tema.

### `ReporReserva` (`Reserva/ReporReserva.cs`)

Deixa pronta a próxima história de um tema para um usuário, com o áudio de cada fala já sintetizado (spec §7.4, ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)). Chamado pelo `ServicoDeReserva` (Infraestrutura), nunca diretamente pela API.

- Entrada: id do usuário, código do tema.
- Saída: `ResultadoDaReposicao` (`SituacaoDaReposicao`: `JaHavia`/`Gerada`/`Reprovada`; `HistoriaId`; `AudiosPreparados`; `AudiosPendentes`).
- Se já há uma história gerada `Pronta` (`IRepositorioDeHistorias.ObterGeradaPronta`) → `JaHavia`, sem gerar nada — mas ainda completa os áudios que faltarem (uma reposição anterior pode ter parado no meio por `VozIndisponivel`). Senão, chama `GerarHistoria`; reprovada nas 3 tentativas → `Reprovada`, sem áudio; aprovada → `Gerada`, e segue para a pré-síntese.
- Pré-síntese (`FalasDaHistoria`, público): para cada fala única da história (`fala`, `falaSeguinte` de `suaVez`/`completar`, `audio` da `escuta`; sem repetir texto+falante), chama `PrepararAudio` (ver abaixo). Usa o **mesmo texto e o mesmo falante** que o front pede ao pré-carregar a história (`web/src/historia/motor.ts`), então cai no mesmo hash de cache — o áudio já está pronto quando o aluno abre a história. `VozIndisponivel` (modelo ainda carregando) interrompe a pré-síntese e conta o resto como pendente (o front sintetiza sob demanda, como sempre fez); um `ErroDeValidacao` numa fala isolada é só logado e pulado.
- Repassa `GeracaoIndisponivel` (quem chama decide se tenta de novo; ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)).

### `ObterHistoria`

Devolve uma história pelo id, para o Histórico poder reabri-la (ver [historia.md](historia.md)).

- Entrada: id do usuário, id da história.
- Saída: `HistoriaDto` (mesmo formato de `ObterProximaHistoria`); `null` se a história não existir ou pertencer a outro usuário (`Historia.UsuarioId` não nulo e diferente do usuário atual).

### `RegistrarTentativa`

Registra uma história jogada até o fim: **confere de novo** cada resposta a partir do conteúdo da história (não confia no que o front calculou), calcula o XP e atualiza as palavras do usuário. Ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md). Desde a entrega 06, se a história era uma gerada ainda `Pronta`, marca-a como `Jogada` para sair da fila da próxima história (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)). Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)), depois de salvar e marcar, enfileira a reposição da reserva do tema (`IFilaDeReserva.Enfileirar`) — nessa ordem, para a reposição ver a história já marcada como `Jogada` e gerar a próxima em vez de achar que "já havia".

- Entrada: id do usuário, id da história, `NovaTentativaDto` (`IniciadaEm` e a lista de `RespostaEnviadaDto`, uma por passo de interação da história: `IndiceDoPasso` e `Opcao` ou `Texto`, conforme o tipo do passo).
- Saída: `ResultadoDaTentativaDto` (`Acertos`, `TotalDeInteracoes`, `XpGanho`, `TermosErrados`); `null` se a história não existir ou pertencer a outro usuário.
- Valida (`ValidarRespostas`) que as respostas enviadas cobrem exatamente as interações da história — nem faltando, nem repetidas, nem apontando para um passo que não é interação — e que cada resposta é compatível com o tipo do passo (índice de opção dentro do intervalo de `Opcoes`, ou texto não nulo com até 200 caracteres no "completar"); qualquer divergência lança `ErroDeValidacao`.
- `IniciadaEm` chega do front como ISO 8601 e pode trazer fuso (hora local) ou não; o caso de uso sempre converte para UTC antes de gravar (`EmUtc`): `DateTimeKind.Local` chama `ToUniversalTime()`; sem fuso (`Unspecified`) assume que já está em UTC e só marca o `Kind`. `ConcluidaEm` vem do relógio do servidor (`TimeProvider.GetUtcNow()`, já em UTC; os testes usam um `TimeProvider` falso).
- Atualiza `PalavraDoUsuario` para cada termo do `vocabulario` da história e cada termo de interação: cria quem ainda não existe (com a tradução do vocabulário, se houver), registra uma vista (`RegistrarVista`) e, se o termo errou nessa tentativa, soma um erro (`RegistrarErro`).
- Grava a tentativa e as palavras numa única chamada a `IUnidadeDeTrabalho.Salvar`. **Depois** disso (fora da unidade de trabalho), se a história era `Origem = Gerada` e `Situacao = Pronta`, chama `IRepositorioDeHistorias.MarcarComoJogada`. **Desvio consciente** (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)): se essa segunda escrita falhar, a tentativa e o XP já estão salvos — nada se perde —, e o único efeito é a história gerada continuar sendo oferecida como a próxima até ser marcada com sucesso numa chamada futura.
- **Limitação conhecida:** o registro não é idempotente. Se a resposta do `POST /api/historias/{id}/tentativas` se perder no caminho (ex.: queda de conexão), a tela da história mostra o resumo local sem XP e o botão "Tentar de novo" (ver [historia.md](historia.md)), que repete a chamada inteira — isso pode gravar a mesma história jogada em dobro. Não há chave de idempotência nem deduplicação no servidor.

### `ObterHistorico`

Lista as tentativas do usuário agrupadas por tema, para a tela de Histórico.

- Entrada: id do usuário.
- Saída: `HistoricoDto` com um `HistoricoDoTemaDto` por tema que tem ao menos uma tentativa, na ordem do nível (`Tema.Ordem`); dentro de cada tema, as jogadas (`HistoriaJogadaDto`) da mais recente para a mais antiga.
- Agrupa pelo id do tema (`Historia.Tema.Id`), não pelo objeto `Tema`: como as tentativas vêm sem rastreamento (`AsNoTracking`, ver [infraestrutura.md](infraestrutura.md)), cada uma pode trazer uma instância diferente do mesmo tema, e agrupar pela referência do objeto as separaria em grupos diferentes.
- `ConcluidaEm` sai marcada como UTC (`DateTime.SpecifyKind(..., DateTimeKind.Utc)`): o EF Core devolve a coluna como `DateTime` sem `Kind` definido; sem marcar, o JSON saía sem o `Z` e o navegador podia interpretar a data como hora local, trocando o dia à noite. Regra geral do projeto: **datas saem da API em UTC com `Z`**; o front formata no fuso `America/Sao_Paulo` (ver [front.md](front.md)).

### `PrepararAudio` e `ObterArquivoDeAudio` (`Audios/`)

Preparam o áudio de uma fala, com cache por hash (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [infraestrutura.md](infraestrutura.md)).

- `PrepararAudio.Executar(PedidoDeAudioDto)`: o texto é aparado (`Trim`) e precisa ter de 1 a 300 caracteres (`TamanhoMaximoDoTexto`), senão `ErroDeValidacao`; a voz vem de `IRepositorioDePersonagens.ObterVoz` pelo código do personagem (personagem inexistente ou sem voz também lança `ErroDeValidacao`); a velocidade é `1.0` (`VelocidadeNormal`) ou `0.75` (`VelocidadeLenta`, quando `Lento`). O hash (`CalcularHash`, público, usado também pelos testes) é o SHA-256, em hexadecimal minúsculo, de `voz|velocidade(0.00)|texto`. Se já houver um áudio guardado com esse hash, devolve direto do cache — mesmo que o gerador não esteja pronto. Senão, exige `gerador.Pronto` (senão `VozIndisponivel`, 503), gera, guarda (`IArmazenamentoDeAudios.Guardar`) e devolve. Um `TextoOuVozInvalidos` ou um `VozFalhouNoTexto` (áudio mudo) do gerador vira `ErroDeValidacao`, sem guardar nada; uma duração zero também (texto sem nenhum som reconhecível). Um WAV mudo que já estivesse no cache não volta: o armazenamento o descarta ao ler (ver [infraestrutura.md](infraestrutura.md)), e ele é gerado de novo.
- `ObterArquivoDeAudio.Executar(hash)`: valida o formato do hash (`^[0-9a-f]{64}$`) antes de perguntar ao armazenamento; hash mal formado ou inexistente devolvem `null` (a API responde `404`).

### `MapeamentoDeHistoria` (interno, `Historias/MapeamentoDeHistoria.cs`)

Função compartilhada por `ObterProximaHistoria` e `ObterHistoria` que monta o `HistoriaDto` a partir de uma `Historia` com o tema carregado (participações e personagens); lança `InvalidOperationException` se o tema não vier carregado.

### `OrdemDoElenco` (interno, `Historias/OrdemDoElenco.cs`)

Ordena os participantes de um tema para o front: o protagonista primeiro, depois os não figurantes, depois os figurantes, cada grupo em ordem alfabética pelo nome do personagem. Usada por `MapeamentoDeHistoria` (participantes do `HistoriaDto`) e por `ObterInicio` (participantes de `TemaResumoDto`/`ContinuarDto`) — é essa ordem que o `Palco` do front usa para decidir quem fica na ponta direita, junto do móvel de atendimento (ver [historia.md](historia.md)).

## DTOs

Os DTOs (`InicioDto`, `NivelDto`, `ProximoNivelDto`, `TemaResumoDto`, `ContinuarDto`, `PersonagemResumoDto`, `HistoriaDto`, `TemaDaHistoriaDto`, `PersonagemDaHistoriaDto`, `NovaTentativaDto`, `RespostaEnviadaDto`, `ResultadoDaTentativaDto`, `HistoricoDto`, `HistoricoDoTemaDto`, `HistoriaJogadaDto`, `ResultadoDaGeracaoDto`, e desde a entrega 13 `NovaContaDto`, `PedidoDeEntradaDto` e `SessaoDto`...) são o contrato com a API e o front. Entidades nunca saem desta camada; `HistoriaDto` leva o `ConteudoDaHistoria` do Domínio porque ele já é um modelo de valor, não uma entidade (ver [dominio.md](dominio.md)). `PedidoDeGeracao` (`Geracao/PedidoDeGeracao.cs`) não é um DTO de API: é o contrato interno entre `GerarHistoria` e `IGeradorDeHistorias`/`IRevisorDeHistorias`, com tudo que o Gemini recebe (nível, tema, participantes, situações recentes, palavras de reforço e os erros da tentativa anterior). `ResultadoDaReposicao` (`Reserva/ResultadoDaReposicao.cs`) também não é um DTO de API: é o resultado interno de `ReporReserva` para o `ServicoDeReserva` (Infraestrutura) decidir o que logar e se reagenda.

## Registro

`AdicionarAplicacao()` registra os casos de uso no contêiner de injeção de dependência (incluindo `ReporReserva`, `CriarConta` e `Entrar`, `AddScoped`) e um `TimeProvider.System` como singleton (usado por `RegistrarTentativa`/`GerarHistoria` para saber a hora atual; os testes substituem por um `TimeProvider` falso). `IFilaDeReserva` não é registrada aqui: quem a implementa é a Infraestrutura (`ServicoDeReserva`, ver [infraestrutura.md](infraestrutura.md)).

## Testes

`tests/Idioma.Testes/Aplicacao/` testa os casos de uso com repositórios falsos, sem banco. `CriarContaTestes` e `EntrarTestes` (entrega 13) usam `ServicoDeContasFalso` e `FilaDeReservaFalsa` (que anota também `UsuariosRepostos`) para conferir as regras e mensagens, o nome normalizado, a recusa sem chamar o serviço e o pedido de reserva só quando a sessão abre.
