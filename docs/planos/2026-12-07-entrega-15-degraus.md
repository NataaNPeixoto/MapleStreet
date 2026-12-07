# Entrega 15 — Degraus dentro dos lugares: plano de implementação

> **Para agentes:** use superpowers:executing-plans (ou subagent-driven-development) para executar tarefa a tarefa. Passos com caixa (`- [ ]`) para acompanhar.

**Objetivo:** cada lugar (tema) do A2 passa a ter 3 **degraus** em sequência, com metas de linguagem crescentes (spec `docs/especificacao/2026-12-07-progressao-e-niveis.md`, seções 2 e 5). Só o degrau atual recebe histórias; concluir 2 histórias do degrau com acerto médio ≥ 80% abre o seguinte; o lugar conclui com os 3; o nível, com todos os lugares.

**Arquitetura:** nova entidade `Degrau` (Domínio) com seed dos 12 degraus do A2; `Historia.DegrauId` (FK) ao lado do `TemaId` que já existe. O progresso continua **calculado das tentativas** ([ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md)), agora por degrau (`RegrasDeProgresso.CalcularProgressoDoTema(degraus, tentativas)`). Um caso de uso auxiliar da Aplicação (`ObterProgressoDoTema`) diz qual é o **degrau em jogo** do usuário num lugar; geração, reserva, próxima história, início e registro de tentativa usam esse degrau. A meta, as situações, o vocabulário e o limite de palavras do degrau vão no pedido ao Gemini e no `ContextoDaValidacao`. 8 histórias-base novas (degraus 2 e 3 dos 4 lugares). Decisão registrada no ADR 017.

**Tecnologias:** ASP.NET Core 10, EF Core 10 + LocalDB, xUnit + `WebApplicationFactory`. Front: Vite + TypeScript (Vitest) — **parte do front fica para outro agente**, com base no contrato abaixo.

**Pronto quando:** concluir 2 histórias do degrau 1 do café abre o degrau 2, e a próxima história gerada segue a meta do degrau 2 (teste de API + teste de aplicação do pedido); as 12 histórias-base passam no validador com o limite do seu degrau; a migration preserva as tentativas existentes no degrau 1 (verificada com uma cópia do banco real); `has-pending-model-changes` limpo; `dotnet build` sem avisos e `dotnet test` verde; documentação das camadas e ADR 017.

**Fora do escopo:** Mercado e Estação (entrega 16), subida de nível e B1 (entrega 17), recuo da ajuda por nível.

---

## Decisões tomadas neste plano (além da spec)

1. **Conclusão do degrau é "uma vez alcançada, para sempre".** A spec mantém a regra de hoje (última tentativa de cada história). Aplicada ao pé da letra, rejogar pelo Histórico uma história de um degrau já concluído e ir mal poderia baixar a média e **rebloquear** o degrau seguinte (e invalidar a reserva gerada para ele). Por isso: `HistoriasConcluidas` e `AcertoMedio` mostram o estado de hoje (última tentativa de cada história), mas `Concluido` é verdadeiro se, em **algum momento** da sequência das tentativas (ordem de `ConcluidaEm`), a condição foi atingida. Continua calculado, sem tabela nova.
2. **Degrau em jogo.** É o degrau atual (primeiro não concluído, por `Ordem`); com o lugar concluído, é o **último** degrau — o lugar continua jogável para prática, com histórias geradas do degrau 3. `degrauAtual` no contrato é nulo quando o lugar está concluído; a história devolvida traz o degrau em jogo.
3. **Reserva por degrau.** A reposição descarta (`Descartada`) as geradas `Pronta` do usuário no lugar que não sejam do degrau em jogo, e então gera para ele. `ObterInicio`/`ObterProximaHistoria` já escolhem só a gerada do degrau em jogo, então uma reserva velha nunca é oferecida, mesmo antes do descarte.
4. **`Historia.TemaId` continua**, ao lado do `DegrauId`: consultas por lugar (situações recentes, registros de geração, histórico) seguem iguais. Quem cria história preenche os dois com o mesmo lugar (`GerarHistoria`, seed).
5. **Ids das histórias-base novas: 1001 a 1008.** O banco real já tem histórias geradas com ids 5 a 13 (identidade); a seed com ids 5–12 colidiria. Depois da seed, a identidade continua de 1009 — inofensivo.
6. **Conteúdo do degrau 1.** O conteúdo atual do tema (situações e vocabulário) é a base do degrau 1, enxugado para o foco do degrau ("Pedir", "Pedir a mesa"...); o que é de outro degrau (ex. "perguntar uma recomendação") passa para o degrau certo. Os campos saem de `Temas` na mesma migration. `MinimoDeHistorias` passa de 3 (tema) para 2 (degrau).
7. **Regras do nível A2** deixam de citar "12 palavras": o limite vem do degrau (10/12/14) e vai no prompt.
8. **Tema sem degraus** (não acontece no seed) nunca está concluído e não tem história.

