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

A partir da entrega 05 (Azure) e 06 (Gemini), as chaves ficam em user-secrets, nunca no repositório:

```powershell
dotnet user-secrets init --project src/Idioma.Api
dotnet user-secrets set "NomeDaChave" "valor" --project src/Idioma.Api
```
