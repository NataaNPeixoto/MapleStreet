# Entrega 01 — Fundação: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** criar a base do projeto — solução .NET em camadas, banco local com os dados iniciais (usuário, nível A2, 4 temas, personagens), o endpoint `GET /api/inicio`, o front Vite + TypeScript exibindo a tela inicial provisória e a documentação de cada camada.

**Arquitetura:** quatro projetos .NET (`Dominio` → `Aplicacao` → `Infraestrutura` → `Api`) mais um projeto de testes; EF Core com SQL Server LocalDB, dados iniciais via `HasData` dentro da migration; front em `web/` sem framework de UI, com proxy do Vite para a API. Especificação: `docs/especificacao/2026-11-06-especificacao-inicial.md`.

**Tecnologias:** .NET 10, ASP.NET Core (controllers), EF Core 10 + SQL Server LocalDB, xUnit + `Microsoft.AspNetCore.Mvc.Testing`, Vite + TypeScript, Vitest.

**Convenções obrigatórias (spec §12):** todo identificador em português e sem acento; exceções só para nomes impostos pelo framework. Mensagens de commit em português. Branch: `entrega/01-fundacao` (já criada a partir da `main`).

---

## Mapa de arquivos

```
Idioma.slnx
CLAUDE.md
src/
  Idioma.Dominio/
    Entidades/Nivel.cs, Tema.cs, Personagem.cs, TemaPersonagem.cs, Usuario.cs
  Idioma.Aplicacao/
    InjecaoDeDependencia.cs
    Usuarios/IUsuarioAtual.cs, IRepositorioDeUsuarios.cs
    Inicio/InicioDto.cs, ObterInicio.cs
  Idioma.Infraestrutura/
    InjecaoDeDependencia.cs
    Dados/IdiomaDbContext.cs, InicializadorDoBanco.cs, RepositorioDeUsuarios.cs
    Dados/Configuracoes/NivelConfiguracao.cs, TemaConfiguracao.cs, PersonagemConfiguracao.cs,
                        TemaPersonagemConfiguracao.cs, UsuarioConfiguracao.cs
    Dados/Migracoes/   (gerado pelo dotnet ef)
  Idioma.Api/
    Program.cs, appsettings.json, Properties/launchSettings.json
    Usuarios/UsuarioUnico.cs
    Controllers/InicioController.cs
tests/
  Idioma.Testes/
    Aplicacao/ObterInicioTestes.cs
    Api/FabricaDaApi.cs, InicioApiTestes.cs
web/
  package.json, tsconfig.json, vite.config.ts, index.html
  src/main.ts, estilos.css
  src/api/tipos.ts, cliente.ts
  src/util/html.ts
  src/telas/inicio.ts, inicio.test.ts
docs/
  README.md, arquitetura.md, glossario.md
  camadas/dominio.md, aplicacao.md, infraestrutura.md, api.md, front.md
  guias/configurar-ambiente.md
  decisoes/001 … 008
```

Todos os comandos abaixo partem da raiz do repositório (`D:\Projetos ASP .NET\Idioma`), em PowerShell.

---

### Tarefa 1: Solução e projetos .NET

**Arquivos:**
- Criar: `Idioma.slnx`, `src/Idioma.Dominio/`, `src/Idioma.Aplicacao/`, `src/Idioma.Infraestrutura/`, `src/Idioma.Api/`, `tests/Idioma.Testes/`

- [ ] **Passo 1: Criar a solução e os projetos**

```powershell
dotnet new sln -n Idioma
dotnet new classlib -n Idioma.Dominio -o src/Idioma.Dominio
dotnet new classlib -n Idioma.Aplicacao -o src/Idioma.Aplicacao
dotnet new classlib -n Idioma.Infraestrutura -o src/Idioma.Infraestrutura
dotnet new webapi -n Idioma.Api -o src/Idioma.Api --use-controllers
dotnet new xunit -n Idioma.Testes -o tests/Idioma.Testes
dotnet sln add src/Idioma.Dominio src/Idioma.Aplicacao src/Idioma.Infraestrutura src/Idioma.Api tests/Idioma.Testes
```

- [ ] **Passo 2: Remover os arquivos de exemplo dos templates**

```powershell
Remove-Item src/Idioma.Dominio/Class1.cs, src/Idioma.Aplicacao/Class1.cs, src/Idioma.Infraestrutura/Class1.cs
Remove-Item src/Idioma.Api/WeatherForecast.cs, src/Idioma.Api/Controllers/WeatherForecastController.cs, src/Idioma.Api/Idioma.Api.http
Remove-Item tests/Idioma.Testes/UnitTest1.cs
```

- [ ] **Passo 3: Referências entre projetos e pacotes**

```powershell
dotnet add src/Idioma.Aplicacao reference src/Idioma.Dominio
dotnet add src/Idioma.Infraestrutura reference src/Idioma.Aplicacao src/Idioma.Dominio
dotnet add src/Idioma.Api reference src/Idioma.Aplicacao src/Idioma.Infraestrutura
dotnet add tests/Idioma.Testes reference src/Idioma.Api src/Idioma.Aplicacao src/Idioma.Dominio src/Idioma.Infraestrutura
dotnet add src/Idioma.Aplicacao package Microsoft.Extensions.DependencyInjection.Abstractions
dotnet add src/Idioma.Infraestrutura package Microsoft.EntityFrameworkCore.SqlServer
dotnet add src/Idioma.Infraestrutura package Microsoft.Extensions.Configuration.Abstractions
dotnet add src/Idioma.Api package Microsoft.EntityFrameworkCore.Design
dotnet add tests/Idioma.Testes package Microsoft.AspNetCore.Mvc.Testing
```

- [ ] **Passo 4: Compilar**

Rodar: `dotnet build`
Esperado: `Build succeeded` sem erros. Se o `Program.cs` do template referenciar algo removido, ele é reescrito por completo na Tarefa 6 — neste passo basta a compilação passar; se falhar só por causa do `Program.cs`, siga para o commit e confirme a compilação ao fim da Tarefa 6.

- [ ] **Passo 5: Commit**

```powershell
git add Idioma.slnx src tests
git commit -m "Cria a solução .NET com os projetos de cada camada"
```

---

### Tarefa 2: Entidades do domínio

**Arquivos:**
- Criar: `src/Idioma.Dominio/Entidades/Nivel.cs`, `Tema.cs`, `Personagem.cs`, `TemaPersonagem.cs`, `Usuario.cs`

As entidades desta entrega são só dados (as regras de progresso chegam na entrega 04), então não há teste de unidade aqui; elas são cobertas pelos testes das Tarefas 3 e 6.

- [ ] **Passo 1: Criar `Nivel.cs`**

```csharp
namespace Idioma.Dominio.Entidades;

public class Nivel
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public int Ordem { get; set; }
    public string Regras { get; set; } = "";
    public List<Tema> Temas { get; set; } = [];
}
```

- [ ] **Passo 2: Criar `Tema.cs`**

```csharp
namespace Idioma.Dominio.Entidades;

public class Tema
{
    public int Id { get; set; }
    public int NivelId { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string Cenario { get; set; } = "";
    /// Uma situação por linha.
    public string Situacoes { get; set; } = "";
    /// Um termo por linha.
    public string VocabularioAlvo { get; set; } = "";
    public int MinimoDeHistorias { get; set; }
    public decimal AcertoMinimo { get; set; }
    public int Ordem { get; set; }
    public Nivel? Nivel { get; set; }
    public List<TemaPersonagem> Personagens { get; set; } = [];
}
```

- [ ] **Passo 3: Criar `Personagem.cs`**

```csharp
namespace Idioma.Dominio.Entidades;

public class Personagem
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Personalidade { get; set; } = "";
    public string JeitoDeFalar { get; set; } = "";
    public string? VozAzure { get; set; }
    public bool Figurante { get; set; }
    public List<TemaPersonagem> Temas { get; set; } = [];
}
```

- [ ] **Passo 4: Criar `TemaPersonagem.cs`**

```csharp
namespace Idioma.Dominio.Entidades;

public class TemaPersonagem
{
    public int TemaId { get; set; }
    public int PersonagemId { get; set; }
    public bool Protagonista { get; set; }
    public Tema? Tema { get; set; }
    public Personagem? Personagem { get; set; }
}
```

- [ ] **Passo 5: Criar `Usuario.cs`**

```csharp
namespace Idioma.Dominio.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int NivelAtualId { get; set; }
    public Nivel? NivelAtual { get; set; }
    public DateTime CriadoEm { get; set; }
}
```

- [ ] **Passo 6: Compilar e commitar**

Rodar: `dotnet build src/Idioma.Dominio`
Esperado: `Build succeeded`.

```powershell
git add src/Idioma.Dominio
git commit -m "Adiciona as entidades de nível, tema, personagem e usuário"
```

---

### Tarefa 3: Caso de uso `ObterInicio` (TDD)

**Arquivos:**
- Criar: `src/Idioma.Aplicacao/Usuarios/IUsuarioAtual.cs`, `src/Idioma.Aplicacao/Usuarios/IRepositorioDeUsuarios.cs`, `src/Idioma.Aplicacao/Inicio/InicioDto.cs`, `src/Idioma.Aplicacao/Inicio/ObterInicio.cs`, `src/Idioma.Aplicacao/InjecaoDeDependencia.cs`
- Teste: `tests/Idioma.Testes/Aplicacao/ObterInicioTestes.cs`

