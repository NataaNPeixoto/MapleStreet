# Configurar o ambiente

## Pré-requisitos

| Ferramenta | Versão usada | Como conferir |
|---|---|---|
| .NET SDK | 10.0 | `dotnet --list-sdks` |
| Ferramenta do EF Core | 10.0 | `dotnet tool list -g` (instalar: `dotnet tool install -g dotnet-ef`) |
| SQL Server LocalDB | instância `MSSQLLocalDB` | `sqllocaldb info` |
| Node.js | 24 (aceita `^22.12.0 \|\| ^24.0.0 \|\| >=26.0.0`, exigência do Vitest 5) | `node --version` |

O LocalDB vem com o Visual Studio ou com o instalador do SQL Server Express (opção "LocalDB").

Se o `dotnet ef` avisar que a ferramenta é mais antiga que o runtime, atualize com `dotnet tool update -g dotnet-ef`.

## Primeira execução

### No Visual Studio (F5 único)

Desde a entrega 09 ([ADR 013](../decisoes/013-front-na-solucao-e-f5-unico.md)):

1. Pré-requisitos além da tabela acima: Visual Studio 2022 17.11 ou mais novo (ou o Visual Studio 2026) com a carga de trabalho **"ASP.NET e desenvolvimento Web"** (*ASP.NET and web development*), que traz o sistema de projetos JavaScript (`.esproj`). Sem ela, o projeto `Idioma.Web` aparece como "não carregado" — o resto da solução funciona normalmente. O **Node.js** precisa estar no `PATH` (reinicie o Visual Studio depois de instalar).
2. Abrir `Idioma.slnx`. O Solution Explorer mostra a pasta `web` com o projeto **`Idioma.Web`** (o código TypeScript do `web/`, na mesma pasta de sempre) ao lado dos projetos .NET.
3. Marcar **`Idioma.Api`** como projeto de inicialização (botão direito → *Definir como Projeto de Inicialização*), perfil `http`. O `Idioma.Web` não precisa ser projeto de inicialização.
4. **F5.** Na primeira compilação em Debug, se faltar `web/node_modules`, o `Idioma.Api.csproj` roda `npm install` sozinho. A API sobe em `http://localhost:5100`, o SpaProxy inicia o `npm run dev` (Vite em `http://localhost:5173`) e o navegador abre em `http://localhost:5100/`, que mostra "Launching the SPA proxy..." e redireciona para `http://localhost:5173/` (a tela inicial) quando o Vite fica pronto. Parar a depuração encerra o Vite também.

No log da API aparece:

```text
info: Microsoft.AspNetCore.SpaProxy.SpaProxyLaunchManager[0]
      No SPA development server running at http://localhost:5173 found.
info: Microsoft.AspNetCore.SpaProxy.SpaProxyLaunchManager[0]
      SPA development server running at 'http://localhost:5173'
info: Microsoft.AspNetCore.SpaProxy.SpaProxyMiddleware[0]
      SPA proxy is ready. Redirecting to http://localhost:5173.
```

O mesmo acontece pela linha de comando com `dotnet run --project src/Idioma.Api` (o perfil `http` é o único do `launchSettings.json`; só não abre o navegador). Se o Vite já estiver rodando na 5173, o SpaProxy só redireciona para ele, sem subir outro.

### Pela linha de comando (dois terminais)

Continua valendo:

```powershell
dotnet build
npm install --prefix web
dotnet run --project src/Idioma.Api   # cria o banco Idioma e aplica as migrations (e sobe o Vite, ver acima)
npm run dev --prefix web              # opcional: se rodar antes da API, o SpaProxy reaproveita este Vite
```

Abrir `http://localhost:5173`. O Vite usa `strictPort`: se a 5173 estiver ocupada por outro programa, ele falha em vez de mudar de porta (o SpaProxy e o proxy `/api` contam com a 5173).