---

## Contrato da API (o front depende dele)

Tipos novos (JSON em camelCase):

```ts
type DegrauResumo = { ordem: number; nome: string };

type DegrauDoTema = {
  ordem: number;               // 1..3
  nome: string;                // "Pedir", "Escolher", "Resolver"
  historiasConcluidas: number; // histórias distintas jogadas neste degrau
  minimoDeHistorias: number;   // 2
  acertoMedio: number | null;  // 0..1, última tentativa de cada história; null sem tentativas
  acertoMinimo: number;        // 0.8
  concluido: boolean;
  atual: boolean;              // o primeiro não concluído (no máximo um por tema)
  bloqueado: boolean;          // depois do atual e ainda não concluído
};
```

### `GET /api/inicio`

Cada item de `temas` fica assim:

```json
{
  "codigo": "cafe", "nome": "Café", "descricao": "…",
  "concluido": false,          // lugar concluído = 3 degraus concluídos
  "temHistoria": true,         // há história (gerada pronta ou base) no degrau em jogo
  "personagens": [{ "codigo": "lia", "nome": "Lia" }],
  "preparandoHistoria": false, // sem gerada pronta do degrau em jogo e a reserva está preparando
  "degraus": [
    { "ordem": 1, "nome": "Pedir", "historiasConcluidas": 3, "minimoDeHistorias": 2, "acertoMedio": 0.9167, "acertoMinimo": 0.8, "concluido": true, "atual": false, "bloqueado": false },
    { "ordem": 2, "nome": "Escolher", "historiasConcluidas": 0, "minimoDeHistorias": 2, "acertoMedio": null, "acertoMinimo": 0.8, "concluido": false, "atual": true, "bloqueado": false },
    { "ordem": 3, "nome": "Resolver", "historiasConcluidas": 0, "minimoDeHistorias": 2, "acertoMedio": null, "acertoMinimo": 0.8, "concluido": false, "atual": false, "bloqueado": true }
  ],
  "degrauAtual": 2             // ordem do degrau atual; null se o lugar está concluído
}
```

**Saem do tema:** `minimoDeHistorias`, `acertoMinimo`, `historiasConcluidas`, `acertoMedio` (agora por degrau). O front passa a usar `degraus.find(d => d.atual)` para "1/2 · 85%".

`continuar` ganha `degrau: DegrauResumo` (o degrau em jogo do lugar sugerido): `{ codigoDoTema, nomeDoTema, tituloDaHistoria, personagens, preparandoHistoria, degrau }`. `nivel.temasConcluidos` conta lugares concluídos (3 degraus). `proximoNivel.liberado` = todos os lugares concluídos.

### `GET /api/temas/{codigo}/proxima-historia` e `GET /api/historias/{id}` (`HistoriaDto`)

- ganha `degrau: DegrauResumo` — o degrau da história;
- `tema` ganha `totalDeDegraus` (para "Degrau 2 de 3"): `tema: { codigo, nome, totalDeDegraus }`.

A próxima história é a gerada pronta do usuário **no degrau em jogo**; senão a base desse degrau. `jaJogada` e `novaEmPreparo` seguem como hoje.

### `POST /api/historias/{id}/tentativas` (`ResultadoDaTentativaDto`)

```json
{
  "acertos": 4, "totalDeInteracoes": 4, "xpGanho": 30, "termosErrados": [],
  "degrauConcluido": { "ordem": 1, "nome": "Pedir" },   // null se esta tentativa não concluiu degrau
  "proximoDegrau": { "ordem": 2, "nome": "Escolher" },  // null se não concluiu degrau ou se era o último
  "lugarConcluido": false                               // true só na tentativa que conclui o 3º degrau
}
```