- [ ] **Passo 1: Criar as interfaces e o DTO (necessários para o teste compilar)**

`src/Idioma.Aplicacao/Usuarios/IUsuarioAtual.cs`:

```csharp
namespace Idioma.Aplicacao.Usuarios;

public interface IUsuarioAtual
{
    int Id { get; }
}
```

`src/Idioma.Aplicacao/Usuarios/IRepositorioDeUsuarios.cs`:

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Usuarios;

public interface IRepositorioDeUsuarios
{
    Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento);
}
```

`src/Idioma.Aplicacao/Inicio/InicioDto.cs`:

```csharp
namespace Idioma.Aplicacao.Inicio;

public sealed record InicioDto(UsuarioDto Usuario, NivelDto Nivel, IReadOnlyList<TemaResumoDto> Temas);

public sealed record UsuarioDto(string Nome);

public sealed record NivelDto(string Codigo, string Nome);

public sealed record TemaResumoDto(
    string Codigo,
    string Nome,
    string Descricao,
    int MinimoDeHistorias,
    IReadOnlyList<string> Personagens);
```

`src/Idioma.Aplicacao/Inicio/ObterInicio.cs` (esqueleto que compila e falha):

```csharp
using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Inicio;

public sealed class ObterInicio(IRepositorioDeUsuarios repositorio)
{
    public Task<InicioDto?> Executar(int usuarioId, CancellationToken cancelamento = default)
        => throw new NotImplementedException();
}
```

- [ ] **Passo 2: Escrever os testes que falham**

`tests/Idioma.Testes/Aplicacao/ObterInicioTestes.cs`:

```csharp
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class ObterInicioTestes
{
    private sealed class RepositorioFalso(Usuario? usuario) : IRepositorioDeUsuarios
    {
        public Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento)
            => Task.FromResult(usuario?.Id == usuarioId ? usuario : null);
    }

    private static Usuario CriarUsuarioComDoisTemas()
    {
        var lia = new Personagem { Id = 1, Codigo = "lia", Nome = "Lia" };
        var marcus = new Personagem { Id = 2, Codigo = "marcus", Nome = "Marcus" };
        var ben = new Personagem { Id = 3, Codigo = "garcom", Nome = "Ben", Figurante = true };

        var restaurante = new Tema
        {
            Codigo = "restaurante", Nome = "Restaurante", Descricao = "Jantar fora", MinimoDeHistorias = 3, Ordem = 2,
            Personagens = [new TemaPersonagem { Personagem = ben }, new TemaPersonagem { Personagem = lia, Protagonista = true }]
        };
        var cafe = new Tema
        {
            Codigo = "cafe", Nome = "Café", Descricao = "Pedido no balcão", MinimoDeHistorias = 3, Ordem = 1,
            Personagens = [new TemaPersonagem { Personagem = marcus }, new TemaPersonagem { Personagem = lia, Protagonista = true }]
        };

        return new Usuario
        {
            Id = 1, Nome = "Natan",
            NivelAtual = new Nivel { Codigo = "A2", Nome = "Básico", Temas = [restaurante, cafe] }
        };
    }

    [Fact]
    public async Task Retorna_usuario_nivel_e_temas_na_ordem_do_nivel()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(CriarUsuarioComDoisTemas()));

        var inicio = await obterInicio.Executar(1);

        Assert.NotNull(inicio);
        Assert.Equal("Natan", inicio.Usuario.Nome);
        Assert.Equal("A2", inicio.Nivel.Codigo);
        Assert.Equal(new[] { "cafe", "restaurante" }, inicio.Temas.Select(t => t.Codigo));
    }

    [Fact]
    public async Task Lista_o_protagonista_primeiro_e_depois_os_demais_por_nome()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(CriarUsuarioComDoisTemas()));

        var inicio = await obterInicio.Executar(1);

        Assert.Equal(new[] { "Lia", "Marcus" }, inicio!.Temas[0].Personagens);
        Assert.Equal(new[] { "Lia", "Ben" }, inicio.Temas[1].Personagens);
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_usuario_nao_existe()
    {
        var obterInicio = new ObterInicio(new RepositorioFalso(null));

        var inicio = await obterInicio.Executar(99);

        Assert.Null(inicio);
    }
}
```

- [ ] **Passo 3: Rodar e confirmar que falham**

Rodar: `dotnet test --filter "FullyQualifiedName~ObterInicioTestes"`
Esperado: 3 testes falhando com `System.NotImplementedException`.

- [ ] **Passo 4: Implementar `ObterInicio`**

`src/Idioma.Aplicacao/Inicio/ObterInicio.cs`:

```csharp
using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Inicio;

public sealed class ObterInicio(IRepositorioDeUsuarios repositorio)
{
    public async Task<InicioDto?> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var usuario = await repositorio.ObterComNivelETemas(usuarioId, cancelamento);
        if (usuario?.NivelAtual is null)
        {
            return null;
        }

        var temas = usuario.NivelAtual.Temas
            .OrderBy(tema => tema.Ordem)
            .Select(tema => new TemaResumoDto(
                tema.Codigo,
                tema.Nome,
                tema.Descricao,
                tema.MinimoDeHistorias,
                tema.Personagens
                    .OrderByDescending(participacao => participacao.Protagonista)
                    .ThenBy(participacao => participacao.Personagem!.Nome)
                    .Select(participacao => participacao.Personagem!.Nome)
                    .ToList()))
            .ToList();

