# Entrega 03 — Tela da história: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** tornar a história do café jogável do início ao fim, no desktop e no celular: a história-base fica no banco no formato JSON do spec, a API a entrega, e o front mostra a tela no layout híbrido validado (palco com Lia e Marcus animados + histórico de falas + rodapé), com as 4 interações, tradução por trecho e voz provisória do navegador com lip sync.

**Arquitetura:** no backend, o conteúdo da história é um modelo de valor no Domínio (`ConteudoDaHistoria`, com passos polimórficos serializados pelo campo `tipo`), guardado como JSON na tabela `Historias`; o caso de uso `ObterProximaHistoria` devolve a história-base do tema com os participantes. No front, a lógica fica em funções puras testadas (`motor.ts`, `voz.ts`, `elementos.ts`), e a tela (`tela.ts`) apenas orquestra motor, palco, voz e DOM. A tela é uma terceira entrada do Vite (`historia.html?tema=cafe`); os cards da tela inicial passam a apontar para ela. Especificação: §3.2, §7.2, §13 (entrega 03).

**Tecnologias:** .NET 10, EF Core 10, System.Text.Json (polimorfismo por discriminador), xUnit; TypeScript 7, Vite 8, Vitest 5, happy-dom, GSAP (via kit de personagens), Web Speech API (provisória até a entrega 05).

**Convenções obrigatórias:** identificadores em português sem acento (classes CSS incluídas); commits em português; branch `entrega/03-tela-historia` (já criada a partir da `main`).

**Fora do escopo:** registrar tentativas, XP e progresso (entrega 04); mudar a tela inicial para cards com progresso (04); voz Azure (05); geração por IA (06); cenários dos outros temas (08).

**Contagem de testes esperada ao final:** .NET 6 → 17; front 37 → cerca de 60.

---

## Mapa de arquivos

```
src/Idioma.Dominio/
  Historias/ConteudoDaHistoria.cs        modelo de valor do conteúdo (passos, falas, trechos, vocabulário)
  Historias/Emocao.cs
  Historias/SerializacaoDaHistoria.cs    opções de JSON + Ler/Escrever
  Historias/OrigemDaHistoria.cs, SituacaoDaHistoria.cs
  Entidades/Historia.cs
src/Idioma.Aplicacao/
  Historias/IRepositorioDeHistorias.cs, HistoriaDto.cs, ObterProximaHistoria.cs
  InjecaoDeDependencia.cs                (+ ObterProximaHistoria)
src/Idioma.Infraestrutura/
  Dados/HistoriasBase/HistoriaBaseDoCafe.cs
  Dados/Configuracoes/HistoriaConfiguracao.cs
  Dados/IdiomaDbContext.cs               (+ Historias)
  Dados/RepositorioDeHistorias.cs
  InjecaoDeDependencia.cs                (+ repositório)
  Dados/Migracoes/*_AdicionaHistorias.*
src/Idioma.Api/Controllers/HistoriasController.cs
tests/Idioma.Testes/
  Dominio/SerializacaoDaHistoriaTestes.cs
  Infraestrutura/HistoriaBaseDoCafeTestes.cs
  Aplicacao/ObterProximaHistoriaTestes.cs
  Api/ColecaoDaApi.cs, HistoriasApiTestes.cs, InicioApiTestes.cs (coleção)
web/
  historia.html, vite.config.ts (+ entrada)
  src/historia.ts                        ponto de entrada da página
  src/api/tipos.ts, cliente.ts           (+ tipos e chamada da história)
  src/historia/motor.ts (+ test)         estado da história e verificação de respostas
  src/historia/voz.ts (+ test)           escolha de voz e planejamento das palavras
  src/historia/fala.ts                   Narrador: Web Speech API + lip sync
  src/historia/sons.ts                   sons curtos de acerto e erro
  src/historia/cenarios.ts               cenário de cada tema (por enquanto, o café)
  src/historia/palco.ts (+ test)         personagens lado a lado no palco
  src/historia/elementos.ts (+ test)     montagem dos elementos (fala, interação, resumo)
  src/historia/tela.ts                   orquestra a tela
  src/historia/historia.css
  src/telas/inicio.ts (+ test)           cards viram links
docs/ (camadas e guia atualizados, camadas/historia.md novo)
```

Comandos a partir da raiz do repositório (`D:\Projetos ASP .NET\Idioma`), em PowerShell.

---

### Tarefa 1: Modelo do conteúdo da história no Domínio (TDD)

**Arquivos:**
- Criar: `src/Idioma.Dominio/Historias/Emocao.cs`, `ConteudoDaHistoria.cs`, `SerializacaoDaHistoria.cs`, `OrigemDaHistoria.cs`, `SituacaoDaHistoria.cs`, `src/Idioma.Dominio/Entidades/Historia.cs`
- Teste: `tests/Idioma.Testes/Dominio/SerializacaoDaHistoriaTestes.cs`

O conteúdo é um **modelo de valor** (não é entidade do EF): é o mesmo JSON que a IA vai produzir na entrega 06. Por isso pode sair da camada de Aplicação dentro do DTO.

- [ ] **Passo 1: Criar `Emocao.cs`**

```csharp
using System.Text.Json.Serialization;

namespace Idioma.Dominio.Historias;

[JsonConverter(typeof(JsonStringEnumConverter<Emocao>))]
public enum Emocao
{
    [JsonStringEnumMemberName("neutra")] Neutra,
    [JsonStringEnumMemberName("feliz")] Feliz,
    [JsonStringEnumMemberName("triste")] Triste,
    [JsonStringEnumMemberName("confusa")] Confusa,
    [JsonStringEnumMemberName("surpresa")] Surpresa,
}
```

- [ ] **Passo 2: Criar `ConteudoDaHistoria.cs`**

```csharp
using System.Text.Json.Serialization;

namespace Idioma.Dominio.Historias;

public sealed record ConteudoDaHistoria(
    string Titulo,
    string TituloPt,
    string Situacao,
    IReadOnlyList<Passo> Passos,
    IReadOnlyList<TermoDoVocabulario> Vocabulario);

public sealed record Trecho(string En, string Pt);

public sealed record Fala(string Falante, Emocao Emocao, IReadOnlyList<Trecho> Trechos);

public sealed record TermoDoVocabulario(string En, string Pt, bool Reforco);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(PassoDeNarracao), "narracao")]
[JsonDerivedType(typeof(PassoDeFala), "fala")]
[JsonDerivedType(typeof(PassoDeCompreensao), "compreensao")]
[JsonDerivedType(typeof(PassoSuaVez), "suaVez")]
[JsonDerivedType(typeof(PassoDeEscuta), "escuta")]
[JsonDerivedType(typeof(PassoDeCompletar), "completar")]
public abstract record Passo;

public sealed record PassoDeNarracao(string Texto) : Passo;

public sealed record PassoDeFala(string Falante, Emocao Emocao, IReadOnlyList<Trecho> Trechos) : Passo;

public sealed record PassoDeCompreensao(string Termo, string Pergunta, IReadOnlyList<string> Opcoes, int Correta) : Passo;

public sealed record PassoSuaVez(string Termo, string Pergunta, IReadOnlyList<string> Opcoes, int Correta, Fala FalaSeguinte) : Passo;

public sealed record PassoDeEscuta(string Termo, string Falante, string Audio, string Pergunta, IReadOnlyList<string> Opcoes, int Correta) : Passo;

public sealed record PassoDeCompletar(
    string Termo,
    string Pergunta,
    string TextoAntes,
    string TextoDepois,
    IReadOnlyList<string> Respostas,
    string Dica,
    Fala FalaSeguinte) : Passo;
```

- [ ] **Passo 3: Criar `SerializacaoDaHistoria.cs` (esqueleto que falha)**

```csharp
using System.Text.Json;

namespace Idioma.Dominio.Historias;

public static class SerializacaoDaHistoria
{
    public static ConteudoDaHistoria Ler(string json) => throw new NotImplementedException();

    public static string Escrever(ConteudoDaHistoria conteudo) => throw new NotImplementedException();
}
```

- [ ] **Passo 4: Escrever os testes — `tests/Idioma.Testes/Dominio/SerializacaoDaHistoriaTestes.cs`**

```csharp
using System.Text.Json;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Dominio;

public class SerializacaoDaHistoriaTestes
{
    private const string Exemplo = """
        {
          "titulo": "Test", "tituloPt": "Teste", "situacao": "pedir no balcão",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia entra no café." },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Hi!", "pt": "Oi!" } ] },
            { "falante": "marcus", "tipo": "escuta", "termo": "latte", "audio": "latte", "pergunta": "O que ele disse?", "opcoes": ["tea", "latte"], "correta": 1 },
            { "tipo": "compreensao", "termo": "hi", "pergunta": "O que a Lia disse?", "opcoes": ["Oi", "Tchau"], "correta": 0 },
            { "tipo": "suaVez", "termo": "thanks", "pergunta": "O que responder?", "opcoes": ["Thanks!", "Bye!"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Thanks!", "pt": "Obrigada!" } ] } },
            { "tipo": "completar", "termo": "here you are", "pergunta": "Complete:", "textoAntes": "Here you", "textoDepois": ".",
              "respostas": ["are"], "dica": "Aqui está.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [ { "en": "Here you are.", "pt": "Aqui está." } ] } }
          ],
          "vocabulario": [ { "en": "latte", "pt": "latte", "reforco": true } ]
        }
        """;

    [Fact]
    public void Le_os_seis_tipos_de_passo_mesmo_com_o_tipo_fora_de_ordem()
    {
        var conteudo = SerializacaoDaHistoria.Ler(Exemplo);

        Assert.IsType<PassoDeNarracao>(conteudo.Passos[0]);
        Assert.IsType<PassoDeFala>(conteudo.Passos[1]);
        Assert.IsType<PassoDeEscuta>(conteudo.Passos[2]);
        Assert.IsType<PassoDeCompreensao>(conteudo.Passos[3]);
        Assert.IsType<PassoSuaVez>(conteudo.Passos[4]);
        Assert.IsType<PassoDeCompletar>(conteudo.Passos[5]);
    }

    [Fact]
    public void Le_a_emocao_os_trechos_e_a_fala_seguinte()
    {
        var conteudo = SerializacaoDaHistoria.Ler(Exemplo);

        var fala = Assert.IsType<PassoDeFala>(conteudo.Passos[1]);
        Assert.Equal(Emocao.Feliz, fala.Emocao);
        Assert.Equal(new Trecho("Hi!", "Oi!"), fala.Trechos[0]);
        var completar = Assert.IsType<PassoDeCompletar>(conteudo.Passos[5]);
        Assert.Equal(Emocao.Neutra, completar.FalaSeguinte.Emocao);
        Assert.True(conteudo.Vocabulario[0].Reforco);
    }

    [Fact]
    public void Escreve_o_tipo_e_a_emocao_no_formato_do_contrato()
    {
        var json = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(Exemplo));

        Assert.Contains("\"tipo\":\"suaVez\"", json);
        Assert.Contains("\"emocao\":\"feliz\"", json);
        Assert.Contains("\"tituloPt\":\"Teste\"", json);
    }

    [Fact]
    public void Ida_e_volta_preserva_o_conteudo()
    {
        var primeira = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(Exemplo));

        var segunda = SerializacaoDaHistoria.Escrever(SerializacaoDaHistoria.Ler(primeira));

        Assert.Equal(primeira, segunda);
    }

    [Fact]
    public void Tipo_de_passo_desconhecido_e_rejeitado()
    {
        const string invalido = """{ "titulo": "T", "tituloPt": "T", "situacao": "s", "passos": [ { "tipo": "danca" } ], "vocabulario": [] }""";

        Assert.Throws<JsonException>(() => SerializacaoDaHistoria.Ler(invalido));
    }
}
```

- [ ] **Passo 5: Rodar e ver falhar**

Rodar: `dotnet test --filter "FullyQualifiedName~SerializacaoDaHistoriaTestes"` → 5 falhando com `NotImplementedException`.

- [ ] **Passo 6: Implementar `SerializacaoDaHistoria.cs`**

```csharp
using System.Text.Json;

namespace Idioma.Dominio.Historias;

public static class SerializacaoDaHistoria
{
    /// O `tipo` do passo pode vir em qualquer posição: a IA não garante a ordem das propriedades.
    public static JsonSerializerOptions Opcoes { get; } = new(JsonSerializerDefaults.Web)
    {
        AllowOutOfOrderMetadataProperties = true,
    };

    public static ConteudoDaHistoria Ler(string json)
        => JsonSerializer.Deserialize<ConteudoDaHistoria>(json, Opcoes)
           ?? throw new JsonException("O conteúdo da história está vazio.");

    public static string Escrever(ConteudoDaHistoria conteudo) => JsonSerializer.Serialize(conteudo, Opcoes);
}
```

Se o teste `Tipo_de_passo_desconhecido_e_rejeitado` falhar porque o .NET lança `NotSupportedException` em vez de `JsonException`, envolver a desserialização em `try/catch (NotSupportedException excecao)` e relançar como `new JsonException(excecao.Message, excecao)` — o contrato é: JSON inválido sempre gera `JsonException`.

- [ ] **Passo 7: Criar os enums e a entidade**

`src/Idioma.Dominio/Historias/OrigemDaHistoria.cs`:

```csharp
namespace Idioma.Dominio.Historias;

public enum OrigemDaHistoria
{
    Base,
    Gerada,
}
```

`src/Idioma.Dominio/Historias/SituacaoDaHistoria.cs`:

```csharp
namespace Idioma.Dominio.Historias;

public enum SituacaoDaHistoria
{
    Gerando,
    Pronta,
    Jogada,
    Descartada,
}
```

`src/Idioma.Dominio/Entidades/Historia.cs`:

