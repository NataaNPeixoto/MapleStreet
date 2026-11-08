# Entrega 04 — Progresso: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** jogar uma história passa a contar: a tentativa é registrada no banco (respostas, acertos, XP), as palavras do usuário são atualizadas, a tela inicial vira a versão definitiva em cards (cabeçalho com XP e palavras para reforçar, cartão "Continuar", progresso do nível e dos temas) e nasce a tela de Histórico, de onde qualquer história jogada pode ser reaberta.

**Arquitetura:** as regras (verificação das respostas, XP, progresso do tema, quando uma palavra precisa de reforço) ficam no Domínio como funções puras testadas. O servidor **confere de novo** cada resposta a partir do conteúdo da história: o front dá o feedback imediato, mas o que vale para o progresso é a conferência do servidor. Os casos de uso da Aplicação (`RegistrarTentativa`, `ObterInicio` ampliado, `ObterHistorico`, `ObterHistoria`) usam repositórios e uma unidade de trabalho; o progresso do tema é **calculado das tentativas**, sem tabela própria (spec §6.3). No front, a tela inicial é reescrita no layout B validado no brainstorm (`prototipos/inicio-opcoes.html`, opção B), com avatares dos personagens montados pelo kit; o Histórico é uma quarta entrada do Vite.

**Tecnologias:** .NET 10, EF Core 10, xUnit; TypeScript 7, Vite 8, Vitest 5, happy-dom, kit de personagens (SVG + GSAP).

**Convenções obrigatórias:** identificadores em português sem acento; commits em português; branch `entrega/04-progresso` (já criada a partir da `main`).

**Decisões desta entrega** (registrar na documentação):
- **Histórias concluídas** de um tema = histórias **distintas** com ao menos uma tentativa; **acerto médio** = média do acerto da **última** tentativa de cada história (reflete o que o usuário sabe hoje). Como hoje só existe a história-base, nenhum tema chega a 3 histórias antes da entrega 06 — é esperado.
- **Palavra para reforçar:** já errada ao menos uma vez e com taxa de erro (`VezesErrada / VezesVista`) de pelo menos 25%.
- **Contagem de uma palavra:** cada termo do `vocabulario` da história e cada `termo` de interação conta uma vista por tentativa; um erro na interação soma um erro ao termo.
- **Tema sem história pronta** aparece como "Em breve" e não abre.
- **Próximo nível:** cartão bloqueado "Em breve · conclua os N temas do A2" (o B1 entra na entrega 08).

**Fora do escopo:** reserva e geração (06/07), voz Azure (05), aba Revisar e Perfil, tela de nível concluído.

**Contagem de testes esperada ao final:** .NET 19 → cerca de 45; front 90 → cerca de 100.

---

## Mapa de arquivos

```
src/Idioma.Dominio/
  Entidades/Tentativa.cs, RespostaDaTentativa.cs, PalavraDoUsuario.cs
  Historias/VerificadorDeRespostas.cs      normalização + conferência de uma resposta
  Progresso/RegrasDeProgresso.cs           XP e progresso do tema
src/Idioma.Aplicacao/
  Comum/IUnidadeDeTrabalho.cs, ErroDeValidacao.cs
  Historias/IRepositorioDeHistorias.cs     (+ ObterPorId, ListarBasesProntas)
  Historias/ObterHistoria.cs, MapeamentoDeHistoria.cs
  Tentativas/IRepositorioDeTentativas.cs, IRepositorioDePalavras.cs
  Tentativas/TentativaDtos.cs, RegistrarTentativa.cs
  Historico/HistoricoDto.cs, ObterHistorico.cs
  Inicio/InicioDto.cs, ObterInicio.cs      (ampliados)
  InjecaoDeDependencia.cs
src/Idioma.Infraestrutura/
  Dados/Configuracoes/TentativaConfiguracao.cs, RespostaDaTentativaConfiguracao.cs, PalavraDoUsuarioConfiguracao.cs
  Dados/IdiomaDbContext.cs (+ DbSets, IUnidadeDeTrabalho)
  Dados/RepositorioDeHistorias.cs (+ métodos), RepositorioDeTentativas.cs, RepositorioDePalavras.cs
  Dados/Migracoes/*_AdicionaTentativasEPalavras.*
  InjecaoDeDependencia.cs
src/Idioma.Api/Controllers/HistoriasController.cs (+ rotas), HistoricoController.cs
tests/Idioma.Testes/
  Dominio/VerificadorDeRespostasTestes.cs, RegrasDeProgressoTestes.cs, PalavraDoUsuarioTestes.cs
  Aplicacao/Dubles.cs, RegistrarTentativaTestes.cs, ObterInicioTestes.cs (reescrito), ObterHistoricoTestes.cs
  Api/ProgressoApiTestes.cs, InicioApiTestes.cs (ajuste)
web/
  historico.html, vite.config.ts (+ entrada)
  src/api/tipos.ts, cliente.ts            (+ tipos e chamadas)
  src/historia/motor.ts (+ test)           guarda a resposta dada
  src/historia/elementos.ts (+ test)       resumo com XP
  src/historia/tela.ts, src/historia.ts    registra a tentativa; abre por id
  src/telas/aparencia.ts                   sigla e cor de cada tema
  src/telas/avatares.ts                    rosto dos personagens nos cards
  src/telas/inicio.ts (+ test)             tela inicial em cards
  src/telas/historico.ts (+ test)          tela de histórico
  src/telas/navegacao.ts                   barra inferior
  src/main.ts, src/historico.ts, src/estilos.css
docs/ (camadas, ADR 009, glossário)
```

Comandos a partir da raiz do repositório (`D:\Projetos ASP .NET\Idioma`), em PowerShell.

---

### Tarefa 1: Regras do Domínio (TDD)

**Arquivos:**
- Criar: `src/Idioma.Dominio/Entidades/Tentativa.cs`, `RespostaDaTentativa.cs`, `PalavraDoUsuario.cs`, `src/Idioma.Dominio/Historias/VerificadorDeRespostas.cs`, `src/Idioma.Dominio/Progresso/RegrasDeProgresso.cs`
- Teste: `tests/Idioma.Testes/Dominio/VerificadorDeRespostasTestes.cs`, `RegrasDeProgressoTestes.cs`, `PalavraDoUsuarioTestes.cs`

- [ ] **Passo 1: Entidades**

`Tentativa.cs`:

```csharp
namespace Idioma.Dominio.Entidades;

/// Uma vez em que o usuário jogou uma história até o fim.
public class Tentativa
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int HistoriaId { get; set; }
    public Historia? Historia { get; set; }
    public DateTime IniciadaEm { get; set; }
    public DateTime ConcluidaEm { get; set; }
    public int Acertos { get; set; }
    public int TotalDeInteracoes { get; set; }
    public int XpGanho { get; set; }
    public List<RespostaDaTentativa> Respostas { get; set; } = [];

    /// De 0 a 1. Uma história sem interações conta como acerto total.
    public decimal Acerto => TotalDeInteracoes == 0 ? 1m : (decimal)Acertos / TotalDeInteracoes;
}
```

`RespostaDaTentativa.cs`:

```csharp
namespace Idioma.Dominio.Entidades;

public class RespostaDaTentativa
{
    public int TentativaId { get; set; }
    public int IndiceDoPasso { get; set; }
    /// O índice da opção escolhida ou o texto digitado.
    public string RespostaDada { get; set; } = "";
    public bool Correta { get; set; }
}
```

`PalavraDoUsuario.cs`:

```csharp
namespace Idioma.Dominio.Entidades;

/// Quantas vezes o usuário viu e errou um termo de vocabulário.
public class PalavraDoUsuario
{
    /// A partir desta taxa de erro (e com ao menos um erro), o termo volta nas próximas histórias.
    public const decimal TaxaDeErroParaReforco = 0.25m;

    public int UsuarioId { get; set; }
    /// Termo em inglês, em minúsculas e sem espaços nas pontas.
    public string Termo { get; set; } = "";
    public string Traducao { get; set; } = "";
    public int VezesVista { get; set; }
    public int VezesErrada { get; set; }
    public DateTime UltimaVez { get; set; }

    public bool PrecisaDeReforco
        => VezesErrada > 0 && VezesVista > 0 && (decimal)VezesErrada / VezesVista >= TaxaDeErroParaReforco;

    public static string NormalizarTermo(string termo) => termo.Trim().ToLowerInvariant();

    public void RegistrarVista(DateTime quando)
    {
        VezesVista++;
        UltimaVez = quando;
    }

    public void RegistrarErro() => VezesErrada++;
}
```

- [ ] **Passo 2: Esqueletos que falham**

`VerificadorDeRespostas.cs`:

```csharp
namespace Idioma.Dominio.Historias;

/// Resposta enviada pelo aluno: o índice de uma opção ou o texto digitado no "completar".
public sealed record RespostaDada(int? Opcao, string? Texto);

/// Confere respostas com as mesmas regras do front (`web/src/historia/motor.ts`).
public static class VerificadorDeRespostas
{
    public static bool EhInteracao(Passo passo) => throw new NotImplementedException();

    public static string TermoDa(Passo interacao) => throw new NotImplementedException();

    public static string Normalizar(string texto) => throw new NotImplementedException();

    public static bool EstaCorreta(Passo interacao, RespostaDada resposta) => throw new NotImplementedException();
}
```

`RegrasDeProgresso.cs`:

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Dominio.Progresso;

public sealed record ProgressoDoTema(int HistoriasConcluidas, decimal? AcertoMedio, bool Concluido);

public static class RegrasDeProgresso
{
    public const int XpPorHistoria = 10;
    public const int XpPorAcerto = 5;

    public static int CalcularXp(int acertos) => throw new NotImplementedException();

    public static ProgressoDoTema CalcularProgressoDoTema(IEnumerable<Tentativa> tentativasDoTema, int minimoDeHistorias, decimal acertoMinimo)
        => throw new NotImplementedException();
}
```

- [ ] **Passo 3: Testes**

`tests/Idioma.Testes/Dominio/VerificadorDeRespostasTestes.cs`:

```csharp
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Dominio;

public class VerificadorDeRespostasTestes
{
    private static readonly Fala FalaQualquer = new("lia", Emocao.Feliz, [new Trecho("Hi", "Oi")]);
    private static readonly PassoDeCompreensao Compreensao = new("hi", "P?", ["A", "B", "C"], 1);
    private static readonly PassoDeCompletar Completar = new("you're", "Complete", "Thanks,", ".", ["you're welcome", "no problem"], "", FalaQualquer);

    [Theory]
    [InlineData("  ARE! ", "are")]
    [InlineData("You’re", "you're")]
    [InlineData("café", "cafe")]
    [InlineData("Room 7", "room 7")]
    [InlineData("Here  you're", "here you're")]
    public void Normaliza_como_o_front(string texto, string esperado)
    {
        Assert.Equal(esperado, VerificadorDeRespostas.Normalizar(texto));
    }

    [Fact]
    public void Reconhece_interacoes_e_o_termo_de_cada_uma()
    {
        Assert.True(VerificadorDeRespostas.EhInteracao(Compreensao));
        Assert.True(VerificadorDeRespostas.EhInteracao(Completar));
        Assert.False(VerificadorDeRespostas.EhInteracao(new PassoDeNarracao("N")));
        Assert.False(VerificadorDeRespostas.EhInteracao(new PassoDeFala("lia", Emocao.Feliz, [])));
        Assert.Equal("hi", VerificadorDeRespostas.TermoDa(Compreensao));
    }

