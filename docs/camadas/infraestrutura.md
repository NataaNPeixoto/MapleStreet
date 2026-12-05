# Camada de infraestrutura (`Idioma.Infraestrutura`)

Implementa as interfaces da Aplicação. Hoje: banco de dados com EF Core, contas com ASP.NET Identity (desde a entrega 13, ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)), voz neural local (Kokoro), o armazenamento de áudio em disco, o cliente do Gemini (geração de histórias, ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)) e o serviço de reserva em segundo plano (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)).

## Banco de dados

- **SQL Server LocalDB** em desenvolvimento. Connection string `Idioma` em `src/Idioma.Api/appsettings.json`.
- `IdiomaDbContext` herda `IdentityUserContext<ContaDeUsuario, int>` (desde a entrega 13: o contexto do Identity só com contas, sem papéis) e expõe `Contas`, `Usuarios`, `Niveis`, `Temas`, `Personagens`, `TemasPersonagens`, `Historias`, `Tentativas` e `PalavrasDosUsuarios`. Também implementa `IUnidadeDeTrabalho` (`Salvar` chama `SaveChangesAsync`): não há um objeto de unidade de trabalho separado, o próprio `DbContext` é registrado como essa interface.
- Cada entidade tem sua configuração em `Dados/Configuracoes/` (tabela, tamanhos, índices, relacionamentos e dados iniciais).
- Tabelas: `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` (chave composta `TemaId` + `PersonagemId`), `Usuarios`, `Historias`, `Tentativas`, `RespostasDasTentativas`, `PalavrasDosUsuarios` e `RegistrosDeGeracao` (desde a entrega 06); desde a entrega 13, as do Identity: `Contas`, `ClaimsDasContas`, `LoginsDasContas` e `TokensDasContas`.

### Tabelas `Tentativas`, `RespostasDasTentativas` e `PalavrasDosUsuarios`

- `TentativaConfiguracao`: chave `Id`; a propriedade calculada `Acerto` é ignorada pelo EF (`Ignore`); FK para `Historias` com `Restrict` e para `Usuarios` com `Restrict` (uma tentativa nunca é excluída em cascata ao excluir a história ou o usuário); índice composto `UsuarioId` + `ConcluidaEm` (é por aí que `RepositorioDeTentativas.ListarDoUsuario` consulta e ordena).
- `RespostaDaTentativaConfiguracao`: chave composta `TentativaId` + `IndiceDoPasso`; `RespostaDada` limitada a 200 caracteres. A relação com `Tentativa.Respostas` é configurada em `TentativaConfiguracao` (`HasMany().WithOne()`) com `Cascade`: apagar uma tentativa apaga suas respostas.
- `PalavraDoUsuarioConfiguracao`: chave composta `UsuarioId` + `Termo`; `Termo` limitado a 100 caracteres, `Traducao` a 200 e obrigatória; a propriedade calculada `PrecisaDeReforco` é ignorada; FK para `Usuarios` em cascata.

### Tabelas das contas (`Contas`, `ClaimsDasContas`, `LoginsDasContas`, `TokensDasContas`)

Desde a entrega 13 (ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)). O modelo vem do Identity (`base.OnModelCreating`, colunas em inglês — `UserName`, `NormalizedUserName`, `PasswordHash`, `LockoutEnd`, `AccessFailedCount`...); `IdiomaDbContext.OnModelCreating` só renomeia as tabelas para português, e `ContaDeUsuarioConfiguracao` liga a conta ao usuário: `UsuarioId` → `Usuarios` (1:1, `Restrict`) com **índice único** — um usuário tem uma conta só, e é esse índice que impede duas contas criadas ao mesmo tempo de herdarem o usuário 1. O índice único do Identity em `NormalizedUserName` (`UserNameIndex`, em maiúsculas) faz o nome de usuário ser único sem diferenciar maiúsculas. Claims, logins externos e tokens ficam vazios (não há login externo nem 2FA), mas o esquema do Identity os inclui.

### Tabela `Historias`

`HistoriaConfiguracao` grava `Origem` e `Situacao` como texto (`nvarchar(20)`), com FK para `Temas` em cascata (`TemaId`) e para `Usuarios` com `Restrict` (`UsuarioId`, nulo nas histórias-base) e um índice composto `TemaId` + `Origem` + `Situacao` (a consulta do `RepositorioDeHistorias` filtra por essas três colunas).

### Tabela `RegistrosDeGeracao`

Desde a entrega 06 (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)). `RegistroDeGeracaoConfiguracao`: chave `Id`; `Erros` limitado a `RegistroDeGeracao.TamanhoMaximoDosErros` (4000 caracteres) e obrigatório; FK para `Temas` e para `Usuarios` com `Restrict` (um registro de geração nunca é excluído em cascata); FK para `Historias` (`HistoriaId`, nulo numa tentativa reprovada) também com `Restrict`; índice composto `TemaId` + `CriadoEm`, usado por `RepositorioDeGeracao.SituacoesRecentes` para achar as últimas histórias geradas de um tema.

## Dados iniciais