```csharp
using Idioma.Dominio.Historias;

namespace Idioma.Dominio.Entidades;

public class Historia
{
    public int Id { get; set; }
    public int TemaId { get; set; }
    public Tema? Tema { get; set; }
    /// Nulo nas histórias-base, que servem a qualquer usuário.
    public int? UsuarioId { get; set; }
    public OrigemDaHistoria Origem { get; set; }
    public SituacaoDaHistoria Situacao { get; set; }
    public string Titulo { get; set; } = "";
    /// `ConteudoDaHistoria` em JSON (ver `SerializacaoDaHistoria`).
    public string Conteudo { get; set; } = "";
    public DateTime CriadaEm { get; set; }
}
```

- [ ] **Passo 8: Rodar e ver passar**

Rodar: `dotnet test` → 11 passando (6 anteriores + 5 novos). `dotnet build` sem avisos.

- [ ] **Passo 9: Commit**

```powershell
git add src/Idioma.Dominio tests/Idioma.Testes/Dominio
git commit -m "Adiciona o modelo do conteúdo da história e a entidade Historia"
```

---

### Tarefa 2: História-base do café, tabela e migration

**Arquivos:**
- Criar: `src/Idioma.Infraestrutura/Dados/HistoriasBase/HistoriaBaseDoCafe.cs`, `src/Idioma.Infraestrutura/Dados/Configuracoes/HistoriaConfiguracao.cs`
- Modificar: `src/Idioma.Infraestrutura/Dados/IdiomaDbContext.cs`
- Teste: `tests/Idioma.Testes/Infraestrutura/HistoriaBaseDoCafeTestes.cs`
- Gerar: migration `AdicionaHistorias`

O roteiro é o da história que você testou no protótipo (`prototipos/historia-cafe.html`), convertido para o contrato do spec §7.2.

- [ ] **Passo 1: Criar `HistoriaBaseDoCafe.cs`**

```csharp
namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão: usada enquanto não há geração por IA e como reserva de segurança depois.
public static class HistoriaBaseDoCafe
{
    public const string Titulo = "O primeiro café na Maple Street";

    public const string Json = """
        {
          "titulo": "A first coffee on Maple Street",
          "tituloPt": "O primeiro café na Maple Street",
          "situacao": "perguntar uma recomendação",
          "passos": [
            { "tipo": "narracao", "texto": "Lia acabou de se mudar para a Maple Street. Hoje ela entra pela primeira vez no café da esquina." },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Good morning!", "pt": "Bom dia!" }, { "en": "Welcome to", "pt": "Bem-vinda ao" }, { "en": "Maple Café.", "pt": "Maple Café." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Hi!", "pt": "Oi!" }, { "en": "I'm Lia.", "pt": "Eu sou a Lia." }, { "en": "I just moved", "pt": "Eu acabei de me mudar" }, { "en": "here.", "pt": "para cá." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh,", "pt": "Ah," }, { "en": "welcome to", "pt": "bem-vinda ao" }, { "en": "the neighborhood!", "pt": "bairro!" } ] },
            { "tipo": "compreensao", "termo": "neighborhood", "pergunta": "Por que o Marcus dá as boas-vindas ao bairro?",
              "opcoes": ["A Lia acabou de se mudar", "A Lia é a nova funcionária do café", "Hoje é o aniversário da Lia"], "correta": 0 },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "What would you like", "pt": "O que você gostaria" }, { "en": "to drink?", "pt": "de beber?" } ] },
            { "tipo": "suaVez", "termo": "recommend", "pergunta": "O que a Lia deveria responder?",
              "opcoes": ["Hmm... what do you recommend?", "I live on Maple Street.", "Good night!"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "Hmm...", "pt": "Hum..." }, { "en": "what do you", "pt": "o que você" }, { "en": "recommend?", "pt": "recomenda?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Try our", "pt": "Experimente o nosso" }, { "en": "cinnamon latte.", "pt": "latte de canela." }, { "en": "It's very popular!", "pt": "Ele é muito popular!" } ] },
            { "tipo": "escuta", "termo": "cinnamon latte", "falante": "marcus", "audio": "cinnamon latte",
              "pergunta": "Ouça e escolha o que o Marcus recomendou", "opcoes": ["chocolate milk", "cinnamon latte", "lemon tea"], "correta": 1 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Sounds great!", "pt": "Parece ótimo!" }, { "en": "One cinnamon latte,", "pt": "Um latte de canela," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "That's", "pt": "São" }, { "en": "four dollars.", "pt": "quatro dólares." } ] },
            { "tipo": "completar", "termo": "here you are", "pergunta": "A Lia entrega o dinheiro. Complete a fala dela:",
              "textoAntes": "Here you", "textoDepois": ".", "respostas": ["are"], "dica": "Em português: \"Aqui está.\"",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Here you are.", "pt": "Aqui está." } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thank you!", "pt": "Obrigado!" }, { "en": "Have a nice day,", "pt": "Tenha um ótimo dia," }, { "en": "Lia!", "pt": "Lia!" } ] }
          ],
          "vocabulario": [
            { "en": "neighborhood", "pt": "bairro", "reforco": false },
            { "en": "recommend", "pt": "recomendar", "reforco": false },
            { "en": "cinnamon latte", "pt": "latte de canela", "reforco": false },
            { "en": "here you are", "pt": "aqui está", "reforco": false }
          ]
        }
        """;
}
```

- [ ] **Passo 2: Escrever o teste — `tests/Idioma.Testes/Infraestrutura/HistoriaBaseDoCafeTestes.cs`**

```csharp
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Infraestrutura;

public class HistoriaBaseDoCafeTestes
{
    private static readonly ConteudoDaHistoria Conteudo = SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json);

    [Fact]
    public void Comeca_com_narracao_e_termina_com_fala()
    {
        Assert.IsType<PassoDeNarracao>(Conteudo.Passos[0]);
        Assert.IsType<PassoDeFala>(Conteudo.Passos[^1]);
    }

    [Fact]
    public void Tem_uma_interacao_de_cada_tipo_e_nunca_duas_seguidas()
    {
        static bool EhInteracao(Passo passo) => passo is PassoDeCompreensao or PassoSuaVez or PassoDeEscuta or PassoDeCompletar;

        Assert.Single(Conteudo.Passos.OfType<PassoDeCompreensao>());
        Assert.Single(Conteudo.Passos.OfType<PassoSuaVez>());
        Assert.Single(Conteudo.Passos.OfType<PassoDeEscuta>());
        Assert.Single(Conteudo.Passos.OfType<PassoDeCompletar>());
        for (var indice = 1; indice < Conteudo.Passos.Count; indice++)
        {
            Assert.False(EhInteracao(Conteudo.Passos[indice]) && EhInteracao(Conteudo.Passos[indice - 1]), $"Interações seguidas no passo {indice}.");
        }
    }

    [Fact]
    public void So_falam_os_participantes_do_tema_e_o_audio_da_escuta_ja_foi_dito()
    {
        var falas = Conteudo.Passos.OfType<PassoDeFala>().Select(f => f.Falante)
            .Concat(Conteudo.Passos.OfType<PassoSuaVez>().Select(p => p.FalaSeguinte.Falante))
            .Concat(Conteudo.Passos.OfType<PassoDeCompletar>().Select(p => p.FalaSeguinte.Falante))
            .Concat(Conteudo.Passos.OfType<PassoDeEscuta>().Select(p => p.Falante));
        Assert.All(falas, falante => Assert.Contains(falante, new[] { "lia", "marcus" }));

        var indiceDaEscuta = Conteudo.Passos.ToList().FindIndex(p => p is PassoDeEscuta);
        var escuta = (PassoDeEscuta)Conteudo.Passos[indiceDaEscuta];
        var falasAnteriores = Conteudo.Passos.Take(indiceDaEscuta).OfType<PassoDeFala>()
            .Select(f => string.Join(' ', f.Trechos.Select(t => t.En)));
        Assert.Contains(falasAnteriores, texto => texto.Contains(escuta.Audio));
    }
}
```

- [ ] **Passo 3: Rodar e ver passar**

Rodar: `dotnet test --filter "FullyQualifiedName~HistoriaBaseDoCafeTestes"` → 3 passando. (O teste chega depois dos dados porque protege um conteúdo escrito à mão.)

- [ ] **Passo 4: Criar `HistoriaConfiguracao.cs`**

```csharp
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class HistoriaConfiguracao : IEntityTypeConfiguration<Historia>
{
    public void Configure(EntityTypeBuilder<Historia> historia)
    {
        historia.ToTable("Historias");
        historia.HasKey(h => h.Id);
        historia.Property(h => h.Titulo).HasMaxLength(200).IsRequired();
        historia.Property(h => h.Conteudo).IsRequired();
        historia.Property(h => h.Origem).HasConversion<string>().HasMaxLength(20);
        historia.Property(h => h.Situacao).HasConversion<string>().HasMaxLength(20);
        historia.HasOne(h => h.Tema).WithMany().HasForeignKey(h => h.TemaId);
        historia.HasOne<Usuario>().WithMany().HasForeignKey(h => h.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        historia.HasIndex(h => new { h.TemaId, h.Origem, h.Situacao });

        historia.HasData(new
        {
            Id = 1,
            TemaId = 1,
            UsuarioId = (int?)null,
            Origem = OrigemDaHistoria.Base,
            Situacao = SituacaoDaHistoria.Pronta,
            Titulo = HistoriaBaseDoCafe.Titulo,
            Conteudo = HistoriaBaseDoCafe.Json,
            CriadaEm = new DateTime(2026, 11, 7, 0, 0, 0, DateTimeKind.Utc),
        });
    }
}
```

- [ ] **Passo 5: Adicionar o `DbSet` em `IdiomaDbContext.cs`**

Depois da linha `public DbSet<TemaPersonagem> TemasPersonagens => Set<TemaPersonagem>();`:

```csharp
    public DbSet<Historia> Historias => Set<Historia>();
```

- [ ] **Passo 6: Gerar a migration**

```powershell
dotnet ef migrations add AdicionaHistorias --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes
```

Esperado: `Done.`. Conferir no `*_AdicionaHistorias.cs`: `CreateTable` de `Historias` (com `Origem`/`Situacao` como `nvarchar(20)`, FK para `Temas` em cascata e para `Usuarios` com `Restrict`, índice composto) e um `InsertData` com a história do café. Rodar `dotnet ef migrations has-pending-model-changes --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api` → sem mudanças pendentes.

- [ ] **Passo 7: Rodar tudo e commitar**

Rodar: `dotnet test` → 14 passando.

```powershell
git add src/Idioma.Infraestrutura tests/Idioma.Testes/Infraestrutura
git commit -m "Adiciona a tabela de histórias com a história-base do café"
```

---

### Tarefa 3: Caso de uso `ObterProximaHistoria` (TDD)

**Arquivos:**
- Criar: `src/Idioma.Aplicacao/Historias/IRepositorioDeHistorias.cs`, `HistoriaDto.cs`, `ObterProximaHistoria.cs`
- Modificar: `src/Idioma.Aplicacao/InjecaoDeDependencia.cs`
- Teste: `tests/Idioma.Testes/Aplicacao/ObterProximaHistoriaTestes.cs`

Nesta entrega a "próxima história" é a história-base do tema. Na entrega 07 ela passa a vir da reserva gerada pela IA, sem mudar o contrato.

- [ ] **Passo 1: Criar interface e DTOs**

`IRepositorioDeHistorias.cs`:

```csharp
using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Historias;

public interface IRepositorioDeHistorias
{
    /// Deve carregar o tema, as participações e o personagem de cada participação.
    Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento);
}
```

`HistoriaDto.cs`:

```csharp
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

public sealed record HistoriaDto(
    int Id,
    string Titulo,
    TemaDaHistoriaDto Tema,
    IReadOnlyList<PersonagemDaHistoriaDto> Personagens,
    ConteudoDaHistoria Conteudo);

public sealed record TemaDaHistoriaDto(string Codigo, string Nome);

public sealed record PersonagemDaHistoriaDto(string Codigo, string Nome, bool Protagonista);
```

`ObterProximaHistoria.cs` (esqueleto):

```csharp
namespace Idioma.Aplicacao.Historias;

public sealed class ObterProximaHistoria(IRepositorioDeHistorias repositorio)
{
    public Task<HistoriaDto?> Executar(string codigoDoTema, CancellationToken cancelamento = default)
        => throw new NotImplementedException();
}
```

- [ ] **Passo 2: Escrever os testes**

```csharp
using Idioma.Aplicacao.Historias;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

public class ObterProximaHistoriaTestes
{
    private const string ConteudoMinimo = """
        { "titulo": "T", "tituloPt": "T pt", "situacao": "s",
          "passos": [ { "tipo": "narracao", "texto": "N" }, { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [ { "en": "Hi", "pt": "Oi" } ] } ],
          "vocabulario": [] }
        """;

    private sealed class RepositorioFalso(Historia? historia) : IRepositorioDeHistorias
    {
        public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
            => Task.FromResult(historia?.Tema?.Codigo == codigoDoTema ? historia : null);
    }

    private static Historia CriarHistoriaDoCafe() => new()
    {
        Id = 7,
        Titulo = "O primeiro café",
        Conteudo = ConteudoMinimo,
        Tema = new Tema
        {
            Codigo = "cafe",
            Nome = "Café",
            Personagens =
            [
                new TemaPersonagem { Personagem = new Personagem { Codigo = "marcus", Nome = "Marcus" } },
                new TemaPersonagem { Personagem = new Personagem { Codigo = "lia", Nome = "Lia" }, Protagonista = true },
            ],
        },
    };

    [Fact]
    public async Task Devolve_a_historia_com_o_tema_e_o_conteudo_lido()
    {
        var historia = await new ObterProximaHistoria(new RepositorioFalso(CriarHistoriaDoCafe())).Executar("cafe");

        Assert.NotNull(historia);
        Assert.Equal(7, historia.Id);
        Assert.Equal(new TemaDaHistoriaDto("cafe", "Café"), historia.Tema);
        Assert.Equal(2, historia.Conteudo.Passos.Count);
        Assert.IsType<PassoDeFala>(historia.Conteudo.Passos[1]);
    }

    [Fact]
    public async Task Lista_o_protagonista_primeiro()
    {
        var historia = await new ObterProximaHistoria(new RepositorioFalso(CriarHistoriaDoCafe())).Executar("cafe");

        Assert.Equal(
            new[] { new PersonagemDaHistoriaDto("lia", "Lia", true), new PersonagemDaHistoriaDto("marcus", "Marcus", false) },
            historia!.Personagens);
    }

    [Fact]
    public async Task Retorna_nulo_quando_o_tema_nao_tem_historia()
    {
        var historia = await new ObterProximaHistoria(new RepositorioFalso(CriarHistoriaDoCafe())).Executar("trabalho");

        Assert.Null(historia);
    }
}
```