    [Fact]
    public void Opcao_so_vale_com_o_indice_certo()
    {
        Assert.True(VerificadorDeRespostas.EstaCorreta(Compreensao, new RespostaDada(1, null)));
        Assert.False(VerificadorDeRespostas.EstaCorreta(Compreensao, new RespostaDada(0, null)));
        Assert.False(VerificadorDeRespostas.EstaCorreta(Compreensao, new RespostaDada(null, "B")));
    }

    [Theory]
    [InlineData("You’re welcome!", true)]
    [InlineData("no problem", true)]
    [InlineData("welcome", false)]
    [InlineData("!!", false)]
    [InlineData("", false)]
    public void Completar_aceita_qualquer_resposta_da_lista_normalizada(string texto, bool esperado)
    {
        Assert.Equal(esperado, VerificadorDeRespostas.EstaCorreta(Completar, new RespostaDada(null, texto)));
    }

    [Fact]
    public void Completar_nao_aceita_opcao()
    {
        Assert.False(VerificadorDeRespostas.EstaCorreta(Completar, new RespostaDada(0, null)));
    }

    [Fact]
    public void Passo_que_nao_e_interacao_e_rejeitado()
    {
        Assert.Throws<ArgumentException>(() => VerificadorDeRespostas.EstaCorreta(new PassoDeNarracao("N"), new RespostaDada(0, null)));
    }
}
```

`tests/Idioma.Testes/Dominio/RegrasDeProgressoTestes.cs`:

```csharp
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Testes.Dominio;

public class RegrasDeProgressoTestes
{
    private static Tentativa Tentativa(int historiaId, int acertos, int total, int dia)
        => new() { HistoriaId = historiaId, Acertos = acertos, TotalDeInteracoes = total, ConcluidaEm = new DateTime(2026, 11, dia) };

    [Theory]
    [InlineData(0, 10)]
    [InlineData(3, 25)]
    [InlineData(4, 30)]
    public void Xp_e_10_pela_historia_mais_5_por_acerto(int acertos, int esperado)
    {
        Assert.Equal(esperado, RegrasDeProgresso.CalcularXp(acertos));
    }

    [Fact]
    public void Sem_tentativas_nao_ha_progresso()
    {
        var progresso = RegrasDeProgresso.CalcularProgressoDoTema([], 3, 0.8m);

        Assert.Equal(new ProgressoDoTema(0, null, false), progresso);
    }

    [Fact]
    public void Conta_historias_distintas_e_usa_a_ultima_tentativa_de_cada_uma()
    {
        var tentativas = new[] { Tentativa(1, 1, 4, 1), Tentativa(1, 4, 4, 2), Tentativa(2, 2, 4, 3) };

        var progresso = RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 3, 0.8m);

        Assert.Equal(2, progresso.HistoriasConcluidas);
        Assert.Equal(0.75m, progresso.AcertoMedio);
        Assert.False(progresso.Concluido);
    }

    [Fact]
    public void Conclui_com_o_minimo_de_historias_e_acerto_suficiente()
    {
        var tentativas = new[] { Tentativa(1, 4, 4, 1), Tentativa(2, 3, 4, 2), Tentativa(3, 4, 4, 3) };

        Assert.True(RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 3, 0.8m).Concluido);
        Assert.False(RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 4, 0.8m).Concluido);
        Assert.False(RegrasDeProgresso.CalcularProgressoDoTema(tentativas, 3, 0.95m).Concluido);
    }
}
```

`tests/Idioma.Testes/Dominio/PalavraDoUsuarioTestes.cs`:

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Dominio;

public class PalavraDoUsuarioTestes
{
    [Theory]
    [InlineData(1, 0, false)]
    [InlineData(1, 1, true)]
    [InlineData(4, 1, true)]
    [InlineData(5, 1, false)]
    [InlineData(0, 0, false)]
    public void Precisa_de_reforco_com_erro_e_taxa_de_ao_menos_25_por_cento(int vistas, int erros, bool esperado)
    {
        var palavra = new PalavraDoUsuario { VezesVista = vistas, VezesErrada = erros };

        Assert.Equal(esperado, palavra.PrecisaDeReforco);
    }

    [Fact]
    public void Registrar_vista_soma_e_guarda_a_data()
    {
        var palavra = new PalavraDoUsuario();
        var quando = new DateTime(2026, 11, 7, 12, 0, 0, DateTimeKind.Utc);

        palavra.RegistrarVista(quando);
        palavra.RegistrarErro();

        Assert.Equal(1, palavra.VezesVista);
        Assert.Equal(1, palavra.VezesErrada);
        Assert.Equal(quando, palavra.UltimaVez);
    }

    [Fact]
    public void Termo_e_normalizado_em_minusculas()
    {
        Assert.Equal("cinnamon latte", PalavraDoUsuario.NormalizarTermo("  Cinnamon Latte "));
    }
}
```

- [ ] **Passo 4: Rodar e ver falhar**

Rodar: `dotnet test --filter "FullyQualifiedName~Dominio"` → os testes novos de `VerificadorDeRespostas` e `RegrasDeProgresso` falham com `NotImplementedException` (os de `PalavraDoUsuario` já passam, pois a entidade foi escrita no Passo 1).

- [ ] **Passo 5: Implementar `VerificadorDeRespostas`**

```csharp
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Idioma.Dominio.Historias;

/// Resposta enviada pelo aluno: o índice de uma opção ou o texto digitado no "completar".
public sealed record RespostaDada(int? Opcao, string? Texto);

/// Confere respostas com as mesmas regras do front (`web/src/historia/motor.ts`).
public static partial class VerificadorDeRespostas
{
    public static bool EhInteracao(Passo passo) => passo is PassoDeCompreensao or PassoSuaVez or PassoDeEscuta or PassoDeCompletar;

    public static string TermoDa(Passo interacao) => interacao switch
    {
        PassoDeCompreensao p => p.Termo,
        PassoSuaVez p => p.Termo,
        PassoDeEscuta p => p.Termo,
        PassoDeCompletar p => p.Termo,
        _ => throw new ArgumentException("O passo não é uma interação.", nameof(interacao)),
    };

    /// Minúsculas, sem acentos, apóstrofos unificados, só letras, dígitos, apóstrofo e espaços simples.
    public static string Normalizar(string texto)
    {
        var decomposto = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var semAcentos = new string(decomposto.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        var apostrofos = Apostrofos().Replace(semAcentos, "'");
        var limpo = ForaDoPermitido().Replace(apostrofos, " ");
        return Espacos().Replace(limpo, " ").Trim();
    }

    public static bool EstaCorreta(Passo interacao, RespostaDada resposta) => interacao switch
    {
        PassoDeCompreensao p => resposta.Opcao == p.Correta,
        PassoSuaVez p => resposta.Opcao == p.Correta,
        PassoDeEscuta p => resposta.Opcao == p.Correta,
        PassoDeCompletar p => CompletarEstaCorreto(p, resposta.Texto),
        _ => throw new ArgumentException("O passo não é uma interação.", nameof(interacao)),
    };

    private static bool CompletarEstaCorreto(PassoDeCompletar completar, string? texto)
    {
        if (texto is null) return false;
        var digitado = Normalizar(texto);
        return digitado.Length > 0 && completar.Respostas.Any(certa => Normalizar(certa) == digitado);
    }

    [GeneratedRegex("[\u2018\u2019\u02BC`\u00B4]")]
    private static partial Regex Apostrofos();

    [GeneratedRegex("[^a-z0-9' ]")]
    private static partial Regex ForaDoPermitido();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacos();
}
```

- [ ] **Passo 6: Implementar `RegrasDeProgresso`**

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Dominio.Progresso;

/// Progresso de um tema, calculado das tentativas (não há tabela de progresso).
public sealed record ProgressoDoTema(int HistoriasConcluidas, decimal? AcertoMedio, bool Concluido);

public static class RegrasDeProgresso
{
    public const int XpPorHistoria = 10;
    public const int XpPorAcerto = 5;

    public static int CalcularXp(int acertos) => XpPorHistoria + XpPorAcerto * acertos;

    /// Histórias concluídas = histórias distintas jogadas; acerto médio = média da última tentativa de cada uma.
    public static ProgressoDoTema CalcularProgressoDoTema(IEnumerable<Tentativa> tentativasDoTema, int minimoDeHistorias, decimal acertoMinimo)
    {
        var ultimas = tentativasDoTema
            .GroupBy(tentativa => tentativa.HistoriaId)
            .Select(grupo => grupo.OrderByDescending(tentativa => tentativa.ConcluidaEm).First())
            .ToList();
        if (ultimas.Count == 0)
        {
            return new ProgressoDoTema(0, null, false);
        }

        var acertoMedio = Math.Round(ultimas.Average(tentativa => tentativa.Acerto), 4);
        return new ProgressoDoTema(ultimas.Count, acertoMedio, ultimas.Count >= minimoDeHistorias && acertoMedio >= acertoMinimo);
    }
}
```

- [ ] **Passo 7: Rodar e ver passar; commit**

Rodar: `dotnet test` → todos passando (19 anteriores + os novos). `dotnet build` sem avisos.

```powershell
git add src/Idioma.Dominio tests/Idioma.Testes/Dominio
git commit -m "Adiciona as regras de verificação, XP, progresso e palavras do usuário no Domínio"
```

---

### Tarefa 2: Tabelas, migration e repositórios

**Arquivos:**
- Criar: `src/Idioma.Infraestrutura/Dados/Configuracoes/TentativaConfiguracao.cs`, `RespostaDaTentativaConfiguracao.cs`, `PalavraDoUsuarioConfiguracao.cs`, `src/Idioma.Aplicacao/Comum/IUnidadeDeTrabalho.cs`, `src/Idioma.Aplicacao/Tentativas/IRepositorioDeTentativas.cs`, `IRepositorioDePalavras.cs`, `src/Idioma.Infraestrutura/Dados/RepositorioDeTentativas.cs`, `RepositorioDePalavras.cs`
- Modificar: `src/Idioma.Aplicacao/Historias/IRepositorioDeHistorias.cs`, `src/Idioma.Infraestrutura/Dados/RepositorioDeHistorias.cs`, `src/Idioma.Infraestrutura/Dados/IdiomaDbContext.cs`, `src/Idioma.Infraestrutura/InjecaoDeDependencia.cs`
- Gerar: migration `AdicionaTentativasEPalavras`

- [ ] **Passo 1: Interfaces da Aplicação**

`src/Idioma.Aplicacao/Comum/IUnidadeDeTrabalho.cs`:

```csharp
namespace Idioma.Aplicacao.Comum;

/// Grava de uma vez tudo o que os repositórios alteraram.
public interface IUnidadeDeTrabalho
{
    Task Salvar(CancellationToken cancelamento);
}
```

`src/Idioma.Aplicacao/Tentativas/IRepositorioDeTentativas.cs`:

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Tentativas;

public interface IRepositorioDeTentativas
{
    void Adicionar(Tentativa tentativa);

    /// Tentativas do usuário com a história e o tema de cada uma, da mais recente para a mais antiga.
    Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento);
}
```

`src/Idioma.Aplicacao/Tentativas/IRepositorioDePalavras.cs`:

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Tentativas;

public interface IRepositorioDePalavras
{
    /// Com rastreamento: as alterações são gravadas pela unidade de trabalho.
    Task<List<PalavraDoUsuario>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento);

    void Adicionar(PalavraDoUsuario palavra);
}
```

Em `IRepositorioDeHistorias.cs`, acrescentar:

```csharp
    /// Deve carregar o tema, as participações e o personagem de cada participação.
    Task<Historia?> ObterPorId(int id, CancellationToken cancelamento);

    /// Histórias-base prontas, com o tema (sem participações).
    Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento);
```

- [ ] **Passo 2: Configurações do EF**

