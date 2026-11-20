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

```powershell
dotnet build
npm install --prefix web
dotnet run --project src/Idioma.Api   # cria o banco Idioma e aplica as migrations
npm run dev --prefix web
```

Abrir `http://localhost:5173`.

Na primeira vez, a API baixa o modelo de voz Kokoro (~156 MB) em segundo plano para `%LOCALAPPDATA%\Idioma\modelos\` (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [infraestrutura.md](../camadas/infraestrutura.md)); acompanhe o progresso no log do console (`Modelo de voz: N% baixado...`). Enquanto o modelo não termina de baixar/carregar, a história é jogável normalmente, com a voz do navegador. Para trocar a voz de um personagem depois: editar o `HasData` em `PersonagemConfiguracao` e gerar uma nova migration, ou rodar um `UPDATE` direto na tabela `Personagens` do banco local — como o hash do cache de áudio inclui a voz, o áudio antigo simplesmente deixa de ser usado, sem precisar apagar nada.

## Testes

```powershell
dotnet test              # unidade + integração (cria o banco IdiomaTestes no LocalDB)
npm test --prefix web
```

## Testar no celular

1. Celular e PC na mesma rede Wi-Fi.
2. O Vite já escuta na rede (`host: true`). Ao rodar `npm run dev --prefix web`, ele mostra o endereço "Network" (ex.: `http://192.168.0.106:5173`).
3. Se o celular não conseguir abrir, o Firewall do Windows pode estar bloqueando o Node em redes privadas. Ver as regras: `Get-NetFirewallRule -DisplayName "Node.js JavaScript Runtime"`.

## Segredos

A voz (Kokoro, desde a entrega 05) roda localmente e não precisa de nenhuma chave. A partir da entrega 06 (Gemini), a chave da IA fica em user-secrets, nunca no repositório:

```powershell
dotnet user-secrets init --project src/Idioma.Api
dotnet user-secrets set "NomeDaChave" "valor" --project src/Idioma.Api
```

## Armadilhas conhecidas

- **`.gitignore` do áudio gerado e maiúsculas/minúsculas:** as pastas de áudio em tempo de execução ficam em `audios/` (minúsculo); o `.gitignore` usa as regras **ancoradas** `/audios/` e `/src/Idioma.Api/audios/` (começando com `/`), não `audios/` solto. O Git no Windows ignora a diferença entre maiúsculas e minúsculas, então uma regra `audios/` sem âncora esconderia também as pastas de **código** `Audios/` (ex.: `src/Idioma.Infraestrutura/Audios/`). Ao mexer no `.gitignore`, mantenha as regras de áudio ancoradas ao caminho completo.