"Concluiu" = o degrau não estava concluído antes desta tentativa e está depois.

### `GET /api/historico`

Cada jogada ganha `degrau: DegrauResumo`: `{ historiaId, titulo, concluidaEm, acertos, totalDeInteracoes, xpGanho, degrau }`.

---

## Estrutura de arquivos

**Domínio**
- Criar `src/Idioma.Dominio/Entidades/Degrau.cs`.
- Modificar `Entidades/Tema.cs` (− `Situacoes`, `VocabularioAlvo`, `MinimoDeHistorias`, `AcertoMinimo`; + `Degraus`), `Entidades/Historia.cs` (+ `DegrauId`, `Degrau`).
- Modificar `Progresso/RegrasDeProgresso.cs` (progresso por degrau e por lugar, nível concluído).
- Modificar `Historias/ValidadorDeHistoria.cs` (mensagem da regra 12 fala do degrau; padrão continua 14).

**Aplicação**
- Criar `Progresso/ObterProgressoDoTema.cs` + `Temas/IRepositorioDeTemas.cs`.
- Criar `Historias/DegrauResumoDto.cs` (tipo compartilhado `DegrauResumoDto(int Ordem, string Nome)`).
- Modificar `Inicio/InicioDto.cs`, `Inicio/ObterInicio.cs`, `Historias/HistoriaDto.cs`, `Historias/MapeamentoDeHistoria.cs`, `Historias/IRepositorioDeHistorias.cs`, `Historias/ObterProximaHistoria.cs`, `Historico/*`, `Tentativas/TentativaDtos.cs`, `Tentativas/RegistrarTentativa.cs`, `Geracao/PedidoDeGeracao.cs`, `Geracao/GerarHistoria.cs`, `Geracao/IRepositorioDeGeracao.cs`, `Reserva/ReporReserva.cs`, `InjecaoDeDependencia.cs`.

**Infraestrutura**
- Criar `Dados/Configuracoes/DegrauConfiguracao.cs` (seed dos 12), `Dados/RepositorioDeTemas.cs`, 8 arquivos em `Dados/HistoriasBase/` (`HistoriaBaseDoCafeEscolher.cs`, `HistoriaBaseDoCafeResolver.cs`, `HistoriaBaseDoRestauranteOpinar.cs`, `HistoriaBaseDoRestauranteReclamar.cs`, `HistoriaBaseDaSaudePosologia.cs`, `HistoriaBaseDaSaudeRemarcar.cs`, `HistoriaBaseDoTrabalhoPedirAjuda.cs`, `HistoriaBaseDoTrabalhoReunioes.cs`).
- Modificar `TemaConfiguracao.cs`, `HistoriaConfiguracao.cs`, `NivelConfiguracao.cs` (regras do A2), `IdiomaDbContext.cs` (+ `Degraus`), `RepositorioDeHistorias.cs`, `RepositorioDeGeracao.cs`, `RepositorioDeTentativas.cs`, `RepositorioDeUsuarios.cs`, `Gemini/MontadorDoPrompt.cs`, `InjecaoDeDependencia.cs`.
- Migration `Dados/Migracoes/*_AdicionaDegraus.cs` (editada à mão, ver Tarefa 8).

**API:** nada novo nos controllers (as rotas são as mesmas; os DTOs mudam).

**Testes:** `Dominio/RegrasDeProgressoTestes.cs`, `Dominio/ValidadorDeHistoriaTestes.cs`, `Aplicacao/*` (dublês com degraus), `Infraestrutura/HistoriasBaseTestes.cs` (12 histórias), `Infraestrutura/MontadorDoPromptTestes.cs`, `Infraestrutura/RepositoriosDaGeracaoTestes.cs`, `Api/DegrausApiTestes.cs` (novo), ajustes em `Api/InicioApiTestes.cs`, `Api/HistoriasApiTestes.cs`, `Api/ProgressoApiTestes.cs`.

---

## Tarefa 1 — Entidade `Degrau` e regras de progresso (Domínio)

**Arquivos:** `Entidades/Degrau.cs`, `Entidades/Tema.cs`, `Entidades/Historia.cs`, `Progresso/RegrasDeProgresso.cs`; teste `tests/Idioma.Testes/Dominio/RegrasDeProgressoTestes.cs`.

- [ ] **Passo 1: entidade**

