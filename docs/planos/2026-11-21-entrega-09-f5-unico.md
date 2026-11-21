# Entrega 09 — Front na solução e F5 único: plano de implementação

**Objetivo:** ver o código do `web/` no Solution Explorer do Visual Studio, como projeto da `Idioma.slnx`, sem mover nada; e, com só o `Idioma.Api` como projeto de inicialização, o F5 subir o Vite junto e abrir o navegador na tela inicial.

**Pronto quando:** `dotnet build Idioma.slnx` sem avisos e sem npm; `dotnet test` e `npm test`/`npm run build` verdes; `dotnet run --project src/Idioma.Api --launch-profile http` inicia o Vite, `http://localhost:5100/` redireciona para o front e `http://localhost:5173/api/inicio` responde 200.

**Fora do escopo:** HTTPS no desenvolvimento; publicação do front pela API.

---

### Tarefa 1: Projeto do front na solução

- [x] `web/Idioma.Web.esproj` com `Microsoft.VisualStudio.JavaScript.Sdk/1.0.7204101` (versão estável mais recente no NuGet), `ShouldRunBuildScript=false`, `ShouldRunNpmInstall=false`, `StartupCommand=npm run dev`, `dist`/`coverage` fora dos itens.
- [x] Conferir no `Sdk.targets` do pacote que o build só roda npm por `RunNpmInstall`/`CoreCompile` (controlados pelas duas propriedades) e que não há alvo de teste.
- [x] Acrescentar à `Idioma.slnx` (pasta `web`); `.gitignore` já cobre `obj/`, `bin/`, `node_modules/`, `web/dist/`.

### Tarefa 2: SpaProxy no Idioma.Api

- [x] `Microsoft.AspNetCore.SpaProxy` 10.0.14; `SpaRoot`, `SpaProxyServerUrl`, `SpaProxyLaunchCommand`; alvo `GarantirDependenciasDoFront` (Debug, sem `node_modules`).
- [x] `launchSettings.json`: `launchBrowser: true` e `ASPNETCORE_HOSTINGSTARTUPASSEMBLIES`; `strictPort` no Vite; log do SpaProxy em `Information` no `appsettings.Development.json`.

### Tarefa 3: Verificação

- [x] Build, testes (.NET e front), build do front.
- [x] Simular o F5 com `Reserva__Habilitada=false` e banco `IdiomaVerificacao09`; conferir log, redirecionamento e proxy `/api`; parar tudo, portas livres, apagar o banco.
- [x] Confirmar que `dotnet test` não inicia `node`.

### Tarefa 4: Documentação

- [x] `CLAUDE.md`, `docs/guias/configurar-ambiente.md`, `docs/camadas/front.md`, `docs/camadas/api.md`, ADR 013.
