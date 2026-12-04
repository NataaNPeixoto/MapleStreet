# Entrega 13 — Contas (cadastro, entrar, sair): plano de implementação

> **Para agentes:** use superpowers:executing-plans (ou subagent-driven-development) para executar tarefa a tarefa. Passos com caixa (`- [ ]`) para acompanhar.

**Objetivo:** o app deixa de ter um usuário único fixo: cada pessoa cria uma conta (nome de usuário + senha), entra e sai; todas as rotas da API passam a exigir sessão. A primeira conta criada herda o progresso que já existe (usuário 1, "Natan").

**Arquitetura:** ASP.NET Core Identity (`IdentityUserContext<ContaDeUsuario, int>`) na Infraestrutura, com a conta ligada 1:1 ao `Usuario` do domínio (`Contas.UsuarioId`, índice único). A sessão é um cookie (`idioma.sessao`) com a claim `idioma.usuario` (id do `Usuario`), lida pelo `IUsuarioAtual` da API. Os casos de uso `CriarConta` e `Entrar` (Aplicação) validam a entrada, chamam `IServicoDeContas` (Infraestrutura, `UserManager`/`SignInManager`) e pedem a reposição da reserva dos temas do usuário.

**Tecnologias:** ASP.NET Core 10, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.14, EF Core 10 + LocalDB, xUnit + `WebApplicationFactory`. Front: Vite + TypeScript (Vitest).

**Pronto quando:** o contrato abaixo responde exatamente como descrito (testes de API cobrindo cada caso); a primeira conta herda o usuário 1 e a segunda começa do zero (teste com banco próprio, inclusive com duas contas criadas ao mesmo tempo); a migration `AdicionaContas` só cria tabelas (nada na seed de `Historias`; `has-pending-model-changes` limpo); `dotnet build` sem avisos e `dotnet test` verde; verificação manual com curl; documentação e ADR 015.

**Fora do escopo:** troca de senha, recuperação de senha, e-mail, exclusão de conta, papéis (roles), login externo, 2FA, limite de contas.

---

## Contrato da API (o front depende dele)

| Método e rota | Corpo | Respostas |
|---|---|---|
| `POST /api/contas` | `{ "nomeDeUsuario", "senha" }` | `201 { "nome" }` + cookie de sessão; `400` ValidationProblem com `errors.nomeDeUsuario` / `errors.senha` (mensagens em português); `409` ProblemDetails `detail: "Esse nome de usuário já está em uso."` |
| `POST /api/sessao` | `{ "nomeDeUsuario", "senha", "lembrar" }` | `200 { "nome" }` + cookie; `401` `detail: "Usuário ou senha incorretos."`; `423` `detail: "Muitas tentativas. Tente de novo em alguns minutos."` (5 erros seguidos bloqueiam por 5 min) |
| `DELETE /api/sessao` | — | `204` (apaga o cookie; funciona mesmo sem sessão) |
| `GET /api/sessao` | — | `200 { "nome" }` ou `401` |
| Todas as outras `/api/*` | — | sem cookie válido: `401` (nunca redireciona) |

Regras: nome de usuário de 3 a 20 caracteres, só letras sem acento, dígitos, `.`, `_`, `-` (espaços nas pontas são removidos), único sem diferenciar maiúsculas. Senha de 8 a 100 caracteres, sem exigência de símbolo, maiúscula ou dígito.

Cookie: `idioma.sessao`, `HttpOnly`, `SameSite=Strict`, `Secure` só quando a requisição é HTTPS (`SameAsRequest`), expiração deslizante de 30 dias; `lembrar: true` → cookie persistente (30 dias); senão, cookie de sessão do navegador. O cadastro abre sessão de navegador (não persistente).

---

## Estrutura de arquivos