```csharp
namespace Idioma.Dominio.Entidades;

/// Um degrau de um lugar (tema): metas de linguagem crescentes dentro do nível (spec 2026-12-07 §2).
public class Degrau
{
    public const int MinimoDeHistoriasPadrao = 2;
    public const decimal AcertoMinimoPadrao = 0.80m;

    public int Id { get; set; }
    public int TemaId { get; set; }
    public Tema? Tema { get; set; }
    /// 1 a 3, na ordem em que o usuário sobe.
    public int Ordem { get; set; }
    public string Nome { get; set; } = "";
    /// Funções comunicativas e estruturas do degrau, enviadas ao Gemini.
    public string MetaDeLinguagem { get; set; } = "";
    /// Uma situação por linha.
    public string Situacoes { get; set; } = "";
    /// Um termo por linha.
    public string VocabularioAlvo { get; set; } = "";
    public int MaximoDePalavrasPorFrase { get; set; }
    public int MinimoDeHistorias { get; set; } = MinimoDeHistoriasPadrao;
    public decimal AcertoMinimo { get; set; } = AcertoMinimoPadrao;
}
```

`Tema`: remove `Situacoes`, `VocabularioAlvo`, `MinimoDeHistorias`, `AcertoMinimo`; acrescenta `public List<Degrau> Degraus { get; set; } = [];`. `Historia`: `public int DegrauId { get; set; }` e `public Degrau? Degrau { get; set; }`.

- [ ] **Passo 2: testes que falham** (`RegrasDeProgressoTestes`), reescritos para a nova assinatura:

```csharp
private static readonly Degrau Pedir = new() { Id = 1, Ordem = 1, Nome = "Pedir", MinimoDeHistorias = 2, AcertoMinimo = 0.8m };
private static readonly Degrau Escolher = new() { Id = 2, Ordem = 2, Nome = "Escolher", MinimoDeHistorias = 2, AcertoMinimo = 0.8m };
private static readonly Degrau Resolver = new() { Id = 3, Ordem = 3, Nome = "Resolver", MinimoDeHistorias = 2, AcertoMinimo = 0.8m };
private static Tentativa Tentativa(Degrau degrau, int historiaId, int acertos, int total, int dia)
    => new() { HistoriaId = historiaId, Historia = new Historia { Id = historiaId, DegrauId = degrau.Id }, Acertos = acertos, TotalDeInteracoes = total, ConcluidaEm = new DateTime(2026, 11, dia) };
```

Casos: sem tentativas → degrau 1 atual, 2 e 3 bloqueados, lugar não concluído; conta histórias distintas e usa a última de cada uma (por degrau); conclui o degrau com 2 histórias e ≥ 80% e o atual passa a ser o 2; conclusão é mantida depois de rejogar mal (decisão 1) enquanto `AcertoMedio` mostra a média de hoje; tentativas de outro degrau não contam; 3 degraus concluídos → lugar concluído, `Atual` nulo, `EmJogo` = degrau 3; degraus fora de ordem na lista são ordenados por `Ordem`; tema sem degraus não conclui; `NivelConcluido` (vazio → falso; todos concluídos → verdadeiro).

- [ ] **Passo 3: implementação**

```csharp
public sealed record ProgressoDoDegrau(Degrau Degrau, int HistoriasConcluidas, decimal? AcertoMedio, bool Concluido);

/// `Degraus` na ordem; `Atual` é o primeiro não concluído; `EmJogo` é o atual ou, com o lugar concluído, o último.
public sealed record ProgressoDoTema(IReadOnlyList<ProgressoDoDegrau> Degraus)
{
    public ProgressoDoDegrau? Atual => Degraus.FirstOrDefault(d => !d.Concluido);
    public bool Concluido => Degraus.Count > 0 && Atual is null;
    public ProgressoDoDegrau? EmJogo => Atual ?? Degraus.LastOrDefault();
    public bool Bloqueado(ProgressoDoDegrau degrau) => !degrau.Concluido && Atual is not null && degrau.Degrau.Ordem > Atual.Degrau.Ordem;
}

public static ProgressoDoDegrau CalcularProgressoDoDegrau(Degrau degrau, IEnumerable<Tentativa> tentativasDoDegrau);
public static ProgressoDoTema CalcularProgressoDoTema(IEnumerable<Degrau> degraus, IEnumerable<Tentativa> tentativasDoTema); // agrupa por Historia.DegrauId
public static bool NivelConcluido(IEnumerable<ProgressoDoTema> lugares) => lista.Count > 0 && lista.All(l => l.Concluido);
```