- [ ] **Passo 3: Rodar e ver falhar**

Rodar: `dotnet test --filter "FullyQualifiedName~ObterProximaHistoriaTestes"` → 3 falhando com `NotImplementedException`.

- [ ] **Passo 4: Implementar**

```csharp
using Idioma.Dominio.Historias;

namespace Idioma.Aplicacao.Historias;

public sealed class ObterProximaHistoria(IRepositorioDeHistorias repositorio)
{
    public async Task<HistoriaDto?> Executar(string codigoDoTema, CancellationToken cancelamento = default)
    {
        var historia = await repositorio.ObterBaseDoTema(codigoDoTema, cancelamento);
        if (historia?.Tema is null)
        {
            return null;
        }

        var personagens = historia.Tema.Personagens
            .OrderByDescending(participacao => participacao.Protagonista)
            .ThenBy(participacao => participacao.Personagem!.Nome)
            .Select(participacao => new PersonagemDaHistoriaDto(
                participacao.Personagem!.Codigo,
                participacao.Personagem.Nome,
                participacao.Protagonista))
            .ToList();

        return new HistoriaDto(
            historia.Id,
            historia.Titulo,
            new TemaDaHistoriaDto(historia.Tema.Codigo, historia.Tema.Nome),
            personagens,
            SerializacaoDaHistoria.Ler(historia.Conteudo));
    }
}
```

- [ ] **Passo 5: Registrar na injeção de dependência**

Em `src/Idioma.Aplicacao/InjecaoDeDependencia.cs`, adicionar `using Idioma.Aplicacao.Historias;` e, depois de `servicos.AddScoped<ObterInicio>();`:

```csharp
        servicos.AddScoped<ObterProximaHistoria>();
```

- [ ] **Passo 6: Rodar e ver passar; commit**

Rodar: `dotnet test` → 17 passando.

```powershell
git add src/Idioma.Aplicacao tests/Idioma.Testes/Aplicacao
git commit -m "Adiciona o caso de uso ObterProximaHistoria"
```

---

### Tarefa 4: Repositório, endpoint e testes de API em coleção

**Arquivos:**
- Criar: `src/Idioma.Infraestrutura/Dados/RepositorioDeHistorias.cs`, `src/Idioma.Api/Controllers/HistoriasController.cs`, `tests/Idioma.Testes/Api/ColecaoDaApi.cs`, `tests/Idioma.Testes/Api/HistoriasApiTestes.cs`
- Modificar: `src/Idioma.Infraestrutura/InjecaoDeDependencia.cs`, `tests/Idioma.Testes/Api/InicioApiTestes.cs`

Com uma segunda classe de testes de API, as duas passam a compartilhar uma única `FabricaDaApi` por meio de uma coleção do xUnit; assim o banco `IdiomaTestes` é recriado uma vez e as classes não rodam em paralelo contra ele.

- [ ] **Passo 1: Coleção dos testes de API**

`tests/Idioma.Testes/Api/ColecaoDaApi.cs`:

```csharp
namespace Idioma.Testes.Api;

/// Todas as classes de teste de API usam a mesma API e o mesmo banco IdiomaTestes, uma de cada vez.
[CollectionDefinition("Api")]
public sealed class ColecaoDaApi : ICollectionFixture<FabricaDaApi>
{
}
```

Em `InicioApiTestes.cs`, trocar a declaração da classe por:

```csharp
[Collection("Api")]
public class InicioApiTestes(FabricaDaApi fabrica)
```

(remover o `: IClassFixture<FabricaDaApi>`).

- [ ] **Passo 2: Escrever os testes de API (falham: rota inexistente)**

`tests/Idioma.Testes/Api/HistoriasApiTestes.cs`:

```csharp
using System.Net;
using System.Text.Json;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class HistoriasApiTestes(FabricaDaApi fabrica)
{
    [Fact]
    public async Task Proxima_historia_do_cafe_vem_com_os_participantes_e_os_passos()
    {
        var resposta = await fabrica.CreateClient().GetAsync("/api/temas/cafe/proxima-historia");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        using var json = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
        var historia = json.RootElement;
        Assert.Equal("O primeiro café na Maple Street", historia.GetProperty("titulo").GetString());
        Assert.Equal("cafe", historia.GetProperty("tema").GetProperty("codigo").GetString());
        Assert.Equal(
            new[] { "lia", "marcus" },
            historia.GetProperty("personagens").EnumerateArray().Select(p => p.GetProperty("codigo").GetString()!));
        var passos = historia.GetProperty("conteudo").GetProperty("passos");
        Assert.Equal("narracao", passos[0].GetProperty("tipo").GetString());
        Assert.Equal("feliz", passos[1].GetProperty("emocao").GetString());
    }

    [Fact]
    public async Task Tema_sem_historia_responde_404()
    {
        var resposta = await fabrica.CreateClient().GetAsync("/api/temas/inexistente/proxima-historia");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
```

Rodar: `dotnet test --filter "FullyQualifiedName~HistoriasApiTestes"` → o primeiro falha (404) e o segundo passa por acaso; seguir.

- [ ] **Passo 3: Repositório**

```csharp
using Idioma.Aplicacao.Historias;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDeHistorias(IdiomaDbContext banco) : IRepositorioDeHistorias
{
    public Task<Historia?> ObterBaseDoTema(string codigoDoTema, CancellationToken cancelamento)
        => banco.Historias
            .AsNoTracking()
            .Include(h => h.Tema!)
                .ThenInclude(t => t.Personagens)
                    .ThenInclude(p => p.Personagem)
            .AsSplitQuery()
            .Where(h => h.Tema!.Codigo == codigoDoTema
                        && h.Origem == OrigemDaHistoria.Base
                        && h.Situacao == SituacaoDaHistoria.Pronta)
            .OrderBy(h => h.Id)
            .FirstOrDefaultAsync(cancelamento);
}
```

Em `src/Idioma.Infraestrutura/InjecaoDeDependencia.cs`, adicionar `using Idioma.Aplicacao.Historias;` e, depois do registro do repositório de usuários:

```csharp
        servicos.AddScoped<IRepositorioDeHistorias, RepositorioDeHistorias>();
```

- [ ] **Passo 4: Controller**

```csharp
using Idioma.Aplicacao.Historias;
using Microsoft.AspNetCore.Mvc;

namespace Idioma.Api.Controllers;

[ApiController]
public sealed class HistoriasController(ObterProximaHistoria obterProximaHistoria) : ControllerBase
{
    [HttpGet("api/temas/{codigo}/proxima-historia")]
    public async Task<ActionResult<HistoriaDto>> ObterProxima(string codigo, CancellationToken cancelamento)
    {
        var historia = await obterProximaHistoria.Executar(codigo, cancelamento);
        return historia is null ? NotFound() : Ok(historia);
    }
}
```

- [ ] **Passo 5: Rodar tudo**

Rodar: `dotnet test` → 19 passando (17 + 2). Conferir à mão: `dotnet run --project src/Idioma.Api` e `Invoke-RestMethod http://localhost:5100/api/temas/cafe/proxima-historia | ConvertTo-Json -Depth 8` (o banco `Idioma` recebe a migration nova ao subir). Parar a API.

- [ ] **Passo 6: Commit**

```powershell
git add src tests
git commit -m "Adiciona o endpoint da próxima história e agrupa os testes de API em coleção"
```

---

### Tarefa 5: Tipos e cliente da história no front

**Arquivos:**
- Modificar: `web/src/api/tipos.ts`, `web/src/api/cliente.ts`

- [ ] **Passo 1: Acrescentar ao fim de `web/src/api/tipos.ts`**

```ts
export type Emocao = 'neutra' | 'feliz' | 'triste' | 'confusa' | 'surpresa';

export interface Trecho {
  en: string;
  pt: string;
}

export interface Fala {
  falante: string;
  emocao: Emocao;
  trechos: Trecho[];
}

interface InteracaoComOpcoes {
  termo: string;
  pergunta: string;
  opcoes: string[];
  correta: number;
}

export type Passo =
  | { tipo: 'narracao'; texto: string }
  | ({ tipo: 'fala' } & Fala)
  | ({ tipo: 'compreensao' } & InteracaoComOpcoes)
  | ({ tipo: 'suaVez'; falaSeguinte: Fala } & InteracaoComOpcoes)
  | ({ tipo: 'escuta'; falante: string; audio: string } & InteracaoComOpcoes)
  | {
      tipo: 'completar';
      termo: string;
      pergunta: string;
      textoAntes: string;
      textoDepois: string;
      respostas: string[];
      dica: string;
      falaSeguinte: Fala;
    };

export interface TermoDoVocabulario {
  en: string;
  pt: string;
  reforco: boolean;
}

export interface ConteudoDaHistoria {
  titulo: string;
  tituloPt: string;
  situacao: string;
  passos: Passo[];
  vocabulario: TermoDoVocabulario[];
}

export interface PersonagemDaHistoria {
  codigo: string;
  nome: string;
  protagonista: boolean;
}

export interface Historia {
  id: number;
  titulo: string;
  tema: { codigo: string; nome: string };
  personagens: PersonagemDaHistoria[];
  conteudo: ConteudoDaHistoria;
}
```

- [ ] **Passo 2: Acrescentar ao fim de `web/src/api/cliente.ts`**

Trocar o `import type { Inicio } from './tipos';` por `import type { Historia, Inicio } from './tipos';` e acrescentar:

```ts
export async function obterProximaHistoria(codigoDoTema: string): Promise<Historia> {
  const resposta = await fetch(`/api/temas/${encodeURIComponent(codigoDoTema)}/proxima-historia`);
  if (resposta.status === 404) {
    throw new Error('Ainda não há história pronta para este tema');
  }
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} ao buscar a história`);
  }
  return (await resposta.json()) as Historia;
}
```

- [ ] **Passo 3: Checar e commitar**

Rodar: `npm run build --prefix web` → sem erros; `npm test --prefix web` → 37 passando.

```powershell
git add web/src/api
git commit -m "Adiciona os tipos e a chamada da história no front"
```

---

### Tarefa 6: Motor da história (TDD)

**Arquivos:**
- Criar: `web/src/historia/motor.ts`
- Teste: `web/src/historia/motor.test.ts`

O motor não conhece DOM, voz nem animação: só a sequência de passos, as respostas e o placar.

- [ ] **Passo 1: Escrever o teste que falha**

```ts
import { describe, expect, it } from 'vitest';
import type { ConteudoDaHistoria } from '../api/tipos';
import { ehInteracao, MotorDaHistoria, normalizarResposta, textoDaFala, verificarResposta } from './motor';

const fala = { falante: 'lia', emocao: 'feliz' as const, trechos: [{ en: 'Here you are.', pt: 'Aqui está.' }] };