**Aplicação** (`src/Idioma.Aplicacao/Contas/`)
- `ContaDtos.cs` — `NovaContaDto(string? NomeDeUsuario, string? Senha)`, `PedidoDeEntradaDto(string? NomeDeUsuario, string? Senha, bool Lembrar)`, `SessaoDto(string Nome)`, `ContaAberta(int UsuarioId, string Nome)`, `SituacaoDaEntrada`, `ResultadoDaEntrada`.
- `IServicoDeContas.cs` — `CriarEEntrar`, `Entrar`, `Sair`.
- `RegrasDaConta.cs` — validação do nome de usuário e da senha (mensagens em português, chaves `nomeDeUsuario`/`senha`).
- `CriarConta.cs`, `Entrar.cs` — casos de uso.
- `CamposInvalidos.cs`, `NomeDeUsuarioEmUso.cs`, `EntradaRecusada.cs`, `ContaBloqueada.cs` — exceções que a API traduz em 400/409/401/423.
- Modificar `Usuarios/IUsuarioAtual.cs` (+ `Nome`), `Usuarios/IRepositorioDeUsuarios.cs` (+ `ListarIdsComConta`), `Reserva/IFilaDeReserva.cs` (+ `EnfileirarTodosOsTemas`), `InjecaoDeDependencia.cs`.

**Infraestrutura**
- `Contas/ContaDeUsuario.cs` — `IdentityUser<int>` + `UsuarioId`/`Usuario`.
- `Contas/CadastroDeContas.cs` — cria a conta; regra "a primeira conta herda o usuário 1" (atômica pelo índice único em `UsuarioId`).
- `Contas/ServicoDeContas.cs` — `IServicoDeContas` com `CadastroDeContas` + `SignInManager`.
- `Contas/FabricaDeClaimsDaConta.cs` — acrescenta a claim `idioma.usuario`; `Contas/TiposDeClaim.cs`.
- `Dados/Configuracoes/ContaDeUsuarioConfiguracao.cs` — FK + índice único.
- `Dados/IdiomaDbContext.cs` — herda `IdentityUserContext<ContaDeUsuario, int>`; tabelas `Contas`, `ClaimsDasContas`, `LoginsDasContas`, `TokensDasContas` (+ `ChavesDeAcessoDasContas` se o esquema do Identity 10 trouxer passkeys).
- `Dados/RepositorioDeUsuarios.cs` (+ `ListarIdsComConta`), `Reserva/OpcoesDaReserva.cs` (− `UsuarioId`), `Reserva/ServicoDeReserva.cs` (subida por usuário com conta; `EnfileirarTodosOsTemas`), `InjecaoDeDependencia.cs` (Identity core).
- `Idioma.Infraestrutura.csproj` — pacote Identity.EntityFrameworkCore e `FrameworkReference Microsoft.AspNetCore.App` (o `SignInManager` só existe no framework compartilhado).
- Migration `Dados/Migracoes/*_AdicionaContas.cs`.

**API**
- `Controllers/ContasController.cs` (`POST /api/contas`), `Controllers/SessaoController.cs` (`POST/GET/DELETE /api/sessao`).
- `Usuarios/UsuarioDaSessao.cs` no lugar de `UsuarioUnico.cs`.
- `Program.cs` — autenticação por cookie do Identity, 401 em vez de redirecionar, `MapControllers().RequireAuthorization()`.

**Testes**
- `Api/FabricaDaApi.cs` — cria a conta "Natan" logo depois de subir (herda o usuário 1) e oferece `CriarClienteDoNatan()` / `CriarClienteComNovaConta()`.
- `Api/ContasApiTestes.cs`, `Api/SessaoApiTestes.cs` — contrato inteiro.
- `Aplicacao/CriarContaTestes.cs`, `Aplicacao/EntrarTestes.cs` — casos de uso com dublês.
- `Infraestrutura/CadastroDeContasTestes.cs` — regra da primeira conta num banco próprio (`IdiomaTestesContas`).
- Ajustar os testes de API existentes para usar o cliente autenticado; `ServicoDeReservaTestes` para a subida por usuário.

---

## Backend

### Tarefa 1: Regras e casos de uso na Aplicação (TDD com dublês)