`CalcularProgressoDoDegrau` percorre as tentativas em ordem de `ConcluidaEm` (depois `Id`), guardando a última de cada história; depois de cada uma, se `ultimas.Count >= MinimoDeHistorias` e a média arredondada a 4 casas `>= AcertoMinimo`, marca `alcancou = true`. No fim, devolve a contagem e a média de hoje e `Concluido = alcancou`.

- [ ] **Passo 4:** `dotnet test --filter RegrasDeProgressoTestes` verde (o resto da solução ainda não compila — as tarefas 2 a 7 ajustam os usos; commit só ao fim da Tarefa 7 se for preciso manter a solução compilando, ou um commit por tarefa com a solução compilando).

## Tarefa 2 — Validador com o limite do degrau

- [ ] Teste em `ValidadorDeHistoriaTestes`: com `MaximoDePalavrasPorFrase = 10`, uma frase de 11 palavras é reprovada com a mensagem "... o degrau permite no máximo 10 por frase"; com 12 passa no degrau de 12.
- [ ] Mudar o texto da regra 12 para "o degrau permite". `MaximoDePalavrasPorFrasePadrao` continua 14 (o maior do A2).

## Tarefa 3 — Persistência: configuração, seed dos 12 degraus e das 12 histórias-base

- [ ] `DegrauConfiguracao`: tabela `Degraus`; `Nome` 40; `MetaDeLinguagem` 1000; `Situacoes`/`VocabularioAlvo` 2000; `AcertoMinimo` precisão (3,2); índice único `(TemaId, Ordem)`; `HasOne(d => d.Tema).WithMany(t => t.Degraus)`.
- [ ] Seed (ids 1–12; tema 1 → 1,2,3; tema 2 → 4,5,6; tema 3 → 7,8,9; tema 4 → 10,11,12). Nomes e metas da tabela 2.3 da spec; limite 10/12/14; mínimo 2; acerto 0,80. Situações e vocabulário concretos (degrau 1 a partir do conteúdo atual do tema, decisão 6). O texto completo fica no código (`DegrauConfiguracao.cs`) e é a fonte da verdade.
- [ ] `HistoriaConfiguracao`: `HasOne(h => h.Degrau).WithMany().HasForeignKey(h => h.DegrauId).OnDelete(DeleteBehavior.Restrict)`; índice `(DegrauId, Origem, Situacao)`; `Base(...)` ganha `degrauId`; as 4 atuais ficam nos degraus 1, 4, 7, 10; as 8 novas com ids 1001–1008 nos degraus 2, 3, 5, 6, 8, 9, 11, 12; `Conteudo = json.ReplaceLineEndings("\n")`.
- [ ] `TemaConfiguracao`: tira os 4 campos e seus valores da seed. `NivelConfiguracao`: regras do A2 sem "12 palavras" ("Frases curtas: o limite de palavras por frase é o do degrau.").

## Tarefa 4 — As 8 histórias-base novas

Mesmo formato das 4 atuais (narração em pt-BR, 8 a 14 falas, as 4 interações uma de cada tipo, nunca duas seguidas, `escuta.audio` copiado de uma fala anterior do mesmo falante, `suaVez`/`completar` com `falaSeguinte` da Lia). Inglês americano natural do A2, com contrações; cada frase dentro do limite do degrau (12 no degrau 2, 14 no degrau 3); perguntas em terceira pessoa ("a Lia", "o Marcus"), nunca "você"; personagens com a personalidade da seed (Marcus falante e fofoqueiro, Oliver sarcástico mas gentil, Ben eficiente, Priya objetiva e tranquilizadora, Mr. Lee confirma se entendeu, Maya informal e prestativa, Mrs. Carter educada e direta).

