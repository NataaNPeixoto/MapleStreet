# 015 — Contas com ASP.NET Identity e cookie

**Situação:** aceita (2026-12-04)

## Contexto

Até a entrega 12, o app tinha um usuário único: `UsuarioUnico` (API) respondia sempre o usuário 1, criado na seed, e a reserva em segundo plano repunha os temas de `Reserva:UsuarioId = 1`. O "login" estava em "fica para depois" na spec (§2). Com o app aberto pela rede local (celular), o usuário quis que outras pessoas pudessem usar o app com o próprio progresso, sem perder o que ele já tinha.

Decisões do usuário: cadastro simples (nome de usuário + senha, sem e-mail); ASP.NET Core Identity com cookie de sessão; o progresso atual (usuário 1, "Natan": XP, tentativas, palavras) fica com a **primeira conta criada**; as contas seguintes começam do zero, no A2.

## Decisão

### Conta separada do usuário

- `ContaDeUsuario : IdentityUser<int>` fica na **Infraestrutura** (`Contas/`), com `UsuarioId` → `Usuarios` (1:1, índice único, `Restrict`). O domínio continua sem saber de senha: `Usuario` (dono do progresso) não muda; só o `Nome` passa a ser o nome de usuário escolhido.
- `IdiomaDbContext` herda `IdentityUserContext<ContaDeUsuario, int>` — o contexto do Identity **sem papéis** (roles): o app não tem perfis. Tabelas com nomes em português: `Contas`, `ClaimsDasContas`, `LoginsDasContas`, `TokensDasContas` (as colunas são as do Identity, em inglês: nomes impostos pelo framework). Esquema padrão do Identity (sem a tabela de passkeys).
- Migration `AdicionaContas`: só `CREATE TABLE`/`CREATE INDEX` (conferido no script SQL); nada nas tabelas existentes, então o banco do usuário não perde dados ao subir.

### Regras

- Nome de usuário: 3 a 20 caracteres, só letras sem acento, dígitos, `.`, `_`, `-` (espaços nas pontas são removidos); único **sem diferenciar maiúsculas** (o Identity grava `NormalizedUserName` em maiúsculas, com índice único). Senha: 8 a 100 caracteres, sem exigir símbolo, maiúscula ou dígito.
- As regras ficam em `RegrasDaConta` (Aplicação), que valida antes e devolve as mensagens em português por campo (`nomeDeUsuario`, `senha`); as opções do Identity repetem os mesmos limites (caracteres permitidos, tamanho mínimo da senha) como segunda barreira.
- Bloqueio do Identity: 5 senhas erradas seguidas bloqueiam a conta por 5 minutos (`423`); uma entrada certa zera a contagem.

### A primeira conta herda o usuário 1

`CadastroDeContas.Criar` (Infraestrutura): enquanto o usuário 1 não tem conta, a nova conta é criada com `UsuarioId = 1` e o usuário 1 é renomeado para o nome escolhido — os dois no **mesmo `SaveChanges`** (uma transação). Depois disso, cada conta ganha um `Usuario` novo (nível A2, sem progresso), também no mesmo `SaveChanges` da conta.

Atomicidade: se duas contas tentarem herdar ao mesmo tempo, o **índice único em `Contas.UsuarioId`** recusa a segunda (`DbUpdateException`, nada dela é gravado — nem a renomeação); o cadastro limpa o rastreador e a cria com um usuário novo. Testado com 6 cadastros simultâneos num banco próprio (`IdiomaTestesContas`).

### Sessão por cookie

- `SignInManager` (Infraestrutura, em `ServicoDeContas`) grava e apaga o cookie; a API usa só o cookie da aplicação (sem login externo nem 2FA), mas registra os esquemas do Identity todos (`AddIdentityCookies`): ao derrubar uma sessão cujo carimbo de segurança não confere, o Identity encerra também os cookies externo e de 2FA, e sem esses esquemas a resposta era `500` em vez de `401`.
- Cookie `idioma.sessao`: `HttpOnly`, `SameSite=Strict` (o front fala com a API pela mesma origem, pelo proxy do Vite — e isso já protege contra CSRF), `Secure` conforme a requisição (`SameAsRequest`: o app roda em HTTP no computador e pela rede local), expiração deslizante de 30 dias. `lembrar: true` → cookie persistente (30 dias); senão, cookie de sessão do navegador. O cadastro abre uma sessão do navegador.
- O cookie leva as claims padrão do Identity (id da conta, nome de usuário, carimbo de segurança) e a claim própria **`idioma.usuario`** (id do `Usuario`), acrescentada por `FabricaDeClaimsDaConta`. `UsuarioDaSessao` (API, no lugar de `UsuarioUnico`) lê o `Id` dessa claim e o `Nome` do nome de usuário.
- As chaves que cifram o cookie são as do Data Protection padrão (no Windows, no perfil do usuário): sobrevivem a reinícios da API.

### API

- `POST /api/contas`, `POST /api/sessao`, `DELETE /api/sessao` são `[AllowAnonymous]`; `GET /api/sessao` e todas as outras rotas exigem sessão (`MapControllers().RequireAuthorization()`).
- Sem sessão, **`401` sem redirecionar** (os eventos `OnRedirectToLogin`/`OnRedirectToAccessDenied` só trocam o status); o front decide para onde ir.

### Reserva

`Reserva:UsuarioId` saiu. `IFilaDeReserva.EnfileirarTodosOsTemas(usuarioId)` repõe os temas configurados de um usuário; é chamado ao criar a conta e ao entrar (`CriarConta`, `Entrar`) e, ao subir a API, para cada usuário com conta (`IRepositorioDeUsuarios.ListarIdsComConta`, lido depois de `AtrasoAoIniciar`; uma falha nessa leitura só é logada).

## Alternativas consideradas

- **JWT no `localStorage`:** exigiria guardar e renovar o token no front, e um token acessível por JavaScript; o cookie `HttpOnly` resolve com menos código num app de mesma origem.
- **`AddIdentityApiEndpoints` (`/register`, `/login` prontos):** contrato em inglês, cadastro por e-mail e respostas fora do padrão do projeto (mensagens em português por campo, `423`).
- **Senha no `Usuario` do domínio, sem Identity:** reinventaria hash de senha, bloqueio e carimbo de segurança.
- **`IdentityDbContext` completo (com papéis):** tabelas de papéis sem uso.

## Consequências

- Primeira subida depois da entrega: a migration cria as tabelas vazias; o progresso continua no usuário 1 até alguém criar a primeira conta (ver [guias/configurar-ambiente.md](../guias/configurar-ambiente.md)). **Quem criar a primeira conta fica com o progresso** — o dono do app deve criá-la antes de abrir o cadastro a outras pessoas.
- Os testes de API entram como "Natan": a `FabricaDaApi` cria essa conta logo depois de subir (sempre a primeira, então herda o usuário 1 em qualquer ordem dos testes).
- Fora do escopo: trocar/recuperar senha, e-mail, excluir conta, limite de contas.
