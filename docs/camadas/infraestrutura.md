# Camada de infraestrutura (`Idioma.Infraestrutura`)

Implementa as interfaces da Aplicação. Hoje: banco de dados com EF Core, voz neural local (Kokoro) e o armazenamento de áudio em disco. Na próxima entrega: cliente do Gemini.

## Banco de dados

- **SQL Server LocalDB** em desenvolvimento. Connection string `Idioma` em `src/Idioma.Api/appsettings.json`.
- `IdiomaDbContext` expõe `Usuarios`, `Niveis`, `Temas`, `Personagens`, `TemasPersonagens`, `Historias`, `Tentativas` e `PalavrasDosUsuarios`. Também implementa `IUnidadeDeTrabalho` (`Salvar` chama `SaveChangesAsync`): não há um objeto de unidade de trabalho separado, o próprio `DbContext` é registrado como essa interface.
- Cada entidade tem sua configuração em `Dados/Configuracoes/` (tabela, tamanhos, índices, relacionamentos e dados iniciais).
- Tabelas: `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` (chave composta `TemaId` + `PersonagemId`), `Usuarios`, `Historias`, `Tentativas`, `RespostasDasTentativas` e `PalavrasDosUsuarios`.

### Tabelas `Tentativas`, `RespostasDasTentativas` e `PalavrasDosUsuarios`

- `TentativaConfiguracao`: chave `Id`; a propriedade calculada `Acerto` é ignorada pelo EF (`Ignore`); FK para `Historias` com `Restrict` e para `Usuarios` com `Restrict` (uma tentativa nunca é excluída em cascata ao excluir a história ou o usuário); índice composto `UsuarioId` + `ConcluidaEm` (é por aí que `RepositorioDeTentativas.ListarDoUsuario` consulta e ordena).
- `RespostaDaTentativaConfiguracao`: chave composta `TentativaId` + `IndiceDoPasso`; `RespostaDada` limitada a 200 caracteres. A relação com `Tentativa.Respostas` é configurada em `TentativaConfiguracao` (`HasMany().WithOne()`) com `Cascade`: apagar uma tentativa apaga suas respostas.
- `PalavraDoUsuarioConfiguracao`: chave composta `UsuarioId` + `Termo`; `Termo` limitado a 100 caracteres, `Traducao` a 200 e obrigatória; a propriedade calculada `PrecisaDeReforco` é ignorada; FK para `Usuarios` em cascata.

### Tabela `Historias`

`HistoriaConfiguracao` grava `Origem` e `Situacao` como texto (`nvarchar(20)`), com FK para `Temas` em cascata (`TemaId`) e para `Usuarios` com `Restrict` (`UsuarioId`, nulo nas histórias-base) e um índice composto `TemaId` + `Origem` + `Situacao` (a consulta do `RepositorioDeHistorias` filtra por essas três colunas).

## Dados iniciais

Ficam em `HasData` nas configurações e, por isso, dentro da migration correspondente: a migration `Inicial` traz o usuário 1, o nível A2, os 4 temas, os 6 personagens fixos e os 4 figurantes, e quem participa de cada tema; a migration `AdicionaHistorias` traz a história-base do café (`Dados/HistoriasBase/HistoriaBaseDoCafe.cs`). Para mudar um dado inicial: editar o `HasData` e gerar uma nova migration.

### Histórias-base

`HistoriaBaseDoCafe` guarda o roteiro do café escrito à mão, como `const string Json` (raw string literal). `HistoriaConfiguracao` grava esse texto no `HasData` passando por `.ReplaceLineEndings("\n")`: a raw string herda o final de linha (CRLF ou LF) de quem fez o checkout do repositório, e sem essa normalização o `dotnet ef migrations has-pending-model-changes` acusa uma mudança pendente sempre que o texto for lido num sistema com o final de linha diferente do usado ao gerar a migration. **Toda história-base nova deve normalizar o `Json` da mesma forma antes de entrar no `HasData`.**

## Migrations