| Degrau | Situação (meta) |
|---|---|
| Café 2 · Escolher | Lia pede recomendação e compara bebidas (*would you…?*, comparativos) |
| Café 3 · Resolver | pedido trocado e troco errado (passado simples, *Could you…?*) |
| Restaurante 2 · Opinar | comentar a comida, pedir mais (adjetivos, *too/enough*, *some/any*) |
| Restaurante 3 · Reclamar e pagar | prato errado, conta (passado simples, *Could we…?*) |
| Saúde 2 · Posologia | doses e horários (*every*, *before/after*, imperativo) |
| Saúde 3 · Remarcar e aconselhar | mudar horário, conselho (*should*, *have to*, passado simples) |
| Trabalho 2 · Pedir ajuda | explicar tarefas (presente contínuo, *Can you show me…?*) |
| Trabalho 3 · Reuniões e prazos | combinar e relatar (passado simples, *going to*, datas e horas) |

- [ ] `HistoriasBaseTestes` passa a ter 12 linhas `{ tema, degrau, json, participantes, limite }`; o teste do validador usa `new ContextoDaValidacao(participantes, "lia", [], limite)`. Rodar até verde. As 4 atuais também precisam caber em 10 palavras por frase — se alguma frase passar, ajustar só o texto da fala (sem mudar a quantidade nem a ordem dos passos, para não invalidar as respostas já gravadas, que guardam o índice do passo).

## Tarefa 5 — Aplicação: progresso do lugar e próxima história

- [ ] `Temas/IRepositorioDeTemas.cs`: `Task<Tema?> ObterComDegraus(string codigo, CancellationToken)` (com degraus, participações e personagens).
- [ ] `Progresso/ObterProgressoDoTema.cs`:

```csharp
public sealed record ProgressoNoTema(Tema Tema, ProgressoDoTema Progresso);

public sealed class ObterProgressoDoTema(IRepositorioDeTemas temas, IRepositorioDeTentativas tentativas)
{
    public async Task<ProgressoNoTema?> Executar(int usuarioId, string codigoDoTema, CancellationToken cancelamento = default)
    {
        var tema = await temas.ObterComDegraus(codigoDoTema, cancelamento);
        if (tema is null) return null;
        var doTema = (await tentativas.ListarDoUsuario(usuarioId, cancelamento)).Where(t => t.Historia?.TemaId == tema.Id);
        return new ProgressoNoTema(tema, RegrasDeProgresso.CalcularProgressoDoTema(tema.Degraus, doTema));
    }
}
```

- [ ] `IRepositorioDeHistorias`: `ObterBaseDoTema` → `ObterBaseDoDegrau(int degrauId)`; `ObterGeradaPronta(usuarioId, codigoDoTema)` → `ObterGeradaPronta(usuarioId, int degrauId)`; `ListarGeradasProntas(usuarioId)` passa a devolver **todas** as geradas prontas do usuário (a mais antiga primeiro), com tema; + `Task<int> DescartarGeradasProntasForaDoDegrau(int usuarioId, int temaId, int degrauId, CancellationToken)` (`ExecuteUpdate` para `Descartada`). `ObterPorId`/`ObterBaseDoDegrau`/`ObterGeradaPronta` carregam também `Degrau` e `Tema.Degraus`.
- [ ] `ObterProximaHistoria`: progresso → `EmJogo`; nulo (tema inexistente ou sem degraus) → 404; gerada pronta do degrau em jogo ?? base do degrau em jogo. Testes: com degrau 1 concluído devolve a base do degrau 2; ignora a gerada pronta do degrau 1; com o lugar concluído devolve a do degrau 3; tema inexistente → nulo.
- [ ] `HistoriaDto` ganha `DegrauResumoDto Degrau`; `TemaDaHistoriaDto(Codigo, Nome, TotalDeDegraus)`. `MapeamentoDeHistoria` exige `Degrau` e `Tema.Degraus` carregados.

## Tarefa 6 — Aplicação: início, histórico e tentativa