`TentativaConfiguracao.cs`:

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class TentativaConfiguracao : IEntityTypeConfiguration<Tentativa>
{
    public void Configure(EntityTypeBuilder<Tentativa> tentativa)
    {
        tentativa.ToTable("Tentativas");
        tentativa.HasKey(t => t.Id);
        tentativa.Ignore(t => t.Acerto);
        tentativa.HasOne(t => t.Historia).WithMany().HasForeignKey(t => t.HistoriaId).OnDelete(DeleteBehavior.Restrict);
        tentativa.HasOne<Usuario>().WithMany().HasForeignKey(t => t.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        tentativa.HasMany(t => t.Respostas).WithOne().HasForeignKey(r => r.TentativaId).OnDelete(DeleteBehavior.Cascade);
        tentativa.HasIndex(t => new { t.UsuarioId, t.ConcluidaEm });
    }
}
```

`RespostaDaTentativaConfiguracao.cs`:

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class RespostaDaTentativaConfiguracao : IEntityTypeConfiguration<RespostaDaTentativa>
{
    public void Configure(EntityTypeBuilder<RespostaDaTentativa> resposta)
    {
        resposta.ToTable("RespostasDasTentativas");
        resposta.HasKey(r => new { r.TentativaId, r.IndiceDoPasso });
        resposta.Property(r => r.RespostaDada).HasMaxLength(200).IsRequired();
    }
}
```

`PalavraDoUsuarioConfiguracao.cs`:

```csharp
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class PalavraDoUsuarioConfiguracao : IEntityTypeConfiguration<PalavraDoUsuario>
{
    public void Configure(EntityTypeBuilder<PalavraDoUsuario> palavra)
    {
        palavra.ToTable("PalavrasDosUsuarios");
        palavra.HasKey(p => new { p.UsuarioId, p.Termo });
        palavra.Property(p => p.Termo).HasMaxLength(100);
        palavra.Property(p => p.Traducao).HasMaxLength(200).IsRequired();
        palavra.Ignore(p => p.PrecisaDeReforco);
        palavra.HasOne<Usuario>().WithMany().HasForeignKey(p => p.UsuarioId).OnDelete(DeleteBehavior.Cascade);
    }
}
```

- [ ] **Passo 3: `IdiomaDbContext`**

Fazer a classe implementar `IUnidadeDeTrabalho` (adicionar `using Idioma.Aplicacao.Comum;`) e acrescentar:

```csharp
    public DbSet<Tentativa> Tentativas => Set<Tentativa>();
    public DbSet<PalavraDoUsuario> PalavrasDosUsuarios => Set<PalavraDoUsuario>();

    public Task Salvar(CancellationToken cancelamento) => SaveChangesAsync(cancelamento);
```

(As configurações já são aplicadas por `ApplyConfigurationsFromAssembly`; conferir em `OnModelCreating`. Se não for o caso, aplicar as três novas como as existentes.)

- [ ] **Passo 4: Repositórios**

`RepositorioDeTentativas.cs`:

```csharp
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeTentativas(IdiomaDbContext banco) : IRepositorioDeTentativas
{
    public void Adicionar(Tentativa tentativa) => banco.Tentativas.Add(tentativa);

    public async Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => await banco.Tentativas
            .AsNoTracking()
            .Include(t => t.Historia!).ThenInclude(h => h.Tema)
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.ConcluidaEm)
            .ToListAsync(cancelamento);
}
```

Atenção: `Include` da `Historia` traz a coluna `Conteudo` (JSON grande). Para a lista não carregar o conteúdo de todas as histórias, projetar sem ele não é possível com `Include`; aceitar por ora (uso pessoal, poucas tentativas) e registrar como ponto de atenção na documentação da Infraestrutura.

`RepositorioDePalavras.cs`:

```csharp
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDePalavras(IdiomaDbContext banco) : IRepositorioDePalavras
{
    public Task<List<PalavraDoUsuario>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => banco.PalavrasDosUsuarios.Where(p => p.UsuarioId == usuarioId).ToListAsync(cancelamento);

    public void Adicionar(PalavraDoUsuario palavra) => banco.PalavrasDosUsuarios.Add(palavra);
}
```

Em `RepositorioDeHistorias.cs`, acrescentar:

```csharp
    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(h => h.Id == id, cancelamento);

    public async Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => await banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema)
            .Where(h => h.Origem == OrigemDaHistoria.Base && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .ToListAsync(cancelamento);
```

- [ ] **Passo 5: Injeção de dependência da Infraestrutura**

Em `InjecaoDeDependencia.cs` (Infraestrutura), com os `using` de `Idioma.Aplicacao.Comum` e `Idioma.Aplicacao.Tentativas`:

```csharp
        servicos.AddScoped<IUnidadeDeTrabalho>(provedor => provedor.GetRequiredService<IdiomaDbContext>());
        servicos.AddScoped<IRepositorioDeTentativas, RepositorioDeTentativas>();
        servicos.AddScoped<IRepositorioDePalavras, RepositorioDePalavras>();
```

- [ ] **Passo 6: Migration**

```powershell
dotnet ef migrations add AdicionaTentativasEPalavras --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
dotnet ef migrations has-pending-model-changes --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api
```

Conferir no arquivo gerado: tabelas `Tentativas`, `RespostasDasTentativas` (chave composta, cascata a partir de `Tentativas`) e `PalavrasDosUsuarios` (chave composta `UsuarioId`+`Termo`); FKs de `Tentativas` para `Historias` e `Usuarios` com `Restrict`; nenhuma alteração na seed existente. Se a migration tentar mexer em `Historias.Conteudo` (seed), parar e investigar o final de linha (ver `HistoriaConfiguracao`).

- [ ] **Passo 7: Rodar e commitar**

Rodar: `dotnet build` sem avisos; `dotnet test` → todos passando.

```powershell
git add src
git commit -m "Adiciona as tabelas de tentativas e palavras do usuário com seus repositórios"
```

---

### Tarefa 3: Caso de uso `RegistrarTentativa` (TDD)

**Arquivos:**
- Criar: `src/Idioma.Aplicacao/Comum/ErroDeValidacao.cs`, `src/Idioma.Aplicacao/Tentativas/TentativaDtos.cs`, `RegistrarTentativa.cs`, `tests/Idioma.Testes/Aplicacao/Dubles.cs`
- Modificar: `src/Idioma.Aplicacao/InjecaoDeDependencia.cs`
- Teste: `tests/Idioma.Testes/Aplicacao/RegistrarTentativaTestes.cs`

- [ ] **Passo 1: DTOs e erro de validação**

`ErroDeValidacao.cs`:

```csharp
namespace Idioma.Aplicacao.Comum;

/// Dados enviados que não fazem sentido para a operação; a API responde 400.
public sealed class ErroDeValidacao(string mensagem) : Exception(mensagem);
```

`TentativaDtos.cs`:

```csharp
namespace Idioma.Aplicacao.Tentativas;

public sealed record NovaTentativaDto(DateTime IniciadaEm, IReadOnlyList<RespostaEnviadaDto> Respostas);

/// `Opcao` nas interações de opções; `Texto` no completar.
public sealed record RespostaEnviadaDto(int IndiceDoPasso, int? Opcao, string? Texto);

public sealed record ResultadoDaTentativaDto(int Acertos, int TotalDeInteracoes, int XpGanho, IReadOnlyList<string> TermosErrados);
```

- [ ] **Passo 2: Dublês compartilhados — `tests/Idioma.Testes/Aplicacao/Dubles.cs`**

```csharp
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

internal sealed class HistoriasFalsas(params Historia[] historias) : IRepositorioDeHistorias
{
    public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Tema?.Codigo == codigoDoTema));

    public Task<Historia?> ObterPorId(int id, CancellationToken cancelamento)
        => Task.FromResult(historias.FirstOrDefault(h => h.Id == id));

    public Task<IReadOnlyList<Historia>> ListarBasesProntas(CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Historia>>(historias);
}

internal sealed class TentativasFalsas : IRepositorioDeTentativas
{
    public List<Tentativa> Todas { get; } = [];

    public void Adicionar(Tentativa tentativa) => Todas.Add(tentativa);

    public Task<IReadOnlyList<Tentativa>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult<IReadOnlyList<Tentativa>>(Todas.Where(t => t.UsuarioId == usuarioId).OrderByDescending(t => t.ConcluidaEm).ToList());
}

internal sealed class PalavrasFalsas : IRepositorioDePalavras
{
    public List<PalavraDoUsuario> Todas { get; } = [];

    public Task<List<PalavraDoUsuario>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => Task.FromResult(Todas.Where(p => p.UsuarioId == usuarioId).ToList());

    public void Adicionar(PalavraDoUsuario palavra) => Todas.Add(palavra);
}

internal sealed class UnidadeDeTrabalhoFalsa : IUnidadeDeTrabalho
{
    public int VezesSalvo { get; private set; }

    public Task Salvar(CancellationToken cancelamento)
    {
        VezesSalvo++;
        return Task.CompletedTask;
    }
}

internal sealed class RelogioFixo(DateTime agora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(agora, TimeSpan.Zero);
}
```

Se `ObterProximaHistoriaTestes.cs` tiver um `RepositorioFalso` próprio, trocá-lo por `HistoriasFalsas` (mantendo os testes iguais).

- [ ] **Passo 3: Esqueleto e testes**

`RegistrarTentativa.cs` (esqueleto):

```csharp
using Idioma.Aplicacao.Comum;

namespace Idioma.Aplicacao.Tentativas;

public sealed class RegistrarTentativa(
    Historias.IRepositorioDeHistorias historias,
    IRepositorioDeTentativas tentativas,
    IRepositorioDePalavras palavras,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    TimeProvider relogio)
{
    /// Nulo se a história não existir ou não for acessível ao usuário.
    public Task<ResultadoDaTentativaDto?> Executar(int usuarioId, int historiaId, NovaTentativaDto nova, CancellationToken cancelamento = default)
        => throw new NotImplementedException();
}
```

`tests/Idioma.Testes/Aplicacao/RegistrarTentativaTestes.cs`:

```csharp
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

public class RegistrarTentativaTestes
{
    private static readonly DateTime Agora = new(2026, 11, 7, 15, 0, 0, DateTimeKind.Utc);

    private static readonly ConteudoDaHistoria Conteudo = new(
        "T", "T pt", "s",
        [
            new PassoDeNarracao("N"),
            new PassoDeCompreensao("neighborhood", "P?", ["A", "B"], 0),
            new PassoDeFala("marcus", Emocao.Feliz, [new Trecho("Hi", "Oi")]),
            new PassoDeCompletar("here you are", "C", "Here you", ".", ["are"], "", new Fala("lia", Emocao.Feliz, [new Trecho("Here you are.", "Aqui está.")])),
        ],
        [new TermoDoVocabulario("Neighborhood", "bairro", false), new TermoDoVocabulario("here you are", "aqui está", false)]);

    private readonly TentativasFalsas tentativas = new();
    private readonly PalavrasFalsas palavras = new();
    private readonly UnidadeDeTrabalhoFalsa unidade = new();

    private RegistrarTentativa CriarCaso(int? donoDaHistoria = null) => new(
        new HistoriasFalsas(new Historia { Id = 5, UsuarioId = donoDaHistoria, Conteudo = SerializacaoDaHistoria.Escrever(Conteudo) }),
        tentativas, palavras, unidade, new RelogioFixo(Agora));

    private static NovaTentativaDto Respostas(int? opcao, string? texto) => new(
        Agora.AddMinutes(-3),
        [new RespostaEnviadaDto(1, opcao, null), new RespostaEnviadaDto(3, null, texto)]);

    [Fact]
    public async Task Confere_as_respostas_no_servidor_e_calcula_o_xp()
    {
        var resultado = await CriarCaso().Executar(1, 5, Respostas(0, "ARE"));

        Assert.Equal(new ResultadoDaTentativaDto(2, 2, 20, []), resultado);
        var tentativa = Assert.Single(tentativas.Todas);
        Assert.Equal((1, 5, 2, 2, 20), (tentativa.UsuarioId, tentativa.HistoriaId, tentativa.Acertos, tentativa.TotalDeInteracoes, tentativa.XpGanho));
        Assert.Equal(Agora, tentativa.ConcluidaEm);
        Assert.Equal(["0", "ARE"], tentativa.Respostas.Select(r => r.RespostaDada));
        Assert.Equal(1, unidade.VezesSalvo);
    }

    [Fact]
    public async Task Erro_conta_na_palavra_e_volta_no_resultado()
    {
        var resultado = await CriarCaso().Executar(1, 5, Respostas(1, "is"));

        Assert.Equal(0, resultado!.Acertos);
        Assert.Equal(10, resultado.XpGanho);
        Assert.Equal(["neighborhood", "here you are"], resultado.TermosErrados);
        var vizinhanca = palavras.Todas.Single(p => p.Termo == "neighborhood");
        Assert.Equal((1, 1, "bairro"), (vizinhanca.VezesVista, vizinhanca.VezesErrada, vizinhanca.Traducao));
    }

    [Fact]
    public async Task Atualiza_palavras_existentes_sem_duplicar()
    {
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "neighborhood", Traducao = "bairro", VezesVista = 2, VezesErrada = 1 });

        await CriarCaso().Executar(1, 5, Respostas(0, "are"));

        Assert.Equal(2, palavras.Todas.Count);
        var vizinhanca = palavras.Todas.Single(p => p.Termo == "neighborhood");
        Assert.Equal((3, 1, Agora), (vizinhanca.VezesVista, vizinhanca.VezesErrada, vizinhanca.UltimaVez));
    }

    [Fact]
    public async Task Historia_inexistente_ou_de_outro_usuario_devolve_nulo()
    {
        Assert.Null(await CriarCaso().Executar(1, 99, Respostas(0, "are")));
        Assert.Null(await CriarCaso(donoDaHistoria: 2).Executar(1, 5, Respostas(0, "are")));
        Assert.Empty(tentativas.Todas);
    }

    [Theory]
    [InlineData("faltando")]
    [InlineData("repetida")]
    [InlineData("fora")]
    [InlineData("nao-interacao")]
    [InlineData("opcao-invalida")]
    public async Task Respostas_que_nao_batem_com_as_interacoes_sao_rejeitadas(string caso)
    {
        RespostaEnviadaDto[] respostas = caso switch
        {
            "faltando" => [new(1, 0, null)],
            "repetida" => [new(1, 0, null), new(1, 0, null), new(3, null, "are")],
            "fora" => [new(1, 0, null), new(3, null, "are"), new(9, 0, null)],
            "nao-interacao" => [new(0, 0, null), new(1, 0, null), new(3, null, "are")],
            _ => [new(1, 7, null), new(3, null, "are")],
        };

        await Assert.ThrowsAsync<ErroDeValidacao>(() => CriarCaso().Executar(1, 5, new NovaTentativaDto(Agora, respostas)));
        Assert.Empty(tentativas.Todas);
    }
}
```

Rodar: `dotnet test --filter "FullyQualifiedName~RegistrarTentativaTestes"` → falham com `NotImplementedException`.

- [ ] **Passo 4: Implementar**

```csharp
using Idioma.Aplicacao.Comum;
using Idioma.Aplicacao.Historias;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Tentativas;

/// Registra uma história jogada até o fim: confere as respostas, calcula o XP e atualiza as palavras do usuário.
public sealed class RegistrarTentativa(
    IRepositorioDeHistorias historias,
    IRepositorioDeTentativas tentativas,
    IRepositorioDePalavras palavras,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    TimeProvider relogio)
{
    /// Nulo se a história não existir ou não for acessível ao usuário.
    public async Task<ResultadoDaTentativaDto?> Executar(int usuarioId, int historiaId, NovaTentativaDto nova, CancellationToken cancelamento = default)
    {
        var historia = await historias.ObterPorId(historiaId, cancelamento);
        if (historia is null || (historia.UsuarioId is not null && historia.UsuarioId != usuarioId))
        {
            return null;
        }

        var conteudo = SerializacaoDaHistoria.Ler(historia.Conteudo);
        var interacoes = conteudo.Passos
            .Select((passo, indice) => (passo, indice))
            .Where(item => VerificadorDeRespostas.EhInteracao(item.passo))
            .ToList();
        ValidarRespostas(nova.Respostas, interacoes);

        var agora = relogio.GetUtcNow().UtcDateTime;
        var respostas = interacoes.Select(interacao =>
        {
            var enviada = nova.Respostas.Single(r => r.IndiceDoPasso == interacao.indice);
            return new RespostaDaTentativa
            {
                IndiceDoPasso = interacao.indice,
                RespostaDada = enviada.Opcao?.ToString() ?? enviada.Texto ?? "",
                Correta = VerificadorDeRespostas.EstaCorreta(interacao.passo, new RespostaDada(enviada.Opcao, enviada.Texto)),
            };
        }).ToList();

        var acertos = respostas.Count(r => r.Correta);
        var tentativa = new Tentativa
        {
            UsuarioId = usuarioId,
            HistoriaId = historia.Id,
            IniciadaEm = nova.IniciadaEm,
            ConcluidaEm = agora,
            Acertos = acertos,
            TotalDeInteracoes = respostas.Count,
            XpGanho = RegrasDeProgresso.CalcularXp(acertos),
            Respostas = respostas,
        };
        tentativas.Adicionar(tentativa);

        var termosErrados = interacoes
            .Where(interacao => !respostas.Single(r => r.IndiceDoPasso == interacao.indice).Correta)
            .Select(interacao => PalavraDoUsuario.NormalizarTermo(VerificadorDeRespostas.TermoDa(interacao.passo)))
            .Distinct()
            .ToList();
        await AtualizarPalavras(usuarioId, conteudo, interacoes.Select(i => VerificadorDeRespostas.TermoDa(i.passo)), termosErrados, agora, cancelamento);

        await unidadeDeTrabalho.Salvar(cancelamento);
        return new ResultadoDaTentativaDto(acertos, respostas.Count, tentativa.XpGanho, termosErrados);
    }

    private static void ValidarRespostas(IReadOnlyList<RespostaEnviadaDto> enviadas, List<(Passo passo, int indice)> interacoes)
    {
        var indicesEsperados = interacoes.Select(i => i.indice).Order().ToList();
        var indicesEnviados = enviadas.Select(r => r.IndiceDoPasso).Order().ToList();
        if (!indicesEsperados.SequenceEqual(indicesEnviados))
        {
            throw new ErroDeValidacao("As respostas devem cobrir cada interação da história exatamente uma vez.");
        }

        foreach (var (passo, indice) in interacoes)
        {
            var enviada = enviadas.Single(r => r.IndiceDoPasso == indice);
            var opcoes = passo switch
            {
                PassoDeCompreensao p => p.Opcoes.Count,
                PassoSuaVez p => p.Opcoes.Count,
                PassoDeEscuta p => p.Opcoes.Count,
                _ => (int?)null,
            };
            var valida = opcoes is null
                ? enviada.Texto is not null && enviada.Texto.Length <= 200
                : enviada.Opcao is >= 0 && enviada.Opcao < opcoes;
            if (!valida)
            {
                throw new ErroDeValidacao($"Resposta inválida para o passo {indice}.");
            }
        }
    }

    private async Task AtualizarPalavras(
        int usuarioId, ConteudoDaHistoria conteudo, IEnumerable<string> termosDasInteracoes,
        IReadOnlyCollection<string> termosErrados, DateTime agora, CancellationToken cancelamento)
    {
        var existentes = (await palavras.ListarDoUsuario(usuarioId, cancelamento)).ToDictionary(p => p.Termo);
        var traducoes = conteudo.Vocabulario
            .GroupBy(termo => PalavraDoUsuario.NormalizarTermo(termo.En))
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First().Pt);
        var vistos = traducoes.Keys
            .Concat(termosDasInteracoes.Select(PalavraDoUsuario.NormalizarTermo))
            .Distinct();

        foreach (var termo in vistos)
        {
            if (!existentes.TryGetValue(termo, out var palavra))
            {
                palavra = new PalavraDoUsuario { UsuarioId = usuarioId, Termo = termo, Traducao = traducoes.GetValueOrDefault(termo, "") };
                palavras.Adicionar(palavra);
                existentes[termo] = palavra;
            }
            else if (palavra.Traducao.Length == 0 && traducoes.TryGetValue(termo, out var traducao))
            {
                palavra.Traducao = traducao;
            }

            palavra.RegistrarVista(agora);
            if (termosErrados.Contains(termo))
            {
                palavra.RegistrarErro();
            }
        }
    }
}
```

Registrar em `src/Idioma.Aplicacao/InjecaoDeDependencia.cs` (com `using Idioma.Aplicacao.Tentativas;`):

```csharp
        servicos.AddScoped<RegistrarTentativa>();
        servicos.TryAddSingleton(TimeProvider.System);
```

(`TryAddSingleton` exige `using Microsoft.Extensions.DependencyInjection.Extensions;`.)

- [ ] **Passo 5: Rodar e commitar**

Rodar: `dotnet test` → todos passando.

```powershell
git add src/Idioma.Aplicacao tests/Idioma.Testes/Aplicacao
git commit -m "Adiciona o caso de uso RegistrarTentativa com conferência das respostas no servidor"
```

---

### Tarefa 4: `ObterInicio` com progresso, `ObterHistorico` e `ObterHistoria` (TDD)

**Arquivos:**
- Modificar: `src/Idioma.Aplicacao/Inicio/InicioDto.cs`, `ObterInicio.cs`, `src/Idioma.Aplicacao/Historias/ObterProximaHistoria.cs`, `src/Idioma.Aplicacao/InjecaoDeDependencia.cs`
- Criar: `src/Idioma.Aplicacao/Historias/MapeamentoDeHistoria.cs`, `ObterHistoria.cs`, `src/Idioma.Aplicacao/Historico/HistoricoDto.cs`, `ObterHistorico.cs`
- Teste: `tests/Idioma.Testes/Aplicacao/ObterInicioTestes.cs` (reescrito), `ObterHistoricoTestes.cs`, e um teste novo em `ObterProximaHistoriaTestes.cs` para `ObterHistoria`

- [ ] **Passo 1: Novo `InicioDto.cs`**

```csharp
namespace Idioma.Aplicacao.Inicio;

public sealed record InicioDto(
    UsuarioDto Usuario,
    NivelDto Nivel,
    int XpTotal,
    int PalavrasParaReforcar,
    ContinuarDto? Continuar,
    IReadOnlyList<TemaResumoDto> Temas);

public sealed record UsuarioDto(string Nome);

/// `TemasConcluidos` de `TotalDeTemas`.
public sealed record NivelDto(string Codigo, string Nome, int TemasConcluidos, int TotalDeTemas);

public sealed record PersonagemResumoDto(string Codigo, string Nome);

/// A próxima história sugerida: do tema jogado por último, se ainda não concluído; senão, do primeiro tema não concluído.
public sealed record ContinuarDto(string CodigoDoTema, string NomeDoTema, string TituloDaHistoria, IReadOnlyList<PersonagemResumoDto> Personagens);

public sealed record TemaResumoDto(
    string Codigo,
    string Nome,
    string Descricao,
    int MinimoDeHistorias,
    decimal AcertoMinimo,
    int HistoriasConcluidas,
    decimal? AcertoMedio,
    bool Concluido,
    bool TemHistoria,
    IReadOnlyList<PersonagemResumoDto> Personagens);
```

- [ ] **Passo 2: Reescrever `ObterInicioTestes.cs`**

Ler o arquivo atual para reaproveitar a montagem do usuário de exemplo (nível A2 com temas e participações). Substituir o `RepositorioFalso` local por uma classe `UsuariosFalsos(Usuario? usuario) : IRepositorioDeUsuarios` (pode ficar em `Dubles.cs`) e escrever os testes abaixo, montando dois temas: `cafe` (Ordem 1, mínimo 3, acerto 0.8, Lia protagonista + Marcus) com história-base pronta Id 1 "O primeiro café", e `trabalho` (Ordem 2) sem história.

```csharp
    [Fact]
    public async Task Sem_tentativas_mostra_tudo_zerado_e_sugere_o_primeiro_tema_com_historia()
    {
        var inicio = await CriarCaso().Executar(1);

        Assert.NotNull(inicio);
        Assert.Equal((0, 0), (inicio.XpTotal, inicio.PalavrasParaReforcar));
        Assert.Equal(new NivelDto("A2", "Básico", 0, 2), inicio.Nivel with { Nome = "Básico" });
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
        Assert.Equal("O primeiro café", inicio.Continuar.TituloDaHistoria);
        Assert.Equal([new PersonagemResumoDto("lia", "Lia"), new PersonagemResumoDto("marcus", "Marcus")], inicio.Continuar.Personagens);
        Assert.Equal([true, false], inicio.Temas.Select(t => t.TemHistoria));
        Assert.Equal((0, (decimal?)null, false), (inicio.Temas[0].HistoriasConcluidas, inicio.Temas[0].AcertoMedio, inicio.Temas[0].Concluido));
    }

    [Fact]
    public async Task Soma_o_xp_conta_as_palavras_fracas_e_calcula_o_progresso_do_tema()
    {
        tentativas.Todas.Add(new Tentativa { UsuarioId = 1, HistoriaId = 1, Historia = historiaDoCafe, Acertos = 3, TotalDeInteracoes = 4, XpGanho = 25, ConcluidaEm = new DateTime(2026, 11, 7) });
        tentativas.Todas.Add(new Tentativa { UsuarioId = 2, HistoriaId = 1, Historia = historiaDoCafe, Acertos = 4, TotalDeInteracoes = 4, XpGanho = 30, ConcluidaEm = new DateTime(2026, 11, 7) });
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "recommend", VezesVista = 1, VezesErrada = 1 });
        palavras.Todas.Add(new PalavraDoUsuario { UsuarioId = 1, Termo = "latte", VezesVista = 1, VezesErrada = 0 });

        var inicio = await CriarCaso().Executar(1);

        Assert.Equal((25, 1), (inicio!.XpTotal, inicio.PalavrasParaReforcar));
        Assert.Equal((1, (decimal?)0.75m, false), (inicio.Temas[0].HistoriasConcluidas, inicio.Temas[0].AcertoMedio, inicio.Temas[0].Concluido));
        Assert.Equal("cafe", inicio.Continuar!.CodigoDoTema);
    }

    [Fact]
    public async Task Usuario_sem_nivel_devolve_nulo()
    {
        Assert.Null(await CriarCaso(semNivel: true).Executar(1));
    }
```

(Ajustar a asserção do `NivelDto` ao nome real do nível montado no teste; o objetivo é conferir `TemasConcluidos = 0` e `TotalDeTemas = 2`.)

- [ ] **Passo 3: Implementar `ObterInicio`**

```csharp
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Inicio;

public sealed class ObterInicio(
    IRepositorioDeUsuarios usuarios,
    IRepositorioDeTentativas tentativas,
    IRepositorioDePalavras palavras,
    IRepositorioDeHistorias historias)
{
    public async Task<InicioDto?> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var usuario = await usuarios.ObterComNivelETemas(usuarioId, cancelamento);
        if (usuario?.NivelAtual is null)
        {
            return null;
        }

        var tentativasDoUsuario = await tentativas.ListarDoUsuario(usuarioId, cancelamento);
        var palavrasDoUsuario = await palavras.ListarDoUsuario(usuarioId, cancelamento);
        var historiasProntas = (await historias.ListarBasesProntas(cancelamento))
            .GroupBy(h => h.TemaId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First());

        var temas = usuario.NivelAtual.Temas
            .OrderBy(tema => tema.Ordem)
            .Select(tema =>
            {
                var progresso = RegrasDeProgresso.CalcularProgressoDoTema(
                    tentativasDoUsuario.Where(t => t.Historia?.TemaId == tema.Id), tema.MinimoDeHistorias, tema.AcertoMinimo);
                return (tema, progresso, historia: historiasProntas.GetValueOrDefault(tema.Id));
            })
            .ToList();

        return new InicioDto(
            new UsuarioDto(usuario.Nome),
            new NivelDto(usuario.NivelAtual.Codigo, usuario.NivelAtual.Nome, temas.Count(t => t.progresso.Concluido), temas.Count),
            tentativasDoUsuario.Sum(t => t.XpGanho),
            palavrasDoUsuario.Count(p => p.PrecisaDeReforco),
            EscolherContinuar(temas, tentativasDoUsuario),
            temas.Select(t => new TemaResumoDto(
                t.tema.Codigo,
                t.tema.Nome,
                t.tema.Descricao,
                t.tema.MinimoDeHistorias,
                t.tema.AcertoMinimo,
                t.progresso.HistoriasConcluidas,
                t.progresso.AcertoMedio,
                t.progresso.Concluido,
                t.historia is not null,
                Participantes(t.tema))).ToList());
    }

    private static ContinuarDto? EscolherContinuar(
        List<(Tema tema, ProgressoDoTema progresso, Historia? historia)> temas, IReadOnlyList<Tentativa> tentativasDoUsuario)
    {
        var temaDaUltima = tentativasDoUsuario.FirstOrDefault()?.Historia?.TemaId;
        var escolhido = temas.FirstOrDefault(t => t.tema.Id == temaDaUltima && !t.progresso.Concluido && t.historia is not null);
        if (escolhido.tema is null)
        {
            escolhido = temas.FirstOrDefault(t => !t.progresso.Concluido && t.historia is not null);
        }

        return escolhido.tema is null
            ? null
            : new ContinuarDto(escolhido.tema.Codigo, escolhido.tema.Nome, escolhido.historia!.Titulo, Participantes(escolhido.tema));
    }

    private static List<PersonagemResumoDto> Participantes(Tema tema)
        => tema.Personagens
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Nome)
            .Select(participacao => new PersonagemResumoDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome))
            .ToList();
}
```

Rodar: `dotnet test --filter "FullyQualifiedName~ObterInicioTestes"` → passando.

- [ ] **Passo 4: `ObterHistoria` e mapeamento comum**

`MapeamentoDeHistoria.cs` (extrair de `ObterProximaHistoria` o código que monta o `HistoriaDto`):

```csharp
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

internal static class MapeamentoDeHistoria
{
    /// Exige o tema carregado com as participações e os personagens.
    public static HistoriaDto ParaDto(Historia historia)
    {
        var tema = historia.Tema ?? throw new InvalidOperationException("A história precisa vir com o tema carregado.");
        var personagens = tema.Personagens
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Nome)
            .Select(participacao => new PersonagemDaHistoriaDto(participacao.Personagem!.Codigo, participacao.Personagem.Nome, participacao.Protagonista))
            .ToList();

        return new HistoriaDto(historia.Id, historia.Titulo, new TemaDaHistoriaDto(tema.Codigo, tema.Nome), personagens, SerializacaoDaHistoria.Ler(historia.Conteudo));
    }
}
```

`ObterProximaHistoria.Executar` passa a terminar com `return historia?.Tema is null ? null : MapeamentoDeHistoria.ParaDto(historia);`.

`ObterHistoria.cs`:

```csharp
namespace Idioma.Aplicacao.Historias;

/// Uma história pelo id, para rejogar pelo Histórico. Histórias de outro usuário não são devolvidas.
public sealed class ObterHistoria(IRepositorioDeHistorias repositorio)
{
    public async Task<HistoriaDto?> Executar(int usuarioId, int historiaId, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterPorId(historiaId, cancelamento);
        if (historia?.Tema is null || (historia.UsuarioId is not null && historia.UsuarioId != usuarioId))
        {
            return null;
        }

        return MapeamentoDeHistoria.ParaDto(historia);
    }
}
```

Teste novo em `ObterProximaHistoriaTestes.cs` (usando `HistoriasFalsas` e a história de exemplo do arquivo):

```csharp
    [Fact]
    public async Task Obter_por_id_respeita_o_dono_da_historia()
    {
        var historia = CriarHistoriaDoCafe();
        var caso = new ObterHistoria(new HistoriasFalsas(historia));

        Assert.Equal(7, (await caso.Executar(1, 7))!.Id);
        historia.UsuarioId = 2;
        Assert.Null(await caso.Executar(1, 7));
        Assert.Null(await caso.Executar(1, 99));
    }
```

- [ ] **Passo 5: `ObterHistorico`**

`HistoricoDto.cs`:

```csharp
namespace Idioma.Aplicacao.Historico;

public sealed record HistoricoDto(IReadOnlyList<HistoricoDoTemaDto> Temas);

/// Só temas com ao menos uma tentativa, na ordem do nível.
public sealed record HistoricoDoTemaDto(string Codigo, string Nome, IReadOnlyList<HistoriaJogadaDto> Historias);

/// Uma linha por tentativa, da mais recente para a mais antiga.
public sealed record HistoriaJogadaDto(int HistoriaId, string Titulo, DateTime ConcluidaEm, int Acertos, int TotalDeInteracoes, int XpGanho);
```

`ObterHistorico.cs`:

```csharp
using Idioma.Aplicacao.Tentativas;

namespace Idioma.Aplicacao.Historico;

public sealed class ObterHistorico(IRepositorioDeTentativas tentativas)
{
    public async Task<HistoricoDto> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var doUsuario = await tentativas.ListarDoUsuario(usuarioId, cancelamento);
        var temas = doUsuario
            .Where(t => t.Historia?.Tema is not null)
            .GroupBy(t => t.Historia!.Tema!)
            .OrderBy(grupo => grupo.Key.Ordem)
            .Select(grupo => new HistoricoDoTemaDto(
                grupo.Key.Codigo,
                grupo.Key.Nome,
                grupo.OrderByDescending(t => t.ConcluidaEm)
                    .Select(t => new HistoriaJogadaDto(t.HistoriaId, t.Historia!.Titulo, t.ConcluidaEm, t.Acertos, t.TotalDeInteracoes, t.XpGanho))
                    .ToList()))
            .ToList();
        return new HistoricoDto(temas);
    }
}
```

Atenção: com `AsNoTracking`, cada `Tentativa` pode trazer uma instância diferente do mesmo `Tema`; agrupar por `grupo.Key` (referência) separaria o mesmo tema. Agrupar por `t.Historia!.Tema!.Id` e pegar o tema do primeiro item do grupo. Ajustar o código acima de acordo e cobrir no teste (duas tentativas com instâncias diferentes do mesmo tema caem no mesmo grupo).

`ObterHistoricoTestes.cs`:

```csharp
using Idioma.Aplicacao.Historico;
using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Aplicacao;

public class ObterHistoricoTestes
{
    private static Tentativa Jogada(int temaId, string codigo, int ordem, int historiaId, int dia, int acertos)
        => new()
        {
            UsuarioId = 1,
            HistoriaId = historiaId,
            Historia = new Historia { Id = historiaId, TemaId = temaId, Titulo = $"História {historiaId}", Tema = new Tema { Id = temaId, Codigo = codigo, Nome = codigo, Ordem = ordem } },
            ConcluidaEm = new DateTime(2026, 11, dia),
            Acertos = acertos,
            TotalDeInteracoes = 4,
            XpGanho = 10 + 5 * acertos,
        };

    [Fact]
    public async Task Agrupa_por_tema_na_ordem_do_nivel_com_a_mais_recente_primeiro()
    {
        var tentativas = new TentativasFalsas();
        tentativas.Todas.AddRange([Jogada(2, "trabalho", 2, 9, 3, 2), Jogada(1, "cafe", 1, 1, 1, 3), Jogada(1, "cafe", 1, 1, 5, 4)]);

        var historico = await new ObterHistorico(tentativas).Executar(1);

        Assert.Equal(["cafe", "trabalho"], historico.Temas.Select(t => t.Codigo));
        Assert.Equal([4, 3], historico.Temas[0].Historias.Select(h => h.Acertos));
    }

    [Fact]
    public async Task Sem_tentativas_o_historico_e_vazio()
    {
        Assert.Empty((await new ObterHistorico(new TentativasFalsas()).Executar(1)).Temas);
    }
}
```

- [ ] **Passo 6: Registrar e commitar**

Em `InjecaoDeDependencia.cs` da Aplicação: `AddScoped<ObterHistoria>()` e `AddScoped<ObterHistorico>()` (com o `using Idioma.Aplicacao.Historico;`).

Rodar: `dotnet test` → todos passando (o teste de API do início pode quebrar no formato dos personagens; ele é ajustado na Tarefa 5 — se quebrar aqui, ajustar já: `Assert.Equal(new[] { "Lia", "Marcus" }, inicio.Temas[0].Personagens.Select(p => p.Nome))`).

```powershell
git add src/Idioma.Aplicacao tests/Idioma.Testes
git commit -m "Amplia o início com XP, progresso e próxima história e adiciona histórico e história por id"
```

---

### Tarefa 5: Endpoints e testes de API

**Arquivos:**
- Modificar: `src/Idioma.Api/Controllers/HistoriasController.cs`, `tests/Idioma.Testes/Api/InicioApiTestes.cs`
- Criar: `src/Idioma.Api/Controllers/HistoricoController.cs`, `tests/Idioma.Testes/Api/ProgressoApiTestes.cs`

- [ ] **Passo 1: Teste de API (falha: rotas inexistentes)**

```csharp
using System.Net;
using System.Net.Http.Json;
using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Historias;
using Idioma.Aplicacao.Inicio;
using Idioma.Aplicacao.Tentativas;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class ProgressoApiTestes(FabricaDaApi fabrica)
{
    private static readonly NovaTentativaDto RespostasDoCafe = new(
        new DateTime(2026, 11, 7, 12, 0, 0, DateTimeKind.Utc),
        [new(4, 0, null), new(6, 1, null), new(8, 1, null), new(11, null, "is")]);

    [Fact]
    public async Task Jogar_a_historia_atualiza_o_inicio_e_o_historico()
    {
        var cliente = fabrica.CreateClient();
        var antes = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");

        var resposta = await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var resultado = await resposta.Content.ReadFromJsonAsync<ResultadoDaTentativaDto>();
        Assert.Equal((2, 4, 20), (resultado!.Acertos, resultado.TotalDeInteracoes, resultado.XpGanho));
        Assert.Equal(["recommend", "here you are"], resultado.TermosErrados);

        var depois = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");
        Assert.Equal(antes!.XpTotal + 20, depois!.XpTotal);
        Assert.True(depois.PalavrasParaReforcar >= 2);
        Assert.True(depois.Temas[0].HistoriasConcluidas >= 1);

        var historico = await cliente.GetFromJsonAsync<HistoricoDto>("/api/historico");
        var cafe = historico!.Temas.Single(t => t.Codigo == "cafe");
        Assert.Contains(cafe.Historias, h => h.HistoriaId == 1 && h.Acertos == 2);
    }

    [Fact]
    public async Task Respostas_incompletas_respondem_400_e_historia_inexistente_404()
    {
        var cliente = fabrica.CreateClient();

        var incompleta = await cliente.PostAsJsonAsync("/api/historias/1/tentativas", RespostasDoCafe with { Respostas = [new(4, 0, null)] });
        var inexistente = await cliente.PostAsJsonAsync("/api/historias/999/tentativas", RespostasDoCafe);

        Assert.Equal(HttpStatusCode.BadRequest, incompleta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }

    [Fact]
    public async Task Historia_por_id_devolve_o_conteudo_e_404_quando_nao_existe()
    {
        var cliente = fabrica.CreateClient();

        var historia = await cliente.GetFromJsonAsync<HistoriaDto>("/api/historias/1");
        var inexistente = await cliente.GetAsync("/api/historias/999");

        Assert.Equal("cafe", historia!.Tema.Codigo);
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }
}
```

Os índices dos passos vêm da história-base do café (`HistoriaBaseDoCafe`): compreensão no passo 4, sua vez no 6, escuta no 8, completar no 11. **Conferir contando os passos do JSON** e ajustar se necessário. Com as respostas acima: compreensão certa (0), sua vez errada (1 ≠ 0), escuta certa (1), completar errado ("is") → 2 acertos, termos errados `recommend` e `here you are`.

Ler `HistoriaDto` com `ReadFromJsonAsync` exige desserializar os passos polimórficos: funciona porque o `[JsonPolymorphic]` está em `Passo`; se falhar por ordem do `tipo`, usar as opções de `SerializacaoDaHistoria.Opcoes` na leitura.

Em `InicioApiTestes`, trocar a asserção dos personagens por `Assert.Equal(new[] { "lia", "marcus" }, inicio.Temas[0].Personagens.Select(p => p.Codigo));`.

Rodar: `dotnet test --filter "FullyQualifiedName~ProgressoApiTestes"` → falham (404/405).

- [ ] **Passo 2: Endpoints**

Em `HistoriasController`, receber também `ObterHistoria`, `RegistrarTentativa` e `IUsuarioAtual` no construtor e acrescentar:

```csharp
    [HttpGet("api/historias/{id:int}")]
    public async Task<ActionResult<HistoriaDto>> Obter(int id, CancellationToken cancelamento)
    {
        var historia = await obterHistoria.Executar(usuarioAtual.Id, id, cancelamento);
        return historia is null ? NotFound() : Ok(historia);
    }

    [HttpPost("api/historias/{id:int}/tentativas")]
    public async Task<ActionResult<ResultadoDaTentativaDto>> RegistrarTentativa(int id, NovaTentativaDto nova, CancellationToken cancelamento)
    {
        try
        {
            var resultado = await registrarTentativa.Executar(usuarioAtual.Id, id, nova, cancelamento);
            return resultado is null ? NotFound() : Ok(resultado);
        }
        catch (ErroDeValidacao erro)
        {
            return ValidationProblem(detail: erro.Message);
        }
    }
```

(O método da action pode se chamar `Registrar` para não colidir com o nome do campo `registrarTentativa`.)

`HistoricoController.cs`:

```csharp
using Idioma.Aplicacao.Historico;
using Idioma.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
[Route("api/historico")]
public sealed class HistoricoController(ObterHistorico obterHistorico, IUsuarioAtual usuarioAtual) : ControllerBase
{
    [HttpGet]
    public Task<HistoricoDto> Obter(CancellationToken cancelamento) => obterHistorico.Executar(usuarioAtual.Id, cancelamento);
}
```

- [ ] **Passo 3: Rodar e commitar**

Rodar: `dotnet test` → todos passando. Conferir à mão com a API rodando: `Invoke-RestMethod http://localhost:5100/api/inicio | ConvertTo-Json -Depth 6`. Parar a API.

```powershell
git add src tests
git commit -m "Adiciona os endpoints de tentativa, história por id e histórico"
```

---

### Tarefa 6: Front — tipos, cliente e registro da tentativa na tela da história

**Arquivos:**
- Modificar: `web/src/api/tipos.ts`, `web/src/api/cliente.ts`, `web/src/historia/motor.ts` (+ test), `web/src/historia/elementos.ts` (+ test), `web/src/historia/tela.ts`, `web/src/historia.ts`, `web/src/telas/inicio.ts` (só o necessário para compilar; a tela é reescrita na Tarefa 7)

- [ ] **Passo 1: Tipos**

Em `tipos.ts`, substituir `Inicio` e `TemaResumo` e acrescentar os novos tipos:

```ts
export interface PersonagemResumo {
  codigo: string;
  nome: string;
}

export interface Inicio {
  usuario: { nome: string };
  nivel: { codigo: string; nome: string; temasConcluidos: number; totalDeTemas: number };
  xpTotal: number;
  palavrasParaReforcar: number;
  continuar: { codigoDoTema: string; nomeDoTema: string; tituloDaHistoria: string; personagens: PersonagemResumo[] } | null;
  temas: TemaResumo[];
}

export interface TemaResumo {
  codigo: string;
  nome: string;
  descricao: string;
  minimoDeHistorias: number;
  acertoMinimo: number;
  historiasConcluidas: number;
  acertoMedio: number | null;
  concluido: boolean;
  temHistoria: boolean;
  personagens: PersonagemResumo[];
}

export interface RespostaEnviada {
  indiceDoPasso: number;
  opcao: number | null;
  texto: string | null;
}

export interface NovaTentativa {
  iniciadaEm: string;
  respostas: RespostaEnviada[];
}

export interface ResultadoDaTentativa {
  acertos: number;
  totalDeInteracoes: number;
  xpGanho: number;
  termosErrados: string[];
}

export interface HistoriaJogada {
  historiaId: number;
  titulo: string;
  concluidaEm: string;
  acertos: number;
  totalDeInteracoes: number;
  xpGanho: number;
}

export interface Historico {
  temas: { codigo: string; nome: string; historias: HistoriaJogada[] }[];
}
```

- [ ] **Passo 2: Cliente**

Em `cliente.ts`, acrescentar (importando os tipos novos):

```ts
async function lerJson<T>(resposta: Response, oQue: string): Promise<T> {
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} ao ${oQue}`);
  }
  return (await resposta.json()) as T;
}

