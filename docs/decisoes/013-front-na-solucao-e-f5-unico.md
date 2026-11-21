# 013 — Front na solução do Visual Studio e F5 único

**Situação:** aceita (2026-11-21)

## Contexto

O front (`web/`) ficava fora da solução: no Visual Studio só apareciam os projetos .NET, e rodar o app exigia dois processos à mão (API e `npm run dev`, ver [ADR 005](005-front-em-typescript-com-vite.md)). O objetivo é ver o código TypeScript no Solution Explorer, sem mudar nada de lugar, e subir tudo com um F5 no `Idioma.Api`.

## Decisão

- **`web/Idioma.Web.esproj`** (SDK `Microsoft.VisualStudio.JavaScript.Sdk/1.0.7204101`) na `Idioma.slnx`, só para exibir e editar o front. `ShouldRunBuildScript` e `ShouldRunNpmInstall` em `false`: o build da solução nunca roda npm. Não é projeto de inicialização.
- **SpaProxy no `Idioma.Api`** (`Microsoft.AspNetCore.SpaProxy` 10.0.14), como no modelo "React and ASP.NET Core": `SpaRoot`, `SpaProxyServerUrl` (`http://localhost:5173`) e `SpaProxyLaunchCommand` (`npm run dev`) no `.csproj`; `ASPNETCORE_HOSTINGSTARTUPASSEMBLIES=Microsoft.AspNetCore.SpaProxy` e `launchBrowser: true` no perfil `http` do `launchSettings.json`. Em Debug, um alvo roda `npm install` se faltar `node_modules`.
- **Um único dono do Vite:** quem sobe o Vite é o SpaProxy do `Idioma.Api`. Se ele já estiver no ar (ex.: `npm run dev` manual), o SpaProxy só redireciona. O Vite usa `strictPort` na 5173.

## Alternativas consideradas

- **Vários projetos de inicialização (API + esproj):** o esproj subiria um Vite e o SpaProxy poderia subir outro; duas configurações de inicialização para manter. Descartado em favor de um caminho só.
- **Só incluir os arquivos do `web/` como itens de solução:** sem o projeto, o VS não oferece o nó npm nem a experiência de projeto JavaScript.
- **Servir o `dist` pela API:** exigiria `npm run build` a cada mudança e perderia o recarregamento do Vite.

## Consequências

- F5 no `Idioma.Api` abre o navegador em `http://localhost:5100/`, que redireciona para a tela inicial no Vite; parar a depuração encerra o Vite.
- `dotnet build`/`dotnet test` continuam sem npm e sem Vite: o `.esproj` não roda scripts, e a `FabricaDaApi` (ambiente `Testes`, sem `launchSettings`) não carrega o SpaProxy.
- O VS precisa da carga de trabalho "ASP.NET e desenvolvimento Web" para carregar o `.esproj`; sem ela, só o `Idioma.Web` fica descarregado.
- O fluxo de dois terminais continua valendo.