- [ ] `ObterInicio`: `IRepositorioDeUsuarios.ObterComNivelETemas` inclui `Temas.Degraus`. Por tema: `CalcularProgressoDoTema`; história = gerada pronta do degrau em jogo (a mais antiga) ?? base do degrau em jogo; `PreparandoHistoria` como hoje, olhando só a gerada do degrau em jogo. `TemaResumoDto(Codigo, Nome, Descricao, Concluido, TemHistoria, Personagens, PreparandoHistoria, Degraus, DegrauAtual)`; `DegrauDoTemaDto(Ordem, Nome, HistoriasConcluidas, MinimoDeHistorias, AcertoMedio, AcertoMinimo, Concluido, Atual, Bloqueado)`; `ContinuarDto` + `Degrau`. Testes reescritos com degraus nos temas falsos, mais: degrau 1 concluído → degrau 2 atual e `continuar.degrau` = 2; gerada pronta de degrau antigo não aparece no título; lugar concluído → `degrauAtual` nulo, `concluido` verdadeiro.
- [ ] `ObterHistorico`: `HistoriaJogadaDto` + `DegrauResumoDto Degrau`; `RepositorioDeTentativas.ListarDoUsuario` inclui `Historia.Degrau`.
- [ ] `RegistrarTentativa`: depois de gravar, calcula o progresso do lugar antes (tentativas já gravadas antes desta) e depois (antes + uma cópia não rastreada da nova, com `Historia = historia`); `DegrauConcluido` = degrau da história se passou de não concluído a concluído; `ProximoDegrau` = degrau seguinte por `Ordem` (nulo no último); `LugarConcluido` = lugar passou de não concluído a concluído. A lista "antes" é lida **antes** de `Salvar` (`ListarDoUsuario` é `AsNoTracking` e não vê a nova). `ResultadoDaTentativaDto(Acertos, TotalDeInteracoes, XpGanho, TermosErrados, DegrauConcluido, ProximoDegrau, LugarConcluido)`. Testes: 2ª história boa do degrau 1 → `DegrauConcluido` = Pedir, `ProximoDegrau` = Escolher; 1ª história → nulos; rejogar história de degrau já concluído → nulos; 2ª do degrau 3 → `LugarConcluido` e `ProximoDegrau` nulo.

## Tarefa 7 — Geração e reserva pelo degrau

- [ ] `PedidoDeGeracao` ganha `DegrauDoPedido Degrau` = `(int Ordem, int Total, string Nome, string MetaDeLinguagem, int MaximoDePalavrasPorFrase)`; `Situacoes`/`VocabularioAlvo` passam a vir do degrau.
- [ ] `GerarHistoria`: recebe `ObterProgressoDoTema`; `IRepositorioDeGeracao.ObterTemaParaGeracao` inclui `Degraus`; tentativas do usuário no lugar → degrau em jogo; tema sem degraus → `InvalidOperationException`. `ContextoDaValidacao(..., degrau.MaximoDePalavrasPorFrase)`; a história nova leva `DegrauId`. Testes: o pedido leva a meta, as situações, o vocabulário e o limite do degrau 2 quando o 1 está concluído; uma frase de 11 palavras reprova no degrau 1 e passa no 2; a história salva tem o `DegrauId` do degrau em jogo.
- [ ] `ReporReserva`: progresso → degrau em jogo; `DescartarGeradasProntasForaDoDegrau`; depois `ObterGeradaPronta(usuarioId, degrau.Id)`; sem ela, gera. Testes: descarta a reserva do degrau 1 concluído e gera para o 2; mantém a reserva do degrau em jogo.
- [ ] `MontadorDoPrompt`: `InstrucaoDoGerador` usa `pedido.Degrau.MaximoDePalavrasPorFrase` ("at most N words (aim for 4 to N-2)"); `PedidoDoGerador` ganha, antes das situações, `Step {Ordem} of {Total}: {Nome}` e `Language goal for this step (build the story around it): {Meta}`. `PedidoDoRevisor` ganha a linha do degrau. Testes em `MontadorDoPromptTestes`.

## Tarefa 8 — Migration `AdicionaDegraus`

- [ ] `dotnet ef migrations add AdicionaDegraus --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api --output-dir Dados/Migracoes`.
- [ ] Editar o `Up` para esta ordem (o scaffold põe `DropColumn` e `AddColumn` antes de criar a tabela):
  1. `CreateTable Degraus` + índice único `(TemaId, Ordem)`;
  2. `InsertData Degraus` (12 linhas);
  3. `AddColumn Historias.DegrauId` (int, não nulo, `defaultValue: 0`);
  4. `migrationBuilder.Sql("UPDATE h SET DegrauId = d.Id FROM Historias h JOIN Degraus d ON d.TemaId = h.TemaId AND d.Ordem = 1;")` — toda história existente (base e gerada) vai para o degrau 1 do seu tema;
  5. `UpdateData` das histórias 1–4 (`DegrauId`) e `InsertData` das 8 novas (ids 1001–1008);
  6. `UpdateData Niveis` (regras do A2);
  7. `DropColumn` em `Temas` (`Situacoes`, `VocabularioAlvo`, `MinimoDeHistorias`, `AcertoMinimo`);
  8. `CreateIndex` em `Historias(DegrauId, Origem, Situacao)` e `AddForeignKey` `Historias.DegrauId → Degraus.Id` (`Restrict`).
  O `Down` faz o inverso (recria as colunas em `Temas` com os valores atuais da seed, apaga as 8 histórias novas, a FK, a coluna e a tabela).
