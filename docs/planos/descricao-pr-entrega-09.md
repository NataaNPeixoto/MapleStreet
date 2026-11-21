## O que foi entregue

- **Front na solução:** `web/Idioma.Web.esproj` (SDK `Microsoft.VisualStudio.JavaScript.Sdk/1.0.7204101`) na `Idioma.slnx`, pasta `web`. O código TypeScript aparece no Solution Explorer sem sair do lugar. `ShouldRunBuildScript` e `ShouldRunNpmInstall` em `false`: o build da solução não roda npm.
- **F5 único:** `Microsoft.AspNetCore.SpaProxy` 10.0.14 no `Idioma.Api` (`SpaRoot`, `SpaProxyServerUrl` `http://localhost:5173`, `SpaProxyLaunchCommand` `npm run dev`), `npm install` automático em Debug quando falta `node_modules`, perfil `http` com `launchBrowser` e `ASPNETCORE_HOSTINGSTARTUPASSEMBLIES` (só Development). F5 no `Idioma.Api` sobe o Vite e abre a tela inicial.
- Vite com `strictPort` na 5173; log do SpaProxy visível em Development.
- Documentação: guia de ambiente (passo a passo no VS, carga de trabalho "ASP.NET e desenvolvimento Web"), camadas front e API, `CLAUDE.md`, ADR 013.

## Verificação

- `dotnet build Idioma.slnx`: 0 avisos, sem npm. Backend: 283 testes, sem nenhum `node` iniciado. Front: 212 testes; `npm run build` ok.
- `dotnet run --project src/Idioma.Api --launch-profile http` (banco `IdiomaVerificacao09`, reserva desligada): o log mostra o SpaProxy iniciando o Vite; `http://localhost:5100/` responde `302` para `http://localhost:5173/`; `http://localhost:5173/api/inicio` responde `200`. Ao parar, Vite e API encerrados e portas livres.

## Como testar

1. Abrir `Idioma.slnx` no Visual Studio; conferir o projeto `Idioma.Web`.
2. `Idioma.Api` como projeto de inicialização, F5: o navegador abre na tela inicial.

Plano: `docs/planos/2026-11-21-entrega-09-f5-unico.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