export async function obterHistoria(id: number): Promise<Historia> {
  const resposta = await fetch(`/api/historias/${id}`);
  if (resposta.status === 404) {
    throw new Error('Esta história não existe mais');
  }
  return lerJson<Historia>(resposta, 'buscar a história');
}

export async function registrarTentativa(historiaId: number, tentativa: NovaTentativa): Promise<ResultadoDaTentativa> {
  const resposta = await fetch(`/api/historias/${historiaId}/tentativas`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(tentativa),
  });
  return lerJson<ResultadoDaTentativa>(resposta, 'salvar o resultado');
}

export async function obterHistorico(): Promise<Historico> {
  return lerJson<Historico>(await fetch('/api/historico'), 'buscar o histórico');
}
```

- [ ] **Passo 3: Motor guarda a resposta dada (TDD)**

Em `motor.test.ts`, no teste "conta os acertos e guarda os termos errados", a expectativa de `motor.respostas` passa a incluir a resposta:

```ts
    expect(motor.respostas).toEqual([
      { indiceDoPasso: 2, termo: 'welcome', correta: false, resposta: { tipo: 'opcao', indice: 1 } },
      { indiceDoPasso: 3, termo: 'here you are', correta: true, resposta: { tipo: 'texto', valor: 'are' } },
    ]);
