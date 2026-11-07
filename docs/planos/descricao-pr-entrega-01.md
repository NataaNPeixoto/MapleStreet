## O que foi entregue

- Solução .NET 10 em camadas: `Idioma.Dominio`, `Idioma.Aplicacao`, `Idioma.Infraestrutura`, `Idioma.Api` e `Idioma.Testes`.
- Banco SQL Server LocalDB com a migration `Inicial` e os dados iniciais: usuário, nível A2, temas Café, Restaurante, Saúde e farmácia e Trabalho, 6 personagens fixos e 4 figurantes.
- Endpoint `GET /api/inicio` (caso de uso `ObterInicio`).
- Front Vite 8 + TypeScript 7 com a tela inicial provisória, que consome a API pelo proxy do Vite.
- Documentação em `docs/`: arquitetura, uma página por camada, guia de ambiente, glossário e 8 ADRs com as decisões do brainstorm. `CLAUDE.md` com comandos e regras do projeto.

## Ajustes feitos nas revisões

- `System.Security.Cryptography.Pkcs` fixado em 10.0.14 para eliminar os alertas de segurança trazidos pelo SqlClient.
- Recriar o banco ao subir só é aceito no ambiente `Testes`, para que o banco de desenvolvimento nunca seja apagado por engano (com teste).
- Teste para o usuário sem nível atual.
- `engines` no `web/package.json` com a versão de Node exigida pelo Vitest 5.
- Variáveis restantes dos templates renomeadas para português.

## Testes

- .NET: 6 testes (5 de unidade e 1 de integração contra o banco `IdiomaTestes` no LocalDB).
- Front: 3 testes com Vitest.

## Como testar

1. `dotnet test` e `npm test --prefix web`.
2. `dotnet run --project src/Idioma.Api` e `npm run dev --prefix web`.
3. Abrir `http://localhost:5173`: devem aparecer o nível A2 e os 4 temas com seus personagens.

Plano: `docs/planos/2026-11-06-entrega-01-fundacao.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
