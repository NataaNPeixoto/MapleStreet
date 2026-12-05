# Arquitetura

## Visão geral

```mermaid
flowchart LR
  W[web/<br/>Vite + TypeScript] -- "/api (proxy do Vite)" --> A[Idioma.Api]
  A --> AP[Idioma.Aplicacao]
  AP --> D[Idioma.Dominio]
  A --> I[Idioma.Infraestrutura]
  I --> AP
  I --> D
  I --> DB[(SQL Server LocalDB)]
```

| Projeto | Responsabilidade | Conhece |
|---|---|---|
| `Idioma.Dominio` | Entidades e regras de negócio puras | nada |
| `Idioma.Aplicacao` | Casos de uso, DTOs, interfaces para o mundo externo (repositórios, usuário atual) | Dominio |
| `Idioma.Infraestrutura` | Implementa as interfaces da Aplicação: EF Core, banco, voz Kokoro local (ADR 010), (depois) Gemini | Aplicacao, Dominio |
| `Idioma.Api` | Expõe os casos de uso por HTTP e monta a injeção de dependência | Aplicacao, Infraestrutura |
| `Idioma.Testes` | Testes de unidade e de integração | todos |
| `web/` | Interface no navegador | só a API, por HTTP |

A regra central: **as dependências apontam para dentro**. O Domínio não sabe que existe banco; a Aplicação declara do que precisa (`IRepositorioDeUsuarios`) e a Infraestrutura entrega. Isso permite testar os casos de uso com implementações falsas e trocar integrações (Gemini, voz) sem mexer nas regras.

## O caminho de uma requisição: `GET /api/inicio`

1. O navegador chama `/api/inicio`; em desenvolvimento, o Vite repassa para `http://localhost:5100`.
2. A autenticação lê o cookie `idioma.sessao`; sem sessão, a API responde `401` e para aqui (desde a entrega 13, ver [ADR 015](decisoes/015-contas-com-identity-e-cookie.md)). Com sessão, `InicioController` recebe a chamada, pega o usuário atual (`IUsuarioAtual` → `UsuarioDaSessao`, que lê o id do usuário da claim `idioma.usuario` do cookie) e executa o caso de uso `ObterInicio`.
3. `ObterInicio` pede ao `IRepositorioDeUsuarios` o usuário com o nível e os temas.
4. `RepositorioDeUsuarios` (Infraestrutura) consulta o banco com EF Core, carregando nível → temas → participações → personagens.
5. `ObterInicio` monta o `InicioDto`: temas na ordem do nível, protagonista primeiro na lista de personagens.
6. O controller devolve o DTO em JSON (camelCase); o front monta a tela com `montarTelaInicial`.

## Inicialização da API

Na subida, `PrepararBanco` aplica as migrations pendentes (`Banco:AplicarMigracoesAoIniciar`). Os dados iniciais (usuário, nível A2, temas e personagens) estão dentro da migration, via `HasData`.