**Arquivos:** criar `src/Idioma.Aplicacao/Contas/*`; testes `tests/Idioma.Testes/Aplicacao/CriarContaTestes.cs`, `EntrarTestes.cs`; dublê `ServicoDeContasFalso` em `tests/Idioma.Testes/Aplicacao/Dubles.cs`.

- [x] **Passo 1: testes que falham** — `CriarContaTestes`:
  - nome válido (`"  natan.p "` → `"natan.p"`), senha de 8 → chama `CriarEEntrar("natan.p", senha)`, devolve `SessaoDto("natan.p")` e pede `EnfileirarTodosOsTemas(usuarioId)`;
  - `[Theory]` nomes inválidos (`""`, `"ab"`, 21 caracteres, `"joão"`, `"com espaço"`, `"a/b"`) → `CamposInvalidos` com `Erros["nomeDeUsuario"]`; senhas inválidas (`null`, 7 e 101 caracteres) → `Erros["senha"]`; os dois juntos → as duas chaves; o serviço não é chamado;
  - serviço devolve `null` → `NomeDeUsuarioEmUso`, nada enfileirado.
  
  `EntrarTestes`: aberta → `SessaoDto(nome)` + `EnfileirarTodosOsTemas`; incorreta → `EntradaRecusada`; bloqueada → `ContaBloqueada`; nome ou senha vazios → `EntradaRecusada` sem chamar o serviço; `lembrar` é repassado.
- [x] **Passo 2:** `dotnet test --filter "FullyQualifiedName~CriarContaTestes|FullyQualifiedName~EntrarTestes"` → falha de compilação.
- [x] **Passo 3: implementação mínima**

```csharp
// RegrasDaConta.cs
public static partial class RegrasDaConta
{
    public const string CampoNomeDeUsuario = "nomeDeUsuario";
    public const string CampoSenha = "senha";
    public const int TamanhoMinimoDoNome = 3, TamanhoMaximoDoNome = 20, TamanhoMinimoDaSenha = 8, TamanhoMaximoDaSenha = 100;
    public const string CaracteresDoNome = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-";

    public static string NormalizarNome(string? nome) => nome?.Trim() ?? "";

    public static Dictionary<string, string[]> Validar(string nome, string? senha) { /* mensagens em português */ }
}

// CriarConta.cs
public sealed class CriarConta(IServicoDeContas contas, IFilaDeReserva reserva)
{
    public async Task<SessaoDto> Executar(NovaContaDto nova, CancellationToken cancelamento)
    {
        var nome = RegrasDaConta.NormalizarNome(nova.NomeDeUsuario);
        var erros = RegrasDaConta.Validar(nome, nova.Senha);
        if (erros.Count > 0) throw new CamposInvalidos(erros);
        var conta = await contas.CriarEEntrar(nome, nova.Senha!, cancelamento) ?? throw new NomeDeUsuarioEmUso();
        reserva.EnfileirarTodosOsTemas(conta.UsuarioId);
        return new SessaoDto(conta.Nome);
    }
}
```

  Mensagens: "Informe o nome de usuário.", "O nome de usuário deve ter de 3 a 20 caracteres.", "Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_).", "Informe a senha.", "A senha deve ter pelo menos 8 caracteres.", "A senha deve ter no máximo 100 caracteres." Registrar `CriarConta` e `Entrar` em `AdicionarAplicacao`. `IFilaDeReserva` ganha `EnfileirarTodosOsTemas(int usuarioId)` (o `FilaDeReservaFalsa` anota em `UsuariosRepostos`; o `ServicoDeReserva` implementa na Tarefa 4).
- [x] **Passo 4:** os testes passam.
- [x] **Passo 5:** commit "Adiciona os casos de uso de criar conta e entrar".

### Tarefa 2: Identity na Infraestrutura, tabelas e migration

**Arquivos:** `Idioma.Infraestrutura.csproj`, `Contas/ContaDeUsuario.cs`, `Contas/TiposDeClaim.cs`, `Contas/FabricaDeClaimsDaConta.cs`, `Dados/Configuracoes/ContaDeUsuarioConfiguracao.cs`, `Dados/IdiomaDbContext.cs`, `InjecaoDeDependencia.cs`, migration.