Ficam em `HasData` nas configurações e, por isso, dentro da migration correspondente: a migration `Inicial` traz o usuário 1, o nível A2, os 4 temas, os 6 personagens fixos e os 4 figurantes, e quem participa de cada tema; a migration `AdicionaHistorias` traz a história-base do café (`Dados/HistoriasBase/HistoriaBaseDoCafe.cs`); a migration `AdicionaHistoriasBaseDosTemasENivelB1` (entrega 08) traz as histórias-base do restaurante, da saúde e farmácia e do trabalho, e o nível B1 (sem temas ainda). Para mudar um dado inicial: editar o `HasData` e gerar uma nova migration.

`NivelConfiguracao.HasData` grava o A2 (`Id = 1`, `Ordem = 2`) e, desde a entrega 08, o B1 (`Id = 2`, `Ordem = 3`, sem temas — aparece na tela inicial como próximo nível, "em breve"; a `Ordem = 1` fica livre para um futuro A1).

### Histórias-base

Uma por tema, em `Dados/HistoriasBase/`: `HistoriaBaseDoCafe`, e, desde a entrega 08, `HistoriaBaseDoRestaurante` ("A table for two" — alergia a amendoim, Oliver reclamando da batata frita, pedir a conta), `HistoriaBaseDaSaude` ("A bad headache" — febre e a posologia "two tablets every six hours") e `HistoriaBaseDoTrabalho` ("First day at the studio" — Maya ajuda a Lia no primeiro dia, Mrs. Carter marca uma reunião às dez e um prazo na sexta). Cada uma guarda o roteiro escrito à mão como `const string Json` (raw string literal). `HistoriaConfiguracao` grava esse texto no `HasData` passando por `.ReplaceLineEndings("\n")`: a raw string herda o final de linha (CRLF ou LF) de quem fez o checkout do repositório, e sem essa normalização o `dotnet ef migrations has-pending-model-changes` acusa uma mudança pendente sempre que o texto for lido num sistema com o final de linha diferente do usado ao gerar a migration. **Toda história-base nova deve normalizar o `Json` da mesma forma antes de entrar no `HasData`.**

## Migrations