```

Rodar → falha. Em `motor.ts`, `RespostaRegistrada` ganha `resposta: RespostaDoAluno` e o `push` em `responder` inclui `resposta`. Rodar → passa.

- [ ] **Passo 4: Resumo com XP (TDD)**

Em `elementos.test.ts`, acrescentar:

```ts
  it('mostra o XP ganho quando informado', () => {
    const resumo = montarResumo(3, 4, [], 25);

    expect(resumo.querySelectorAll('.numero')).toHaveLength(2);
    expect(resumo.textContent).toContain('+25');
  });
```

Rodar → falha. Em `elementos.ts`, `montarResumo(acertos, total, termosErrados, xpGanho?: number)`: quando `xpGanho !== undefined`, acrescentar um segundo `.numero` com `<b>+${xpGanho}</b><span>XP</span>` (por `textContent`). Rodar → passa.

- [ ] **Passo 5: Tela registra a tentativa**

Em `tela.ts`:
- Guardar `private iniciadaEm?: Date;` e preencher no primeiro clique em "Começar" (no `proximo()` quando o motor ainda não começou).
- `finalizar()` vira assíncrono: desabilita o botão com o rótulo "Salvando…", chama `registrarTentativa(this.historia.id, { iniciadaEm: (this.iniciadaEm ?? new Date()).toISOString(), respostas })`, onde `respostas` vem de `this.motor.respostas.map(r => ({ indiceDoPasso: r.indiceDoPasso, opcao: r.resposta.tipo === 'opcao' ? r.resposta.indice : null, texto: r.resposta.tipo === 'texto' ? r.resposta.valor : null }))`.
  - Sucesso: resumo com `resultado.acertos`, `resultado.totalDeInteracoes`, `resultado.termosErrados` e `resultado.xpGanho` (o que vale é a conferência do servidor); rodapé verde "História concluída!" e botão "Voltar ao início".
  - Erro: resumo com os números do motor e sem XP; rodapé vermelho com "Não foi possível salvar o resultado." e botão "Tentar de novo" que repete o envio (sem duplicar o resumo: remover o resumo anterior antes de adicionar o novo).
- O tipo da história (`Historia`) já tem `id`.

- [ ] **Passo 6: Abrir por id**

Em `web/src/historia.ts`: se a URL tiver `?id=<número>`, usar `obterHistoria(id)`; senão, `obterProximaHistoria(tema ?? 'cafe')`. Melhorar a mensagem de erro com a classe `.erro-da-pagina` (estilizada na Tarefa 7): parágrafo e um link "Voltar ao início" com a classe `botao-voltar`.

- [ ] **Passo 7: Compilar, testar, commitar**

Em `web/src/telas/inicio.ts`, ajustar só o necessário para compilar (`tema.personagens.map(p => p.nome).join(', ')`) e o `inicio.test.ts` (dados de exemplo no formato novo) — a tela é reescrita na Tarefa 7.

Rodar: `npm test --prefix web` e `npm run build --prefix web` sem erros.

```powershell
git add web
git commit -m "Registra a tentativa ao fim da história e permite abrir uma história pelo id"
```

---

### Tarefa 7: Tela inicial em cards, Histórico e barra inferior (TDD nas funções de montagem)

**Arquivos:**
- Criar: `web/src/telas/aparencia.ts`, `web/src/telas/avatares.ts`, `web/src/telas/navegacao.ts`, `web/src/telas/historico.ts` (+ `historico.test.ts`), `web/src/historico.ts`, `web/historico.html`
- Modificar: `web/src/telas/inicio.ts` (+ test), `web/src/main.ts`, `web/src/estilos.css`, `web/vite.config.ts`, `web/index.html` (se precisar da fonte Nunito e de `viewport-fit=cover`)

Referência visual: opção **B** de `prototipos/inicio-opcoes.html` (abrir e reproduzir o visual, adaptando a largura: no celular ocupa a tela; no desktop, coluna central de até 720px com a grade de temas em 2 colunas, ou 3–4 se couber).

- [ ] **Passo 1: Aparência e navegação**

`aparencia.ts`:

```ts
export interface AparenciaDoTema {
  sigla: string;
  cor: string;
}

