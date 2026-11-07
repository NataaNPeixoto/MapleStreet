# 008 — Banco local com SQL Server LocalDB e dados iniciais na migration

**Situação:** aceita (2026-11-06)

## Contexto
O app roda localmente por enquanto. O stack conhecido é .NET + EF Core + SQL Server.

## Decisão
SQL Server LocalDB em desenvolvimento, com EF Core e migrations. Os dados iniciais (usuário, nível, temas, personagens) ficam em `HasData`, dentro da migration. A API aplica as migrations pendentes ao iniciar. O usuário único já é uma linha da tabela `Usuarios`, para o login entrar depois sem refazer o banco.

## Alternativas consideradas
- **SQLite:** zero instalação, mas diferente do SQL Server que será usado na Azure.
- **Seed por código na inicialização:** flexível, mas os dados ficariam fora do histórico de migrations.

## Consequências
- O mesmo provedor do ambiente de produção futuro (Azure SQL).
- Mudar um dado inicial exige uma nova migration.
