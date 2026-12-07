# Idioma

App pessoal de prática de inglês no modo *Stories*, com histórias geradas por IA. Na interface o produto se chama **Maple Street** (identidade "Mundo vivo", [ADR 016](docs/decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md)); o código continua `Idioma.*`. Especificação: `docs/especificacao/2026-11-06-especificacao-inicial.md`. Documentação: `docs/README.md`.

## Comandos

```powershell
dotnet build
dotnet test                              # requer LocalDB (MSSQLLocalDB)
dotnet run --project src/Idioma.Api      # http://localhost:5100; = F5 no VS: sobe o Vite junto (SpaProxy, ADR 013)
npm install --prefix web
npm run dev --prefix web                 # http://localhost:5173 (proxy /api -> 5100); se já estiver no ar, o SpaProxy reaproveita
# vitrine do elenco: http://localhost:5173/vitrine.html
# história: http://localhost:5173/historia.html?tema=cafe (com a API rodando)
# histórico: http://localhost:5173/historico.html
# apresentação (pública): http://localhost:5173/bem-vindo.html — entrar/criar conta: /entrar.html; as demais páginas exigem sessão
npm test --prefix web
npm run build --prefix web              # checagem de tipos + build (Node ^22.12 / 24 / >=26)
dotnet ef migrations add Nome --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

No Visual Studio: abrir `Idioma.slnx`, `Idioma.Api` como projeto de inicialização e F5 — o SpaProxy sobe o Vite e abre o navegador na tela inicial. O projeto `web/Idioma.Web.esproj` só exibe o front na solução (o build da solução não roda npm).

## Regras do projeto

- **Tudo em português, sem acento:** classes, métodos, propriedades, variáveis, tabelas, rotas, arquivos e o schema JSON da IA. Exceções só para nomes impostos pelo framework e para o conteúdo em inglês ensinado.
- **Camadas:** Dominio ← Aplicacao ← Infraestrutura/Api. Entidades não saem da Aplicação; a API devolve DTOs.
- **Entregas graduais:** uma branch por entrega (`entrega/NN-nome`, roteiro na spec §13), integrada na `main` por PR no GitHub. Cada entrega tem plano em `docs/planos/`.
- **Documentação junto com o código:** uma tarefa só termina com a documentação da camada afetada atualizada em `docs/` (em português). Decisões novas viram ADR em `docs/decisoes/`.
- **Testes:** xUnit em `tests/Idioma.Testes` (unidade com dublês; integração com `FabricaDaApi` e banco `IdiomaTestes`); Vitest no front.
- **Segredos** (Gemini) só em user-secrets. A voz (Kokoro, ver [ADR 010](docs/decisoes/010-voz-local-com-kokoro.md)) roda localmente, sem chave nenhuma.
- Mensagens de commit em português.