const APARENCIAS: Record<string, AparenciaDoTema> = {
  cafe: { sigla: 'CAF', cor: '#5E8F4E' },
  restaurante: { sigla: 'RES', cor: '#C9572A' },
  saude: { sigla: 'SAÚ', cor: '#3E9E8E' },
  trabalho: { sigla: 'TRA', cor: '#4F7FCF' },
};

export function aparenciaDoTema(codigo: string): AparenciaDoTema {
  return APARENCIAS[codigo] ?? { sigla: codigo.slice(0, 3).toUpperCase(), cor: '#8E5BB5' };
}
```

`navegacao.ts`:

```ts
export type Aba = 'inicio' | 'historico';

export function montarNavegacao(ativa: Aba): string {
  const aba = (codigo: Aba, rotulo: string, href: string) =>
    `<a class="aba${codigo === ativa ? ' ativa' : ''}" href="${href}"${codigo === ativa ? ' aria-current="page"' : ''}>${rotulo}</a>`;
  return `<nav class="navegacao" aria-label="Navegação principal">${aba('inicio', 'Início', '/')}${aba('historico', 'Histórico', '/historico.html')}</nav>`;
}
```

- [ ] **Passo 2: Testes da tela inicial (reescrever `inicio.test.ts`)**

```ts
import { describe, expect, it } from 'vitest';
import type { Inicio } from '../api/tipos';
import { descreverProgresso, montarTelaInicial } from './inicio';