const conteudo: ConteudoDaHistoria = {
  titulo: 'T', tituloPt: 'T', situacao: 's', vocabulario: [],
  passos: [
    { tipo: 'narracao', texto: 'Começo.' },
    { tipo: 'fala', falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Good morning!', pt: 'Bom dia!' }, { en: 'Welcome.', pt: 'Bem-vinda.' }] },
    { tipo: 'compreensao', termo: 'welcome', pergunta: 'P?', opcoes: ['Certa', 'Errada'], correta: 0 },
    { tipo: 'completar', termo: 'here you are', pergunta: 'Complete', textoAntes: 'Here you', textoDepois: '.', respostas: ['are'], dica: '', falaSeguinte: fala },
    { tipo: 'fala', falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Bye!', pt: 'Tchau!' }] },
  ],
};

describe('funções do motor', () => {
  it('reconhece as interações', () => {
    expect(conteudo.passos.map(ehInteracao)).toEqual([false, false, true, true, false]);
  });

  it('junta os trechos da fala em inglês', () => {
    expect(textoDaFala(conteudo.passos[1] as never)).toBe('Good morning! Welcome.');
  });

  it('normaliza a resposta digitada', () => {
    expect(normalizarResposta('  ARE! ')).toBe('are');
    expect(normalizarResposta("Here  you're")).toBe("here you're");
  });

  it('verifica uma interação de opções', () => {
    const compreensao = conteudo.passos[2];
    if (!ehInteracao(compreensao)) throw new Error('esperava interação');

    expect(verificarResposta(compreensao, { tipo: 'opcao', indice: 0 })).toEqual({ correta: true, respostaCerta: 'Certa', falaSeguinte: undefined });
    expect(verificarResposta(compreensao, { tipo: 'opcao', indice: 1 }).correta).toBe(false);
    expect(verificarResposta(compreensao, { tipo: 'texto', valor: 'Certa' }).correta).toBe(false);
  });

  it('verifica o completar ignorando maiúsculas e pontuação', () => {
    const completar = conteudo.passos[3];
    if (!ehInteracao(completar)) throw new Error('esperava interação');

    expect(verificarResposta(completar, { tipo: 'texto', valor: 'Are.' })).toEqual({ correta: true, respostaCerta: 'Here you are.', falaSeguinte: fala });
    expect(verificarResposta(completar, { tipo: 'texto', valor: 'is' }).correta).toBe(false);
  });
});

describe('MotorDaHistoria', () => {
  it('começa antes do primeiro passo, com progresso zero', () => {
    const motor = new MotorDaHistoria(conteudo);

    expect(motor.comecou).toBe(false);
    expect(motor.passoAtual).toBeUndefined();
    expect(motor.progresso).toBe(0);
    expect(motor.totalDeInteracoes).toBe(2);
  });

  it('avança passo a passo e termina depois do último', () => {
    const motor = new MotorDaHistoria(conteudo);

    expect(motor.avancar()?.tipo).toBe('narracao');
    expect(motor.avancar()?.tipo).toBe('fala');
    expect(motor.avancar()?.tipo).toBe('compreensao');
    motor.responder({ tipo: 'opcao', indice: 0 });
    expect(motor.avancar()?.tipo).toBe('completar');
    motor.responder({ tipo: 'texto', valor: 'are' });
    expect(motor.avancar()?.tipo).toBe('fala');
    expect(motor.avancar()).toBeUndefined();
    expect(motor.terminou).toBe(true);
    expect(motor.progresso).toBe(1);
  });

  it('não deixa avançar sem responder a interação', () => {
    const motor = new MotorDaHistoria(conteudo);
    motor.avancar();
    motor.avancar();
    motor.avancar();

    expect(motor.aguardandoResposta).toBe(true);
    expect(() => motor.avancar()).toThrow('Responda');
  });

  it('não aceita resposta fora de interação nem resposta repetida', () => {
    const motor = new MotorDaHistoria(conteudo);
    motor.avancar();

    expect(() => motor.responder({ tipo: 'opcao', indice: 0 })).toThrow('não é uma interação');

    motor.avancar();
    motor.avancar();
    motor.responder({ tipo: 'opcao', indice: 1 });
    expect(() => motor.responder({ tipo: 'opcao', indice: 0 })).toThrow('já foi respondida');
  });

  it('conta os acertos e guarda os termos errados', () => {
    const motor = new MotorDaHistoria(conteudo);
    motor.avancar();
    motor.avancar();
    motor.avancar();
    motor.responder({ tipo: 'opcao', indice: 1 });
    motor.avancar();
    motor.responder({ tipo: 'texto', valor: 'are' });

    expect(motor.acertos).toBe(1);
    expect(motor.termosErrados).toEqual(['welcome']);
    expect(motor.respostas).toEqual([
      { indiceDoPasso: 2, termo: 'welcome', correta: false },
      { indiceDoPasso: 3, termo: 'here you are', correta: true },
    ]);
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./motor`.

- [ ] **Passo 3: Implementar `motor.ts`**

```ts
import type { ConteudoDaHistoria, Fala, Passo } from '../api/tipos';

export type Interacao = Extract<Passo, { tipo: 'compreensao' | 'suaVez' | 'escuta' | 'completar' }>;

export type RespostaDoAluno = { tipo: 'opcao'; indice: number } | { tipo: 'texto'; valor: string };

export interface ResultadoDaResposta {
  correta: boolean;
  respostaCerta: string;
  falaSeguinte?: Fala;
}

export interface RespostaRegistrada {
  indiceDoPasso: number;
  termo: string;
  correta: boolean;
}

const TIPOS_DE_INTERACAO: ReadonlySet<Passo['tipo']> = new Set(['compreensao', 'suaVez', 'escuta', 'completar']);

export function ehInteracao(passo: Passo): passo is Interacao {
  return TIPOS_DE_INTERACAO.has(passo.tipo);
}

export function textoDaFala(fala: Fala): string {
  return fala.trechos.map(trecho => trecho.en).join(' ');
}

export function normalizarResposta(texto: string): string {
  return texto.toLowerCase().replace(/[^a-z' ]/g, ' ').replace(/\s+/g, ' ').trim();
}

export function verificarResposta(interacao: Interacao, resposta: RespostaDoAluno): ResultadoDaResposta {
  if (interacao.tipo === 'completar') {
    const correta = resposta.tipo === 'texto'
      && interacao.respostas.some(certa => normalizarResposta(certa) === normalizarResposta(resposta.valor));
    return {
      correta,
      respostaCerta: `${interacao.textoAntes} ${interacao.respostas[0]}${interacao.textoDepois}`,
      falaSeguinte: interacao.falaSeguinte,
    };
  }
  return {
    correta: resposta.tipo === 'opcao' && resposta.indice === interacao.correta,
    respostaCerta: interacao.opcoes[interacao.correta],
    falaSeguinte: interacao.tipo === 'suaVez' ? interacao.falaSeguinte : undefined,
  };
}

/** Sequência de passos de uma história e o placar das respostas. Não conhece tela, voz nem animação. */
export class MotorDaHistoria {
  readonly conteudo: ConteudoDaHistoria;
  private indiceAtual = -1;
  private readonly registradas: RespostaRegistrada[] = [];

  constructor(conteudo: ConteudoDaHistoria) {
    this.conteudo = conteudo;
  }

  get passoAtual(): Passo | undefined {
    return this.conteudo.passos[this.indiceAtual];
  }

  get comecou(): boolean {
    return this.indiceAtual >= 0;
  }

  get terminou(): boolean {
    return this.indiceAtual >= this.conteudo.passos.length;
  }

  /** De 0 (antes do primeiro passo) a 1 (depois do último). */
  get progresso(): number {
    const total = this.conteudo.passos.length;
    return total === 0 ? 1 : Math.min(1, Math.max(0, this.indiceAtual) / total);
  }

  get totalDeInteracoes(): number {
    return this.conteudo.passos.filter(ehInteracao).length;
  }

  get acertos(): number {
    return this.registradas.filter(resposta => resposta.correta).length;
  }

  get respostas(): readonly RespostaRegistrada[] {
    return this.registradas;
  }

  get termosErrados(): string[] {
    return [...new Set(this.registradas.filter(resposta => !resposta.correta).map(resposta => resposta.termo))];
  }

  get aguardandoResposta(): boolean {
    const passo = this.passoAtual;
    return passo !== undefined && ehInteracao(passo)
      && !this.registradas.some(resposta => resposta.indiceDoPasso === this.indiceAtual);
  }

  avancar(): Passo | undefined {
    if (this.aguardandoResposta) {
      throw new Error('Responda a interação antes de avançar.');
    }
    if (!this.terminou) {
      this.indiceAtual++;
    }
    return this.passoAtual;
  }

  responder(resposta: RespostaDoAluno): ResultadoDaResposta {
    const passo = this.passoAtual;
    if (!passo || !ehInteracao(passo)) {
      throw new Error('O passo atual não é uma interação.');
    }
    if (!this.aguardandoResposta) {
      throw new Error('Esta interação já foi respondida.');
    }
    const resultado = verificarResposta(passo, resposta);
    this.registradas.push({ indiceDoPasso: this.indiceAtual, termo: passo.termo, correta: resultado.correta });
    return resultado;
  }
}
```

- [ ] **Passo 4: Rodar e ver passar; commit**

Rodar: `npm test --prefix web` → todos passando; `npm run build --prefix web` → sem erros.

```powershell
git add web/src/historia/motor.ts web/src/historia/motor.test.ts
git commit -m "Adiciona o motor da história com verificação das respostas"
```

---

### Tarefa 7: Voz provisória (TDD nas partes puras)

**Arquivos:**
- Criar: `web/src/historia/voz.ts`, `web/src/historia/fala.ts`, `web/src/historia/sons.ts`
- Teste: `web/src/historia/voz.test.ts`

Até a entrega 05, a voz é a do navegador (Web Speech API). As partes puras (escolha da voz e planejamento das palavras) são testadas; o `Narrador`, que depende do navegador, é conferido na tela.

- [ ] **Passo 1: Escrever o teste que falha — `voz.test.ts`**

```ts
import { describe, expect, it } from 'vitest';
import { escolherVoz, planejarPalavras, SEGUNDOS_POR_LETRA } from './voz';

const vozes = [
  { name: 'Microsoft Maria - Portuguese (Brazil)', lang: 'pt-BR' },
  { name: 'Microsoft David - English (United States)', lang: 'en-US' },
  { name: 'Microsoft Zira - English (United States)', lang: 'en-US' },
  { name: 'Microsoft Ava Online (Natural) - English (United States)', lang: 'en-US' },
  { name: 'Microsoft Guy Online (Natural) - English (United States)', lang: 'en-US' },
  { name: 'Google UK English Female', lang: 'en-GB' },
];

describe('escolherVoz', () => {
  it('prefere a voz natural com o nome preferido', () => {
    expect(escolherVoz(vozes, { preferencias: ['ava'], feminina: true })?.name).toContain('Ava');
    expect(escolherVoz(vozes, { preferencias: ['guy'], feminina: false })?.name).toContain('Guy');
  });

  it('sem a preferida, escolhe uma natural do mesmo gênero', () => {
    expect(escolherVoz(vozes, { preferencias: ['jenny'], feminina: true })?.name).toContain('Ava');
    expect(escolherVoz(vozes, { preferencias: ['brian'], feminina: false })?.name).toContain('Guy');
  });

  it('não confunde "female" com "male"', () => {
    const semNaturais = vozes.filter(voz => !/natural/i.test(voz.name));

    expect(escolherVoz(semNaturais, { preferencias: [], feminina: false })?.name).toContain('David');
  });

  it('ignora vozes que não são em inglês e devolve nulo sem nenhuma', () => {
    expect(escolherVoz([vozes[0]], { preferencias: [], feminina: true })).toBeNull();
  });
});

describe('planejarPalavras', () => {
  it('guarda a posição de cada palavra no texto', () => {
    const { palavras } = planejarPalavras("Hi! I'm Lia.", false);

    expect(palavras.map(p => [p.palavra, p.posicao])).toEqual([['Hi!', 0], ["I'm", 4], ['Lia.', 8]]);
  });

  it('dá mais tempo depois de pontuação', () => {
    const { palavras } = planejarPalavras('Hi! Hi', false);

    expect(palavras[0].inicio).toBe(0);
    expect(palavras[1].inicio).toBeCloseTo(2 * SEGUNDOS_POR_LETRA + 0.25);
  });

  it('no modo lento a fala dura mais', () => {
    expect(planejarPalavras('Good morning!', true).duracao).toBeGreaterThan(planejarPalavras('Good morning!', false).duracao);
  });

  it('texto vazio não tem palavras', () => {
    expect(planejarPalavras('   ', false)).toEqual({ palavras: [], duracao: 0 });
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./voz`.

- [ ] **Passo 3: Implementar `voz.ts`**

```ts
export const SEGUNDOS_POR_LETRA = 0.068;
export const SEGUNDOS_POR_LETRA_LENTO = 0.105;

export interface VozDisponivel {
  name: string;
  lang: string;
}

export interface PerfilDeVoz {
  preferencias: string[];
  feminina: boolean;
}

/** Provisório: vozes do navegador parecidas com o personagem, até a entrega 05 definir as vozes da Azure. */
export const PERFIS_DE_VOZ: Record<string, PerfilDeVoz> = {
  lia: { preferencias: ['ava', 'emma', 'aria'], feminina: true },
  oliver: { preferencias: ['andrew', 'brian', 'christopher'], feminina: false },
  grace: { preferencias: ['michelle', 'jenny', 'sonia', 'libby'], feminina: true },
  theo: { preferencias: ['ana'], feminina: false },
  priya: { preferencias: ['jenny', 'aria', 'michelle'], feminina: true },
  marcus: { preferencias: ['guy', 'christopher', 'eric', 'roger'], feminina: false },
};

const NOMES_FEMININOS = /aria|jenny|ava|emma|michelle|samantha|zira|sonia|libby|female/i;
const NOMES_MASCULINOS = /guy|andrew|brian|christopher|eric|roger|david|mark|ryan|thomas|william|daniel|\bmale\b/i;

export function escolherVoz<T extends VozDisponivel>(vozes: T[], perfil: PerfilDeVoz): T | null {
  const emIngles = vozes.filter(voz => /^en/i.test(voz.lang));
  const naturais = emIngles.filter(voz => /natural|neural/i.test(voz.name));
  const genero = perfil.feminina ? NOMES_FEMININOS : NOMES_MASCULINOS;
  const pelaPreferencia = (lista: T[]) => {
    for (const nome of perfil.preferencias) {
      const voz = lista.find(candidata => candidata.name.toLowerCase().includes(nome));
      if (voz) return voz;
    }
    return undefined;
  };
  return pelaPreferencia(naturais)
    ?? naturais.find(voz => genero.test(voz.name))
    ?? pelaPreferencia(emIngles)
    ?? emIngles.find(voz => genero.test(voz.name))
    ?? emIngles.find(voz => voz.lang === 'en-US')
    ?? emIngles[0]
    ?? null;
}

export interface PalavraPlanejada {
  palavra: string;
  /** Posição da palavra no texto, no mesmo formato do `charIndex` da Web Speech API. */
  posicao: number;
  /** Segundos desde o começo da fala. */
  inicio: number;
}

/** Quando cada palavra começa, estimado pelo número de letras; usado quando o navegador não informa os limites das palavras. */
export function planejarPalavras(texto: string, lento: boolean): { palavras: PalavraPlanejada[]; duracao: number } {
  const porLetra = lento ? SEGUNDOS_POR_LETRA_LENTO : SEGUNDOS_POR_LETRA;
  const pausaCurta = lento ? 0.12 : 0.07;
  const pausaLonga = lento ? 0.35 : 0.25;
  const palavras: PalavraPlanejada[] = [];
  let tempo = 0;
  for (const encontrada of texto.matchAll(/\S+/g)) {
    const palavra = encontrada[0];
    palavras.push({ palavra, posicao: encontrada.index ?? 0, inicio: tempo });
    tempo += palavra.replace(/[^a-z]/gi, '').length * porLetra + (/[,.!?]$/.test(palavra) ? pausaLonga : pausaCurta);
  }
  return { palavras, duracao: tempo };
}
```

- [ ] **Passo 4: Rodar e ver passar**

Rodar: `npm test --prefix web` → todos passando.

- [ ] **Passo 5: Criar `fala.ts` (Narrador)**

```ts
import type { Personagem } from '../personagens/personagem';
import { escolherVoz, PERFIS_DE_VOZ, planejarPalavras, SEGUNDOS_POR_LETRA, SEGUNDOS_POR_LETRA_LENTO, type PerfilDeVoz, type PalavraPlanejada } from './voz';

export interface OpcoesDaFala {
  lento: boolean;
  /** Recebe a posição da palavra sendo dita no texto, ou -1 quando a fala acaba. */
  aoMudarDePalavra?: (posicao: number) => void;
}

const PERFIL_PADRAO: PerfilDeVoz = { preferencias: [], feminina: true };

/** Faz um personagem falar com a voz do navegador, mexendo a boca. Uma fala por vez: uma nova interrompe a anterior. */
export class Narrador {
  private vozes: SpeechSynthesisVoice[] = [];
  private idDaFala = 0;
  private encerrarAtual?: () => void;
  private readonly temSintese = typeof window !== 'undefined' && 'speechSynthesis' in window;

  constructor() {
    if (!this.temSintese) return;
    const carregar = () => { this.vozes = speechSynthesis.getVoices(); };
    carregar();
    speechSynthesis.addEventListener('voiceschanged', carregar);
  }

  interromper(): void {
    this.idDaFala++;
    if (this.temSintese) speechSynthesis.cancel();
    this.encerrarAtual?.();
    this.encerrarAtual = undefined;
  }

  falar(personagem: Personagem, texto: string, opcoes: OpcoesDaFala): Promise<void> {
    this.interromper();
    const id = this.idDaFala;
    const plano = planejarPalavras(texto, opcoes.lento);
    const segundosPorLetra = opcoes.lento ? SEGUNDOS_POR_LETRA_LENTO : SEGUNDOS_POR_LETRA;

    return new Promise(resolver => {
      const temporizadores: ReturnType<typeof setTimeout>[] = [];
      let terminou = false;
      let recebeuLimites = false;
      let comecou = false;
      let simulando = false;

      const encerrar = () => {
        if (terminou) return;
        terminou = true;
        temporizadores.forEach(clearTimeout);
        personagem.pararDeFalar();
        opcoes.aoMudarDePalavra?.(-1);
        resolver();
      };
      this.encerrarAtual = encerrar;

      const animar = (palavra: PalavraPlanejada) => {
        opcoes.aoMudarDePalavra?.(palavra.posicao);
        personagem.animarPalavra(palavra.palavra, segundosPorLetra);
      };

      // Sem os limites de palavra do navegador, a boca segue o tempo estimado.
      const simular = (encerrarNoFim: boolean) => {
        if (simulando) return;
        simulando = true;
        for (const palavra of plano.palavras) {
          temporizadores.push(setTimeout(() => { if (!recebeuLimites) animar(palavra); }, palavra.inicio * 1000));
        }
        if (encerrarNoFim) temporizadores.push(setTimeout(encerrar, plano.duracao * 1000 + 150));
      };

      personagem.comecarAFalar();
      const voz = escolherVoz(this.vozes, PERFIS_DE_VOZ[personagem.ficha.codigo] ?? PERFIL_PADRAO);
      if (!this.temSintese || !voz) {
        simular(true);
        return;
      }

      const enunciado = new SpeechSynthesisUtterance(texto);
      enunciado.voice = voz;
      enunciado.lang = voz.lang;
      enunciado.rate = opcoes.lento ? 0.7 : 1;
      enunciado.onstart = () => {
        if (id !== this.idDaFala) return;
        comecou = true;
        temporizadores.push(setTimeout(() => { if (!recebeuLimites) simular(false); }, 250));
      };
      enunciado.onboundary = evento => {
        if (id !== this.idDaFala || (evento.name && evento.name !== 'word')) return;
        recebeuLimites = true;
        const palavra = plano.palavras.find(p => evento.charIndex >= p.posicao && evento.charIndex < p.posicao + p.palavra.length)
          ?? plano.palavras.find(p => p.posicao >= evento.charIndex);
        if (palavra) animar(palavra);
      };
      enunciado.onend = () => { if (id === this.idDaFala) encerrar(); };
      enunciado.onerror = () => { if (id === this.idDaFala) encerrar(); };
      speechSynthesis.speak(enunciado);
      temporizadores.push(setTimeout(() => { if (!comecou && id === this.idDaFala) simular(true); }, 1500));
    });
  }
}
```

- [ ] **Passo 6: Criar `sons.ts`**

```ts
let contexto: AudioContext | null = null;

function tocarNotas(frequencias: number[], forma: OscillatorType, duracao: number, volume: number): void {
  try {
    contexto ??= new AudioContext();
    frequencias.forEach((frequencia, indice) => {
      const oscilador = contexto!.createOscillator();
      const ganho = contexto!.createGain();
      const inicio = contexto!.currentTime + indice * 0.09;
      oscilador.type = forma;
      oscilador.frequency.value = frequencia;
      ganho.gain.setValueAtTime(0.0001, inicio);
      ganho.gain.exponentialRampToValueAtTime(volume, inicio + 0.02);
      ganho.gain.exponentialRampToValueAtTime(0.0001, inicio + duracao);
      oscilador.connect(ganho).connect(contexto!.destination);
      oscilador.start(inicio);
      oscilador.stop(inicio + duracao + 0.05);
    });
  } catch {
    // Sem áudio disponível (ex.: navegador bloqueou): o feedback visual basta.
  }
}

export function tocarSomDeAcerto(): void {
  tocarNotas([660, 880, 1320], 'sine', 0.28, 0.16);
}

export function tocarSomDeErro(): void {
  tocarNotas([220, 175], 'triangle', 0.22, 0.18);
}
```

- [ ] **Passo 7: Checar e commitar**

Rodar: `npm run build --prefix web` → sem erros; `npm test --prefix web` → todos passando.

```powershell
git add web/src/historia/voz.ts web/src/historia/voz.test.ts web/src/historia/fala.ts web/src/historia/sons.ts
git commit -m "Adiciona a voz provisória do navegador com lip sync e os sons de feedback"
```

---

### Tarefa 8: Palco (TDD)

**Arquivos:**
- Criar: `web/src/historia/cenarios.ts`, `web/src/historia/palco.ts`
- Teste: `web/src/historia/palco.test.ts`

O protagonista fica à esquerda e gesticula com o braço direito (na direção dos outros); os demais ficam à direita e gesticulam com o esquerdo. Cada personagem recebe um prefixo próprio (`palco-<codigo>`) para os ids do SVG, e o `<svg>` entra na página **antes** de o `Personagem` ser criado (os pontos de giro dependem do tamanho visível).

- [ ] **Passo 1: Criar `cenarios.ts`**

```ts
/** Elementos fixos do cenário de cada tema (marcação estática). Os demais temas ganham cenário na entrega 08. */
export const CENARIOS: Record<string, string> = {
  cafe: `
    <div class="cenario-janela"></div>
    <div class="cenario-quadro"><b>MAPLE CAFÉ</b>cinnamon latte $4<br>black coffee $3<br>lemon tea $3</div>
    <div class="cenario-balcao"></div>`,
};
```

- [ ] **Passo 2: Escrever o teste que falha — `palco.test.ts`**

```ts
// @vitest-environment happy-dom
import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('gsap', () => {
  const criarAnimacao = () => {
    const animacao: Record<string, unknown> = { kill: vi.fn() };
    animacao.to = vi.fn(() => animacao);
    animacao.call = vi.fn(() => animacao);
    return animacao;
  };
  return { gsap: { set: vi.fn(), to: vi.fn(criarAnimacao), fromTo: vi.fn(criarAnimacao), timeline: vi.fn(criarAnimacao), killTweensOf: vi.fn() } };
});

import { Palco } from './palco';

const participantes = [
  { codigo: 'marcus', nome: 'Marcus', protagonista: false },
  { codigo: 'lia', nome: 'Lia', protagonista: true },
];

function criarRaiz(): HTMLElement {
  const raiz = document.createElement('section');
  document.body.append(raiz);
  return raiz;
}

describe('Palco', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    document.body.innerHTML = '';
  });

  it('põe o protagonista à esquerda e os demais à direita', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'cafe');

    const atores = [...raiz.querySelectorAll<HTMLElement>('.ator')];
    expect(atores.map(ator => ator.dataset.personagem)).toEqual(['lia', 'marcus']);
    expect(atores[0].classList.contains('ator-esquerda')).toBe(true);
    expect(atores[1].classList.contains('ator-direita')).toBe(true);
    expect(atores[0].querySelector('.ator-nome')?.textContent).toBe('Lia');
  });

  it('usa um prefixo próprio por personagem nos ids do SVG', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'cafe');

    expect(raiz.querySelector('#palco-lia-recorte-olho-esquerdo')).not.toBeNull();
    expect(raiz.querySelector('#palco-marcus-recorte-olho-esquerdo')).not.toBeNull();
  });

  it('monta o cenário do tema e configura os gestos pelo lado', () => {
    const raiz = criarRaiz();

    const palco = new Palco(raiz, participantes, 'cafe');

    expect(raiz.classList.contains('palco-cafe')).toBe(true);
    expect(raiz.querySelector('.cenario-balcao')).not.toBeNull();
    expect(palco.protagonista.bracoQueGesticula).toBe('direito');
    expect(palco.personagem('marcus').bracoQueGesticula).toBe('esquerdo');
  });

  it('marca só quem está falando', () => {
    const raiz = criarRaiz();
    const palco = new Palco(raiz, participantes, 'cafe');

    palco.marcarFalante('marcus');
    expect([...raiz.querySelectorAll('.ator.falando')].map(ator => (ator as HTMLElement).dataset.personagem)).toEqual(['marcus']);

    palco.marcarFalante(null);
    expect(raiz.querySelectorAll('.ator.falando')).toHaveLength(0);
  });

  it('recusa personagem sem ficha e personagem fora do palco', () => {
    expect(() => new Palco(criarRaiz(), [{ codigo: 'ninguem', nome: 'X', protagonista: true }], 'cafe')).toThrow('não tem ficha');
    expect(() => new Palco(criarRaiz(), participantes, 'cafe').personagem('grace')).toThrow('não está no palco');
  });

  it('limpa tudo ao ser destruído', () => {
    const raiz = criarRaiz();
    const palco = new Palco(raiz, participantes, 'cafe');

    palco.destruir();

    expect(raiz.innerHTML).toBe('');
  });
});
```

- [ ] **Passo 3: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./palco`.

- [ ] **Passo 4: Implementar `palco.ts`**

```ts
import type { PersonagemDaHistoria } from '../api/tipos';
import { obterFicha } from '../personagens/fichas';
import { Personagem } from '../personagens/personagem';
import { CENARIOS } from './cenarios';

const ESPACO_SVG = 'http://www.w3.org/2000/svg';
/** Recorte do personagem no palco: da cabeça à cintura. */
const RECORTE_DO_PALCO = '20 40 320 345';

interface Ator {
  personagem: Personagem;
  elemento: HTMLElement;
}

/** Os personagens de uma história lado a lado sobre o cenário do tema. */
export class Palco {
  private readonly raiz: HTMLElement;
  private readonly atores = new Map<string, Ator>();
  private readonly codigoDoProtagonista: string;

  constructor(raiz: HTMLElement, participantes: PersonagemDaHistoria[], codigoDoTema: string) {
    this.raiz = raiz;
    raiz.classList.add('palco', `palco-${codigoDoTema}`);
    raiz.innerHTML = CENARIOS[codigoDoTema] ?? '';

    const ordenados = [...participantes].sort((a, b) => Number(b.protagonista) - Number(a.protagonista));
    ordenados.forEach((participante, indice) => {
      const ficha = obterFicha(participante.codigo);
      if (!ficha) {
        throw new Error(`O personagem "${participante.codigo}" não tem ficha no kit.`);
      }
      const lado = indice === 0 ? 'esquerda' : 'direita';
      const elemento = document.createElement('div');
      elemento.className = `ator ator-${lado}`;
      elemento.dataset.personagem = participante.codigo;
      elemento.style.setProperty('--posicao', String(Math.max(0, indice - 1)));
      const nome = document.createElement('span');
      nome.className = 'ator-nome';
      nome.textContent = participante.nome;
      const svg = document.createElementNS(ESPACO_SVG, 'svg');
      svg.setAttribute('viewBox', RECORTE_DO_PALCO);
      svg.setAttribute('preserveAspectRatio', 'xMidYMax meet');
      svg.setAttribute('role', 'img');
      svg.setAttribute('aria-label', participante.nome);
      elemento.append(nome, svg);
      raiz.append(elemento);

      const personagem = new Personagem(svg, ficha, `palco-${participante.codigo}`);
      personagem.bracoQueGesticula = lado === 'esquerda' ? 'direito' : 'esquerdo';
      personagem.definirOlharPadrao(lado === 'esquerda' ? [3, 0] : [-3, 0]);
      this.atores.set(participante.codigo, { personagem, elemento });
    });
    this.codigoDoProtagonista = ordenados[0]?.codigo ?? '';
  }

  get protagonista(): Personagem {
    return this.personagem(this.codigoDoProtagonista);
  }

  personagem(codigo: string): Personagem {
    const ator = this.atores.get(codigo);
    if (!ator) {
      throw new Error(`O personagem "${codigo}" não está no palco.`);
    }
    return ator.personagem;
  }

  marcarFalante(codigo: string | null): void {
    for (const [codigoDoAtor, ator] of this.atores) {
      ator.elemento.classList.toggle('falando', codigoDoAtor === codigo);
    }
  }

  destruir(): void {
    for (const ator of this.atores.values()) {
      ator.personagem.destruir();
    }
    this.atores.clear();
    this.raiz.innerHTML = '';
  }
}
```

- [ ] **Passo 5: Rodar e ver passar; commit**

Rodar: `npm test --prefix web` → todos passando; `npm run build --prefix web` → sem erros.

```powershell
git add web/src/historia/cenarios.ts web/src/historia/palco.ts web/src/historia/palco.test.ts
git commit -m "Adiciona o palco com os personagens da história lado a lado"
```

---

### Tarefa 9: Elementos da tela (TDD)

**Arquivos:**
- Criar: `web/src/historia/elementos.ts`
- Teste: `web/src/historia/elementos.test.ts`

Funções que montam os pedaços do histórico (abertura, narração, fala, interação, resumo). Todo texto vindo da história entra por `textContent`, nunca por `innerHTML`.

- [ ] **Passo 1: Escrever o teste que falha — `elementos.test.ts`**

```ts
// @vitest-environment happy-dom
import { describe, expect, it, vi } from 'vitest';
import type { Fala } from '../api/tipos';
import { montarFala, montarInteracao, montarNarracao, montarResumo } from './elementos';
import type { Interacao } from './motor';

const fala: Fala = { falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Try our', pt: 'Experimente o nosso' }, { en: '<b>latte</b>', pt: 'latte' }] };

const compreensao: Interacao = { tipo: 'compreensao', termo: 't', pergunta: 'Por quê?', opcoes: ['A', 'B', 'C'], correta: 1 };
const completar: Interacao = {
  tipo: 'completar', termo: 'here you are', pergunta: 'Complete:', textoAntes: 'Here you', textoDepois: '.',
  respostas: ['are'], dica: 'Aqui está.', falaSeguinte: fala,
};

describe('montarFala', () => {
  it('mostra o nome e um trecho por tradução, sem interpretar HTML', () => {
    const { elemento } = montarFala(fala, 'Marcus', 'direita');

    expect(elemento.classList.contains('fala-direita')).toBe(true);
    expect(elemento.querySelector('.fala-nome')?.textContent).toBe('Marcus');
    const trechos = [...elemento.querySelectorAll<HTMLElement>('.trecho')];
    expect(trechos.map(trecho => trecho.dataset.traducao)).toEqual(['Experimente o nosso', 'latte']);
    expect(trechos[1].textContent).toBe('<b>latte</b>');
    expect(elemento.querySelector('b')).toBeNull();
  });

  it('marca o trecho que está sendo dito', () => {
    const montada = montarFala(fala, 'Marcus', 'direita');

    montada.marcarPalavraDita(8);
    expect([...montada.elemento.querySelectorAll('.trecho.dito')].map(t => t.textContent)).toEqual(['<b>latte</b>']);

    montada.marcarPalavraDita(-1);
    expect(montada.elemento.querySelectorAll('.trecho.dito')).toHaveLength(0);
  });
});

describe('montarNarracao', () => {
  it('mostra o texto da narração', () => {
    expect(montarNarracao('A Lia entra.').textContent).toBe('A Lia entra.');
  });
});

describe('montarInteracao', () => {
  it('só tem resposta depois de escolher uma opção', () => {
    const aoMudar = vi.fn();
    const montada = montarInteracao(compreensao, aoMudar);

    expect(montada.elemento.querySelector('.interacao-tipo')?.textContent).toBe('Compreensão');
    expect(montada.obterResposta()).toBeNull();

    montada.elemento.querySelectorAll<HTMLButtonElement>('.opcao')[2].click();

    expect(aoMudar).toHaveBeenCalled();
    expect(montada.obterResposta()).toEqual({ tipo: 'opcao', indice: 2 });
  });

  it('marca a certa e a escolhida errada, e trava as opções', () => {
    const montada = montarInteracao(compreensao, () => {});
    const opcoes = montada.elemento.querySelectorAll<HTMLButtonElement>('.opcao');
    opcoes[0].click();

    montada.mostrarResultado({ correta: false, respostaCerta: 'B' }, { tipo: 'opcao', indice: 0 });

    expect(opcoes[1].classList.contains('certa')).toBe(true);
    expect(opcoes[0].classList.contains('errada')).toBe(true);
    expect([...opcoes].every(opcao => opcao.disabled)).toBe(true);
  });

  it('no completar a resposta é o texto digitado e o erro mostra a palavra certa', () => {
    const montada = montarInteracao(completar, () => {});
    const campo = montada.elemento.querySelector<HTMLInputElement>('input')!;

    expect(montada.obterResposta()).toBeNull();
    campo.value = ' is ';
    campo.dispatchEvent(new Event('input'));
    expect(montada.obterResposta()).toEqual({ tipo: 'texto', valor: 'is' });

    montada.mostrarResultado({ correta: false, respostaCerta: 'Here you are.' }, { tipo: 'texto', valor: 'is' });
    expect(campo.value).toBe('are');
    expect(campo.classList.contains('errada')).toBe(true);
    expect(campo.disabled).toBe(true);
  });

  it('a escuta tem botão para ouvir de novo', () => {
    const ouvir = vi.fn();
    const escuta: Interacao = { tipo: 'escuta', termo: 'l', falante: 'marcus', audio: 'latte', pergunta: 'Ouça', opcoes: ['latte', 'tea'], correta: 0 };

    montarInteracao(escuta, () => {}, ouvir).elemento.querySelector<HTMLButtonElement>('.botao-escutar')!.click();

    expect(ouvir).toHaveBeenCalled();
  });
});

describe('montarResumo', () => {
  it('mostra os acertos e os termos que vão voltar', () => {
    const resumo = montarResumo(3, 4, ['recommend']);

    expect(resumo.textContent).toContain('3/4');
    expect(resumo.textContent).toContain('recommend');
  });

  it('sem erros, diz que não há nada para revisar', () => {
    expect(montarResumo(4, 4, []).textContent).toContain('nada para revisar');
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./elementos`.

- [ ] **Passo 3: Implementar `elementos.ts`**

```ts
import type { Fala } from '../api/tipos';
import type { Interacao, RespostaDoAluno, ResultadoDaResposta } from './motor';

export type LadoDaFala = 'esquerda' | 'direita';

const ICONE_DE_SOM = '<svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M3 9v6h4l5 5V4L7 9H3zm13.5 3a4.5 4.5 0 0 0-2.5-4v8a4.5 4.5 0 0 0 2.5-4zM14 3.2v2.1a7 7 0 0 1 0 13.4v2.1a9 9 0 0 0 0-17.6z"/></svg>';

const ROTULOS_DAS_INTERACOES: Record<Interacao['tipo'], string> = {
  compreensao: 'Compreensão',
  suaVez: 'Sua vez',
  escuta: 'Escuta',
  completar: 'Complete',
};

function criar<K extends keyof HTMLElementTagNameMap>(tag: K, classe: string, texto?: string): HTMLElementTagNameMap[K] {
  const elemento = document.createElement(tag);
  elemento.className = classe;
  if (texto !== undefined) elemento.textContent = texto;
  return elemento;
}

export function montarAbertura(tituloPt: string, nomeDoTema: string): HTMLElement {
  const abertura = criar('section', 'abertura');
  abertura.append(
    criar('span', 'abertura-rotulo', `Maple Street · ${nomeDoTema}`),
    criar('h1', '', tituloPt),
    criar('p', '', 'Toque nas palavras sublinhadas para ver a tradução e no botão roxo para ouvir de novo.'),
  );
  return abertura;
}

export function montarNarracao(texto: string): HTMLElement {
  return criar('p', 'narracao', texto);
}

export interface FalaMontada {
  elemento: HTMLElement;
  botaoOuvir: HTMLButtonElement;
  /** Destaca o trecho que contém a posição (no texto da fala); -1 limpa o destaque. */
  marcarPalavraDita(posicao: number): void;
}

export function montarFala(fala: Fala, nomeDoFalante: string, lado: LadoDaFala): FalaMontada {
  const elemento = criar('div', `fala fala-${lado}`);
  const balao = criar('div', 'fala-balao');
  const texto = criar('p', '');
  const intervalos: { trecho: HTMLElement; inicio: number; fim: number }[] = [];
  let posicao = 0;
  fala.trechos.forEach((trecho, indice) => {
    if (indice > 0) {
      texto.append(' ');
      posicao += 1;
    }
    const elementoDoTrecho = criar('span', 'trecho', trecho.en);
    elementoDoTrecho.dataset.traducao = trecho.pt;
    elementoDoTrecho.tabIndex = 0;
    texto.append(elementoDoTrecho);
    intervalos.push({ trecho: elementoDoTrecho, inicio: posicao, fim: posicao + trecho.en.length });
    posicao += trecho.en.length;
  });
  const botaoOuvir = criar('button', 'botao-ouvir');
  botaoOuvir.type = 'button';
  botaoOuvir.setAttribute('aria-label', 'Ouvir de novo');
  botaoOuvir.innerHTML = ICONE_DE_SOM;
  balao.append(texto, botaoOuvir);
  elemento.append(criar('span', 'fala-nome', nomeDoFalante), balao);
  return {
    elemento,
    botaoOuvir,
    marcarPalavraDita: alvo => intervalos.forEach(({ trecho, inicio, fim }) => trecho.classList.toggle('dito', alvo >= inicio && alvo < fim)),
  };
}

export interface InteracaoMontada {
  elemento: HTMLElement;
  obterResposta(): RespostaDoAluno | null;
  mostrarResultado(resultado: ResultadoDaResposta, resposta: RespostaDoAluno): void;
  focar(): void;
}

export function montarInteracao(interacao: Interacao, aoMudarResposta: () => void, aoPedirAudio?: () => void): InteracaoMontada {
  const elemento = criar('section', 'interacao');
  elemento.append(criar('span', 'interacao-tipo', ROTULOS_DAS_INTERACOES[interacao.tipo]), criar('h3', '', interacao.pergunta));

  if (interacao.tipo === 'escuta' && aoPedirAudio) {
    const botao = criar('button', 'botao-escutar');
    botao.type = 'button';
    botao.innerHTML = `${ICONE_DE_SOM} Ouvir`;
    botao.addEventListener('click', aoPedirAudio);
    const linha = criar('div', 'escuta');
    linha.append(botao);
    elemento.append(linha);
  }

  if (interacao.tipo === 'completar') {
    const lacuna = criar('p', 'lacuna');
    const campo = criar('input', '');
    campo.type = 'text';
    campo.autocomplete = 'off';
    campo.spellcheck = false;
    campo.setAttribute('autocapitalize', 'none');
    campo.setAttribute('aria-label', 'Palavra que falta');
    campo.addEventListener('input', aoMudarResposta);
    lacuna.append(`${interacao.textoAntes} `, campo, interacao.textoDepois);
    elemento.append(lacuna, criar('span', 'dica', interacao.dica));
    return {
      elemento,
      obterResposta: () => (campo.value.trim() ? { tipo: 'texto', valor: campo.value.trim() } : null),
      mostrarResultado: resultado => {
        campo.disabled = true;
        campo.classList.add(resultado.correta ? 'certa' : 'errada');
        if (!resultado.correta) campo.value = interacao.respostas[0];
      },
      focar: () => campo.focus({ preventScroll: true }),
    };
  }

  const opcoes = criar('div', `opcoes${interacao.opcoes.length === 3 ? ' opcoes-tres' : ''}`);
  let escolhida = -1;
  const botoes = interacao.opcoes.map((texto, indice) => {
    const botao = criar('button', 'opcao', texto);
    botao.type = 'button';
    botao.addEventListener('click', () => {
      escolhida = indice;
      botoes.forEach((outro, posicao) => outro.classList.toggle('selecionada', posicao === indice));
      aoMudarResposta();
    });
    return botao;
  });
  opcoes.append(...botoes);
  elemento.append(opcoes);
  return {
    elemento,
    obterResposta: () => (escolhida >= 0 ? { tipo: 'opcao', indice: escolhida } : null),
    mostrarResultado: resultado => {
      botoes.forEach((botao, indice) => {
        botao.disabled = true;
        botao.classList.remove('selecionada');
        if (indice === interacao.correta) botao.classList.add('certa');
        else if (indice === escolhida && !resultado.correta) botao.classList.add('errada');
      });
    },
    focar: () => botoes[0]?.focus({ preventScroll: true }),
  };
}

export function montarResumo(acertos: number, total: number, termosErrados: string[]): HTMLElement {
  const resumo = criar('section', 'resumo');
  const numero = criar('div', 'numero');
  numero.append(criar('b', '', `${acertos}/${total}`), criar('span', '', 'Acertos'));
  const numeros = criar('div', 'numeros');
  numeros.append(numero);
  const revisao = termosErrados.length > 0
    ? criar('p', 'resumo-texto', `Vão voltar nas próximas histórias: ${termosErrados.join(', ')}`)
    : criar('p', 'resumo-texto', 'Nenhum erro: nada para revisar desta vez.');
  resumo.append(criar('h2', '', 'História concluída!'), numeros, revisao);
  return resumo;
}
```

- [ ] **Passo 4: Rodar e ver passar; commit**

Rodar: `npm test --prefix web` → todos passando; `npm run build --prefix web` → sem erros.

```powershell
git add web/src/historia/elementos.ts web/src/historia/elementos.test.ts
git commit -m "Adiciona os elementos da tela da história"
```

---

### Tarefa 10: Tela da história, página e estilos

**Arquivos:**
- Criar: `web/src/historia/tela.ts`, `web/src/historia/historia.css`, `web/src/historia.ts`, `web/historia.html`
- Modificar: `web/vite.config.ts`

A tela orquestra: motor (o que vem a seguir), palco (quem está em cena), narrador (voz e boca) e elementos (histórico). O layout e o visual são os do protótipo validado (`prototipos/historia-cafe.html`), com as classes renomeadas para português.

- [ ] **Passo 1: Criar `tela.ts`**

```ts
import type { Emocao, Fala, Historia } from '../api/tipos';
import { montarAbertura, montarFala, montarInteracao, montarNarracao, montarResumo, type InteracaoMontada, type LadoDaFala } from './elementos';
import { Narrador } from './fala';
import { ehInteracao, MotorDaHistoria, textoDaFala, type Interacao } from './motor';
import { Palco } from './palco';
import { tocarSomDeAcerto, tocarSomDeErro } from './sons';

type EstadoDoRodape = 'neutro' | 'acertou' | 'errou';

const ICONE_DE_SAIR = '<svg width="20" height="20" viewBox="0 0 20 20" aria-hidden="true"><path d="M4 4 L16 16 M16 4 L4 16" stroke="currentColor" stroke-width="3" stroke-linecap="round"/></svg>';

/** A tela de uma história: palco, histórico de falas e rodapé, conduzidos pelo motor. */
export class TelaDaHistoria {
  private readonly historia: Historia;
  private readonly motor: MotorDaHistoria;
  private readonly narrador = new Narrador();
  private readonly palco: Palco;
  private readonly historico: HTMLElement;
  private readonly rodape: HTMLElement;
  private readonly mensagem: HTMLElement;
  private readonly botaoPrincipal: HTMLButtonElement;
  private readonly barraDeProgresso: HTMLElement;
  private readonly progresso: HTMLElement;
  private readonly traducao: HTMLElement;
  private lento = false;
  private aoClicarNoPrincipal: () => void = () => {};
  private falaAtual?: HTMLElement;

  constructor(raiz: HTMLElement, historia: Historia) {
    this.historia = historia;
    this.motor = new MotorDaHistoria(historia.conteudo);
    raiz.classList.add('tela-historia');
    raiz.innerHTML = `
      <header class="barra-superior">
        <a class="botao-sair" href="/" aria-label="Sair da história">${ICONE_DE_SAIR}</a>
        <div class="progresso" role="progressbar" aria-label="Progresso da história" aria-valuemin="0" aria-valuemax="100" aria-valuenow="0"><i></i></div>
        <button type="button" class="botao-devagar" aria-pressed="false">Devagar</button>
      </header>
      <section class="palco" aria-label="Cena"></section>
      <main class="historico" aria-live="polite"></main>
      <footer class="rodape">
        <div class="rodape-mensagem"></div>
        <button type="button" class="botao-principal">Começar</button>
      </footer>
      <div class="traducao" role="tooltip"></div>`;

    this.historico = raiz.querySelector('.historico')!;
    this.rodape = raiz.querySelector('.rodape')!;
    this.mensagem = raiz.querySelector('.rodape-mensagem')!;
    this.botaoPrincipal = raiz.querySelector('.botao-principal')!;
    this.progresso = raiz.querySelector('.progresso')!;
    this.barraDeProgresso = this.progresso.querySelector('i')!;
    this.traducao = raiz.querySelector('.traducao')!;
    this.palco = new Palco(raiz.querySelector('.palco')!, historia.personagens, historia.tema.codigo);

    this.botaoPrincipal.addEventListener('click', () => { if (!this.botaoPrincipal.disabled) this.aoClicarNoPrincipal(); });
    const botaoDevagar = raiz.querySelector<HTMLButtonElement>('.botao-devagar')!;
    botaoDevagar.addEventListener('click', () => {
      this.lento = !this.lento;
      botaoDevagar.setAttribute('aria-pressed', String(this.lento));
    });
    document.addEventListener('keydown', evento => {
      const alvo = document.activeElement?.tagName;
      if (evento.key === 'Enter' && alvo !== 'INPUT' && alvo !== 'BUTTON' && !this.botaoPrincipal.disabled) this.botaoPrincipal.click();
    });
    this.ligarTraducao();
  }

  iniciar(): void {
    this.historico.append(montarAbertura(this.historia.conteudo.tituloPt, this.historia.tema.nome));
    this.definirRodape('neutro', 'Começar', true);
    this.aoClicarNoPrincipal = () => this.proximo();
    this.atualizarProgresso();
  }

  private proximo(): void {
    const passo = this.motor.avancar();
    this.atualizarProgresso();
    if (!passo) {
      this.finalizar();
      return;
    }
    if (passo.tipo === 'narracao') {
      this.adicionar(montarNarracao(passo.texto));
      this.definirRodape('neutro', 'Continuar', true);
      this.aoClicarNoPrincipal = () => this.proximo();
    } else if (passo.tipo === 'fala') {
      this.definirRodape('neutro', 'Continuar', false);
      this.aoClicarNoPrincipal = () => this.proximo();
      void this.encenar(passo).then(() => {
        if (this.motor.passoAtual === passo) this.botaoPrincipal.disabled = false;
      });
    } else if (ehInteracao(passo)) {
      this.mostrarInteracao(passo);
    }
  }

  /** Mostra a fala no histórico e a faz ser dita no palco. O botão de ouvir repete a fala. */
  private encenar(fala: Fala): Promise<void> {
    const participante = this.historia.personagens.find(p => p.codigo === fala.falante);
    const lado: LadoDaFala = participante?.protagonista ? 'esquerda' : 'direita';
    const montada = montarFala(fala, participante?.nome ?? fala.falante, lado);
    const dizer = () => this.falar(fala.falante, textoDaFala(fala), fala.emocao, montada.marcarPalavraDita);
    montada.botaoOuvir.addEventListener('click', () => void dizer());
    this.falaAtual?.classList.remove('fala-atual');
    montada.elemento.classList.add('fala-atual');
    this.falaAtual = montada.elemento;
    this.adicionar(montada.elemento);
    return dizer();
  }

  private async falar(codigo: string, texto: string, emocao?: Emocao, aoMudarDePalavra?: (posicao: number) => void): Promise<void> {
    const personagem = this.palco.personagem(codigo);
    if (emocao) personagem.definirExpressao(emocao);
    this.palco.marcarFalante(codigo);
    try {
      await this.narrador.falar(personagem, texto, { lento: this.lento, aoMudarDePalavra });
    } finally {
      this.palco.marcarFalante(null);
    }
  }

  private mostrarInteracao(interacao: Interacao): void {
    this.definirRodape('neutro', 'Verificar', false);
    const ouvir = interacao.tipo === 'escuta' ? () => void this.falar(interacao.falante, interacao.audio) : undefined;
    const montada: InteracaoMontada = montarInteracao(
      interacao,
      () => { this.botaoPrincipal.disabled = montada.obterResposta() === null; },
      ouvir,
    );
    this.adicionar(montada.elemento);
    montada.focar();
    if (ouvir) setTimeout(ouvir, 300);
    this.aoClicarNoPrincipal = () => this.verificar(interacao, montada);
  }

  private verificar(interacao: Interacao, montada: InteracaoMontada): void {
    const resposta = montada.obterResposta();
    if (!resposta) return;
    const resultado = this.motor.responder(resposta);
    montada.mostrarResultado(resultado, resposta);
    if (resultado.correta) {
      this.palco.protagonista.comemorar();
      tocarSomDeAcerto();
    } else {
      this.palco.protagonista.lamentar();
      tocarSomDeErro();
    }
    this.definirRodape(
      resultado.correta ? 'acertou' : 'errou',
      'Continuar',
      !resultado.falaSeguinte,
      resultado.correta ? 'Muito bem!' : `Resposta certa: ${resultado.respostaCerta}`,
    );
    this.aoClicarNoPrincipal = () => this.proximo();
    const seguinte = resultado.falaSeguinte;
    if (seguinte) {
      setTimeout(() => {
        void this.encenar(seguinte).then(() => {
          if (this.motor.passoAtual === interacao) this.botaoPrincipal.disabled = false;
        });
      }, 700);
    }
  }

  private finalizar(): void {
    this.adicionar(montarResumo(this.motor.acertos, this.motor.totalDeInteracoes, this.motor.termosErrados));
    this.palco.protagonista.comemorar();
    this.definirRodape('acertou', 'Voltar ao início', true, 'História concluída!');
    this.aoClicarNoPrincipal = () => { window.location.href = '/'; };
  }

  private definirRodape(estado: EstadoDoRodape, rotulo: string, habilitado: boolean, mensagem = ''): void {
    this.rodape.className = estado === 'neutro' ? 'rodape' : `rodape rodape-${estado}`;
    this.botaoPrincipal.textContent = rotulo;
    this.botaoPrincipal.disabled = !habilitado;
    this.mensagem.textContent = mensagem;
  }

  private adicionar(elemento: HTMLElement): void {
    this.historico.append(elemento);
    requestAnimationFrame(() => { this.historico.scrollTop = this.historico.scrollHeight; });
  }

  private atualizarProgresso(): void {
    const porcentagem = Math.round(this.motor.progresso * 100);
    this.barraDeProgresso.style.width = `${porcentagem}%`;
    this.progresso.setAttribute('aria-valuenow', String(porcentagem));
  }

  /** Tradução do trecho ao passar o mouse (desktop) ou tocar (celular). */
  private ligarTraducao(): void {
    const mostrar = (trecho: HTMLElement) => {
      const area = trecho.getBoundingClientRect();
      this.traducao.textContent = trecho.dataset.traducao ?? '';
      this.traducao.style.left = `${Math.min(window.innerWidth - 80, Math.max(80, area.left + area.width / 2))}px`;
      this.traducao.style.top = `${area.top}px`;
      this.traducao.classList.add('visivel');
    };
    const esconder = () => this.traducao.classList.remove('visivel');
    const trechoDoEvento = (evento: Event) => (evento.target as HTMLElement).closest<HTMLElement>('.trecho');
    this.historico.addEventListener('mouseover', evento => { const trecho = trechoDoEvento(evento); if (trecho) mostrar(trecho); });
    this.historico.addEventListener('mouseout', evento => { if (trechoDoEvento(evento)) esconder(); });
    this.historico.addEventListener('click', evento => { const trecho = trechoDoEvento(evento); if (trecho) mostrar(trecho); });
    this.historico.addEventListener('focusin', evento => { const trecho = trechoDoEvento(evento); if (trecho) mostrar(trecho); });
    this.historico.addEventListener('focusout', esconder);
    this.historico.addEventListener('scroll', esconder, { passive: true });
    document.addEventListener('pointerdown', evento => { if (!trechoDoEvento(evento)) esconder(); });
  }
}
```

- [ ] **Passo 2: Criar `historia.css`**

Portar o `<style>` de `prototipos/historia-cafe.html` para `web/src/historia/historia.css`, **com o mesmo visual**, aplicando estas regras:

1. **Renomear as classes** conforme a tabela:

| Protótipo | Novo |
|---|---|
| `.app` | `.tela-historia` |
| `.top` | `.barra-superior` |
| `.icon-btn` | `.botao-sair` |
| `.progress` (+ `i`) | `.progresso` (+ `i`) |
| `.slow` | `.botao-devagar` |
| `.stage` | `.palco` |
| `.stage .window` / `.menu` / `.counter` / `.chip` | `.cenario-janela` / `.cenario-quadro` / `.cenario-balcao` / (remover o selo) |
| `.actor`, `.actor.lia`, `.actor.marcus`, `.actor.talking` | `.ator`, `.ator-esquerda`, `.ator-direita`, `.ator.falando` |
| `.tag` | `.ator-nome` |
| `.feed` | `.historico` |
| `.narr` | `.narracao` |
| `.intro`, `.intro .kicker` | `.abertura`, `.abertura-rotulo` |
| `.msg`, `.msg.lia`, `.msg.marcus`, `.msg.now` | `.fala`, `.fala-esquerda`, `.fala-direita`, `.fala-atual` |
| `.who`, `.bub`, `.tok`, `.tok.active`, `.play` | `.fala-nome`, `.fala-balao`, `.trecho`, `.trecho.dito`, `.botao-ouvir` |
| `.task`, `.task .kind`, `.opts`, `.opts.three`, `.opt` (`.sel`, `.right`, `.wrong`) | `.interacao`, `.interacao-tipo`, `.opcoes`, `.opcoes-tres`, `.opcao` (`.selecionada`, `.certa`, `.errada`) |
| `.listen`, `.big-play`, `.fill` (+ `input.right/.wrong`), `.hint` | `.escuta`, `.botao-escutar`, `.lacuna` (+ `input.certa/.errada`), `.dica` |
| `.done`, `.stats`, `.stat`, `.review` | `.resumo`, `.numeros`, `.numero`, `.resumo-texto` |
| `.foot`, `.foot.ok`, `.foot.bad`, `.msgx`, `.primary` | `.rodape`, `.rodape-acertou`, `.rodape-errou`, `.rodape-mensagem`, `.botao-principal` |
| `#tip`, `#tip.show` | `.traducao`, `.traducao.visivel` |

2. **Variáveis CSS em português**: `--fundo-pagina`, `--fundo-tela`, `--tinta`, `--suave`, `--linha`, `--destaque`, `--destaque-escuro`, `--acerto`, `--acerto-escuro`, `--erro`, `--erro-escuro`, `--marca-texto`, `--nome-esquerda` (`#C99A2E`), `--nome-direita` (`#4F7E41`), com os mesmos valores do protótipo.
3. **Página inteira**: `html, body { height: 100%; }`; `.tela-historia` com `height: 100dvh` no celular e o cartão centralizado a partir de 720px, como no protótipo.
4. **Palco do café**: o gradiente de fundo fica em `.palco-cafe`; `.cenario-balcao` fica com `z-index: 2`, `.ator-esquerda` com `z-index: 3` e `.ator-direita` com `z-index: 1` (o balcão fica na frente do Marcus e atrás da Lia). Para mais de um personagem à direita: `.ator-direita { right: calc(6% + var(--posicao) * 30%); }`.
5. **SVG dos atores**: `.ator svg { width: 100%; height: 100%; overflow: visible; display: block; }` (pulo, confete e "?" saem da caixa).
6. **Celular**: manter as regras do protótipo para `max-width: 480px` (rodapé quebra linha) e respeitar `env(safe-area-inset-*)` na barra superior e no rodapé.
7. **Movimento reduzido**: `@media (prefers-reduced-motion: reduce) { .historico { scroll-behavior: auto; } }`.

- [ ] **Passo 3: Criar `web/src/historia.ts` e `web/historia.html`**

`web/src/historia.ts`:

```ts
import './estilos.css';
import './historia/historia.css';
import { obterProximaHistoria } from './api/cliente';
import { TelaDaHistoria } from './historia/tela';
import { escaparHtml } from './util/html';

const raiz = document.querySelector<HTMLElement>('#historia')!;
const codigoDoTema = new URLSearchParams(window.location.search).get('tema') ?? 'cafe';

obterProximaHistoria(codigoDoTema)
  .then(historia => new TelaDaHistoria(raiz, historia).iniciar())
  .catch((erro: Error) => {
    raiz.innerHTML = `<p class="erro">Não foi possível abrir a história: ${escaparHtml(erro.message)}.
      <a href="/">Voltar ao início</a></p>`;
  });
```

`web/historia.html`:

```html
<!doctype html>
<html lang="pt-BR">
  <head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <title>Idioma · História</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Nunito:wght@500;700;800;900&display=swap" />
  </head>
  <body class="pagina-historia">
    <div id="historia"></div>
    <script type="module" src="/src/historia.ts"></script>
  </body>
</html>
```

Em `historia.css`, garantir que `.pagina-historia` anule o espaçamento do `#app` da tela inicial (o `#historia` ocupa a tela inteira no celular).

- [ ] **Passo 4: Terceira entrada no `vite.config.ts`**

No objeto `input`, acrescentar:

```ts
        historia: fileURLToPath(new URL('./historia.html', import.meta.url)),
```

- [ ] **Passo 5: Conferir de ponta a ponta**

1. `npm test --prefix web` → todos passando; `npm run build --prefix web` → `dist` com `index.html`, `vitrine.html` e `historia.html`.
2. Subir a API (`dotnet run --project src/Idioma.Api`) e o front (`npm run dev --prefix web`) e abrir `http://localhost:5173/historia.html?tema=cafe` **no Edge**. Jogar a história inteira: abertura → narração → falas (boca mexendo, trecho falado destacado, "Continuar" só depois do áudio) → as 4 interações (acertar algumas e errar outras: rodapé verde/vermelho, Lia comemora/lamenta, a resposta certa aparece no erro, a fala seguinte é encenada no "Sua vez" e no "Completar") → resumo final → "Voltar ao início".
3. Conferir também: tradução ao passar o mouse e ao tocar, botão de ouvir de novo, "Devagar", e `historia.html?tema=trabalho` mostrando a mensagem de que ainda não há história.
4. Conferir no tamanho de celular (390 × 844): rodapé visível, palco com os dois personagens, nada cortado. Se for possível, automatizar com o Edge em modo headless pelo protocolo de depuração (perfil temporário fora do repositório), lembrando que o `--virtual-time-budget` congela as animações.

- [ ] **Passo 6: Commit**

```powershell
git add web/src/historia/tela.ts web/src/historia/historia.css web/src/historia.ts web/historia.html web/vite.config.ts
git commit -m "Adiciona a tela da história jogável do café"
```

---

### Tarefa 11: Tela inicial aponta para as histórias

**Arquivos:**
- Modificar: `web/src/telas/inicio.ts`, `web/src/telas/inicio.test.ts`, `web/src/estilos.css`

- [ ] **Passo 1: Teste que falha**

Acrescentar ao `describe('montarTelaInicial')` em `inicio.test.ts`:

```ts
  it('cada card leva à história do tema', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('href="/historia.html?tema=cafe"');
    expect(html).toContain('href="/historia.html?tema=restaurante"');
  });
```

Rodar: `npm test --prefix web` → esse teste falha.

- [ ] **Passo 2: Implementar**

Em `inicio.ts`, trocar `montarCardDeTema` por:

```ts
function montarCardDeTema(tema: TemaResumo): string {
  const codigo = escaparHtml(tema.codigo);
  return `
    <li class="tema" data-tema="${codigo}">
      <a class="tema-link" href="/historia.html?tema=${encodeURIComponent(tema.codigo)}">
        <h2>${escaparHtml(tema.nome)}</h2>
        <p>${escaparHtml(tema.descricao)}</p>
        <small>${escaparHtml(tema.personagens.join(', '))} · mínimo de ${tema.minimoDeHistorias} histórias</small>
      </a>
    </li>`;
}
```

Em `estilos.css`, acrescentar:

```css
.tema-link { display: block; color: inherit; text-decoration: none; }
.tema:has(.tema-link:hover) { border-color: var(--destaque); }
.tema-link:focus-visible { outline: 3px solid var(--destaque); outline-offset: 4px; border-radius: 12px; }
```

- [ ] **Passo 3: Rodar, conferir e commitar**

Rodar: `npm test --prefix web` → todos passando. Abrir `http://localhost:5173/` com a API rodando e clicar no card do Café: abre a história.

```powershell
git add web/src/telas web/src/estilos.css
git commit -m "Liga os cards da tela inicial às histórias"
```

---

### Tarefa 12: Documentação

**Arquivos:**
- Criar: `docs/camadas/historia.md`
- Modificar: `docs/camadas/dominio.md`, `aplicacao.md`, `infraestrutura.md`, `api.md`, `front.md`, `docs/README.md`, `docs/glossario.md`, `CLAUDE.md`

- [ ] **Passo 1: Criar `docs/camadas/historia.md`**

````markdown
# Tela da história (`web/src/historia/`)

A página `historia.html?tema=<codigo>` busca a próxima história do tema na API e a conduz passo a passo: palco com os personagens animados no topo, histórico das falas com rolagem e um rodapé com um único botão (ver [ADR 006](../decisoes/006-tela-da-historia-hibrida.md)).

## Arquivos

| Arquivo | Responsabilidade |
|---|---|
| `motor.ts` | Sequência de passos, respostas e placar. Não conhece tela, voz nem animação |
| `voz.ts` | Escolha da voz do navegador por personagem e tempo estimado de cada palavra |
| `fala.ts` | `Narrador`: faz um personagem falar com a Web Speech API, mexendo a boca |
| `sons.ts` | Sons curtos de acerto e erro |
| `cenarios.ts` | Cenário de cada tema (hoje, o café) |
| `palco.ts` | Personagens lado a lado: protagonista à esquerda, demais à direita |
| `elementos.ts` | Monta abertura, narração, fala, interação e resumo |
| `tela.ts` | `TelaDaHistoria`: orquestra motor, palco, narrador e elementos |
| `../historia.ts`, `../../historia.html` | Ponto de entrada da página |

## Fluxo

1. **Abertura** com o título; botão "Começar".
2. **Narração**: aparece no histórico; "Continuar" liberado na hora.
3. **Fala**: aparece no histórico e é dita no palco (expressão da fala, boca, trecho destacado, braço gesticulando). "Continuar" só libera quando o áudio termina.
4. **Interação**: o cartão entra no histórico e o botão vira "Verificar", liberado quando há resposta. Ao verificar: o rodapé fica verde ou vermelho, a protagonista comemora ou lamenta, um som toca e, no erro, a resposta certa aparece. Em "Sua vez" e "Completar", a fala seguinte é encenada antes de liberar o "Continuar".
5. **Resumo**: acertos e os termos errados (que voltarão nas próximas histórias a partir da entrega 07); "Voltar ao início".

## Interações

| Tipo | Resposta | Verificação |
|---|---|---|
| Compreensão | Opção em português | Índice igual ao `correta` |
| Sua vez | Fala em inglês | Índice igual ao `correta`; depois encena `falaSeguinte` |
| Escuta | Opção em inglês, depois de ouvir o `audio` (toca sozinho e pelo botão "Ouvir") | Índice igual ao `correta` |
| Completar | Texto digitado | Igual a uma das `respostas`, ignorando maiúsculas e pontuação; depois encena `falaSeguinte` |

## Voz (provisória)

Até a entrega 05, a voz é a do navegador. `escolherVoz` prefere as vozes "Natural" (presentes no Edge, iguais às neurais da Azure) com o nome preferido do personagem, depois o gênero. Quando o navegador informa os limites das palavras, a boca e o destaque acompanham a fala; senão, seguem o tempo estimado por `planejarPalavras`. Uma fala nova interrompe a anterior.

## Tradução

Cada trecho da fala guarda a tradução em `data-traducao`. Ela aparece ao passar o mouse, ao tocar ou ao focar o trecho pelo teclado.

## Testes

- `motor.test.ts`, `voz.test.ts`: lógica pura, ambiente Node.
- `palco.test.ts`, `elementos.test.ts`: happy-dom (o palco com o GSAP substituído por um dublê).
- O `Narrador` e a `TelaDaHistoria` dependem do navegador (voz, animação) e são conferidos jogando a história.
````

- [ ] **Passo 2: Atualizar as camadas**

- `docs/camadas/dominio.md`: acrescentar na tabela a entidade `Historia` ("Uma história de um tema; `Conteudo` guarda o JSON do roteiro; `Origem` diz se é base ou gerada, `Situacao` em que ponto do ciclo está; `UsuarioId` é nulo nas histórias-base") e uma seção "## Conteúdo da história" explicando `ConteudoDaHistoria` (passos polimórficos pelo campo `tipo`: `narracao`, `fala`, `compreensao`, `suaVez`, `escuta`, `completar`; `Emocao` em minúsculas; `SerializacaoDaHistoria.Ler/Escrever`; aceita o `tipo` fora de ordem porque a IA não garante ordem; tipo desconhecido gera `JsonException`) e que ele é um modelo de valor que pode sair da Aplicação dentro do DTO.
- `docs/camadas/aplicacao.md`: interface `IRepositorioDeHistorias` (implementação `RepositorioDeHistorias`) e o caso de uso `ObterProximaHistoria` (entrada: código do tema; saída: `HistoriaDto` com tema, participantes com o protagonista primeiro e o conteúdo lido; `null` se o tema não tiver história; hoje devolve a história-base, na entrega 07 virá da reserva).
- `docs/camadas/infraestrutura.md`: tabela `Historias` (Origem e Situacao como texto, FK para Temas em cascata e para Usuarios com Restrict, índice TemaId+Origem+Situacao), a história-base do café em `Dados/HistoriasBase/HistoriaBaseDoCafe.cs` (dados iniciais na migration `AdicionaHistorias`) e o `RepositorioDeHistorias`.
- `docs/camadas/api.md`: linha `GET /api/temas/{codigo}/proxima-historia` (200 com `HistoriaDto`, 404 se o tema não tiver história) com um exemplo curto de resposta (título, tema, personagens e os dois primeiros passos); na seção "Testes", trocar o parágrafo sobre a futura coleção por: "As classes de teste de API ficam na coleção `Api` (`ColecaoDaApi`): compartilham uma única `FabricaDaApi`, recriam o banco `IdiomaTestes` uma vez e não rodam em paralelo."
- `docs/camadas/front.md`: na tabela "Estrutura", linhas para `src/historia/` ("Tela da história, ver [historia.md](historia.md)") e `historia.html`, `src/historia.ts` ("Página da história, terceira entrada do Vite"); a frase "Na próxima entrega entra `src/historia/`..." vira "A tela inicial definitiva, com progresso, chega na entrega 04."; e mencionar que os cards da tela inicial levam a `historia.html?tema=<codigo>`.
- `docs/README.md`: linha `| [camadas/historia.md](camadas/historia.md) | Tela da história: motor, palco, voz, interações |`.
- `docs/glossario.md`: linhas **Passo** ("Cada momento de uma história: narração, fala ou interação") e **Motor da história** ("A parte do front que sabe qual é o próximo passo, verifica as respostas e conta os acertos").
- `CLAUDE.md`: no bloco de comandos, depois da linha da vitrine, `# história: http://localhost:5173/historia.html?tema=cafe (com a API rodando)`.

- [ ] **Passo 3: Conferir e commitar**

Reler cada arquivo; conferir que todo nome citado existe no código (`Grep`).

```powershell
git add docs CLAUDE.md
git commit -m "Documenta a tela da história, o conteúdo das histórias e o novo endpoint"
```

---

### Tarefa 13: Verificação final, Pull Request e merge

- [ ] **Passo 1: Rodar tudo**

```powershell
dotnet build
dotnet test
npm test --prefix web
npm run build --prefix web
```

Esperado: .NET 19 passando; front todos passando; `dist` com as três páginas.

- [ ] **Passo 2: Jogar a história do início ao fim** no desktop e na largura de celular (Tarefa 10, Passo 5).

- [ ] **Passo 3: Descrição do PR** em `docs/planos/descricao-pr-entrega-03.md` (o que foi entregue, testes, como testar, link do plano, rodapé do Claude Code) — no mesmo formato das entregas anteriores.

- [ ] **Passo 4: Commit, push, PR e merge**

```powershell
git add docs/planos/descricao-pr-entrega-03.md
git commit -m "Adiciona a descrição do PR da entrega 03"
git push -u origin entrega/03-tela-historia
gh pr create --base main --title "Entrega 03: tela da história" --body-file docs/planos/descricao-pr-entrega-03.md
gh pr merge --merge
```

O usuário dispensou a revisão de cada PR: depois das revisões internas, fazer o merge e seguir.