- [x] `PackageReference Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.14` + `FrameworkReference Microsoft.AspNetCore.App`.
- [x] `IdiomaDbContext : IdentityUserContext<ContaDeUsuario, int>`; `OnModelCreating` chama `base.OnModelCreating` antes de `ApplyConfigurationsFromAssembly` e renomeia as tabelas (`Contas`, `ClaimsDasContas`, `LoginsDasContas`, `TokensDasContas`, passkeys se houver). Sem papéis (roles): o app não tem perfis.
- [x] `ContaDeUsuarioConfiguracao`: `HasOne(c => c.Usuario).WithOne().HasForeignKey<ContaDeUsuario>(c => c.UsuarioId).OnDelete(Restrict)` + índice único em `UsuarioId` (é ele que impede duas contas de herdarem o usuário 1).
- [x] `AddIdentityCore<ContaDeUsuario>(opcoes)` com usuário (`AllowedUserNameCharacters = RegrasDaConta.CaracteresDoNome`), senha (8, sem exigências), bloqueio (5 tentativas, 5 min, vale para contas novas), `.AddEntityFrameworkStores<IdiomaDbContext>().AddSignInManager().AddClaimsPrincipalFactory<FabricaDeClaimsDaConta>()`. A normalização padrão do Identity (`UpperInvariantLookupNormalizer`) faz a unicidade sem diferenciar maiúsculas (`NormalizedUserName` + índice único `UserNameIndex`).
- [x] Migration: `dotnet ef migrations add AdicionaContas --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes --configuration Release` (Release porque a API do usuário pode estar rodando e travando `bin/Debug`). Conferir: `Up` só tem `CreateTable`/`CreateIndex`; nenhum `UpdateData` em `Historias`; `dotnet ef migrations has-pending-model-changes` limpo.
- [x] Testes existentes continuam verdes; commit "Adiciona as tabelas de contas do ASP.NET Identity".

### Tarefa 3: Cadastro com a regra da primeira conta (TDD, banco próprio)

**Arquivos:** `Contas/CadastroDeContas.cs`, `Contas/ServicoDeContas.cs`; teste `tests/Idioma.Testes/Infraestrutura/CadastroDeContasTestes.cs`.

- [x] **Teste que falha** (banco `IdiomaTestesContas`, recriado a cada teste com `EnsureDeleted` + `Migrate`, apagado no fim; `ServiceCollection` com `AddDbContext`, `AddLogging`, `AddIdentityCore` igual à produção via `AdicionarContas`):
  - primeira conta → `UsuarioId == 1` e `Usuarios[1].Nome == nome escolhido`; segunda → usuário novo, nível A2, nome = nome de usuário, `UsuarioId != 1`;
  - nome repetido com outra caixa (`"Natan"` / `"NATAN"`) → `null`;
  - duas contas criadas ao mesmo tempo (escopos separados, `Task.WhenAll`) → exatamente uma com `UsuarioId == 1`.
- [x] **Implementação:**

```csharp
public sealed class CadastroDeContas(IdiomaDbContext banco, UserManager<ContaDeUsuario> contas, TimeProvider relogio)
{
    public const int UsuarioDoProgressoAnterior = 1;

    /// Null quando o nome já está em uso. Se nenhuma conta usa o usuário 1, a nova conta o herda (e o renomeia);
    /// se outra conta o herdou ao mesmo tempo, o índice único em Contas.UsuarioId recusa e esta ganha um usuário novo.
    public async Task<ContaDeUsuario?> Criar(string nomeDeUsuario, string senha, CancellationToken cancelamento)
    {
        if (await PodeHerdar(cancelamento))
        {
            var herdada = await TentarCriar(nomeDeUsuario, senha, herdar: true, cancelamento);
            if (herdada.Conta is not null || herdada.NomeEmUso) return herdada.Conta;
        }
        return (await TentarCriar(nomeDeUsuario, senha, herdar: false, cancelamento)).Conta;
    }
}
```

  `TentarCriar` monta a conta (com `UsuarioId = 1` e o `Usuario` 1 renomeado no mesmo `SaveChanges`, ou com um `Usuario` novo no grafo), chama `UserManager.CreateAsync` (um único `SaveChanges` = uma transação), trata `DuplicateUserName` como nome em uso e, em `DbUpdateException`, limpa o rastreador e decide: nome já existe → em uso; senão → herança perdida para outra conta, cria com usuário novo.