const lia = { codigo: 'lia', nome: 'Lia' };
const marcus = { codigo: 'marcus', nome: 'Marcus' };

const tema = (codigo: string, extra: Partial<Inicio['temas'][number]> = {}): Inicio['temas'][number] => ({
  codigo, nome: codigo, descricao: `Descrição ${codigo}`, minimoDeHistorias: 3, acertoMinimo: 0.8,
  historiasConcluidas: 0, acertoMedio: null, concluido: false, temHistoria: true, personagens: [lia], ...extra,
});

const exemplo: Inicio = {
  usuario: { nome: 'Natan' },
  nivel: { codigo: 'A2', nome: 'Básico', temasConcluidos: 1, totalDeTemas: 4 },
  xpTotal: 120,
  palavrasParaReforcar: 3,
  continuar: { codigoDoTema: 'cafe', nomeDoTema: 'Café', tituloDaHistoria: 'O primeiro café', personagens: [lia, marcus] },
  temas: [
    tema('cafe', { nome: 'Café', historiasConcluidas: 2, acertoMedio: 0.85, personagens: [lia, marcus] }),
    tema('restaurante', { temHistoria: false }),
    tema('saude'),
    tema('trabalho', { historiasConcluidas: 3, acertoMedio: 0.92, concluido: true }),
  ],
};

describe('descreverProgresso', () => {
  it('cobre os quatro estados do tema', () => {
    expect(descreverProgresso(exemplo.temas[0])).toBe('2/3 · 85% de acerto');
    expect(descreverProgresso(exemplo.temas[1])).toBe('Em breve');
    expect(descreverProgresso(exemplo.temas[2])).toBe('Nenhuma ainda');
    expect(descreverProgresso(exemplo.temas[3])).toBe('Concluído · 92%');
  });
});

describe('montarTelaInicial', () => {
  it('mostra nível, XP e palavras para reforçar no cabeçalho', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('A2');
    expect(html).toContain('120 XP');
    expect(html).toContain('3 para reforçar');
  });

  it('tem o cartão continuar com a história e os avatares', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('O primeiro café');
    expect(html).toContain('href="/historia.html?tema=cafe"');
    expect(html).toContain('data-avatar="lia"');
    expect(html).toContain('data-avatar="marcus"');
  });

  it('mostra o progresso do nível', () => {
    expect(montarTelaInicial(exemplo)).toContain('1 de 4 temas concluídos');
  });

  it('só os temas com história viram links', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('href="/historia.html?tema=saude"');
    expect(html).not.toContain('href="/historia.html?tema=restaurante"');
  });

  it('mostra o próximo nível bloqueado e a navegação com Início ativo', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('conclua os 4 temas do A2');
    expect(html).toContain('aria-current="page"');
  });

  it('sem história sugerida, não mostra o cartão continuar', () => {
    expect(montarTelaInicial({ ...exemplo, continuar: null })).not.toContain('class="continuar"');
  });

  it('escapa o texto vindo da API', () => {
    const html = montarTelaInicial({ ...exemplo, usuario: { nome: '<script>' }, temas: [tema('x', { nome: '<b>X</b>' })] });

    expect(html).not.toContain('<b>X</b>');
    expect(html).toContain('&lt;b&gt;X&lt;/b&gt;');
  });
});
```

Rodar → falha.

- [ ] **Passo 3: Implementar `inicio.ts`**

```ts
import type { Inicio, PersonagemResumo, TemaResumo } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { aparenciaDoTema } from './aparencia';
import { montarNavegacao } from './navegacao';

const porcentagem = (valor: number) => `${Math.round(valor * 100)}%`;

export function descreverProgresso(tema: TemaResumo): string {
  if (!tema.temHistoria) return 'Em breve';
  if (tema.concluido) return `Concluído · ${porcentagem(tema.acertoMedio ?? 1)}`;
  if (tema.historiasConcluidas === 0) return 'Nenhuma ainda';
  return `${tema.historiasConcluidas}/${tema.minimoDeHistorias} · ${porcentagem(tema.acertoMedio ?? 0)} de acerto`;
}

function montarAvatar(personagem: PersonagemResumo): string {
  return `<svg class="avatar" data-avatar="${escaparHtml(personagem.codigo)}" role="img" aria-label="${escaparHtml(personagem.nome)}"></svg>`;
}

function montarBarra(fracao: number, rotulo: string): string {
  const valor = Math.round(Math.min(1, Math.max(0, fracao)) * 100);
  return `<div class="barra" role="progressbar" aria-label="${escaparHtml(rotulo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}"><i style="width:${valor}%"></i></div>`;
}

function montarContinuar(continuar: NonNullable<Inicio['continuar']>): string {
  const href = `/historia.html?tema=${encodeURIComponent(continuar.codigoDoTema)}`;
  return `
    <a class="continuar" href="${href}">
      <span class="avatares">${continuar.personagens.map(montarAvatar).join('')}</span>
      <span class="continuar-texto">
        <b>Próxima: ${escaparHtml(continuar.nomeDoTema)}</b>
        <small>${escaparHtml(continuar.tituloDaHistoria)} · ${escaparHtml(continuar.personagens.map(p => p.nome).join(' e '))}</small>
      </span>
      <span class="botao-jogar">Jogar</span>
    </a>`;
}

function montarCardDeTema(tema: TemaResumo): string {
  const aparencia = aparenciaDoTema(tema.codigo);
  const fracao = tema.concluido ? 1 : tema.historiasConcluidas / Math.max(1, tema.minimoDeHistorias);
  const classes = ['tema', tema.concluido ? 'concluido' : '', tema.temHistoria ? '' : 'em-breve'].filter(Boolean).join(' ');
  const conteudo = `
      <span class="icone-do-tema" style="background:${aparencia.cor}" aria-hidden="true">${escaparHtml(aparencia.sigla)}</span>
      <b>${escaparHtml(tema.nome)}</b>
      ${montarBarra(fracao, `Progresso em ${tema.nome}`)}
      <small>${escaparHtml(descreverProgresso(tema))}</small>`;
  return tema.temHistoria
    ? `<li class="${classes}"><a class="tema-link" href="/historia.html?tema=${encodeURIComponent(tema.codigo)}" title="${escaparHtml(tema.descricao)}">${conteudo}</a></li>`
    : `<li class="${classes}" aria-disabled="true">${conteudo}</li>`;
}

