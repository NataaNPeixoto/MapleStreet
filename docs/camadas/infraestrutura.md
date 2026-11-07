# Camada de infraestrutura (`Idioma.Infraestrutura`)

Implementa as interfaces da Aplicação. Hoje: banco de dados com EF Core. Nas próximas entregas: clientes do Gemini e da Azure Speech e o armazenamento de áudio.

## Banco de dados

- **SQL Server LocalDB** em desenvolvimento. Connection string `Idioma` em `src/Idioma.Api/appsettings.json`.
- `IdiomaDbContext` expõe `Usuarios`, `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` e `Historias`.
- Cada entidade tem sua configuração em `Dados/Configuracoes/` (tabela, tamanhos, índices, relacionamentos e dados iniciais).
- Tabelas: `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` (chave composta `TemaId` + `PersonagemId`), `Usuarios` e `Historias`.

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

A API aplica as migrations pendentes ao iniciar (`PrepararBanco`). Para aplicar manualmente: `dotnet ef database update --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api`.

## Repositórios

`RepositorioDeUsuarios.ObterComNivelETemas` carrega usuário → nível → temas → participações → personagens sem rastreamento (`AsNoTracking`) e em consultas separadas (`AsSplitQuery`), para evitar a multiplicação de linhas dos `Include` encadeados.

`RepositorioDeHistorias.ObterBaseDoTema` carrega, da mesma forma (`AsNoTracking` + `AsSplitQuery`), a história-base (`Origem = Base`, `Situacao = Pronta`) do tema pedido, com o tema, as participações e os personagens.

## Registro

`AdicionarInfraestrutura()` registra o `DbContext` e os repositórios. A connection string é lida quando o `DbContext` é criado, o que permite aos testes de integração apontar para outro banco.

## Pacotes

`System.Security.Cryptography.Pkcs` está fixado em 10.0.14 no `.csproj` para substituir a versão com alertas de segurança que o `Microsoft.Data.SqlClient` traz. Quando o SqlClient trouxer uma versão corrigida, essa referência pode sair.