        return new InicioDto(
            new UsuarioDto(usuario.Nome),
            new NivelDto(usuario.NivelAtual.Codigo, usuario.NivelAtual.Nome),
            temas);
    }
}
```

- [ ] **Passo 5: Registrar o caso de uso na injeção de dependência**

`src/Idioma.Aplicacao/InjecaoDeDependencia.cs`:

```csharp
using Idioma.Aplicacao.Inicio;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Aplicacao;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection servicos)
    {
        servicos.AddScoped<ObterInicio>();
        return servicos;
    }
}
```

- [ ] **Passo 6: Rodar e confirmar que passam**

Rodar: `dotnet test --filter "FullyQualifiedName~ObterInicioTestes"`
Esperado: `Passed: 3`.

- [ ] **Passo 7: Commit**

```powershell
git add src/Idioma.Aplicacao tests/Idioma.Testes/Aplicacao
git commit -m "Adiciona o caso de uso ObterInicio com testes"
```

---

### Tarefa 4: Banco de dados — contexto, configurações e dados iniciais

**Arquivos:**
- Criar: `src/Idioma.Infraestrutura/Dados/IdiomaDbContext.cs` e os 5 arquivos em `src/Idioma.Infraestrutura/Dados/Configuracoes/`

Os dados iniciais ficam em `HasData`, portanto entram na migration (não há código de seed rodando na inicialização). `HasData` recebe objetos anônimos para não esbarrar nas propriedades de navegação.

- [ ] **Passo 1: Criar `IdiomaDbContext.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class IdiomaDbContext(DbContextOptions<IdiomaDbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Nivel> Niveis => Set<Nivel>();
    public DbSet<Tema> Temas => Set<Tema>();
    public DbSet<Personagem> Personagens => Set<Personagem>();
    public DbSet<TemaPersonagem> TemasPersonagens => Set<TemaPersonagem>();

    protected override void OnModelCreating(ModelBuilder modelo)
        => modelo.ApplyConfigurationsFromAssembly(typeof(IdiomaDbContext).Assembly);
}
```

- [ ] **Passo 2: Criar `Configuracoes/NivelConfiguracao.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class NivelConfiguracao : IEntityTypeConfiguration<Nivel>
{
    public void Configure(EntityTypeBuilder<Nivel> nivel)
    {
        nivel.ToTable("Niveis");
        nivel.HasKey(n => n.Id);
        nivel.Property(n => n.Codigo).HasMaxLength(5).IsRequired();
        nivel.HasIndex(n => n.Codigo).IsUnique();
        nivel.Property(n => n.Nome).HasMaxLength(60).IsRequired();
        nivel.Property(n => n.Regras).HasMaxLength(2000).IsRequired();

        nivel.HasData(new
        {
            Id = 1,
            Codigo = "A2",
            Nome = "Básico",
            Ordem = 2,
            Regras = "Tempos verbais: presente simples e contínuo, passado simples, going to, can/could, would like.\n"
                   + "Frases com no máximo 12 palavras.\n"
                   + "Vocabulário do cotidiano, mais o vocabulário-alvo do tema."
        });
    }
}
```

- [ ] **Passo 3: Criar `Configuracoes/TemaConfiguracao.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class TemaConfiguracao : IEntityTypeConfiguration<Tema>
{
    public void Configure(EntityTypeBuilder<Tema> tema)
    {
        tema.ToTable("Temas");
        tema.HasKey(t => t.Id);
        tema.Property(t => t.Codigo).HasMaxLength(40).IsRequired();
        tema.HasIndex(t => t.Codigo).IsUnique();
        tema.Property(t => t.Nome).HasMaxLength(80).IsRequired();
        tema.Property(t => t.Descricao).HasMaxLength(300).IsRequired();
        tema.Property(t => t.Cenario).HasMaxLength(1000).IsRequired();
        tema.Property(t => t.Situacoes).HasMaxLength(2000).IsRequired();
        tema.Property(t => t.VocabularioAlvo).HasMaxLength(2000).IsRequired();
        tema.Property(t => t.AcertoMinimo).HasPrecision(3, 2);
        tema.HasOne(t => t.Nivel).WithMany(n => n.Temas).HasForeignKey(t => t.NivelId);

        tema.HasData(
            new
            {
                Id = 1, NivelId = 1, Codigo = "cafe", Nome = "Café", Ordem = 1, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "Pedidos rápidos e conversa no café da esquina da Maple Street.",
                Cenario = "Maple Café, o café da esquina. Marcus atende no balcão e conhece todo mundo do bairro.",
                Situacoes = "pedir no balcão\nperguntar uma recomendação\npagar e receber o troco\nconversa rápida sobre o bairro",
                VocabularioAlvo = "coffee\nlatte\ntea\nmuffin\nsmall\nlarge\nto go\nhere you are\nhow much\nrecommend"
            },
            new
            {
                Id = 2, NivelId = 1, Codigo = "restaurante", Nome = "Restaurante", Ordem = 2, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "Reserva, cardápio, pedido e conta num restaurante.",
                Cenario = "Um restaurante no centro. Lia janta com Oliver, que é cozinheiro amador e opina sobre tudo. Ben é o garçom.",
                Situacoes = "reservar uma mesa\nler o cardápio\npedir entrada e prato principal\nfalar de uma alergia\npedir a conta\ndeixar gorjeta",
                VocabularioAlvo = "reservation\nmenu\nstarter\nmain course\ndessert\nallergic\nwaiter\nbill\ncheck\ntip"
            },
            new
            {
                Id = 3, NivelId = 1, Codigo = "saude", Nome = "Saúde e farmácia", Ordem = 3, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "Sintomas, remédios e horários na farmácia e com a Priya.",
                Cenario = "A farmácia do bairro e o prédio da Maple Street. Priya é médica residente e mora no andar de cima; Mr. Lee é o farmacêutico.",
                Situacoes = "descrever sintomas\npedir um remédio\nentender a posologia\nmarcar um horário\npedir conselho a uma vizinha médica",
                VocabularioAlvo = "headache\nfever\ncough\nsore throat\nmedicine\npill\ntwice a day\nprescription\npharmacy\nfeel better"
            },
            new
            {
                Id = 4, NivelId = 1, Codigo = "trabalho", Nome = "Trabalho", Ordem = 4, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "O dia a dia da Lia no novo emprego de designer.",
                Cenario = "O estúdio de design onde a Lia começou a trabalhar. Maya é a colega de mesa e Mrs. Carter é a chefe.",
                Situacoes = "primeiro dia de trabalho\napresentar-se aos colegas\npedir ajuda\nmarcar uma reunião\nfalar da rotina",
                VocabularioAlvo = "meeting\ncolleague\nboss\ndeadline\nproject\nemail\nschedule\nbreak\nfinish\nhelp"
            });
    }
}
```

- [ ] **Passo 4: Criar `Configuracoes/PersonagemConfiguracao.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class PersonagemConfiguracao : IEntityTypeConfiguration<Personagem>
{
    public void Configure(EntityTypeBuilder<Personagem> personagem)
    {
        personagem.ToTable("Personagens");
        personagem.HasKey(p => p.Id);
        personagem.Property(p => p.Codigo).HasMaxLength(40).IsRequired();
        personagem.HasIndex(p => p.Codigo).IsUnique();
        personagem.Property(p => p.Nome).HasMaxLength(60).IsRequired();
        personagem.Property(p => p.Personalidade).HasMaxLength(500).IsRequired();
        personagem.Property(p => p.JeitoDeFalar).HasMaxLength(500).IsRequired();
        personagem.Property(p => p.VozAzure).HasMaxLength(100);

        personagem.HasData(
            new { Id = 1, Codigo = "lia", Nome = "Lia", Figurante = false,
                  Personalidade = "24 anos, designer recém-chegada à cidade. Curiosa, animada, meio atrapalhada.",
                  JeitoDeFalar = "Frases curtas e entusiasmadas; faz muitas perguntas; admite quando não entende." },
            new { Id = 2, Codigo = "oliver", Nome = "Oliver", Figurante = false,
                  Personalidade = "32 anos, colega de apartamento da Lia, cozinheiro amador. Sarcástico, mas gentil.",
                  JeitoDeFalar = "Ironia leve e comentários sobre comida; nunca é grosseiro." },
            new { Id = 3, Codigo = "grace", Nome = "Grace", Figurante = false,
                  Personalidade = "63 anos, vizinha aposentada, ex-comissária de bordo. Contadora de histórias, viajada.",
                  JeitoDeFalar = "Calma e calorosa; adora lembrar de viagens com \"When I was...\"." },
            new { Id = 4, Codigo = "theo", Nome = "Theo", Figurante = false,
                  Personalidade = "10 anos, neto da Grace. Pergunta tudo.",
                  JeitoDeFalar = "Frases muito simples e diretas; começa muitas falas com \"Why\" ou \"Can we\"." },
            new { Id = 5, Codigo = "priya", Nome = "Priya", Figurante = false,
                  Personalidade = "29 anos, médica residente que mora no andar de cima. Prática, rápida, gentil no aperto.",
                  JeitoDeFalar = "Objetiva e tranquilizadora; dá instruções claras." },
            new { Id = 6, Codigo = "marcus", Nome = "Marcus", Figurante = false,
                  Personalidade = "47 anos, dono do café da esquina. Caloroso, fofoqueiro, conhece todo mundo.",
                  JeitoDeFalar = "Simpático e falante; chama os clientes pelo nome; adora uma novidade do bairro." },
            new { Id = 7, Codigo = "garcom", Nome = "Ben", Figurante = true,
                  Personalidade = "Garçom do restaurante. Educado e eficiente.",
                  JeitoDeFalar = "Frases de atendimento: \"Are you ready to order?\", \"Anything else?\"." },
            new { Id = 8, Codigo = "farmaceutico", Nome = "Mr. Lee", Figurante = true,
                  Personalidade = "Farmacêutico do bairro. Atencioso e cuidadoso.",
                  JeitoDeFalar = "Explica a posologia devagar e confirma se o cliente entendeu." },
            new { Id = 9, Codigo = "colega", Nome = "Maya", Figurante = true,
                  Personalidade = "Colega de mesa da Lia no estúdio. Prestativa e bem-humorada.",
                  JeitoDeFalar = "Informal e amigável; oferece ajuda." },
            new { Id = 10, Codigo = "chefe", Nome = "Mrs. Carter", Figurante = true,
                  Personalidade = "Chefe do estúdio de design. Exigente, mas justa.",
                  JeitoDeFalar = "Educada e direta; fala de prazos e reuniões." });
    }
}
```

- [ ] **Passo 5: Criar `Configuracoes/TemaPersonagemConfiguracao.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class TemaPersonagemConfiguracao : IEntityTypeConfiguration<TemaPersonagem>
{
    public void Configure(EntityTypeBuilder<TemaPersonagem> participacao)
    {
        participacao.ToTable("TemasPersonagens");
        participacao.HasKey(p => new { p.TemaId, p.PersonagemId });
        participacao.HasOne(p => p.Tema).WithMany(t => t.Personagens).HasForeignKey(p => p.TemaId);
        participacao.HasOne(p => p.Personagem).WithMany(p => p.Temas).HasForeignKey(p => p.PersonagemId);

        participacao.HasData(
            new { TemaId = 1, PersonagemId = 1, Protagonista = true },
            new { TemaId = 1, PersonagemId = 6, Protagonista = false },
            new { TemaId = 2, PersonagemId = 1, Protagonista = true },
            new { TemaId = 2, PersonagemId = 2, Protagonista = false },
            new { TemaId = 2, PersonagemId = 7, Protagonista = false },
            new { TemaId = 3, PersonagemId = 1, Protagonista = true },
            new { TemaId = 3, PersonagemId = 5, Protagonista = false },
            new { TemaId = 3, PersonagemId = 8, Protagonista = false },
            new { TemaId = 4, PersonagemId = 1, Protagonista = true },
            new { TemaId = 4, PersonagemId = 9, Protagonista = false },
            new { TemaId = 4, PersonagemId = 10, Protagonista = false });
    }
}
```

- [ ] **Passo 6: Criar `Configuracoes/UsuarioConfiguracao.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> usuario)
    {
        usuario.ToTable("Usuarios");
        usuario.HasKey(u => u.Id);
        usuario.Property(u => u.Nome).HasMaxLength(80).IsRequired();
        usuario.HasOne(u => u.NivelAtual).WithMany().HasForeignKey(u => u.NivelAtualId).OnDelete(DeleteBehavior.Restrict);

        usuario.HasData(new
        {
            Id = 1,
            Nome = "Natan",
            NivelAtualId = 1,
            CriadoEm = new DateTime(2026, 11, 6, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
```

- [ ] **Passo 7: Compilar e commitar**

Rodar: `dotnet build src/Idioma.Infraestrutura`
Esperado: `Build succeeded`.

```powershell
git add src/Idioma.Infraestrutura
git commit -m "Adiciona o contexto do banco com configurações e dados iniciais"
```

---

### Tarefa 5: Repositório, inicializador do banco e migration inicial

**Arquivos:**
- Criar: `src/Idioma.Infraestrutura/Dados/RepositorioDeUsuarios.cs`, `src/Idioma.Infraestrutura/Dados/InicializadorDoBanco.cs`, `src/Idioma.Infraestrutura/InjecaoDeDependencia.cs`, `src/Idioma.Infraestrutura/Dados/Migracoes/*`

- [ ] **Passo 1: Criar `RepositorioDeUsuarios.cs`**

```csharp
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeUsuarios(IdiomaDbContext banco) : IRepositorioDeUsuarios
{
    public Task<Usuario?> ObterComNivelETemas(int usuarioId, CancellationToken cancelamento)
        => banco.Usuarios
            .AsNoTracking()
            .Include(u => u.NivelAtual!)
                .ThenInclude(n => n.Temas)
                    .ThenInclude(t => t.Personagens)
                        .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == usuarioId, cancelamento);
}
```

- [ ] **Passo 2: Criar `InicializadorDoBanco.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Infraestrutura.Dados;

public static class InicializadorDoBanco
{
    /// Lê "Banco:RecriarAoIniciar" (usado só pelos testes de integração) e "Banco:AplicarMigracoesAoIniciar".
    public static void PrepararBanco(this IServiceProvider servicos, IConfiguration configuracao)
    {
        using var escopo = servicos.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<IdiomaDbContext>();

        if (configuracao.GetValue<bool>("Banco:RecriarAoIniciar"))
        {
            banco.Database.EnsureDeleted();
        }

        if (configuracao.GetValue<bool>("Banco:AplicarMigracoesAoIniciar"))
        {
            banco.Database.Migrate();
        }
    }
}
```

`GetValue<T>` vem do pacote `Microsoft.Extensions.Configuration.Binder`. Se a compilação acusar que `GetValue` não existe, rodar `dotnet add src/Idioma.Infraestrutura package Microsoft.Extensions.Configuration.Binder` e compilar de novo.

- [ ] **Passo 3: Criar `src/Idioma.Infraestrutura/InjecaoDeDependencia.cs`**

A connection string é lida quando o `DbContext` é criado (e não no registro), para que os testes de integração possam trocá-la.

```csharp
using Idioma.Aplicacao.Usuarios;
using Idioma.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Idioma.Infraestrutura;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection servicos)
    {
        servicos.AddDbContext<IdiomaDbContext>((provedor, opcoes) =>
            opcoes.UseSqlServer(provedor.GetRequiredService<IConfiguration>().GetConnectionString("Idioma")));

        servicos.AddScoped<IRepositorioDeUsuarios, RepositorioDeUsuarios>();
        return servicos;
    }
}
```

- [ ] **Passo 4: Compilar**

Rodar: `dotnet build src/Idioma.Infraestrutura`
Esperado: `Build succeeded`.

A migration precisa da API configurada (Tarefa 6) como projeto de inicialização; ela é gerada no Passo 6 da Tarefa 6. Commit desta tarefa:

```powershell
git add src/Idioma.Infraestrutura
git commit -m "Adiciona o repositório de usuários e o inicializador do banco"
```

---

### Tarefa 6: API — `GET /api/inicio` com teste de integração

**Arquivos:**
- Criar: `tests/Idioma.Testes/Api/FabricaDaApi.cs`, `tests/Idioma.Testes/Api/InicioApiTestes.cs`, `src/Idioma.Api/Usuarios/UsuarioUnico.cs`, `src/Idioma.Api/Controllers/InicioController.cs`
- Substituir: `src/Idioma.Api/Program.cs`, `src/Idioma.Api/appsettings.json`, `src/Idioma.Api/Properties/launchSettings.json`
- Gerar: `src/Idioma.Infraestrutura/Dados/Migracoes/*`

- [ ] **Passo 1: Substituir `Program.cs`**

```csharp
using Idioma.Aplicacao;
using Idioma.Aplicacao.Usuarios;
using Idioma.Api.Usuarios;
using Idioma.Infraestrutura;
using Idioma.Infraestrutura.Dados;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AdicionarAplicacao();
builder.Services.AdicionarInfraestrutura();
builder.Services.AddSingleton<IUsuarioAtual, UsuarioUnico>();

var app = builder.Build();

app.Services.PrepararBanco(app.Configuration);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();

public partial class Program;
```

- [ ] **Passo 2: Criar `Usuarios/UsuarioUnico.cs`**

```csharp
using Idioma.Aplicacao.Usuarios;

namespace Idioma.Api.Usuarios;

/// Enquanto não há login, toda requisição é do usuário 1 (criado nos dados iniciais).
public sealed class UsuarioUnico : IUsuarioAtual
{
    public int Id => 1;
}
```

- [ ] **Passo 3: Substituir `appsettings.json` e `Properties/launchSettings.json`**

`src/Idioma.Api/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "Idioma": "Server=(localdb)\\MSSQLLocalDB;Database=Idioma;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Banco": {
    "AplicarMigracoesAoIniciar": true,
    "RecriarAoIniciar": false
  }
}
```

`src/Idioma.Api/Properties/launchSettings.json`:

```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5100",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

Se existir `src/Idioma.Api/appsettings.Development.json` do template, mantê-lo (só tem logging).

- [ ] **Passo 4: Escrever o teste de integração (falha: rota ainda não existe)**

`tests/Idioma.Testes/Api/FabricaDaApi.cs`:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Idioma.Testes.Api;

/// Sobe a API inteira contra um banco LocalDB próprio dos testes, recriado a cada execução.
public sealed class FabricaDaApi : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testes");
        builder.ConfigureAppConfiguration((_, configuracao) => configuracao.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Idioma"] = "Server=(localdb)\\MSSQLLocalDB;Database=IdiomaTestes;Trusted_Connection=True;TrustServerCertificate=True",
            ["Banco:RecriarAoIniciar"] = "true",
            ["Banco:AplicarMigracoesAoIniciar"] = "true"
        }));
    }
}
```

`tests/Idioma.Testes/Api/InicioApiTestes.cs`:

```csharp
using System.Net.Http.Json;
using Idioma.Aplicacao.Inicio;

namespace Idioma.Testes.Api;

public class InicioApiTestes(FabricaDaApi fabrica) : IClassFixture<FabricaDaApi>
{
    [Fact]
    public async Task Inicio_retorna_o_usuario_o_nivel_A2_e_os_quatro_temas_em_ordem()
    {
        var cliente = fabrica.CreateClient();

        var inicio = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");

        Assert.NotNull(inicio);
        Assert.Equal("Natan", inicio.Usuario.Nome);
        Assert.Equal("A2", inicio.Nivel.Codigo);
        Assert.Equal(new[] { "cafe", "restaurante", "saude", "trabalho" }, inicio.Temas.Select(t => t.Codigo));
        Assert.Equal(new[] { "Lia", "Marcus" }, inicio.Temas[0].Personagens);
    }
}
```

- [ ] **Passo 5: Criar o controller**

`src/Idioma.Api/Controllers/InicioController.cs`:

```csharp
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/inicio")]
public sealed class InicioController(ObterInicio obterInicio, IUsuarioAtual usuarioAtual) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<InicioDto>> Obter(CancellationToken cancelamento)
    {
        var inicio = await obterInicio.Executar(usuarioAtual.Id, cancelamento);
        return inicio is null ? NotFound() : Ok(inicio);
    }
}
```

- [ ] **Passo 6: Gerar a migration inicial**

```powershell
dotnet ef migrations add Inicial --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

Esperado: `Done.` e três arquivos novos em `src/Idioma.Infraestrutura/Dados/Migracoes/` (`*_Inicial.cs`, `*_Inicial.Designer.cs`, `IdiomaDbContextModelSnapshot.cs`). Abrir `*_Inicial.cs` e confirmar que há `InsertData` para `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` e `Usuarios`.

- [ ] **Passo 7: Rodar todos os testes**

Rodar: `dotnet test`
Esperado: `Passed: 4` (3 de `ObterInicioTestes` + 1 de `InicioApiTestes`). O teste de integração cria o banco `IdiomaTestes` no LocalDB.

- [ ] **Passo 8: Subir a API e conferir à mão**

Em um terminal: `dotnet run --project src/Idioma.Api`
Em outro: `Invoke-RestMethod http://localhost:5100/api/inicio | ConvertTo-Json -Depth 5`
Esperado: JSON com `usuario.nome = "Natan"`, `nivel.codigo = "A2"` e os 4 temas (`cafe`, `restaurante`, `saude`, `trabalho`). O banco `Idioma` é criado na primeira execução. Parar a API (Ctrl+C).

- [ ] **Passo 9: Commit**

```powershell
git add src tests
git commit -m "Adiciona o endpoint GET /api/inicio, a migration inicial e o teste de integração"
```

---

### Tarefa 7: Front — projeto Vite + TypeScript

**Arquivos:**
- Criar: `web/package.json`, `web/tsconfig.json`, `web/vite.config.ts`, `web/index.html`

Os arquivos são escritos à mão (sem `npm create vite`) para o resultado não depender das perguntas interativas do criador.

- [ ] **Passo 1: Criar `web/package.json`**

```json
{
  "name": "idioma-web",
  "private": true,
  "version": "0.1.0",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc && vite build",
    "test": "vitest run"
  }
}
```

- [ ] **Passo 2: Instalar as dependências de desenvolvimento**

```powershell
npm install --prefix web -D vite typescript vitest
```

Esperado: `web/node_modules/` e `web/package-lock.json` criados, e `devDependencies` preenchidas no `package.json`.

- [ ] **Passo 3: Criar `web/tsconfig.json`**

```json
{
  "compilerOptions": {
    "target": "ES2022",
    "module": "ESNext",
    "moduleResolution": "bundler",
    "lib": ["ES2022", "DOM", "DOM.Iterable"],
    "strict": true,
    "noEmit": true,
    "skipLibCheck": true,
    "isolatedModules": true,
    "types": ["vite/client"]
  },
  "include": ["src"]
}
```

- [ ] **Passo 4: Criar `web/vite.config.ts`**

`host: true` deixa o servidor acessível pela rede de casa (teste no celular); o proxy manda `/api` para a API.

```ts
import { defineConfig } from 'vitest/config';

export default defineConfig({
  server: {
    host: true,
    port: 5173,
    proxy: { '/api': 'http://localhost:5100' },
  },
  test: { environment: 'node' },
});
```

- [ ] **Passo 5: Criar `web/index.html`**

```html
<!doctype html>
<html lang="pt-BR">
  <head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <title>Idioma</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Nunito:wght@600;700;800;900&display=swap" />
  </head>
  <body>
    <div id="app"></div>
    <script type="module" src="/src/main.ts"></script>
  </body>
</html>
```

- [ ] **Passo 6: Commit**

```powershell
git add web/package.json web/package-lock.json web/tsconfig.json web/vite.config.ts web/index.html
git commit -m "Cria o projeto do front com Vite e TypeScript"
```

---

### Tarefa 8: Front — tela inicial provisória (TDD)

**Arquivos:**
- Criar: `web/src/api/tipos.ts`, `web/src/api/cliente.ts`, `web/src/util/html.ts`, `web/src/telas/inicio.ts`, `web/src/main.ts`, `web/src/estilos.css`
- Teste: `web/src/telas/inicio.test.ts`

A tela de cards definitiva (com progresso) é da entrega 04; aqui a tela só prova que front, API e banco conversam.

- [ ] **Passo 1: Criar os tipos e o utilitário de escape**

`web/src/api/tipos.ts`:

```ts
export interface Inicio {
  usuario: { nome: string };
  nivel: { codigo: string; nome: string };
  temas: TemaResumo[];
}

export interface TemaResumo {
  codigo: string;
  nome: string;
  descricao: string;
  minimoDeHistorias: number;
  personagens: string[];
}
```

`web/src/util/html.ts`:

```ts
const substituicoes: Record<string, string> = {
  '&': '&amp;',
  '<': '&lt;',
  '>': '&gt;',
  '"': '&quot;',
  "'": '&#39;',
};

export function escaparHtml(texto: string): string {
  return texto.replace(/[&<>"']/g, caractere => substituicoes[caractere]);
}
```

- [ ] **Passo 2: Escrever o teste que falha**

`web/src/telas/inicio.test.ts`:

```ts
import { describe, expect, it } from 'vitest';
import type { Inicio } from '../api/tipos';
import { montarTelaInicial } from './inicio';

const exemplo: Inicio = {
  usuario: { nome: 'Natan' },
  nivel: { codigo: 'A2', nome: 'Básico' },
  temas: [
    { codigo: 'cafe', nome: 'Café', descricao: 'Pedidos no balcão', minimoDeHistorias: 3, personagens: ['Lia', 'Marcus'] },
    { codigo: 'restaurante', nome: 'Restaurante', descricao: 'Jantar fora', minimoDeHistorias: 3, personagens: ['Lia', 'Ben', 'Oliver'] },
  ],
};

describe('montarTelaInicial', () => {
  it('mostra o nome do usuário e o nível', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('Olá, Natan');
    expect(html).toContain('Nível A2 · Básico');
  });

  it('mostra um card por tema, na ordem recebida, com os personagens', () => {
    const html = montarTelaInicial(exemplo);

    const ordem = [...html.matchAll(/data-tema="([^"]+)"/g)].map(m => m[1]);
    expect(ordem).toEqual(['cafe', 'restaurante']);
    expect(html).toContain('Lia, Marcus');
  });

  it('escapa HTML vindo da API', () => {
    const html = montarTelaInicial({ ...exemplo, usuario: { nome: '<script>x</script>' } });

    expect(html).not.toContain('<script>');
    expect(html).toContain('&lt;script&gt;');
  });
});
```

- [ ] **Passo 3: Rodar e confirmar que falha**

Rodar: `npm test --prefix web`
Esperado: FALHA — `Failed to resolve import "./inicio"` (o módulo ainda não existe).

- [ ] **Passo 4: Implementar `montarTelaInicial`**

`web/src/telas/inicio.ts`:

```ts
import type { Inicio, TemaResumo } from '../api/tipos';
import { escaparHtml } from '../util/html';

function montarCardDeTema(tema: TemaResumo): string {
  return `
    <li class="tema" data-tema="${escaparHtml(tema.codigo)}">
      <h2>${escaparHtml(tema.nome)}</h2>
      <p>${escaparHtml(tema.descricao)}</p>
      <small>${escaparHtml(tema.personagens.join(', '))} · mínimo de ${tema.minimoDeHistorias} histórias</small>
    </li>`;
}

export function montarTelaInicial(dados: Inicio): string {
  return `
    <header class="cabecalho">
      <span class="selo-nivel">${escaparHtml(dados.nivel.codigo)}</span>
      <span>Olá, ${escaparHtml(dados.usuario.nome)}</span>
    </header>
    <main class="conteudo">
      <h1>Nível ${escaparHtml(dados.nivel.codigo)} · ${escaparHtml(dados.nivel.nome)}</h1>
      <ul class="temas">${dados.temas.map(montarCardDeTema).join('')}</ul>
    </main>`;
}
```

- [ ] **Passo 5: Rodar e confirmar que passa**

Rodar: `npm test --prefix web`
Esperado: `3 passed`.

- [ ] **Passo 6: Criar o cliente da API, o ponto de entrada e os estilos**

`web/src/api/cliente.ts`:

```ts
import type { Inicio } from './tipos';

export async function obterInicio(): Promise<Inicio> {
  const resposta = await fetch('/api/inicio');
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} em /api/inicio`);
  }
  return (await resposta.json()) as Inicio;
}
```

`web/src/main.ts`:

```ts
import './estilos.css';
import { obterInicio } from './api/cliente';
import { montarTelaInicial } from './telas/inicio';
import { escaparHtml } from './util/html';

const app = document.querySelector<HTMLDivElement>('#app')!;

obterInicio()
  .then(dados => {
    app.innerHTML = montarTelaInicial(dados);
  })
  .catch((erro: Error) => {
    app.innerHTML = `<p class="erro">Não foi possível carregar o início: ${escaparHtml(erro.message)}.
      Confira se a API está rodando em http://localhost:5100.</p>`;
  });
```

`web/src/estilos.css`:

```css
:root {
  --fundo: #EFE7DC;
  --superficie: #FBF7F1;
  --tinta: #33263B;
  --suave: #7F7386;
  --linha: #E7DCCD;
  --destaque: #8E5BB5;
}

* { box-sizing: border-box; }

body {
  margin: 0;
  background: var(--fundo);
  color: var(--tinta);
  font-family: "Nunito", "Segoe UI", system-ui, sans-serif;
}

#app { max-width: 820px; margin: 0 auto; padding: 16px; }

.cabecalho { display: flex; align-items: center; gap: 10px; font-weight: 800; }
.selo-nivel { background: var(--destaque); color: #fff; border-radius: 99px; padding: 3px 10px; font-weight: 900; }

.conteudo h1 { font-size: 24px; font-weight: 900; }

.temas { list-style: none; padding: 0; margin: 0; display: grid; gap: 12px; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); }
.tema { background: var(--superficie); border: 2px solid var(--linha); border-bottom-width: 4px; border-radius: 16px; padding: 14px; }
.tema h2 { margin: 0 0 4px; font-size: 18px; }
.tema p { margin: 0 0 8px; color: var(--suave); line-height: 1.45; }
.tema small { color: var(--suave); font-weight: 700; }

.erro { background: #FCE6E6; color: #C24A4A; border-radius: 12px; padding: 12px; font-weight: 700; }
```

- [ ] **Passo 7: Conferir build e execução com a API**

Rodar: `npm run build --prefix web`
Esperado: `tsc` sem erros e `vite build` gerando `web/dist/`.

Com a API rodando (`dotnet run --project src/Idioma.Api`), rodar `npm run dev --prefix web` e abrir `http://localhost:5173`.
Esperado: "Olá, Natan", "Nível A2 · Básico" e 4 cards (Café, Restaurante, Saúde e farmácia, Trabalho), cada um com os personagens. Parar a API e recarregar a página: deve aparecer a mensagem de erro em vermelho.

- [ ] **Passo 8: Commit**

```powershell
git add web/src
git commit -m "Adiciona a tela inicial provisória consumindo GET /api/inicio"
```

---

### Tarefa 9: Documentação das camadas

**Arquivos:**
- Criar: `docs/README.md`, `docs/arquitetura.md`, `docs/glossario.md`, `docs/camadas/dominio.md`, `docs/camadas/aplicacao.md`, `docs/camadas/infraestrutura.md`, `docs/camadas/api.md`, `docs/camadas/front.md`, `docs/guias/configurar-ambiente.md`

- [ ] **Passo 1: Criar `docs/README.md`**

````markdown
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
| [decisoes/](decisoes/) | Registro das decisões de arquitetura (ADRs) |
| [guias/](guias/) | Passo a passo de tarefas comuns |
| [planos/](planos/) | Planos de implementação de cada entrega |
| [glossario.md](glossario.md) | Termos do projeto |

## Convenções

- Todo identificador no código é em português, sem acento. Exceções: nomes impostos pelo framework (`Controller`, `DbContext`, `Program`) e o conteúdo em inglês ensinado pelo app.
- Uma branch por entrega (`entrega/NN-nome`), integrada na `main` por Pull Request.
- Uma entrega só termina com testes passando e esta documentação atualizada.
````

- [ ] **Passo 2: Criar `docs/arquitetura.md`**

````markdown
# Arquitetura

## Visão geral

```mermaid
flowchart LR
  W[web/<br/>Vite + TypeScript] -- "/api (proxy do Vite)" --> A[Idioma.Api]
  A --> AP[Idioma.Aplicacao]
  AP --> D[Idioma.Dominio]
  A --> I[Idioma.Infraestrutura]
  I --> AP
  I --> DB[(SQL Server LocalDB)]
```

| Projeto | Responsabilidade | Conhece |
|---|---|---|
| `Idioma.Dominio` | Entidades e regras de negócio puras | nada |
| `Idioma.Aplicacao` | Casos de uso, DTOs, interfaces para o mundo externo (repositórios, usuário atual) | Dominio |
| `Idioma.Infraestrutura` | Implementa as interfaces da Aplicação: EF Core, banco, (depois) Gemini e Azure | Aplicacao, Dominio |
| `Idioma.Api` | Expõe os casos de uso por HTTP e monta a injeção de dependência | Aplicacao, Infraestrutura |
| `Idioma.Testes` | Testes de unidade e de integração | todos |
| `web/` | Interface no navegador | só a API, por HTTP |

A regra central: **as dependências apontam para dentro**. O Domínio não sabe que existe banco; a Aplicação declara do que precisa (`IRepositorioDeUsuarios`) e a Infraestrutura entrega. Isso permite testar os casos de uso com implementações falsas e trocar integrações (Gemini, Azure) sem mexer nas regras.

## O caminho de uma requisição: `GET /api/inicio`

1. O navegador chama `/api/inicio`; em desenvolvimento, o Vite repassa para `http://localhost:5100`.
2. `InicioController` recebe a chamada, pega o usuário atual (`IUsuarioAtual`, hoje sempre o usuário 1) e executa o caso de uso `ObterInicio`.
3. `ObterInicio` pede ao `IRepositorioDeUsuarios` o usuário com o nível e os temas.
4. `RepositorioDeUsuarios` (Infraestrutura) consulta o banco com EF Core, carregando nível → temas → participações → personagens.
5. `ObterInicio` monta o `InicioDto`: temas na ordem do nível, protagonista primeiro na lista de personagens.
6. O controller devolve o DTO em JSON (camelCase); o front monta a tela com `montarTelaInicial`.

## Inicialização da API

Na subida, `PrepararBanco` aplica as migrations pendentes (`Banco:AplicarMigracoesAoIniciar`). Os dados iniciais (usuário, nível A2, temas e personagens) estão dentro da migration, via `HasData`.
````

- [ ] **Passo 3: Criar `docs/camadas/dominio.md`**

```markdown
# Camada de domínio (`Idioma.Dominio`)

Contém as entidades do negócio. Não referencia nenhum outro projeto nem pacote.

## Entidades

| Entidade | O que representa |
|---|---|
| `Nivel` | Um nível da escala CEFR (ex.: A2). `Regras` descreve, em texto, os limites de gramática e vocabulário que a IA deve respeitar. |
| `Tema` | Um cenário dentro de um nível (Café, Restaurante...). Guarda descrição, cenário, situações possíveis e vocabulário-alvo (um item por linha), além das metas de conclusão: `MinimoDeHistorias` e `AcertoMinimo` (0,80 = 80%). |
| `Personagem` | Um personagem que fala nas histórias. `Personalidade` e `JeitoDeFalar` entram no prompt da IA. `Figurante` diferencia o elenco fixo de personagens de apoio (garçom, farmacêutico...). `VozAzure` é preenchida na entrega 05. |
| `TemaPersonagem` | Quem participa de cada tema; `Protagonista` marca quem conduz a história (a Lia em todos os temas do A2). |
| `Usuario` | Quem estuda. Por enquanto existe só o usuário 1; o login vem depois. |

## Regras

Nesta entrega o domínio só guarda dados. As regras de progresso (conclusão de tema e de nível, XP, palavras fracas) chegam na entrega 04 e serão documentadas aqui.
```

- [ ] **Passo 4: Criar `docs/camadas/aplicacao.md`**

```markdown
# Camada de aplicação (`Idioma.Aplicacao`)

Orquestra os casos de uso. Conhece o domínio e declara, por interfaces, tudo o que precisa do mundo externo.

## Interfaces (implementadas fora desta camada)

| Interface | Para quê | Implementação atual |
|---|---|---|
| `IUsuarioAtual` | Saber quem está usando o app | `UsuarioUnico` na API (sempre o usuário 1) |
| `IRepositorioDeUsuarios` | Carregar o usuário com nível, temas e personagens | `RepositorioDeUsuarios` na Infraestrutura |

## Casos de uso

### `ObterInicio`

Monta os dados da tela inicial.

- Entrada: id do usuário.
- Saída: `InicioDto` com o usuário, o nível atual e os temas do nível; ou `null` se o usuário não existir.
- Regras: temas ordenados por `Tema.Ordem`; em cada tema, o protagonista vem primeiro e os demais em ordem alfabética.

## DTOs

Os DTOs (`InicioDto`, `TemaResumoDto`...) são o contrato com a API e o front. Entidades nunca saem desta camada.

## Registro

`AdicionarAplicacao()` registra os casos de uso no contêiner de injeção de dependência.

## Testes

`tests/Idioma.Testes/Aplicacao/` testa os casos de uso com repositórios falsos, sem banco.
```

- [ ] **Passo 5: Criar `docs/camadas/infraestrutura.md`**

````markdown
# Camada de infraestrutura (`Idioma.Infraestrutura`)

Implementa as interfaces da Aplicação. Hoje: banco de dados com EF Core. Nas próximas entregas: clientes do Gemini e da Azure Speech e o armazenamento de áudio.

## Banco de dados

- **SQL Server LocalDB** em desenvolvimento. Connection string `Idioma` em `src/Idioma.Api/appsettings.json`.
- `IdiomaDbContext` expõe `Usuarios`, `Niveis`, `Temas`, `Personagens` e `TemasPersonagens`.
- Cada entidade tem sua configuração em `Dados/Configuracoes/` (tabela, tamanhos, índices, relacionamentos e dados iniciais).
- Tabelas: `Niveis`, `Temas`, `Personagens`, `TemasPersonagens` (chave composta `TemaId` + `PersonagemId`) e `Usuarios`.

## Dados iniciais

Ficam em `HasData` nas configurações e, por isso, dentro da migration `Inicial`: o usuário 1, o nível A2, os 4 temas, os 6 personagens fixos e os 4 figurantes, e quem participa de cada tema. Para mudar um dado inicial: editar o `HasData` e gerar uma nova migration.

## Migrations

```powershell
dotnet ef migrations add NomeDaMudanca --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

A API aplica as migrations pendentes ao iniciar (`PrepararBanco`). Para aplicar manualmente: `dotnet ef database update --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api`.

## Repositórios

`RepositorioDeUsuarios.ObterComNivelETemas` carrega usuário → nível → temas → participações → personagens sem rastreamento (`AsNoTracking`) e em consultas separadas (`AsSplitQuery`), para evitar a multiplicação de linhas dos `Include` encadeados.

## Registro

`AdicionarInfraestrutura()` registra o `DbContext` e os repositórios. A connection string é lida quando o `DbContext` é criado, o que permite aos testes de integração apontar para outro banco.
````

- [ ] **Passo 6: Criar `docs/camadas/api.md`**

````markdown
# Camada de API (`Idioma.Api`)

Expõe os casos de uso por HTTP e monta a aplicação.

## Endpoints

| Método e rota | Caso de uso | Resposta |
|---|---|---|
| `GET /api/inicio` | `ObterInicio` | `200` com `InicioDto`; `404` se o usuário atual não existir |

Exemplo de resposta:

```json
{
  "usuario": { "nome": "Natan" },
  "nivel": { "codigo": "A2", "nome": "Básico" },
  "temas": [
    { "codigo": "cafe", "nome": "Café", "descricao": "Pedidos rápidos e conversa no café da esquina da Maple Street.",
      "minimoDeHistorias": 3, "personagens": ["Lia", "Marcus"] }
  ]
}
```

Em desenvolvimento, o documento OpenAPI fica em `http://localhost:5100/openapi/v1.json`.

## Inicialização (`Program.cs`)

1. Registra controllers, OpenAPI, Aplicação, Infraestrutura e o usuário atual (`UsuarioUnico`).
2. Prepara o banco (`PrepararBanco`): aplica migrations se `Banco:AplicarMigracoesAoIniciar` for `true`.
3. Mapeia os controllers.

## Configuração (`appsettings.json`)

| Chave | Uso |
|---|---|
| `ConnectionStrings:Idioma` | Banco da aplicação (LocalDB) |
| `Banco:AplicarMigracoesAoIniciar` | Aplica migrations pendentes ao subir |
| `Banco:RecriarAoIniciar` | Apaga e recria o banco ao subir. Só os testes de integração ligam isso. |

A API escuta em `http://localhost:5100` (`Properties/launchSettings.json`).

## Usuário atual

Enquanto não há login, `UsuarioUnico` responde sempre o usuário 1. Quando o login chegar, só essa implementação muda.

## Testes

`tests/Idioma.Testes/Api/` sobe a API inteira com `WebApplicationFactory` (`FabricaDaApi`) contra o banco `IdiomaTestes`, recriado a cada execução.
````

- [ ] **Passo 7: Criar `docs/camadas/front.md`**

````markdown
# Front (`web/`)

Aplicação no navegador em **TypeScript + Vite**, sem framework de UI. As telas são funções que recebem dados e devolvem HTML, o que as mantém simples de testar.

## Estrutura

| Pasta/arquivo | Responsabilidade |
|---|---|
| `src/main.ts` | Ponto de entrada: busca os dados e monta a tela |
| `src/api/tipos.ts` | Tipos das respostas da API (espelham os DTOs da Aplicação) |
| `src/api/cliente.ts` | Chamadas HTTP à API |
| `src/telas/` | Uma função por tela (`montarTelaInicial`) |
| `src/util/html.ts` | `escaparHtml`: todo texto vindo da API passa por aqui antes de virar HTML |
| `src/estilos.css` | Estilos e paleta |

Nas próximas entregas entram `src/personagens/` (kit SVG + GSAP) e `src/historia/` (motor da história).

## Desenvolvimento

```powershell
npm install --prefix web   # primeira vez
npm run dev --prefix web   # http://localhost:5173 (e no celular, pelo IP do PC na porta 5173)
npm test --prefix web      # Vitest
npm run build --prefix web # checagem de tipos + build de produção em web/dist
```

O Vite repassa `/api` para `http://localhost:5100`, então a API precisa estar rodando.

## Segurança

Todo texto vindo da API é escapado com `escaparHtml` antes de entrar no HTML, para que um nome ou descrição nunca vire código na página.

## Tela inicial (provisória)

Mostra o usuário, o nível e um card por tema com descrição e personagens. A versão definitiva, com progresso e o cartão "Continuar", é da entrega 04.
````

- [ ] **Passo 8: Criar `docs/guias/configurar-ambiente.md`**

````markdown
# Configurar o ambiente

## Pré-requisitos

| Ferramenta | Versão usada | Como conferir |
|---|---|---|
| .NET SDK | 10.0 | `dotnet --list-sdks` |
| Ferramenta do EF Core | 10.0 | `dotnet tool list -g` (instalar: `dotnet tool install -g dotnet-ef`) |
| SQL Server LocalDB | instância `MSSQLLocalDB` | `sqllocaldb info` |
| Node.js | 24 | `node --version` |

O LocalDB vem com o Visual Studio ou com o instalador do SQL Server Express (opção "LocalDB").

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
````

- [ ] **Passo 9: Criar `docs/glossario.md`**

```markdown
# Glossário

| Termo | Significado |
|---|---|
| **CEFR** | Quadro Europeu Comum de Referência para Línguas: escala A1, A2, B1, B2, C1, C2. O app usa os níveis como espinha dorsal da progressão. |
| **Nível** | Um degrau da escala CEFR. Define regras de gramática e vocabulário para a IA. |
| **Tema** | Um cenário dentro de um nível (Café, Restaurante...). Os temas de um nível são de escolha livre. |
| **História** | Um diálogo interativo entre personagens, com narração, falas e interações. |
| **Interação** | Um momento em que o aluno responde: compreensão, sua vez, escuta ou completar. |
| **Protagonista** | Quem conduz as histórias de um tema (a Lia, no A2). |
| **Figurante** | Personagem de apoio montado com o kit (garçom, farmacêutico, colega, chefe). |
| **Kit de personagens** | Esqueleto SVG comum (olhos, boca, braços, expressões) mais uma ficha por personagem. |
| **Visema** | Formato da boca correspondente a um som. A Azure envia os visemas com o tempo exato de cada um, o que permite o lip sync. |
| **Reserva** | A história já gerada, validada e com áudio pronto que fica esperando o aluno em cada tema. |
| **História-base** | História escrita à mão, usada quando a geração por IA falha. |
| **Palavra de reforço** | Termo que o aluno errou e que volta obrigatoriamente nas próximas histórias. |
| **Entrega** | Etapa do roteiro de desenvolvimento, com branch própria e critério de pronto. |
| **ADR** | Architecture Decision Record: registro de uma decisão de arquitetura, com motivo e alternativas. |
```

- [ ] **Passo 10: Commit**

```powershell
git add docs
git commit -m "Documenta a arquitetura, cada camada, o ambiente e o glossário"
```

---

### Tarefa 10: Registros de decisão (ADRs)

**Arquivos:**
- Criar: `docs/decisoes/001-geracao-por-ia-com-trilhos.md` … `docs/decisoes/008-banco-local-e-dados-iniciais.md`

Formato de todos: Situação, Contexto, Decisão, Alternativas consideradas, Consequências.

- [ ] **Passo 1: Criar `001-geracao-por-ia-com-trilhos.md`**

```markdown
# 001 — Histórias geradas por IA com trilhos

**Situação:** aceita (2026-11-06)

## Contexto
O modo *Stories* do Duolingo usa conteúdo fixo, escrito por uma equipe. Para um projeto pessoal, escrever todo o conteúdo à mão é inviável, e conteúdo fixo perde a graça depois da primeira vez.

## Decisão
As histórias são geradas por IA (Gemini, plano gratuito), mas dentro de trilhos definidos pelo projeto: cenário e situações do tema, personagens com ficha de personalidade, regras do nível e vocabulário-alvo. A IA devolve JSON num schema fixo, validado em C# e revisado por uma segunda chamada de IA antes de ser usado.

## Alternativas consideradas
- **Conteúdo fixo escrito à mão:** qualidade garantida, mas pouco conteúdo e nenhuma rejogabilidade.
- **IA totalmente livre (conversa sem roteiro):** máxima variedade, mas qualidade imprevisível e difícil de encaixar nas interações e no progresso.

## Consequências
- Rejogabilidade e adaptação aos erros do aluno.
- Exige validador, revisor, tentativas e histórias-base de reserva para quando a IA falhar.
- Dependência de um serviço externo gratuito, isolada atrás de `IGeradorDeHistorias`.
```

- [ ] **Passo 2: Criar `002-reserva-de-historias-em-segundo-plano.md`**

```markdown
# 002 — Reserva de histórias geradas em segundo plano

**Situação:** aceita (2026-11-06)

## Contexto
Gerar uma história (roteiro, validação, revisão e áudio de cada fala) leva de 10 a 30 segundos e depende de serviços externos.

## Decisão
O backend mantém uma história pronta por tema. Quando o aluno termina uma, um serviço em segundo plano gera, valida e sintetiza a próxima.

## Alternativas consideradas
- **Gerar na hora:** simples, mas o aluno espera a cada história e fica sem história se o serviço falhar.
- **Biblioteca gerada uma vez:** previsível, mas perde a rejogabilidade e a adaptação aos erros.

## Consequências
- O aluno nunca espera.
- Há tempo para validar com calma e tentar de novo.
- A geração respeita com folga os limites por minuto do plano gratuito.
```

- [ ] **Passo 3: Criar `003-voz-azure-com-cache.md`**

```markdown
# 003 — Voz neural da Azure com cache

**Situação:** aceita (2026-11-06)

## Contexto
Pronúncia é central no estudo; vozes robóticas atrapalham. O projeto precisa de custo zero.

## Decisão
Azure AI Speech no plano gratuito (F0), com voz neural por personagem. Cada fala é sintetizada uma única vez e guardada em disco, com os visemas, sob a chave voz + texto + velocidade. A versão lenta só é gerada quando pedida.

## Alternativas consideradas
- **Voz do navegador (Web Speech API):** grátis e sem backend, mas a qualidade varia por navegador e aparelho; as vozes boas só existem no Edge.
- **Google Cloud TTS:** qualidade parecida, mas sem visemas com tempo, o que dificulta o lip sync.

## Consequências
- Voz consistente em qualquer navegador e no celular.
- Visemas permitem lip sync exato nos personagens.
- O cache faz a cota gratuita durar e torna o replay gratuito.
```

- [ ] **Passo 4: Criar `004-personagens-em-svg-com-gsap.md`**

```markdown
# 004 — Personagens em SVG animados com GSAP

**Situação:** aceita (2026-11-06)

## Contexto
Os personagens precisam piscar, falar com a boca sincronizada, mudar de expressão e gesticular, sem custo e sob controle total do código.

## Decisão
Personagens desenhados em SVG em camadas, no próprio código, animados com GSAP. Um esqueleto comum (olhos com pálpebras, boca com visemas, braços em dois segmentos com cinemática inversa, 5 expressões) recebe uma ficha por personagem. O Canva serve só para o conceito visual.

## Alternativas consideradas
- **Rive:** animação de esqueleto muito fluida (é o que o Duolingo usa), mas a arte é montada num editor externo e há limites no plano gratuito.
- **Lottie:** animações leves, mas dependem do After Effects, que é pago.
- **Imagens estáticas do Canva:** simples, mas sem lip sync nem gestos.

## Consequências
- Tudo versionado no repositório, sem dependência de ferramenta externa.
- Figurantes saem do mesmo esqueleto trocando a ficha.
- O estilo precisa ser flat e geométrico; detalhe e textura não cabem.
```

- [ ] **Passo 5: Criar `005-front-em-typescript-com-vite.md`**

```markdown
# 005 — Front em TypeScript com Vite, separado da API

**Situação:** aceita (2026-11-06)

## Contexto
A tela da história é praticamente um jogo: animações, áudio, tooltips e muito estado no navegador.

## Decisão
API ASP.NET Core só com JSON e front separado em TypeScript + Vite, sem framework de UI. Bibliotecas usadas diretamente: GSAP e Floating UI.

## Alternativas consideradas
- **Blazor:** C# de ponta a ponta, mas cada animação, áudio e tooltip passaria por interop C# ↔ JS.
- **MVC/Razor com JS nas páginas:** familiar, mas a tela da história viraria um script grande dentro de uma view.

## Consequências
- As bibliotecas de animação funcionam do jeito para o qual foram feitas.
- O backend fica limpo, só C#.
- Dois processos em desenvolvimento (API e Vite), ligados pelo proxy do Vite.
```

- [ ] **Passo 6: Criar `006-tela-da-historia-hibrida.md`**

```markdown
# 006 — Tela da história híbrida com avanço manual

**Situação:** aceita (2026-11-06), validada em protótipo no desktop e no celular

## Contexto
O aluno precisa ver os personagens animados e, ao mesmo tempo, conseguir reler as falas no próprio ritmo.

## Decisão
Palco com os personagens no topo e histórico de falas com rolagem embaixo, como um chat. O botão de interação aparece no rodapé quando necessário. A história só avança quando o aluno toca em "Continuar", que é liberado ao fim do áudio da fala.

## Alternativas consideradas
- **Feed de conversa:** fácil de reler, mas os personagens quase não aparecem.
- **Palco com um balão por vez:** mais vivo, mas reler exige abrir um histórico.
- **Avanço automático:** mais fluido, mas atropela quem ainda está entendendo a frase.

## Consequências
- Personagens e leitura convivem na mesma tela.
- O ritmo é do aluno.
```

- [ ] **Passo 7: Criar `007-codigo-em-portugues.md`**

```markdown
# 007 — Código em português

**Situação:** aceita (2026-11-06)

## Contexto
O projeto é pessoal e em português; o domínio (nível, tema, tentativa, palavra de reforço) é pensado em português.

## Decisão
Todo identificador é em português e sem acento: classes, métodos, propriedades, variáveis, tabelas, colunas, rotas, arquivos e o schema JSON da IA. Exceções: nomes impostos pelo framework (`Controller`, `DbContext`, `Program`), nomes de pacotes e o conteúdo em inglês que o app ensina.

## Alternativas consideradas
- **Código em inglês:** padrão de mercado, mas criaria duas línguas para o mesmo conceito (`Theme` no código, "tema" na conversa e na documentação).

## Consequências
- Código, banco, documentação e conversa usam as mesmas palavras.
- Convivência com nomes em inglês do framework, aceita como exceção.
```

- [ ] **Passo 8: Criar `008-banco-local-e-dados-iniciais.md`**

```markdown
# 008 — Banco local com SQL Server LocalDB e dados iniciais na migration

**Situação:** aceita (2026-11-06)

## Contexto
O app roda localmente por enquanto. O stack conhecido é .NET + EF Core + SQL Server.

## Decisão
SQL Server LocalDB em desenvolvimento, com EF Core e migrations. Os dados iniciais (usuário, nível, temas, personagens) ficam em `HasData`, dentro da migration. A API aplica as migrations pendentes ao iniciar. O usuário único já é uma linha da tabela `Usuarios`, para o login entrar depois sem refazer o banco.

## Alternativas consideradas
- **SQLite:** zero instalação, mas diferente do SQL Server que será usado na Azure.
- **Seed por código na inicialização:** flexível, mas os dados ficariam fora do histórico de migrations.

## Consequências
- O mesmo provedor do ambiente de produção futuro (Azure SQL).
- Mudar um dado inicial exige uma nova migration.
```

- [ ] **Passo 9: Commit**

```powershell
git add docs/decisoes
git commit -m "Registra as decisões de arquitetura do brainstorm como ADRs"
```

---

### Tarefa 11: `CLAUDE.md` do projeto

**Arquivos:**
- Criar: `CLAUDE.md`

- [ ] **Passo 1: Criar `CLAUDE.md`**

````markdown
# Idioma

App pessoal de prática de inglês no modo *Stories*, com histórias geradas por IA. Especificação: `docs/especificacao/2026-11-06-especificacao-inicial.md`. Documentação: `docs/README.md`.

## Comandos

```powershell
dotnet build
dotnet test                              # requer LocalDB (MSSQLLocalDB)
dotnet run --project src/Idioma.Api      # http://localhost:5100
npm install --prefix web
npm run dev --prefix web                 # http://localhost:5173 (proxy /api -> 5100)
npm test --prefix web
dotnet ef migrations add Nome --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

## Regras do projeto

- **Tudo em português, sem acento:** classes, métodos, propriedades, variáveis, tabelas, rotas, arquivos e o schema JSON da IA. Exceções só para nomes impostos pelo framework e para o conteúdo em inglês ensinado.
- **Camadas:** Dominio ← Aplicacao ← Infraestrutura/Api. Entidades não saem da Aplicação; a API devolve DTOs.
- **Entregas graduais:** uma branch por entrega (`entrega/NN-nome`, roteiro na spec §13), integrada na `main` por PR no GitHub. Cada entrega tem plano em `docs/planos/`.
- **Documentação junto com o código:** uma tarefa só termina com a documentação da camada afetada atualizada em `docs/` (em português). Decisões novas viram ADR em `docs/decisoes/`.
- **Testes:** xUnit em `tests/Idioma.Testes` (unidade com dublês; integração com `FabricaDaApi` e banco `IdiomaTestes`); Vitest no front.
- **Segredos** (Gemini, Azure) só em user-secrets.
- Mensagens de commit em português.
````

- [ ] **Passo 2: Commit**

```powershell
git add CLAUDE.md
git commit -m "Adiciona o CLAUDE.md com comandos e regras do projeto"
```

---

### Tarefa 12: Verificação final e Pull Request

- [ ] **Passo 1: Rodar tudo do zero**

```powershell
dotnet build
dotnet test
npm test --prefix web
npm run build --prefix web
```

Esperado: build sem erros; `Passed: 4` no .NET; `3 passed` no Vitest; build do front sem erros.

- [ ] **Passo 2: Conferir de ponta a ponta**

Subir a API e o front (Tarefa 8, Passo 7) e confirmar a tela com os 4 temas. Conferir também no celular, pelo endereço "Network" que o Vite mostra.

- [ ] **Passo 3: Conferir o estado do repositório**

Rodar: `git status --short`
Esperado: nada pendente; `bin/`, `obj/`, `node_modules/` e `web/dist/` ignorados.

- [ ] **Passo 4: Criar a descrição do PR**

Criar `docs/planos/descricao-pr-entrega-01.md` com:

```markdown
## O que foi entregue

- Solução .NET em camadas: `Idioma.Dominio`, `Idioma.Aplicacao`, `Idioma.Infraestrutura`, `Idioma.Api` e `Idioma.Testes`.
- Banco SQL Server LocalDB com migration inicial e dados iniciais: usuário, nível A2, temas Café, Restaurante, Saúde e farmácia e Trabalho, 6 personagens fixos e 4 figurantes.
- Endpoint `GET /api/inicio` (caso de uso `ObterInicio`).
- Front Vite + TypeScript com a tela inicial provisória.
- Documentação: arquitetura, cada camada, guia de ambiente, glossário e 8 ADRs.

## Como testar

1. `dotnet test` e `npm test --prefix web`.
2. `dotnet run --project src/Idioma.Api` e `npm run dev --prefix web`.
3. Abrir `http://localhost:5173`: devem aparecer o nível A2 e os 4 temas com seus personagens.

Plano: `docs/planos/2026-11-06-entrega-01-fundacao.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
```

- [ ] **Passo 5: Commitar, enviar a branch e abrir o PR**

```powershell
git add docs/planos/descricao-pr-entrega-01.md
git commit -m "Adiciona a descrição do PR da entrega 01"
git push -u origin entrega/01-fundacao
gh pr create --base main --title "Entrega 01: fundação" --body-file docs/planos/descricao-pr-entrega-01.md
```

Esperado: o `gh` imprime a URL do PR. O merge na `main` só é feito depois da revisão do usuário.
