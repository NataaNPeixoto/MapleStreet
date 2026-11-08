# Camada de infraestrutura (`Idioma.Infraestrutura`)

Implementa as interfaces da Aplicação. Hoje: banco de dados com EF Core. Nas próximas entregas: clientes do Gemini e da Azure Speech e o armazenamento de áudio.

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

A API aplica as migrations pendentes ao iniciar (`PrepararBanco`). Para aplicar manualmente: `dotnet ef database update --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api`. A migration `AdicionaTentativasEPalavras` criou as três tabelas desta entrega; não alterou nenhum dado inicial (`HasData`) existente.

## Repositórios

`RepositorioDeUsuarios.ObterComNivelETemas` carrega usuário → nível → temas → participações → personagens sem rastreamento (`AsNoTracking`) e em consultas separadas (`AsSplitQuery`), para evitar a multiplicação de linhas dos `Include` encadeados.

`RepositorioDeHistorias.ObterBaseDoTema` e `ObterPorId` carregam, da mesma forma (`AsNoTracking` + `AsSplitQuery`), a história com o tema, as participações e os personagens — a primeira filtrando por tema e por `Origem = Base`/`Situacao = Pronta`, a segunda pelo id. `ListarBasesProntas` traz todas as histórias-base prontas com o tema (sem participações), uma por tema, usada por `ObterInicio` para saber quais temas têm história.

`RepositorioDeTentativas.Adicionar` só marca a tentativa para inserção (`banco.Tentativas.Add`); quem grava é a unidade de trabalho. `ListarDoUsuario` lê sem rastreamento, incluindo a história e o tema de cada tentativa (`Include(t => t.Historia!).ThenInclude(h => h.Tema)`), ordenada da mais recente para a mais antiga.

**Atenção:** esse `Include` da história traz também a coluna `Conteudo` (o JSON do roteiro) de cada história distinta jogada. Não é possível evitar isso com `Include` sem deixar de rastrear a entidade `Historia` como está hoje; aceito por ora (uso pessoal, poucas tentativas) — ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md). Se o volume crescer, a alternativa é projetar só os campos necessários em vez de `Include`.

`RepositorioDePalavras.ListarDoUsuario` lê **com** rastreamento (sem `AsNoTracking`): `RegistrarTentativa` altera as palavras existentes diretamente nessas instâncias, e a unidade de trabalho grava as alterações junto com a tentativa nova.

## Registro

`AdicionarInfraestrutura()` registra o `DbContext`, os repositórios (`IRepositorioDeUsuarios`, `IRepositorioDeHistorias`, `IRepositorioDeTentativas`, `IRepositorioDePalavras`) e `IUnidadeDeTrabalho` apontando para a instância do `IdiomaDbContext` já resolvida no mesmo escopo (`provedor.GetRequiredService<IdiomaDbContext>()`). A connection string é lida quando o `DbContext` é criado, o que permite aos testes de integração apontar para outro banco.

## Pacotes

`System.Security.Cryptography.Pkcs` está fixado em 10.0.14 no `.csproj` para substituir a versão com alertas de segurança que o `Microsoft.Data.SqlClient` traz. Quando o SqlClient trouxer uma versão corrigida, essa referência pode sair.