```powershell
dotnet ef migrations add NomeDaMudanca --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

A API aplica as migrations pendentes ao iniciar (`PrepararBanco`). Para aplicar manualmente: `dotnet ef database update --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api`. A migration `AdicionaTentativasEPalavras` criou as três tabelas desta entrega; não alterou nenhum dado inicial (`HasData`) existente. A migration `RenomeiaVozEDefineVozes` (entrega 05) renomeia a coluna `VozAzure` para `Voz` (`RenameColumn`, sem perder dados) e atualiza o `HasData` dos 10 personagens com as vozes Kokoro iniciais.

## Repositórios

`RepositorioDeUsuarios.ObterComNivelETemas` carrega usuário → nível → temas → participações → personagens sem rastreamento (`AsNoTracking`) e em consultas separadas (`AsSplitQuery`), para evitar a multiplicação de linhas dos `Include` encadeados.

`RepositorioDeHistorias.ObterBaseDoTema` e `ObterPorId` carregam, da mesma forma (`AsNoTracking` + `AsSplitQuery`), a história com o tema, as participações e os personagens — a primeira filtrando por tema e por `Origem = Base`/`Situacao = Pronta`, a segunda pelo id. `ListarBasesProntas` traz todas as histórias-base prontas com o tema (sem participações), uma por tema, usada por `ObterInicio` para saber quais temas têm história.

`RepositorioDeTentativas.Adicionar` só marca a tentativa para inserção (`banco.Tentativas.Add`); quem grava é a unidade de trabalho. `ListarDoUsuario` lê sem rastreamento, incluindo a história e o tema de cada tentativa (`Include(t => t.Historia!).ThenInclude(h => h.Tema)`), ordenada da mais recente para a mais antiga.

**Atenção:** esse `Include` da história traz também a coluna `Conteudo` (o JSON do roteiro) de cada história distinta jogada. Não é possível evitar isso com `Include` sem deixar de rastrear a entidade `Historia` como está hoje; aceito por ora (uso pessoal, poucas tentativas) — ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md). Se o volume crescer, a alternativa é projetar só os campos necessários em vez de `Include`.

`RepositorioDePalavras.ListarDoUsuario` lê **com** rastreamento (sem `AsNoTracking`): `RegistrarTentativa` altera as palavras existentes diretamente nessas instâncias, e a unidade de trabalho grava as alterações junto com a tentativa nova.

`RepositorioDePersonagens.ObterVoz` (`Dados/RepositorioDePersonagens.cs`) lê sem rastreamento só a coluna `Voz` pelo `Codigo`, devolvendo `null` se o personagem não existir ou não tiver voz preenchida.

## Voz (Kokoro)

Desde a entrega 05, a voz roda localmente — ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) (substitui o [ADR 003](../decisoes/003-voz-azure-com-cache.md), Azure AI Speech, descartado por não ser possível criar a conta Microsoft necessária).

### `GeradorDeVozKokoro` (`Voz/GeradorDeVozKokoro.cs`)

Implementa `IGeradorDeVoz` como *singleton*, com `IDisposable`. Sintetiza com o modelo `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped` (arquivo `onnx/model_fp16.onnx`, ~156 MB, Apache-2.0) chamando o ONNX Runtime **direto**: o `KokoroWavSynthesizer` da biblioteca `KokoroSharp.CPU` 0.8.4 (MIT) não aceita esse modelo (nomes de entrada/saída diferentes — `input_ids`/`durations`). `GeradorDeVozKokoro` reaproveita só as peças públicas da biblioteca: `Tokenizer.Tokenize` (fonemização via `MisakiSharp`, Apache-2.0, sem depender do `espeak`/`espeak-ng` GPL), `KokoroVoiceManager` (estilo de cada voz), `PhonemeTimestamp.FromModelOutput` (duração de cada fonema → tempo) e `KokoroPlayback.PostProcessSamples` (corta o silêncio das pontas e devolve quanto foi cortado do início, usado para deslocar os tempos dos fonemas). O WAV (PCM16 mono 24 kHz) é montado à mão (cabeçalho RIFF de 44 bytes + amostras com `Clamp` em ±1).

- `Carregar(caminho)`: cria a `InferenceSession` (`IntraOpNumThreads = Environment.ProcessorCount`, `InterOpNumThreads = 1`) e confere que o modelo tem as saídas `waveform` e `durations` (senão lança — é a variante errada do Kokoro). Só depois disso `Pronto` fica verdadeiro.
- `Gerar`: uma síntese por vez (`SemaphoreSlim(1,1)`, respeitando o `CancellationToken` na espera); cada fonema devolvido é limitado à duração real do áudio (o modelo estima durações que passam do fim).
- `Tokenizar` e `ObterVoz` são `internal` (`InternalsVisibleTo("Idioma.Testes")` em `AssemblyInfo.cs`) para os testes exercitarem a tokenização e a busca de voz sem carregar o modelo ONNX real; lançam `TextoOuVozInvalidos` (nunca `ArgumentException`) para texto sem fonema reconhecível ou voz inexistente, para a API nunca devolver `500` nesses casos.
- **Medidas** (máquina de desenvolvimento): carga do modelo ~2–4 s; síntese fria (primeira depois de carregar) ~3–3,7 s; quente ~1,6–2,6 s por fala; do cache em disco, ~70 ms. Com o modelo carregado, a API usa **~0,9–1 GB de RAM** — relevante para a escolha de hospedagem ao publicar.

### `PreparadorDaVoz` (`Voz/PreparadorDaVoz.cs`)

`BackgroundService` que, ao subir a API (se `Voz:Habilitada`), baixa o modelo (se ainda não existir no caminho resolvido) e carrega o `GeradorDeVozKokoro` — tudo fora do caminho de inicialização (`Task.Yield()` logo no início), então nunca atrasa o startup. Enquanto isso, `IGeradorDeVoz.Pronto` é falso e a API responde `503` (o front usa a voz do navegador).

- Download: `HttpClient` com timeout total de 30 min (`TimeoutTotalDoDownload`) e aborta se passar 2 min sem receber nenhum byte novo (`TimeoutSemProgresso`, reiniciado a cada leitura); grava num `<caminho>.baixando` e move por cima do destino só ao terminar. Qualquer falha (erro de rede, cancelamento, API parando) apaga o `.baixando` parcial. Loga o progresso a cada 10%.
- Se o modelo baixado não carregar, o erro é logado orientando apagar o arquivo para forçar um novo download na próxima subida; a API continua no ar com o fallback do navegador.

### `OpcoesDaVoz` (`Voz/OpcoesDaVoz.cs`)

Seção `Voz` do `appsettings.json`: `UrlDoModelo`, `PastaDosAudios` (vazio = `%LOCALAPPDATA%\Idioma\audios`), `CaminhoDoModelo` (vazio = `%LOCALAPPDATA%\Idioma\modelos\<nome do arquivo de UrlDoModelo>`) e `Habilitada` (falso nos testes — ver `FabricaDaApi` em [api.md](api.md)). Os métodos `ResolverPastaDosAudios`/`ResolverCaminhoDoModelo` sempre devolvem caminhos absolutos.

### `ArmazenamentoDeAudiosEmDisco` (`Audios/ArmazenamentoDeAudiosEmDisco.cs`)

Implementa `IArmazenamentoDeAudios` como *singleton*. Cada áudio vira dois arquivos em `<pasta>/<2 primeiros hex do hash>/`: `<hash>.wav` e `<hash>.json` (duração e fonemas, em camelCase). `Guardar` grava o WAV antes do JSON (`ObterDados` só considera o áudio pronto quando os dois existem) e os dois são gravados **atomicamente**: um arquivo temporário (`<caminho>.<guid>.tmp`) é escrito por inteiro e só então movido (`File.Move(..., overwrite: true)`) por cima do destino — nunca fica um arquivo pela metade. Se dois pedidos iguais chegam ao mesmo tempo e o segundo tenta mover por cima de um WAV que o primeiro já está servindo (aberto para leitura), o Windows recusa a troca; como o conteúdo seria idêntico (mesmo hash), o arquivo já gravado simplesmente fica. O hash é validado (`^[0-9a-f]{64}$`) de novo neste ponto — defesa em profundidade, mesmo já validado em `PrepararAudio`/`ObterArquivoDeAudio` — porque esta classe é quem efetivamente toca o disco.

## Registro

`AdicionarInfraestrutura()` registra o `DbContext`, os repositórios (`IRepositorioDeUsuarios`, `IRepositorioDeHistorias`, `IRepositorioDeTentativas`, `IRepositorioDePalavras`, `IRepositorioDePersonagens`) e `IUnidadeDeTrabalho` apontando para a instância do `IdiomaDbContext` já resolvida no mesmo escopo (`provedor.GetRequiredService<IdiomaDbContext>()`). A connection string é lida quando o `DbContext` é criado, o que permite aos testes de integração apontar para outro banco.

Também registra `OpcoesDaVoz` (`BindConfiguration`), `IArmazenamentoDeAudios`/`GeradorDeVozKokoro` como *singletons* (`IGeradorDeVoz` resolve para a mesma instância de `GeradorDeVozKokoro`) e `PreparadorDaVoz` como `IHostedService` (`AddHostedService`).

## Pacotes

`System.Security.Cryptography.Pkcs` está fixado em 10.0.14 no `.csproj` para substituir a versão com alertas de segurança que o `Microsoft.Data.SqlClient` traz. Quando o SqlClient trouxer uma versão corrigida, essa referência pode sair.

`KokoroSharp.CPU` 0.8.4 (MIT) traz o `Microsoft.ML.OnnxRuntime` e o fonemizador `MisakiSharp` (Apache-2.0) — ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md).