```powershell
dotnet ef migrations add NomeDaMudanca --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

A API aplica as migrations pendentes ao iniciar (`PrepararBanco`). Para aplicar manualmente: `dotnet ef database update --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api`. A migration `AdicionaTentativasEPalavras` criou as três tabelas desta entrega; não alterou nenhum dado inicial (`HasData`) existente. A migration `RenomeiaVozEDefineVozes` (entrega 05) renomeia a coluna `VozAzure` para `Voz` (`RenameColumn`, sem perder dados) e atualiza o `HasData` dos 10 personagens com as vozes Kokoro iniciais. A migration `AdicionaRegistrosDeGeracao` (entrega 06) cria a tabela `RegistrosDeGeracao`, sem alterar nenhum dado inicial existente. A migration `AdicionaHistoriasBaseDosTemasENivelB1` (entrega 08) só insere dados (`InsertData`): as três histórias-base novas e o nível B1, sem alterar nenhuma tabela. A migration `AdicionaContas` (entrega 13) só cria as tabelas das contas e seus índices (`CREATE TABLE`/`CREATE INDEX`, conferido no script SQL), sem tocar em dados existentes: o progresso do usuário 1 continua lá até a primeira conta herdá-lo.

Se a API estiver rodando (e travando `bin/Debug`), gere migrations com `--configuration Release`.

## Repositórios

`RepositorioDeNiveis.ObterSeguinte` (desde a entrega 08, `Dados/RepositorioDeNiveis.cs`) lê sem rastreamento o nível de menor `Ordem` acima da ordem recebida (`Where(n => n.Ordem > ordem).OrderBy(n => n.Ordem).FirstOrDefaultAsync`) — usado por `ObterInicio` para achar o próximo nível; `null` se o atual já for o último.

`RepositorioDeUsuarios.ObterComNivelETemas` carrega usuário → nível → temas → participações → personagens sem rastreamento (`AsNoTracking`) e em consultas separadas (`AsSplitQuery`), para evitar a multiplicação de linhas dos `Include` encadeados. `ListarIdsComConta` (entrega 13) devolve o `UsuarioId` de cada conta, em ordem.

`RepositorioDeHistorias.ObterBaseDoTema` e `ObterPorId` carregam, da mesma forma (`AsNoTracking` + `AsSplitQuery`), a história com o tema, as participações e os personagens — a primeira filtrando por tema e por `Origem = Base`/`Situacao = Pronta`, a segunda pelo id. `ListarBasesProntas` traz todas as histórias-base prontas com o tema (sem participações), uma por tema, usada por `ObterInicio` para saber quais temas têm história.

`RepositorioDeTentativas.Adicionar` só marca a tentativa para inserção (`banco.Tentativas.Add`); quem grava é a unidade de trabalho. `ListarDoUsuario` lê sem rastreamento, incluindo a história e o tema de cada tentativa (`Include(t => t.Historia!).ThenInclude(h => h.Tema)`), ordenada da mais recente para a mais antiga. `UsuarioJaJogou` (desde 2026-12-05) é um `AnyAsync` por usuário e história.

**Atenção:** esse `Include` da história traz também a coluna `Conteudo` (o JSON do roteiro) de cada história distinta jogada. Não é possível evitar isso com `Include` sem deixar de rastrear a entidade `Historia` como está hoje; aceito por ora (uso pessoal, poucas tentativas) — ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md). Se o volume crescer, a alternativa é projetar só os campos necessários em vez de `Include`.

`RepositorioDePalavras.ListarDoUsuario` lê **com** rastreamento (sem `AsNoTracking`): `RegistrarTentativa` altera as palavras existentes diretamente nessas instâncias, e a unidade de trabalho grava as alterações junto com a tentativa nova.

`RepositorioDePersonagens.ObterVoz` (`Dados/RepositorioDePersonagens.cs`) lê sem rastreamento só a coluna `Voz` pelo `Codigo`, devolvendo `null` se o personagem não existir ou não tiver voz preenchida.

`RepositorioDeHistorias.ObterGeradaPronta` traz a história gerada (`Origem = Gerada`, `Situacao = Pronta`) mais antiga do usuário num tema, com tema e participantes (mesmo padrão `AsNoTracking` + `AsSplitQuery` das demais consultas desta classe); `MarcarComoJogada` grava direto no banco, sem passar pela unidade de trabalho (`ExecuteUpdateAsync`, só muda `Situacao` para `Jogada`, e só se a história ainda for `Gerada`/`Pronta` — ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)).

`RepositorioDeGeracao` (`Dados/RepositorioDeGeracao.cs`, desde a entrega 06): `Adicionar`/`AdicionarHistoria` só marcam para inserção (quem grava é a unidade de trabalho); `SituacoesRecentes` lê, sem rastreamento, a `situacao` das histórias geradas do usuário num tema, da mais recente para a mais antiga — lendo o JSON de `Conteudo` só até o campo `situacao` (`JsonDocument.Parse`, sem desserializar a história inteira), e ignorando silenciosamente (`null`) um conteúdo que não esteja no formato atual; `ObterTemaParaGeracao` carrega o tema com o nível e os participantes (com o personagem de cada um), para montar o `PedidoDeGeracao`.

## Contas (`Contas/`)

Desde a entrega 13 (ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)).

- **`ContaDeUsuario`:** `IdentityUser<int>` + `UsuarioId`/`Usuario` (o `Usuario` do domínio, dono do progresso).
- **`CadastroDeContas.Criar(nome, senha)`:** devolve a conta criada, ou `null` se o nome já estiver em uso. Enquanto o usuário 1 (`UsuarioDoProgressoAnterior`) não tem conta, a nova conta o **herda**: `UsuarioId = 1` e o `Nome` do usuário 1 passa a ser o nome de usuário, gravados no mesmo `SaveChanges` do `UserManager.CreateAsync` (uma transação). Depois, cada conta ganha um `Usuario` novo (nível `CodigoDoNivelInicial` = A2, `CriadoEm` pelo `TimeProvider`), também no mesmo `SaveChanges`. Corrida: se duas contas tentarem herdar ao mesmo tempo, o índice único em `Contas.UsuarioId` recusa a segunda (`DbUpdateException`); o cadastro limpa o rastreador e, se o nome não tiver sido tomado no meio tempo, cria a conta com um usuário novo. `DuplicateUserName` do Identity (ou a mesma corrida no índice do nome) → `null`.
- **`ServicoDeContas`** (`IServicoDeContas`): `CriarEEntrar` = cadastro + `SignInManager.SignInAsync(conta, isPersistent: false)`; `Entrar` = `FindByNameAsync` (normalizado, sem diferenciar maiúsculas) + `PasswordSignInAsync(conta, senha, lembrar, lockoutOnFailure: true)` — `Succeeded` → `Aberta` com o `UserName` gravado, `IsLockedOut` → `Bloqueada`, o resto (inclusive conta inexistente) → `Incorreta`; `Sair` = `SignOutAsync`. O esquema do cookie é registrado pela API (ver [api.md](api.md)).
- **`FabricaDeClaimsDaConta`:** `UserClaimsPrincipalFactory` que acrescenta a claim `TiposDeClaim.UsuarioId` (`idioma.usuario`) ao cookie; também usada quando o Identity revalida o carimbo de segurança.
- **`AdicionarContas()`** (chamado por `AdicionarInfraestrutura`; também usado pelos testes do cadastro): `AddIdentityCore<ContaDeUsuario>` com `AllowedUserNameCharacters = RegrasDaConta.CaracteresDoNome`, e-mail não exigido, senha de no mínimo 8 sem outras exigências, bloqueio de 5 tentativas por 5 minutos (`AllowedForNewUsers`); `AddEntityFrameworkStores<IdiomaDbContext>`, `AddSignInManager`, `AddClaimsPrincipalFactory<FabricaDeClaimsDaConta>`; `CadastroDeContas` e `IServicoDeContas` *scoped*.
- **Testes:** `CadastroDeContasTestes` usa um banco LocalDB próprio (`IdiomaTestesContas`, criado pela fixture `BancoDasContas` e apagado no fim; limpo antes de cada teste), porque no `IdiomaTestes` da coleção `Api` o usuário 1 já tem conta. Cobre a herança com renomeação, a segunda conta com usuário novo no A2, o nome repetido em outra caixa e 6 cadastros simultâneos (só um herda).

## Voz (Kokoro)

Desde a entrega 05, a voz roda localmente — ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) (substitui o [ADR 003](../decisoes/003-voz-azure-com-cache.md), Azure AI Speech, descartado por não ser possível criar a conta Microsoft necessária).

### `GeradorDeVozKokoro` (`Voz/GeradorDeVozKokoro.cs`)

Implementa `IGeradorDeVoz` como *singleton*, com `IDisposable`. Sintetiza com o modelo `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped` (arquivo `onnx/model.onnx`, fp32, ~325 MB, Apache-2.0 — até 2026-12 era o `onnx/model_fp16.onnx`, que gera áudio mudo em algumas frases; ver "Áudio mudo" no [ADR 010](../decisoes/010-voz-local-com-kokoro.md)) chamando o ONNX Runtime **direto**: o `KokoroWavSynthesizer` da biblioteca `KokoroSharp.CPU` 0.8.4 (MIT) não aceita esse modelo (nomes de entrada/saída diferentes — `input_ids`/`durations`). `GeradorDeVozKokoro` reaproveita só as peças públicas da biblioteca: `Tokenizer.Tokenize` (fonemização via `MisakiSharp`, Apache-2.0, sem depender do `espeak`/`espeak-ng` GPL), `KokoroVoiceManager` (estilo de cada voz), `PhonemeTimestamp.FromModelOutput` (duração de cada fonema → tempo) e `KokoroPlayback.PostProcessSamples` (corta o silêncio das pontas e devolve quanto foi cortado do início, usado para deslocar os tempos dos fonemas). O WAV (PCM16 mono 24 kHz) é montado à mão (cabeçalho RIFF de 44 bytes + amostras com `Clamp` em ±1).

- `Carregar(caminho)`: cria a `InferenceSession` (`IntraOpNumThreads = Environment.ProcessorCount`, `InterOpNumThreads = 1`) e confere que o modelo tem as saídas `waveform` e `durations` (senão lança — é a variante errada do Kokoro). Só depois disso `Pronto` fica verdadeiro.
- `Gerar`: uma síntese por vez (`SemaphoreSlim(1,1)`, respeitando o `CancellationToken` na espera); cada fonema devolvido é limitado à duração real do áudio (o modelo estima durações que passam do fim). Antes de montar o WAV, confere as amostras (`VerificacaoDeAudio.AmostrasAudiveis`): qualquer NaN/infinito ou pico abaixo de 0,01 lança `VozFalhouNoTexto` (Aplicação) — o áudio mudo nunca é devolvido nem guardado. Não repete a síntese: a saída do modelo é determinística e ajustes pequenos (velocidade 0,99/1,01, otimizações de grafo desligadas) não resolveram no diagnóstico.
- `Tokenizar` e `ObterVoz` são `internal` (`InternalsVisibleTo("Idioma.Testes")` em `AssemblyInfo.cs`) para os testes exercitarem a tokenização e a busca de voz sem carregar o modelo ONNX real; lançam `TextoOuVozInvalidos` (nunca `ArgumentException`) para texto sem fonema reconhecível ou voz inexistente, para a API nunca devolver `500` nesses casos.
- **Medidas** (máquina de desenvolvimento): carga do modelo ~2–4 s; síntese fria (primeira depois de carregar) ~3–3,7 s; quente ~1,6–2,6 s por fala; do cache em disco, ~70 ms. Com o modelo fp16 carregado, a API usava **~0,9–1 GB de RAM**; com o fp32 (padrão desde 2026-12), ~270 MB a mais (~1,2 GB de working set depois de sintetizar as histórias-base), com síntese média igual ou mais rápida (~2,3 s contra ~3,2 s) — ver "Áudio mudo" no ADR 010. Relevante para a escolha de hospedagem ao publicar.

### `PreparadorDaVoz` (`Voz/PreparadorDaVoz.cs`)

`BackgroundService` que, ao subir a API (se `Voz:Habilitada`), baixa o modelo (se ainda não existir no caminho resolvido) e carrega o `GeradorDeVozKokoro` — tudo fora do caminho de inicialização (`Task.Yield()` logo no início), então nunca atrasa o startup. Enquanto isso, `IGeradorDeVoz.Pronto` é falso e a API responde `503` (o front usa a voz do navegador).

- Download: `HttpClient` com timeout total de 30 min (`TimeoutTotalDoDownload`) e aborta se passar 2 min sem receber nenhum byte novo (`TimeoutSemProgresso`, reiniciado a cada leitura); grava num `<caminho>.baixando` e move por cima do destino só ao terminar. Qualquer falha (erro de rede, cancelamento, API parando) apaga o `.baixando` parcial. Loga o progresso a cada 10%.
- Se o modelo baixado não carregar, o erro é logado orientando apagar o arquivo para forçar um novo download na próxima subida; a API continua no ar com o fallback do navegador.

### `OpcoesDaVoz` (`Voz/OpcoesDaVoz.cs`)

Seção `Voz` do `appsettings.json`: `UrlDoModelo`, `PastaDosAudios` (vazio = `%LOCALAPPDATA%\Idioma\audios`), `CaminhoDoModelo` (vazio = `%LOCALAPPDATA%\Idioma\modelos\<nome do arquivo de UrlDoModelo>`) e `Habilitada` (falso nos testes — ver `FabricaDaApi` em [api.md](api.md)). Os métodos `ResolverPastaDosAudios`/`ResolverCaminhoDoModelo` sempre devolvem caminhos absolutos.

### `ArmazenamentoDeAudiosEmDisco` (`Audios/ArmazenamentoDeAudiosEmDisco.cs`)

Implementa `IArmazenamentoDeAudios` como *singleton*. Cada áudio vira dois arquivos em `<pasta>/<2 primeiros hex do hash>/`: `<hash>.wav` e `<hash>.json` (duração e fonemas, em camelCase). `Guardar` grava o WAV antes do JSON (`ObterDados` só considera o áudio pronto quando os dois existem) e os dois são gravados **atomicamente**: um arquivo temporário (`<caminho>.<guid>.tmp`) é escrito por inteiro e só então movido (`File.Move(..., overwrite: true)`) por cima do destino — nunca fica um arquivo pela metade. Se dois pedidos iguais chegam ao mesmo tempo e o segundo tenta mover por cima de um WAV que o primeiro já está servindo (aberto para leitura), o Windows recusa a troca; como o conteúdo seria idêntico (mesmo hash), o arquivo já gravado simplesmente fica. O hash é validado (`^[0-9a-f]{64}$`) de novo neste ponto — defesa em profundidade, mesmo já validado em `PrepararAudio`/`ObterArquivoDeAudio` — porque esta classe é quem efetivamente toca o disco.

Ao ler (`ObterDados`), o WAV é conferido (`VerificacaoDeAudio.WavAudivel`, só para o WAV PCM16 de cabeçalho de 44 bytes que o gerador monta; qualquer outro conteúdo é aceito como está): se for mudo — gravado antes da correção do áudio mudo —, o JSON e o WAV são apagados e `ObterDados` devolve nulo, então `PrepararAudio` gera de novo. Ler o WAV (~50–150 kB) custa pouco perto da síntese, e a verificação fica onde o cache é lido, sem varrer a pasta toda na subida. Se o WAV estiver aberto (sendo servido) e o Windows recusar apagar, ele fica e o próximo `Guardar` o substitui.

### `VerificacaoDeAudio` (`Audios/VerificacaoDeAudio.cs`)

Classe estática `internal` (testada em `VerificacaoDeAudioTestes`): `AmostrasAudiveis(amostras)` é falso com qualquer NaN/infinito ou pico abaixo de `PicoMinimo` (0,01; a fala normal fica em 0,3–0,7); `WavAudivel(bytes)` aplica o mesmo limiar em PCM16 (~327). Usada pelo `GeradorDeVozKokoro` (antes de montar o WAV) e pelo `ArmazenamentoDeAudiosEmDisco` (ao ler do cache).

## Gemini

Desde a entrega 06 (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)): gera e revisa histórias, "com trilhos" (cenário, situações e vocabulário-alvo do tema, fichas de personalidade). Isolado atrás de `IGeradorDeHistorias`/`IRevisorDeHistorias` (Aplicação, ver [aplicacao.md](aplicacao.md)).

### `ClienteGemini` (`Gemini/ClienteGemini.cs`)

*Singleton*. Chama `POST {UrlBase}/models/{Modelo}:generateContent`, pedindo saída estruturada (`generationConfig.responseJsonSchema`). A chave vai só no cabeçalho `x-goog-api-key`, nunca na URL nem em log.

- **Uma chamada por vez:** `SemaphoreSlim(1,1)` serializa as chamadas, com um intervalo mínimo entre o início de duas (`OpcoesDoGemini.IntervaloMinimoEntreChamadas`, 7 s — limite por minuto do plano gratuito), medido com `TimeProvider.GetTimestamp`/`GetElapsedTime`.
- **Sem chave:** `GeracaoIndisponivel`, com a mensagem orientando `dotnet user-secrets set "Gemini:Chave" ...`.
- **`429`:** espera o `Retry-After` do cabeçalho ou o `retryDelay` do corpo (`google.rpc.RetryInfo`, ex. `"34s"`; sem nenhum dos dois, `EsperaPadraoApos429` = 30 s) e tenta **uma** vez mais, com o mesmo modelo — **se** a espera pedida não passar de `EsperaMaximaApos429` (90 s). Se passar (cota diária esgotada — não adianta esperar) ou se o segundo `429` também vier com espera longa, a chamada tenta **uma** vez o `OpcoesDoGemini.ModeloReserva` em vez de esperar, respeitando o mesmo intervalo mínimo entre chamadas (desde a entrega 07, ver "Nota" no [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md) e o [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)); sem `ModeloReserva`, ou se a reserva também responder `429`/`5xx`, `GeracaoIndisponivel`. Um segundo `429` com espera curta desiste direto (sem tentar a reserva), como antes desta entrega.
- **`500`/`502`/`503`/`504`** (erro passageiro do Google — no teste real, o `503` de alta demanda do modelo principal foi o caso comum): tenta de novo **uma** vez com o `OpcoesDoGemini.ModeloReserva`, respeitando o mesmo intervalo mínimo entre chamadas; se `ModeloReserva` estiver vazio, ou a reserva também responder um desses status, `GeracaoIndisponivel`. Qual modelo gerou a resposta usada é sempre logado (`Information`).
- **Tempo esgotado no principal** (desde 2026-12-05): com `ModeloReserva` configurado, a chamada ao `Modelo` tem um tempo-limite próprio, menor (`OpcoesDoGemini.TempoLimiteDoPrincipal`, 45 s); se estourar, a **mesma** chamada vai **uma** vez para o `ModeloReserva`, com o `TempoLimite` normal (120 s) e respeitando o intervalo mínimo (`EnviarAoPrincipal`). A resposta da reserva é final: qualquer status fora de `200`, ou outro tempo esgotado, vira `GeracaoIndisponivel` (sem nova tentativa). Vale também para a segunda chamada ao principal depois de um `429` curto. O cancelamento pedido por quem chama (o token recebido) continua sendo cancelamento — nunca cai na reserva. Sem `ModeloReserva`, o principal usa o `TempoLimite`. Motivo: no uso real, o `gemini-3.8-flash` passou a não responder em 120 s e a reposição da reserva só reagendava, deixando o aluno na história-base já jogada.
- **Qualquer outro status fora de `200`** (`402`, outros `4xx`), erro de rede (`HttpRequestException`) ou tempo esgotado da reserva/sem reserva (`OpcoesDoGemini.TempoLimite`, 120 s, via um `CancellationTokenSource` ligado ao token recebido): `GeracaoIndisponivel` direto, com a `error.message` do corpo do Google resumida em até 500 caracteres (`MensagemDeErro`) — nunca a chave, que nem chega a ir no corpo.
- **Resposta bloqueada ou sem conteúdo** (`finishReason` diferente de `STOP`, sem candidatos ou texto vazio): `InvalidOperationException`, para reprovar só aquela tentativa (`GerarHistoria` trata isso separado de `GeracaoIndisponivel`). Partes de "pensamento" (`thought: true`) são ignoradas ao montar o texto (`ExtrairTexto`).
- Registrado como `AddHttpClient(ClienteGemini.NomeDoHttpClient, cliente => cliente.Timeout = Timeout.InfiniteTimeSpan)`: o tempo-limite é todo controlado por chamada dentro do `ClienteGemini`, não pelo `HttpClient`.

### `SchemaDaHistoria` (`Gemini/SchemaDaHistoria.cs`)

Monta o JSON Schema do contrato da história (spec §7.2) para o `responseJsonSchema`, por pedido (o `falante` só aceita os códigos dos participantes daquele tema). `passos` é um array de `anyOf` de 6 formas de objeto — uma por tipo de passo (`narracao`, `fala`, `compreensao`, `suaVez`, `escuta`, `completar`), cada uma com `tipo` num `enum` de um único valor e os campos obrigatórios daquele tipo (`required` em todos). O schema garante só a forma; o conteúdo (regras de negócio) é todo do `ValidadorDeHistoria` (Domínio, ver [dominio.md](dominio.md)). O `anyOf` é aceito sem erro pelo `gemini-3.5-flash-lite` (confirmado no teste real, ver "Resultados do teste real" no [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)).

### `MontadorDoPrompt` (`Gemini/MontadorDoPrompt.cs`)

Monta os textos enviados ao Gemini, sempre em inglês (o conteúdo em português pedido à IA fica descrito em inglês nas instruções):

- `InstrucaoDoGerador`: as regras fixas do nível e da estrutura da história (8 a 14 falas, exatamente 4 interações, uma de cada tipo, nunca seguidas, no máximo `ValidadorDeHistoria.MaximoDePalavrasPorFrasePadrao` palavras por frase inglesa — a mesma constante do Domínio, nunca pode divergir dela), o formato de cada tipo de passo e um exemplo de formato (a história-base do café, compactada numa linha só como referência de forma, pedindo uma situação diferente).
- `PedidoDoGerador`: tema, cenário, participantes com ficha, situações possíveis, vocabulário-alvo, situações recentes (para não repetir) e palavras de reforço; na 2ª/3ª tentativa, acrescenta os erros da tentativa anterior (`PedidoDeGeracao.ErrosDaTentativaAnterior`), pedindo para evitá-los.
- `InstrucaoDoRevisor`/`PedidoDoRevisor`: instrui o revisor a só marcar `"erro"` para gramática errada, frase não natural para um nativo americano, tradução errada, opção correta ambígua/duplicada ou conteúdo inadequado — o resto é `"sugestao"`.

### `GeradorDeHistoriasGemini` e `RevisorDeHistoriasGemini` (`Gemini/`)

Implementam `IGeradorDeHistorias` (temperatura 0,9 — mais variedade) e `IRevisorDeHistorias` (temperatura 0,2 — mais consistência), ambos chamando `ClienteGemini.GerarJson` com o prompt de `MontadorDoPrompt` e o schema correspondente (`SchemaDaHistoria.Montar` ou o schema fixo de problemas do revisor, `{ problemas: [{ gravidade, passo, descricao }] }`). `RevisorDeHistoriasGemini.Ler` normaliza qualquer `gravidade` que não seja exatamente `"sugestao"` como `"erro"` — na dúvida, reprova; um JSON fora do formato esperado vira `InvalidOperationException` (reprova só aquela tentativa).

### `OpcoesDoGemini` (`Gemini/OpcoesDoGemini.cs`)

Seção `Gemini` do `appsettings.json`: `Modelo` (`gemini-3.8-flash`), `ModeloReserva` (`gemini-3.5-flash-lite`, usado quando o principal responder `500`/`502`/`503`/`504`; vazio desliga a reserva), `UrlBase`, `IntervaloMinimoEntreChamadas` (7 s), `TempoLimite` (120 s) e `TempoLimiteDoPrincipal` (45 s, o limite do `Modelo` quando há `ModeloReserva`; estourou, a chamada vai para a reserva). `Chave` **nunca** vai no `appsettings.json`: fica só no user-secrets do projeto da API (`Gemini:Chave`, ver [guias/configurar-ambiente.md](../guias/configurar-ambiente.md)); nos testes de integração, `FabricaDaApi` configura `Gemini:Chave` como string vazia e troca `IGeradorDeHistorias`/`IRevisorDeHistorias` por dublês — o Gemini real nunca é chamado nos testes.

## Reserva

Desde a entrega 07 (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)): repõe automaticamente a próxima história de cada tema, em segundo plano. Isolado atrás de `IFilaDeReserva` (Aplicação, ver [aplicacao.md](aplicacao.md)), que o resto do código usa para enfileirar um pedido sem conhecer a fila nem o `BackgroundService` por trás dela.

### `ServicoDeReserva` (`Reserva/ServicoDeReserva.cs`)

*Singleton*, registrado nos três papéis que implementa: `IFilaDeReserva` (para quem enfileira pedidos, ex. `RegistrarTentativa`), `IEstadoDaReserva` (desde 2026-12-05, para quem pergunta se um tema está em preparo, ex. `ObterInicio`) e `IHostedService`/`BackgroundService` (para o host chamar `ExecuteAsync`).

- **Fila em memória:** `Channel<PedidoDeReserva>` sem limite, com um único consumidor (`SingleReader = true`); um `HashSet` de pendentes (protegido por um `Lock`) evita duplicar o mesmo usuário+tema enquanto ele ainda não foi atendido. A fila **não sobrevive a um reinício** da API — é reconstruída enfileirando de novo os temas configurados de cada usuário com conta ao subir.
- **`EnfileirarTodosOsTemas(usuarioId)`** (desde a entrega 13): enfileira, na ordem, cada tema de `OpcoesDaReserva.TemasParaRepor()` para o usuário — chamado por `CriarConta` e `Entrar` (Aplicação) e na subida.
- **Um escopo de DI por pedido:** `IServiceScopeFactory.CreateAsyncScope()` resolve um `ReporReserva` scoped para cada pedido atendido (`Atender`), do mesmo jeito que um request HTTP resolveria — nenhum `DbContext` é compartilhado entre pedidos.
- **Ao subir** (`ExecuteAsync`): libera a inicialização da API com `Task.Yield()` logo no início (nunca atrasa o startup); se `Reserva:Habilitada` for falso, loga e termina sem subir a fila. Senão, espera `Reserva:AtrasoAoIniciar` (`TimeProvider`, para testar sem esperar de verdade), lê num escopo próprio os usuários com conta (`IRepositorioDeUsuarios.ListarIdsComConta`; uma falha nessa leitura só é logada, e a fila segue atendendo os outros gatilhos), enfileira `EnfileirarTodosOsTemas` de cada um e começa a consumir a fila (`fila.Reader.ReadAllAsync`). Até a entrega 12, repunha só `Reserva:UsuarioId` (1), configuração removida na entrega 13.
- **Reagendamento:** um pedido que lança `GeracaoIndisponivel` (via `ReporReserva` → `GerarHistoria`) é reagendado com espera crescente — `EsperasAposIndisponivel` = 1, 5 e 15 min —, contada por usuário+tema (`indisponiveisSeguidas`); depois da terceira espera, desiste (loga `Warning`) até o próximo gatilho. `Enfileirar` (qualquer gatilho novo, incluindo os da subida) zera essa contagem antes de colocar o pedido na fila — um problema passageiro não atrasa pedidos futuros. Qualquer outra exceção só é logada (`Error`) e a fila segue para o próximo pedido.
- **Estado consultável (`EstaPreparando`, desde 2026-12-05):** um usuário+tema está "em preparo" enquanto o pedido está nos pendentes (na fila), é o que está sendo atendido agora (`emAndamento`) ou espera um reagendamento (`aguardandoReagendamento`, preenchido em `Reagendar` e esvaziado quando o pedido volta para a fila ou a API para). Tudo sob o mesmo `Lock` da fila. Depois que a reserva desiste (terceiro reagendamento), ou com `Reserva:Habilitada = false`, devolve falso. Uma reposição que acha a gerada pronta (`JaHavia`) também conta como "em preparo" enquanto completa os áudios — quem consulta (`ObterInicio`) ignora o estado quando já há gerada pronta.
- **Ao atender com sucesso:** loga (`Information`) a situação (`JaHavia`/`Gerada`/`Reprovada`), o id da história, o tempo gasto e os áudios preparados/pendentes (`ResultadoDaReposicao`, ver [aplicacao.md](aplicacao.md)) — é o que aparece no console ao acompanhar a reserva (ver [guias/configurar-ambiente.md](../guias/configurar-ambiente.md)).

### `OpcoesDaReserva` (`Reserva/OpcoesDaReserva.cs`)

Seção `Reserva` do `appsettings.json`: `Habilitada` (padrão `true`; `false` desliga tudo — `Enfileirar` ignora os pedidos e o `BackgroundService` não sobe a fila nem repõe nada ao iniciar), `Temas` (lista; vazia usa `TemasPadrao` — desde a entrega 08, os 4 temas do A2 (`["cafe", "restaurante", "saude", "trabalho"]`, também o padrão do `appsettings.json`) — sem valor inicial na propriedade, para o *binder* da configuração não acrescentar os itens configurados a uma lista já preenchida) e `AtrasoAoIniciar` (padrão 20 s). `UsuarioId` saiu na entrega 13: a reserva repõe os usuários com conta. `TemasParaRepor()` resolve a lista efetiva (o padrão, ou os temas configurados sem vazios, aparados e sem repetição). Como a fila é sequencial (um pedido por vez, respeitando o intervalo mínimo entre chamadas ao Gemini), repor os 4 temas ao subir leva cerca de 1 minuto por tema.

## Registro

`AdicionarInfraestrutura()` registra o `DbContext`, os repositórios (`IRepositorioDeUsuarios`, `IRepositorioDeNiveis`, `IRepositorioDeHistorias`, `IRepositorioDeTentativas`, `IRepositorioDePalavras`, `IRepositorioDePersonagens`, `IRepositorioDeGeracao`) e `IUnidadeDeTrabalho` apontando para a instância do `IdiomaDbContext` já resolvida no mesmo escopo (`provedor.GetRequiredService<IdiomaDbContext>()`). A connection string é lida quando o `DbContext` é criado, o que permite aos testes de integração apontar para outro banco.

Também registra `OpcoesDaVoz` (`BindConfiguration`), `IArmazenamentoDeAudios`/`GeradorDeVozKokoro` como *singletons* (`IGeradorDeVoz` resolve para a mesma instância de `GeradorDeVozKokoro`) e `PreparadorDaVoz` como `IHostedService` (`AddHostedService`); `OpcoesDoGemini` (`BindConfiguration`), `ClienteGemini` como *singleton* e `IGeradorDeHistorias`/`IRevisorDeHistorias` como *scoped*; e, desde a entrega 07, `OpcoesDaReserva` (`BindConfiguration`) e `ServicoDeReserva` como *singleton*, com `IFilaDeReserva` e o `IHostedService` resolvendo para essa mesma instância (`provedor.GetRequiredService<ServicoDeReserva>()`).

## Pacotes

`System.Security.Cryptography.Pkcs` está fixado em 10.0.14 no `.csproj` para substituir a versão com alertas de segurança que o `Microsoft.Data.SqlClient` traz. Quando o SqlClient trouxer uma versão corrigida, essa referência pode sair.

`KokoroSharp.CPU` 0.8.4 (MIT) traz o `Microsoft.ML.OnnxRuntime` e o fonemizador `MisakiSharp` (Apache-2.0) — ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md).

`Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.14 (desde a entrega 13) traz o Identity e seus *stores* do EF Core. Como o `SignInManager` só existe no framework compartilhado do ASP.NET Core, o projeto tem `<FrameworkReference Include="Microsoft.AspNetCore.App" />` — e, por isso, os pacotes `Microsoft.Extensions.*` que referenciava explicitamente (`Http`, `Hosting.Abstractions`, `Configuration.*`, `Options.ConfigurationExtensions`) saíram do `.csproj`: já vêm do framework (o `AddHttpClient` do `ClienteGemini` continua o mesmo). O projeto de testes (`Idioma.Testes`) usa `JsonSchema.Net` só para conferir, nos testes, que o schema montado por `SchemaDaHistoria` tem a forma esperada — nunca referenciado pela Infraestrutura em produção.