- [x] `ServicoDeContas : IServicoDeContas` — `CriarEEntrar` (cadastro + `SignInManager.SignInAsync(conta, isPersistent: false)`), `Entrar` (`PasswordSignInAsync(nome, senha, lembrar, lockoutOnFailure: true)` → `Aberta`/`Incorreta`/`Bloqueada`; nome devolvido = `UserName` gravado), `Sair` (`SignOutAsync`).
- [x] `IRepositorioDeUsuarios.ListarIdsComConta` em `RepositorioDeUsuarios`.
- [x] Commit "Cria contas com a regra da primeira conta herdando o usuário 1".

### Tarefa 4: Reserva por usuário com conta

**Arquivos:** `Reserva/OpcoesDaReserva.cs`, `Reserva/ServicoDeReserva.cs`, `tests/Idioma.Testes/Infraestrutura/ServicoDeReservaTestes.cs`.

- [x] **Testes que falham:** ao subir, repõe os temas configurados de cada usuário com conta (dublê de `IRepositorioDeUsuarios` devolvendo `[1, 2]` → pedidos `(1,cafe),(1,trabalho),(2,cafe),(2,trabalho)`); sem contas, não gera nada; `EnfileirarTodosOsTemas(3)` enfileira os temas configurados para o usuário 3.
- [x] **Implementação:** remover `OpcoesDaReserva.UsuarioId`; depois de `AtrasoAoIniciar`, ler `ListarIdsComConta` num escopo (falha logada, a fila segue) e enfileirar `EnfileirarTodosOsTemas` de cada um; `EnfileirarTodosOsTemas` percorre `TemasParaRepor()`.
- [x] Commit "Repõe a reserva de cada usuário com conta".

### Tarefa 5: Sessão na API (cookie, 401, controllers)

**Arquivos:** `Program.cs`, `Usuarios/UsuarioDaSessao.cs` (remove `UsuarioUnico.cs`), `Controllers/ContasController.cs`, `Controllers/SessaoController.cs`, `tests/Idioma.Testes/Api/*`.

- [x] **Fábrica de testes:** `CreateHost` cria a conta "Natan" (senha fixa dos testes) com `CadastroDeContas` logo depois de subir — sempre a primeira conta, então herda o usuário 1 em qualquer ordem de testes. `CriarClienteDoNatan()` (entra com `POST /api/sessao`, o `HttpClient` guarda o cookie) e `CriarClienteComNovaConta()` (nome único `t` + 12 hex). Testes existentes passam a usar `CriarClienteDoNatan()`.
- [x] **Testes que falham** (`ContasApiTestes`, `SessaoApiTestes`): cadastro 201 com `nome` + cookie e `GET /api/sessao` 200; 400 com `errors.nomeDeUsuario`/`errors.senha` em português; 409 com o `detail` exato (inclusive outra caixa); a segunda conta tem usuário próprio (`/api/inicio` com o próprio nome e XP 0; a conta Natan aponta para o usuário 1 no banco); entrar 200 (nome gravado, mesmo digitando em outra caixa); 401 com o `detail`; 423 na 5.ª senha errada e com a senha certa depois; sair 204 e `GET /api/sessao` 401 depois; `[Theory]` com cada rota protegida → 401 sem `Location`; cookie `idioma.sessao` com `httponly`, `samesite=strict`, sem `secure` em HTTP, com `expires` só quando `lembrar`; cadastro e entrada pedem `EnfileirarTodosOsTemas`.
- [x] **Implementação:**

