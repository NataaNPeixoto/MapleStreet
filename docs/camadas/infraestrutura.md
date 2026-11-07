# Camada de infraestrutura (`Idioma.Infraestrutura`)

Implementa as interfaces da Aplicação. Hoje: banco de dados com EF Core. Nas próximas entregas: clientes do Gemini e da Azure Speech e o armazenamento de áudio.

## Banco de dados

- **SQL Server LocalDB** em desenvolvimento. Connection string `Idioma` em `src/Idioma.Api/appsettings.json`.
- `IdiomaDbContext` expõe `Usuarios`, `Niveis`, `Temas`, `Personagens` e `TemasPersonagens`.
- Cada entidade tem sua configuração em `Dados/Configuracoes/` (tabela, tamanhos, índices, relacionamentos e dados iniciais).
- Tabelas: `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` (chave composta `TemaId` + `PersonagemId`) e `Usuarios`.

## Dados iniciais

Ficam em `HasData` nas configurações e, por isso, dentro da migration `Inicial`: o usuário 1, o nível A2, os 4 temas, os 6 personagens fixos e os 4 figurantes, e quem participa de cada tema. Para mudar um dado inicial: editar o `HasData` e gerar uma nova migration.

## Migrations

```powershell
dotnet ef migrations add NomeDaMudanca --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

A API aplica as migrations pendentes ao iniciar (`PrepararBanco`). Para aplicar manualmente: `dotnet ef database update --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api`.

## Repositórios

`RepositorioDeUsuarios.ObterComNivelETemas` carrega usuário → nível → temas → participações → personagens sem rastreamento (`AsNoTracking`) e em consultas separadas (`AsSplitQuery`), para evitar a multiplicação de linhas dos `Include` encadeados.

## Registro

`AdicionarInfraestrutura()` registra o `DbContext` e os repositórios. A connection string é lida quando o `DbContext` é criado, o que permite aos testes de integração apontar para outro banco.

## Pacotes

`System.Security.Cryptography.Pkcs` está fixado em 10.0.14 no `.csproj` para substituir a versão com alertas de segurança que o `Microsoft.Data.SqlClient` traz. Quando o SqlClient trouxer uma versão corrigida, essa referência pode sair.