Na primeira vez, a API baixa o modelo de voz Kokoro (~325 MB, versão fp32) em segundo plano para `%LOCALAPPDATA%\Idioma\modelos\` (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [infraestrutura.md](../camadas/infraestrutura.md)); acompanhe o progresso no log do console (`Modelo de voz: N% baixado...`). Enquanto o modelo não termina de baixar/carregar, a história é jogável normalmente, com a voz do navegador. Para trocar a voz de um personagem depois: editar o `HasData` em `PersonagemConfiguracao` e gerar uma nova migration, ou rodar um `UPDATE` direto na tabela `Personagens` do banco local — como o hash do cache de áudio inclui a voz, o áudio antigo simplesmente deixa de ser usado, sem precisar apagar nada.

### Criar a primeira conta (desde a entrega 13)

Desde a entrega 13 ([ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)), o app exige uma conta (nome de usuário + senha). Na primeira subida depois de atualizar, a migration `AdicionaContas` só cria as tabelas das contas — vazias; nada do progresso existente é apagado.

1. Abrir o app e escolher **criar conta** (`POST /api/contas`). Nome de usuário de 3 a 20 caracteres (letras sem acento, números, `.`, `_`, `-`), senha de 8 a 100.
2. **A primeira conta criada herda o progresso que já existe** (o usuário 1, "Natan": XP, tentativas, palavras para reforçar, histórias geradas), e o nome mostrado no app passa a ser o nome de usuário escolhido. Por isso, crie a sua conta **antes** de deixar outra pessoa se cadastrar.
3. As contas seguintes começam do zero, no A2, cada uma com o próprio progresso e a própria reserva.

Para conferir quem herdou: `SELECT c.UserName, c.UsuarioId, u.Nome FROM Contas c JOIN Usuarios u ON u.Id = c.UsuarioId` no banco `Idioma` (a conta com `UsuarioId = 1` é a herdeira).

Sem sessão, toda rota da API responde `401`. Com "lembrar de mim", a sessão dura 30 dias no navegador; 5 senhas erradas seguidas bloqueiam a conta por 5 minutos. Não há recuperação de senha: se esquecer, apague a conta no banco (`DELETE FROM Contas WHERE UserName = '...'`) e crie de novo — o progresso continua no usuário, e a nova conta só o herda se for do usuário 1 (que volta a ficar sem conta).

## Testes

```powershell
dotnet test              # unidade + integração (cria os bancos IdiomaTestes e IdiomaTestesContas no LocalDB)
npm test --prefix web
```

O `dotnet build`/`dotnet test` da solução não rodam npm nenhum (nem `npm install`, nem `npm run build`, nem o Vitest) e não sobem o Vite: o `Idioma.Web.esproj` desliga os scripts do npm no build e os testes de integração (`FabricaDaApi`) não carregam o SpaProxy (ver [ADR 013](../decisoes/013-front-na-solucao-e-f5-unico.md)). Os testes do front continuam no `npm test --prefix web`.

## Testar no celular

1. Celular e PC na mesma rede Wi-Fi.
2. O Vite já escuta na rede (`host: true`). Ao rodar `npm run dev --prefix web`, ele mostra o endereço "Network" (ex.: `http://192.168.0.106:5173`).
3. Se o celular não conseguir abrir, o Firewall do Windows pode estar bloqueando o Node em redes privadas. Ver as regras: `Get-NetFirewallRule -DisplayName "Node.js JavaScript Runtime"`.

## Segredos

A voz (Kokoro, desde a entrega 05) roda localmente e não precisa de nenhuma chave. Desde a entrega 06, a geração de histórias usa o Gemini, e a chave fica no user-secrets, nunca no repositório (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)):

```powershell
dotnet user-secrets init --project src/Idioma.Api   # já feito (UserSecretsId no Idioma.Api.csproj); repetir não tem efeito
dotnet user-secrets set "Gemini:Chave" "<sua chave>" --project src/Idioma.Api
```

A chave sai de um projeto do [Google AI Studio](https://aistudio.google.com/apikey). **Atenção ao modo de faturamento do projeto escolhido:** uma chave de um projeto no modo **pago** (mesmo com uso gratuito) pode ter o crédito pré-pago esgotado — nesse caso toda chamada ao Gemini responde `HTTP 402` ("Your prepayment credits are depleted"), em qualquer modelo. É um problema de faturamento da chave, não do código: a API trata isso como qualquer outro erro do Gemini (`POST /api/temas/{codigo}/historias` responde `503` com a mensagem do Google, e a história-base continua valendo normalmente). Para evitar isso:

- **Recomendado:** gerar a chave a partir de um **projeto novo** em <https://aistudio.google.com/apikey> — um projeto novo nasce no plano gratuito.
- **Alternativa:** remover o faturamento do projeto atual em <https://ai.studio/projects>, voltando-o ao plano gratuito.

### Gerar uma história com a IA

Com a API no ar e a chave gravada, `POST /api/temas/{codigo}/historias` gera uma história nova na hora (síncrono; pode levar mais de um minuto, por causa da espera entre chamadas ao Gemini). Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)), isso também acontece **automaticamente** em segundo plano (ver "Acompanhar a reserva" abaixo); o endpoint manual continua funcionando do mesmo jeito, por exemplo para forçar uma reposição sem esperar o atraso ou o reagendamento:

```powershell
Invoke-RestMethod -Method Post http://localhost:5100/api/temas/cafe/historias
```

A resposta traz `sucesso`, `historiaId` (quando aprovada), `tentativas` e `erros` das tentativas reprovadas (ver [camadas/api.md](../camadas/api.md)). Cada tentativa de geração (aprovada ou não) fica gravada na tabela `RegistrosDeGeracao` do banco `Idioma` (`TemaId`, `NumeroDaTentativa`, `Sucesso`, `Erros`, `DuracaoEmMs`, `HistoriaId`) — útil para ver por que uma tentativa foi reprovada, sem precisar repetir a chamada.

### Acompanhar a reserva e o reforço nos logs

Desde a entrega 07 ([ADR 012](../decisoes/012-reserva-em-segundo-plano.md)), a API repõe a reserva de cada tema automaticamente: ao subir (depois de 20 s, `Reserva:AtrasoAoIniciar`) e sempre que uma história é jogada até o fim. Tudo aparece no log do console (`dotnet run --project src/Idioma.Api`), sem precisar abrir o banco:

```text
info: Idioma.Infraestrutura.Reserva.ServicoDeReserva[0]
      Reserva: repondo cafe do usuário 1 daqui a 20 s.
info: Idioma.Aplicacao.Geracao.GerarHistoria[0]
      Gerando uma história de 'cafe' para o usuário 1; palavras de reforço: small, muffin.
info: Idioma.Infraestrutura.Reserva.ServicoDeReserva[0]
      Reserva de 'cafe' (usuário 1): Gerada, história 8, em 39,2 s; áudios prontos 12, pendentes 0.
```

- **"palavras de reforço: ..."** (ou `"nenhuma"`): aparece em toda chamada ao Gemini para gerar uma história (`GerarHistoria`), automática ou manual — são as até 5 palavras que o usuário mais erra (`SelecionarPalavrasDeReforco`, spec §4.3).
- **"Reserva de '{tema}' ... {Situação}, história {id} ... áudios prontos N, pendentes M"**: o resultado de cada reposição. `Situação` é `JaHavia` (já tinha uma pronta, só completou áudio), `Gerada` (gerou e aprovou) ou `Reprovada` (as 3 tentativas falharam; a história-base continua valendo).
- Uma reposição que bate numa `GeracaoIndisponivel` (sem chave, cota, rede) loga um `Warning` com o motivo e o reagendamento (`"nova tentativa em N min"`, 1/5/15 min; depois disso, `"desistindo até o próximo gatilho"`).
- **Desligar a reserva:** `Reserva__Habilitada=false` (variável de ambiente; o `__` separa as seções, como nas demais chaves do ASP.NET Core) ou `"Reserva": { "Habilitada": false }` no `appsettings.Development.json` — nenhuma geração automática acontece, só o gatilho manual (`POST /api/temas/{codigo}/historias`) continua disponível.

### Cota do Gemini

O plano gratuito tem limite por minuto (`Gemini:IntervaloMinimoEntreChamadas`, 7 s entre chamadas) e limite diário. Um `429` de limite por minuto é absorvido automaticamente (espera e tenta de novo). Um `429` que pede uma espera longa (cota diária esgotada) faz o `ClienteGemini` tentar uma vez o `Gemini:ModeloReserva` (que tem cota própria) em vez de esperar — ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md); se a reserva também recusar, a chamada (manual ou automática) fica indisponível (`GeracaoIndisponivel`/`503`) até o dia seguinte ou até a cota renovar. Com a reserva em segundo plano ligada, isso aparece no log como um reagendamento (ver acima) em vez de um erro imediato para o usuário.

## Armadilhas conhecidas

- **`.gitignore` do áudio gerado e maiúsculas/minúsculas:** as pastas de áudio em tempo de execução ficam em `audios/` (minúsculo); o `.gitignore` usa as regras **ancoradas** `/audios/` e `/src/Idioma.Api/audios/` (começando com `/`), não `audios/` solto. O Git no Windows ignora a diferença entre maiúsculas e minúsculas, então uma regra `audios/` sem âncora esconderia também as pastas de **código** `Audios/` (ex.: `src/Idioma.Infraestrutura/Audios/`). Ao mexer no `.gitignore`, mantenha as regras de áudio ancoradas ao caminho completo.