```csharp
construtor.Services.AddHttpContextAccessor();
construtor.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
construtor.Services.ConfigureApplicationCookie(cookie =>
{
    cookie.Cookie.Name = "idioma.sessao";
    cookie.Cookie.HttpOnly = true;
    cookie.Cookie.SameSite = SameSiteMode.Strict;
    cookie.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    cookie.ExpireTimeSpan = TimeSpan.FromDays(30);
    cookie.SlidingExpiration = true;
    cookie.Events.OnRedirectToLogin = contexto => { contexto.Response.StatusCode = 401; return Task.CompletedTask; };
    cookie.Events.OnRedirectToAccessDenied = contexto => { contexto.Response.StatusCode = 403; return Task.CompletedTask; };
});
construtor.Services.AddAuthorization();
construtor.Services.AddScoped<IUsuarioAtual, UsuarioDaSessao>();
// ...
aplicacao.UseAuthentication();
aplicacao.UseAuthorization();
aplicacao.MapControllers().RequireAuthorization();
```

  `ContasController` e `SessaoController` com `[AllowAnonymous]` em `POST /api/contas`, `POST /api/sessao` e `DELETE /api/sessao`; `GET /api/sessao` exige sessão e devolve `SessaoDto(usuarioAtual.Nome)`. `CamposInvalidos` → `ValidationProblem` com as chaves do contrato e título "Dados inválidos."; `NomeDeUsuarioEmUso` → 409; `EntradaRecusada` → 401; `ContaBloqueada` → 423.
- [x] `dotnet build` sem avisos, `dotnet test` verde; commit "Exige sessão nas rotas da API e adiciona contas e sessão".

### Tarefa 6: Verificação manual e banco do usuário

- [x] Publicar a API numa pasta temporária (`dotnet build src/Idioma.Api -o <temp>`), subir com `ConnectionStrings__Idioma` → `IdiomaVerificacao13`, `Reserva__Habilitada=false`, `Voz__Habilitada=false`, `ASPNETCORE_URLS=http://localhost:5198`; com `curl -c/-b` exercitar: 401 sem sessão, cadastro 400/201/409, `GET /api/sessao`, `/api/inicio` (a primeira conta herdou o usuário 1, renomeado para o nome escolhido), segunda conta, sair, entrar 401/200, bloqueio 423, `Set-Cookie`. Parar, apagar o banco e as pastas.
- [x] Conferir o SQL da migration (`dotnet ef migrations script <anterior> AdicionaContas`): só `CREATE TABLE`/`CREATE INDEX`.

### Tarefa 7: Documentação

- [x] ADR 015 "Contas com ASP.NET Identity e cookie" (`docs/decisoes/015-contas-com-identity-e-cookie.md`).
- [x] `docs/camadas/{dominio,aplicacao,infraestrutura,api}.md`, `docs/arquitetura.md` (o usuário atual vem da sessão), spec (§2 login sai de "fica para depois"; §6.3 `ContaDeUsuario`; §6.4 rotas novas e 401; §13 entrega 13), guia `configurar-ambiente.md` (criar a primeira conta herda o progresso), `docs/README.md`, glossário.
- [x] Commit "Documenta as contas (ADR 015)".

---

## Front (feito em paralelo por outro agente, só em `web/`)

- Página pública de apresentação e página de entrar/criar conta (formulário com `nomeDeUsuario`, `senha`, "lembrar de mim"), mostrando as mensagens de `errors.*` (400) e o `detail` (401/409/423).
- Cliente HTTP: qualquer `401` de `/api/*` leva à página de entrar; ao entrar/criar, volta para a tela inicial; botão "Sair" (`DELETE /api/sessao`).
- `GET /api/sessao` para decidir, na apresentação, entre "Entrar" e "Continuar".
- Testes Vitest das telas novas e do tratamento do 401; `npm test` e `npm run build` verdes; `docs/camadas/front.md`.