export function montarTelaInicial(dados: Inicio): string {
  const { nivel } = dados;
  return `
    <header class="cabecalho">
      <span class="selo-nivel">${escaparHtml(nivel.codigo)}</span>
      <span class="ola">Olá, ${escaparHtml(dados.usuario.nome)}</span>
      <span class="pilula">${dados.xpTotal} XP</span>
      <span class="pilula">${dados.palavrasParaReforcar} para reforçar</span>
    </header>
    <main class="conteudo">
      ${dados.continuar ? montarContinuar(dados.continuar) : ''}
      <section class="cartao-nivel">
        <div class="linha"><b>Nível ${escaparHtml(nivel.codigo)} · ${escaparHtml(nivel.nome)}</b><small>${nivel.temasConcluidos} de ${nivel.totalDeTemas} temas concluídos</small></div>
        ${montarBarra(nivel.totalDeTemas === 0 ? 0 : nivel.temasConcluidos / nivel.totalDeTemas, `Progresso no nível ${nivel.codigo}`)}
      </section>
      <h2 class="secao">Temas do ${escaparHtml(nivel.codigo)}</h2>
      <ul class="temas">${dados.temas.map(montarCardDeTema).join('')}</ul>
      <h2 class="secao">Próximo nível</h2>
      <div class="tema bloqueado"><span class="icone-do-tema" aria-hidden="true">?</span><b>Em breve · conclua os ${nivel.totalDeTemas} temas do ${escaparHtml(nivel.codigo)}</b></div>
    </main>
    ${montarNavegacao('inicio')}`;
}
```

Rodar → os testes de `inicio.test.ts` passam.

- [ ] **Passo 4: Avatares — `avatares.ts`**

```ts
import { obterFicha } from '../personagens/fichas';
import { Personagem } from '../personagens/personagem';

/** Recorte do rosto no viewBox 360×570 do kit. Ajustar olhando a tela, se preciso. */
const RECORTE_DO_ROSTO = '95 40 170 170';

/** Monta o personagem do kit em cada `svg[data-avatar]` já presente na página (precisam estar visíveis). */
export function montarAvatares(raiz: ParentNode): Personagem[] {
  const montados: Personagem[] = [];
  raiz.querySelectorAll<SVGSVGElement>('svg[data-avatar]').forEach((svg, indice) => {
    const ficha = obterFicha(svg.dataset.avatar ?? '');
    if (!ficha) return;
    svg.setAttribute('viewBox', RECORTE_DO_ROSTO);
    montados.push(new Personagem(svg, ficha, `avatar-${indice}-${ficha.codigo}`));
  });
  return montados;
}
```

Em `main.ts`: depois de `raiz.innerHTML = montarTelaInicial(dados);`, chamar `montarAvatares(raiz)`.

Conferir no navegador e ajustar `RECORTE_DO_ROSTO` para enquadrar cabeça e cabelo de todos os 6 personagens (o coque da Lia e o topete do Marcus não podem ser cortados). Se o personagem não couber num único recorte, usar o mais alto necessário.

- [ ] **Passo 5: Histórico (TDD)**

`historico.test.ts`:

```ts
import { describe, expect, it } from 'vitest';
import { montarTelaDoHistorico } from './historico';

describe('montarTelaDoHistorico', () => {
  it('lista as histórias por tema com data, acertos e link para rejogar', () => {
    const html = montarTelaDoHistorico({
      temas: [{ codigo: 'cafe', nome: 'Café', historias: [
        { historiaId: 1, titulo: 'O primeiro café', concluidaEm: '2026-11-07T15:00:00Z', acertos: 3, totalDeInteracoes: 4, xpGanho: 25 },
      ] }],
    });

    expect(html).toContain('Café');
    expect(html).toContain('O primeiro café');
    expect(html).toContain('3/4 acertos');
    expect(html).toContain('+25 XP');
    expect(html).toContain('07/11/2026');
    expect(html).toContain('href="/historia.html?id=1"');
    expect(html).toContain('aria-current="page"');
  });

  it('sem histórias, convida a jogar a primeira', () => {
    const html = montarTelaDoHistorico({ temas: [] });

    expect(html).toContain('Você ainda não jogou nenhuma história');
    expect(html).toContain('href="/"');
  });

  it('escapa o título', () => {
    const html = montarTelaDoHistorico({ temas: [{ codigo: 'c', nome: 'C', historias: [
      { historiaId: 2, titulo: '<i>x</i>', concluidaEm: '2026-11-07T15:00:00Z', acertos: 0, totalDeInteracoes: 4, xpGanho: 10 },
    ] }] });

    expect(html).not.toContain('<i>x</i>');
  });
});
```

`historico.ts`:

```ts
import type { Historico, HistoriaJogada } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { aparenciaDoTema } from './aparencia';
import { montarNavegacao } from './navegacao';

const FORMATO_DA_DATA = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', timeZone: 'America/Sao_Paulo' });

function montarLinha(jogada: HistoriaJogada): string {
  const data = FORMATO_DA_DATA.format(new Date(jogada.concluidaEm));
  return `
    <li class="jogada">
      <div class="jogada-texto">
        <b>${escaparHtml(jogada.titulo)}</b>
        <small>${data} · ${jogada.acertos}/${jogada.totalDeInteracoes} acertos · +${jogada.xpGanho} XP</small>
      </div>
      <a class="botao-rejogar" href="/historia.html?id=${jogada.historiaId}">Jogar de novo</a>
    </li>`;
}

export function montarTelaDoHistorico(dados: Historico): string {
  const conteudo = dados.temas.length === 0
    ? `<p class="vazio">Você ainda não jogou nenhuma história. <a href="/">Escolha um tema no início</a>.</p>`
    : dados.temas.map(tema => `
        <section class="historico-do-tema">
          <h2><span class="icone-do-tema" style="background:${aparenciaDoTema(tema.codigo).cor}" aria-hidden="true">${escaparHtml(aparenciaDoTema(tema.codigo).sigla)}</span>${escaparHtml(tema.nome)}</h2>
          <ul class="jogadas">${tema.historias.map(montarLinha).join('')}</ul>
        </section>`).join('');
  return `
    <header class="cabecalho"><h1>Histórico</h1></header>
    <main class="conteudo">${conteudo}</main>
    ${montarNavegacao('historico')}`;
}
```

(O fuso fixo em `America/Sao_Paulo` deixa o teste estável em qualquer máquina.)

`web/src/historico.ts` (página): igual ao `main.ts`, buscando `obterHistorico()` e montando `montarTelaDoHistorico`; erro com `.erro`. `web/historico.html`: cópia do `index.html` com título "Idioma · Histórico" e o script `/src/historico.ts`. Em `vite.config.ts`, a entrada `historico`.

- [ ] **Passo 6: Estilos**

Reescrever `estilos.css` reproduzindo a opção B do protótipo, com variáveis em português e as classes acima: `.cabecalho` (selo do nível, `.ola`, `.pilula`), `.continuar` (cartão com borda roxa clara, `.avatares` sobrepostos com `.avatar` 44px redondo com fundo claro e `overflow: hidden`, `.botao-jogar` verde com sombra inferior), `.cartao-nivel`, `.barra` (+ `i`), `.secao` (rótulo em maiúsculas), `.temas` (grade 2 colunas no celular, `repeat(auto-fill, minmax(160px, 1fr))` no desktop), `.tema` (+ `.concluido` com texto verde, `.em-breve` e `.bloqueado` com opacidade .55, `.tema-link`, hover/foco), `.icone-do-tema`, `.navegacao` (barra fixa embaixo, com `env(safe-area-inset-bottom)`; `.aba.ativa` roxa) — e o `#app` com `padding-bottom` suficiente para a barra não cobrir o conteúdo. Histórico: `.historico-do-tema`, `.jogadas`, `.jogada`, `.botao-rejogar`, `.vazio`. Página de erro da história: `.erro-da-pagina` e `.botao-voltar` (centralizados, com margem lateral de 16px). Manter `.erro`.

- [ ] **Passo 7: Conferir e commitar**

Rodar: `npm test --prefix web` e `npm run build --prefix web` (o `dist` passa a ter `historico.html`). Subir API e Vite (porta própria, ex. 5177) e conferir no navegador em 1280×800 e 390×844: tela inicial (avatares enquadrados, cards, barra inferior não cobre conteúdo), jogar a história do café até o fim (resumo com XP), voltar ao início (XP, "para reforçar" e o card do café atualizados), Histórico (a jogada aparece; "Jogar de novo" abre a história por id e, ao terminar, cria outra linha), `historia.html?tema=trabalho` (erro estilizado). Console sem erros. Parar os processos iniciados.

```powershell
git add web
git commit -m "Reescreve a tela inicial em cards com progresso e adiciona a tela de Histórico"
```

---

### Tarefa 8: Documentação

**Arquivos:**
- Criar: `docs/decisoes/009-progresso-calculado-das-tentativas.md`
- Modificar: `docs/camadas/dominio.md`, `aplicacao.md`, `infraestrutura.md`, `api.md`, `front.md`, `historia.md`, `docs/README.md`, `docs/glossario.md`, `CLAUDE.md`

- [ ] **Passo 1: ADR 009** (mesmo formato dos ADRs existentes; ler `docs/decisoes/008-*.md` antes): "Progresso calculado das tentativas e conferência das respostas no servidor". Contexto, decisão (as cinco decisões listadas no topo deste plano + o servidor confere as respostas de novo, com a mesma normalização do front), consequências (normalização duplicada em C# e TypeScript — os testes dos dois lados usam os mesmos casos; com uma só história-base, nenhum tema conclui antes da entrega 06; a lista de tentativas carrega o conteúdo das histórias, aceitável no uso pessoal), alternativas consideradas (tabela de progresso; confiar no `correta` do front; contar tentativas em vez de histórias distintas).
- [ ] **Passo 2: Camadas** — documentar o que o código faz hoje (ler os arquivos): entidades `Tentativa`, `RespostaDaTentativa`, `PalavraDoUsuario`, `VerificadorDeRespostas`, `RegrasDeProgresso` (Domínio); `IUnidadeDeTrabalho`, `ErroDeValidacao`, `RegistrarTentativa`, `ObterInicio` ampliado, `ObterHistoria`, `ObterHistorico` (Aplicação); tabelas novas e chaves, repositórios, `IdiomaDbContext` como unidade de trabalho (Infraestrutura); `GET /api/inicio` (exemplo novo), `GET /api/historias/{id}`, `POST /api/historias/{id}/tentativas` (corpo, 200/400/404), `GET /api/historico` (API); tela inicial em cards, avatares, Histórico, barra inferior, `historico.html` (Front); registro da tentativa no fim, abrir por `?id=` e resumo com XP (`historia.md`).
- [ ] **Passo 3:** `docs/README.md` (ADR 009), `glossario.md` (Tentativa, Palavra para reforçar, XP), `CLAUDE.md` (URL do histórico no bloco de comandos).
- [ ] **Passo 4:** conferir com Grep que todo nome citado existe; commit:

```powershell
git add docs CLAUDE.md
git commit -m "Documenta o progresso, as tentativas, a tela inicial em cards e o Histórico"
```

---

### Tarefa 9: Verificação final, Pull Request e merge

- [ ] Rodar `dotnet build`, `dotnet test`, `npm test --prefix web`, `npm run build --prefix web`.
- [ ] Jogar no navegador: início → café → fim (XP) → início atualizado → Histórico → jogar de novo.
- [ ] Descrição do PR em `docs/planos/descricao-pr-entrega-04.md` (mesmo formato da entrega 03).
- [ ] Commit, push, `gh pr create --base main --title "Entrega 04: progresso" --body-file docs/planos/descricao-pr-entrega-04.md`, `gh pr merge --merge`.
