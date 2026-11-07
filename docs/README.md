# Idioma — documentação

App pessoal para praticar inglês com histórias interativas (modo *Stories*), geradas por IA dentro de trilhos definidos pelo projeto. A especificação completa está em [especificacao/2026-11-06-especificacao-inicial.md](especificacao/2026-11-06-especificacao-inicial.md).

## Como rodar

Pré-requisitos e configuração: [guias/configurar-ambiente.md](guias/configurar-ambiente.md).

```powershell
dotnet run --project src/Idioma.Api      # API em http://localhost:5100
npm run dev --prefix web                 # front em http://localhost:5173
```

## Mapa da documentação

| Documento | Conteúdo |
|---|---|
| [arquitetura.md](arquitetura.md) | Camadas, dependências e o caminho de uma requisição |
| [camadas/dominio.md](camadas/dominio.md) | Entidades e regras de negócio |
| [camadas/aplicacao.md](camadas/aplicacao.md) | Casos de uso, DTOs e contratos com o mundo externo |
| [camadas/infraestrutura.md](camadas/infraestrutura.md) | Banco, EF Core, migrations e dados iniciais |
| [camadas/api.md](camadas/api.md) | Endpoints, configuração e inicialização |
| [camadas/front.md](camadas/front.md) | Estrutura do front, telas e testes |
| [camadas/personagens.md](camadas/personagens.md) | Kit de personagens: fichas, esqueleto, expressões, fala |
| [camadas/historia.md](camadas/historia.md) | Tela da história: motor, palco, voz, interações |
| [decisoes/](decisoes/) | Registro das decisões de arquitetura (ADRs) |
| [guias/](guias/) | Passo a passo de tarefas comuns |
| [planos/](planos/) | Planos de implementação de cada entrega |
| [glossario.md](glossario.md) | Termos do projeto |

## Convenções

- Todo identificador no código é em português, sem acento. Exceções: nomes impostos pelo framework (`Controller`, `DbContext`, `Program`) e o conteúdo em inglês ensinado pelo app.
- Uma branch por entrega (`entrega/NN-nome`), integrada na `main` por Pull Request.
- Uma entrega só termina com testes passando e esta documentação atualizada.