- [ ] `dotnet ef migrations has-pending-model-changes ...` → "No changes".
- [ ] `Tentativas` não é tocada: o progresso continua ligado às mesmas histórias, agora do degrau 1.

## Tarefa 9 — API e testes de API

- [ ] Ajustar `InicioApiTestes`, `HistoriasApiTestes`, `ProgressoApiTestes` aos DTOs novos.
- [ ] `DegrausApiTestes` (coleção "Api", conta nova por teste — independente de ordem): (a) conta nova vê 4 lugares com degraus `[atual, bloqueado, bloqueado]`; (b) jogar 2 histórias do degrau 1 do café com tudo certo (a base do degrau 1 e uma gerada pronta do degrau 1 inserida no banco do teste) → o resultado da 2ª traz `degrauConcluido = Pedir`, `proximoDegrau = Escolher`; `/api/inicio` mostra o degrau 2 atual; `proxima-historia` devolve a base do degrau 2 ("Degrau 2"); `POST /api/temas/cafe/historias` (gerador falso) gera para o degrau 2 e o pedido recebido pelo gerador falso traz a meta do degrau 2; (c) histórico mostra o degrau de cada jogada.

## Tarefa 10 — Verificação da migration com dados reais

- [ ] `BACKUP DATABASE Idioma TO DISK = '<scratchpad>\Idioma15.bak' WITH COPY_ONLY` e `RESTORE DATABASE IdiomaVerificacao15 ... WITH MOVE` (o banco do usuário não muda).
- [ ] `dotnet ef database update --connection "...Database=IdiomaVerificacao15..."`.
- [ ] Conferir: nenhuma tentativa a menos; toda história com `DegrauId` do degrau 1 do seu tema (exceto as 8 bases novas); progresso do café no degrau 1 (3 histórias, 91,67%, concluído) e degrau 2 atual. Subir a API apontando para esse banco (`ConnectionStrings__Idioma`, porta livre) com uma conta temporária não é necessário: a conferência é feita por SQL + `RegrasDeProgresso` em teste.
- [ ] Apagar: `ALTER DATABASE IdiomaVerificacao15 SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE IdiomaVerificacao15` (PowerShell + `System.Data.SqlClient`) e o `.bak`.

## Tarefa 11 — Documentação

- [ ] ADR 017 "Degraus dentro dos lugares" (contexto, decisão, as 8 decisões acima, alternativas: tabela de progresso, degrau sem `TemaId` na história, conclusão recalculada sempre).
- [ ] `docs/camadas/dominio.md`, `aplicacao.md`, `infraestrutura.md`, `api.md` (contrato), `docs/glossario.md` (degrau, degrau em jogo).
- [ ] `docs/especificacao/2026-11-06-especificacao-inicial.md`: nota no topo apontando para a spec de 2026-12-07.

## Tarefa 12 (outro agente) — Front

Com base no contrato: `web/src/api/tipos.ts` (tipos novos; tirar os 4 campos do tema), `telas/inicio.ts` (balcão: "Degrau 2 de 3 · Escolher", três marcadores ✓/atual/bloqueado, "1/2 · 85%" do degrau atual, selo "Concluído" só com o lugar concluído), barra da história (lugar + degrau, `tema.totalDeDegraus`), resumo ("Degrau concluído! Próximo: Resolver" / "Lugar concluído!"), histórico (degrau por jogada); testes Vitest.

---

## Comandos de verificação

```powershell
dotnet build                      # sem avisos
dotnet test                       # requer LocalDB
dotnet ef migrations has-pending-model-changes --project src/Idioma.Infraestrutura --startup-project src/Idioma.Api
```

Se o `bin` estiver travado pela API aberta no Visual Studio: `dotnet build -o <pasta temporária fora do repositório>` / `dotnet test -o ...`.
