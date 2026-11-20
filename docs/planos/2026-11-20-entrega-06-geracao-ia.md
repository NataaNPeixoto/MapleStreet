# Entrega 06 — Geração de histórias por IA: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** gerar histórias novas com o Gemini "com trilhos" (spec §7): pedido com nível, tema, participantes e situações recentes; saída estruturada no schema da §7.2; validação em C# (§7.3); revisão por uma segunda chamada; até 3 tentativas registradas; se tudo falhar, a história-base continua valendo. Uma história gerada e aprovada fica **Pronta** para o usuário e passa a ser servida por `GET /api/temas/{codigo}/proxima-historia` antes da história-base; ao ser jogada, vira **Jogada**.

**Pronto quando (spec §13):** uma história nova gerada pela IA passa na validação e é jogável do início ao fim.

**Arquitetura:**
- **Domínio:** `ValidadorDeHistoria` (regras puras da §7.3 itens 1–4, devolve a lista de erros em português) e `RegistroDeGeracao` (entidade). `SerializacaoDaHistoria` fica estrita (campos obrigatórios, emoção só como texto).
- **Aplicação:** `IGeradorDeHistorias` (pedido → JSON), `IRevisorDeHistorias` (conteúdo → problemas), `IRepositorioDeGeracao`; caso de uso `GerarHistoria` (até 3 tentativas, registra cada uma, salva a aprovada); `ObterProximaHistoria` prefere a gerada; `RegistrarTentativa` marca a gerada como Jogada.
- **Infraestrutura:** `ClienteGemini` (REST `generateContent` com `responseJsonSchema`), `GeradorDeHistoriasGemini` (monta o prompt e o schema), `RevisorDeHistoriasGemini`, `OpcoesDoGemini` (seção `Gemini`; a chave vem do user-secrets `Gemini:Chave`).
- **API:** `POST /api/temas/{codigo}/historias` gera agora (síncrono, pode levar ~1 min) — gatilho manual desta entrega; a entrega 07 troca pelo `ServicoDeReserva` automático.

**Decisões desta entrega** (vão para o ADR 011):
- Modelo padrão `gemini-2.5-flash` (configurável em `Gemini:Modelo`); revisor usa o mesmo modelo. Chamadas sequenciais, com espera mínima de 7 s entre chamadas (limite por minuto do plano gratuito).
- **Nível (§7.3 item 3):** sem lista A2 licenciada ainda (§15), a regra é só o tamanho: no máximo **14 palavras por frase** em cada fala (folga sobre o "~12" da spec) e o vocabulário de reforço/alvo é livre.
- **Revisor:** devolve problemas com `gravidade` `erro` ou `sugestao`; só `erro` reprova (sugestões vão para o registro). Desvio consciente do "qualquer problema reprova", para não descartar histórias boas por gosto.
- **Reforço (§7.3 item 4):** nesta entrega a lista de reforço vai vazia (as palavras fracas entram na 07); a regra já existe: se houver palavras pedidas, ao menos metade precisa aparecer no texto em inglês.
- Histórias geradas são do usuário (`UsuarioId`), origem `Gerada`. A `Historia.Titulo` recebe o `tituloPt`.
- Só o Café tem cenário e fichas de todos os participantes no front; gerar para os outros temas funciona na API, mas jogar é com a entrega 08.

**Fora do escopo:** reserva automática e palavras fracas no prompt (07); temas além do café jogáveis (08).

---

## Mapa de arquivos

```
src/Idioma.Dominio/
  Historias/SerializacaoDaHistoria.cs          (estrita)
  Historias/ValidadorDeHistoria.cs              regras §7.3 (1–4)
  Entidades/RegistroDeGeracao.cs
src/Idioma.Aplicacao/Geracao/
  PedidoDeGeracao.cs                             o que vai ao Gemini (nível, tema, participantes, situações recentes, reforço)
  IGeradorDeHistorias.cs, IRevisorDeHistorias.cs, IRepositorioDeGeracao.cs
  GerarHistoria.cs, ResultadoDaGeracaoDto.cs
src/Idioma.Aplicacao/Historias/ObterProximaHistoria.cs, IRepositorioDeHistorias.cs   (+ geradas)
src/Idioma.Aplicacao/Tentativas/RegistrarTentativa.cs                                 (marca Jogada)
src/Idioma.Infraestrutura/
  Gemini/OpcoesDoGemini.cs, ClienteGemini.cs, SchemaDaHistoria.cs, MontadorDoPrompt.cs
  Gemini/GeradorDeHistoriasGemini.cs, RevisorDeHistoriasGemini.cs
  Dados/Configuracoes/RegistroDeGeracaoConfiguracao.cs, Dados/RepositorioDeGeracao.cs
  Dados/RepositorioDeHistorias.cs               (+ métodos)
  Dados/Migracoes/*_AdicionaRegistrosDeGeracao.*
src/Idioma.Api/Controllers/HistoriasController.cs (+ POST gerar), appsettings.json (seção Gemini)
tests/Idioma.Testes/
  Dominio/ValidadorDeHistoriaTestes.cs, SerializacaoDaHistoriaTestes.cs (+ estrita)
  Aplicacao/GerarHistoriaTestes.cs, ObterProximaHistoriaTestes.cs, RegistrarTentativaTestes.cs
  Infraestrutura/ClienteGeminiTestes.cs, MontadorDoPromptTestes.cs, SchemaDaHistoriaTestes.cs
  Api/GeracaoApiTestes.cs, FabricaDaApi.cs (dublês do Gemini)
docs/ (ADR 011, spec §7/§6.3/§6.4/§13, camadas, guia com o user-secrets do Gemini)
```

Branch: `entrega/06-geracao-ia` (já criada). O `src/Idioma.Api/Idioma.Api.csproj` já tem o `UserSecretsId` (adicionado pelo `dotnet user-secrets init`): **commitar junto na Tarefa 5**.

---

### Tarefa 1: Serialização estrita e validador (Domínio, TDD)

- [ ] **Passo 1: serialização estrita** — em `SerializacaoDaHistoria.Opcoes`: `RespectNullableAnnotations = true`, `RespectRequiredConstructorParameters = true`; o enum `Emocao` com `JsonStringEnumConverter<Emocao>(allowIntegerValues: false)` (ajustar o atributo do enum ou as opções). Testes novos: campo obrigatório ausente (`falaSeguinte`, `trechos`, `opcoes`) → `JsonException`; `"emocao": 3` → `JsonException`; a história-base do café continua lendo.
- [ ] **Passo 2: `ValidadorDeHistoria`** — `public static IReadOnlyList<string> Validar(ConteudoDaHistoria conteudo, ContextoDaValidacao contexto)`, com `public sealed record ContextoDaValidacao(IReadOnlyCollection<string> Participantes, string Protagonista, IReadOnlyCollection<string> PalavrasDeReforco, int MaximoDePalavrasPorFrase = 14)`. Cada regra que falha acrescenta uma mensagem em português que cite o passo (`"Passo 7: ..."`) — essas mensagens vão para o `RegistroDeGeracao` e, na 2ª/3ª tentativa, de volta ao Gemini. Regras:
  1. Título e tituloPt preenchidos (≤ 120 caracteres); `situacao` preenchida.
  2. Começa com `narracao`; termina com `fala`; nunca duas interações seguidas.
  3. Exatamente 4 interações, uma de cada tipo.
  4. Falas (passos `fala` + `falaSeguinte`) entre 8 e 14.
  5. Todo `falante` (falas, `falaSeguinte`, escuta) é participante; `falaSeguinte` de `suaVez` e `completar` é do protagonista.
  6. Cada fala tem ao menos 1 trecho; todo trecho tem `en` e `pt` não vazios.
  7. Interações de opções: 2 a 4 opções, não vazias, sem repetição (comparação normalizada com `VerificadorDeRespostas.Normalizar`), `correta` dentro do intervalo; `pergunta` preenchida.
  8. `termo` de toda interação não vazio e ≤ 100 caracteres; idem `vocabulario[].en` (≤ 100) e `pt` (≤ 200).
  9. Escuta: `audio` não vazio e presente (normalizado, como sequência de palavras) numa fala **anterior** do mesmo `falante`.
  10. Completar: `respostas` com ao menos 1 item não vazio; `Normalizar(textoAntes + " " + respostas[0] + textoDepois)` == `Normalizar(texto da falaSeguinte)`.
  11. Sua vez: `Normalizar(opcoes[correta])` == `Normalizar(texto da falaSeguinte)`.
  12. Nível: cada frase (texto em inglês de cada fala, dividido por `.`, `!`, `?`) com no máximo `MaximoDePalavrasPorFrase` palavras.
  13. Reforço: se houver palavras de reforço, ao menos metade (arredondando para cima) aparece no texto em inglês das falas (normalizado).
  14. Narração em português não vazia (≤ 300 caracteres).
- [ ] **Passo 3: testes** (`ValidadorDeHistoriaTestes.cs`): a história-base do café passa sem erros; um teste por regra que a viola (partindo de uma cópia válida e alterando um ponto — use `with` nos records), conferindo que a mensagem cita o passo; reforço com 0, 2 e 3 palavras.
- [ ] **Passo 4:** `dotnet test` verde. Commit: "Torna a leitura da história estrita e adiciona o validador das regras da spec".

---

### Tarefa 2: Registro de geração e repositórios

- [ ] **Passo 1: entidade** `RegistroDeGeracao { Id, TemaId, UsuarioId, NumeroDaTentativa, Sucesso, Erros (string, um por linha, até 4000), DuracaoEmMs, HistoriaId?, CriadoEm }`. Configuração (`RegistrosDeGeracao`, FKs Restrict, índice `TemaId, CriadoEm`), migration `AdicionaRegistrosDeGeracao` (conferir que não mexe na seed de `Historias`; `has-pending-model-changes` limpo).
- [ ] **Passo 2: `IRepositorioDeGeracao`** (Aplicação): `void Adicionar(RegistroDeGeracao)`; `void AdicionarHistoria(Historia)`; `Task<IReadOnlyList<string>> SituacoesRecentes(int usuarioId, int temaId, int quantidade, ct)` (das histórias geradas do usuário no tema, mais recentes primeiro); `Task<Tema?> ObterTemaParaGeracao(string codigo, ct)` (com nível e participantes + personagens).
- [ ] **Passo 3: `IRepositorioDeHistorias`** ganha `Task<Historia?> ObterGeradaPronta(int usuarioId, string codigoDoTema, ct)` (a mais antiga Pronta de origem Gerada do usuário no tema, com tema/participantes) e `Task MarcarComoJogada(int historiaId, ct)` (só se for `Gerada` e `Pronta`; usa `ExecuteUpdateAsync`). `ObterPorId` passa a ignorar histórias `Gerando`/`Descartada`.
- [ ] **Passo 4:** implementações na Infraestrutura, DI, `dotnet test` verde (atualizar os dublês em `tests/Idioma.Testes/Aplicacao/Dubles.cs`). Commit: "Adiciona o registro das gerações e as consultas das histórias geradas".

---

### Tarefa 3: Caso de uso `GerarHistoria` e próxima história (TDD)

- [ ] **Passo 1: contratos** (`src/Idioma.Aplicacao/Geracao/`):

```csharp
public sealed record ParticipanteDoPedido(string Codigo, string Nome, string Personalidade, string JeitoDeFalar, bool Protagonista);

public sealed record PedidoDeGeracao(
    string Nivel, string RegrasDoNivel, string Tema, string Cenario,
    IReadOnlyList<string> Situacoes, IReadOnlyList<string> VocabularioAlvo,
    IReadOnlyList<ParticipanteDoPedido> Participantes,
    IReadOnlyList<string> SituacoesRecentes, IReadOnlyList<string> PalavrasDeReforco,
    IReadOnlyList<string> ErrosDaTentativaAnterior);

public interface IGeradorDeHistorias
{
    /// Devolve o JSON da história (schema da spec §7.2). Lança GeracaoIndisponivel se o serviço não responder.
    Task<string> Gerar(PedidoDeGeracao pedido, CancellationToken cancelamento);
}

public sealed record ProblemaDeRevisao(string Gravidade, string Descricao);

public interface IRevisorDeHistorias
{
    Task<IReadOnlyList<ProblemaDeRevisao>> Revisar(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido, CancellationToken cancelamento);
}

/// Sem chave configurada, cota esgotada ou serviço fora do ar.
public sealed class GeracaoIndisponivel(string mensagem) : Exception(mensagem);

public sealed record ResultadoDaGeracaoDto(bool Sucesso, int? HistoriaId, int Tentativas, IReadOnlyList<string> Erros);
```

- [ ] **Passo 2: testes** (`GerarHistoriaTestes.cs`, dublês com respostas em fila): sucesso na 1ª (salva Historia `Gerada`/`Pronta`/`UsuarioId`, título = tituloPt, 1 registro com Sucesso); JSON inválido na 1ª e válido na 2ª (2 registros; o 2º pedido leva os erros da 1ª em `ErrosDaTentativaAnterior`); validação falha 3× → `Sucesso = false`, nenhuma história, 3 registros com os erros; revisor com `erro` reprova e com só `sugestao` aprova (sugestões vão para `Erros` do registro com prefixo "Sugestão:"); `GeracaoIndisponivel` interrompe sem novas tentativas e registra; tema inexistente → `ErroDeValidacao`; o pedido traz as regras do nível, situações, participantes com protagonista e as situações recentes. Cada registro grava `DuracaoEmMs` (use `TimeProvider`).
- [ ] **Passo 3: implementar `GerarHistoria`** (`Executar(int usuarioId, string codigoDoTema, ct)`): monta o `PedidoDeGeracao` a partir do tema (situações e vocabulário-alvo são linhas dos campos do tema), até 3 tentativas: `Gerar` → `SerializacaoDaHistoria.Ler` (JsonException vira erro "JSON inválido: …") → `ValidadorDeHistoria.Validar` → `Revisar`; registra cada tentativa; aprovada → `AdicionarHistoria` + `Salvar`. Salvar os registros mesmo quando falha.
- [ ] **Passo 4: próxima história** — `ObterProximaHistoria.Executar` recebe `usuarioId` e devolve a gerada Pronta, se houver; senão a base. `RegistrarTentativa` chama `MarcarComoJogada` (dentro da mesma unidade de trabalho; ajustar o controller que passa o usuário). Testes: gerada tem prioridade; depois de jogada, volta a base; base nunca vira Jogada.
- [ ] **Passo 5:** DI, testes verdes. Commit: "Adiciona a geração de histórias com validação, revisão e até três tentativas".

---

### Tarefa 4: Cliente Gemini, prompt e schema (Infraestrutura)

- [ ] **Passo 1: `OpcoesDoGemini`** (seção `Gemini`): `Chave` (user-secrets), `Modelo` = `gemini-2.5-flash`, `UrlBase` = `https://generativelanguage.googleapis.com/v1beta`, `IntervaloMinimoEntreChamadas` = 7 s, `TempoLimite` = 120 s. `appsettings.json` traz tudo **menos a chave**.
- [ ] **Passo 2: `ClienteGemini`** (via `IHttpClientFactory`, singleton com `SemaphoreSlim` para serializar e respeitar o intervalo mínimo): `Task<string> GerarJson(string instrucaoDoSistema, string pedido, JsonNode schema, double temperatura, ct)` → `POST {UrlBase}/models/{Modelo}:generateContent` com cabeçalho **`x-goog-api-key`** (nunca a chave na URL nem em log), corpo `{ systemInstruction: { parts: [{ text }] }, contents: [{ role: "user", parts: [{ text }] }], generationConfig: { responseMimeType: "application/json", responseJsonSchema: <schema>, temperature } }`; devolve `candidates[0].content.parts[0].text`. Erros: sem chave → `GeracaoIndisponivel("Configure a chave do Gemini com dotnet user-secrets...")`; 429 → espera o `Retry-After` (ou 30 s) e tenta **uma** vez mais, depois `GeracaoIndisponivel`; 5xx/timeout → `GeracaoIndisponivel`; resposta bloqueada/sem candidatos → `InvalidOperationException` com o `finishReason` (vira erro de tentativa). Testes com `HttpMessageHandler` falso: corpo enviado (modelo, cabeçalho, schema, sem chave na URL), extração do texto, 429 com nova tentativa, sem chave, bloqueio.
- [ ] **Passo 3: `SchemaDaHistoria`** — JSON Schema do contrato §7.2 para o `responseJsonSchema`: objeto com `titulo`, `tituloPt`, `situacao`, `passos` (array com `anyOf` de 6 objetos, cada um com `tipo` em `enum` de um valor só e os campos obrigatórios do tipo), `vocabulario`; `emocao` com `enum` das 5 emoções; `falante` com `enum` dos códigos dos participantes (o schema é montado por pedido). Teste: a história-base do café valida contra o schema (usar `JsonSchema.Net` **só no projeto de testes**, ou validar a forma manualmente se preferir não adicionar pacote) e o schema tem `required` em todos os campos obrigatórios. **Conferir com uma chamada real** (Tarefa 5) que o modelo aceita o `anyOf`; se o Gemini recusar o schema, simplificar: `passos` como objeto único com `tipo` em `enum` e todos os campos opcionais (o validador pega o resto) — e registrar no ADR.
- [ ] **Passo 4: `MontadorDoPrompt`** — instrução do sistema (em inglês para o modelo, com as regras: nível e regras do nível; 8–14 falas; narração de abertura em português; exatamente 4 interações, uma de cada tipo, nunca seguidas; perguntas e opções de compreensão em português; opções de "sua vez" e "escuta" em inglês; `falaSeguinte` do protagonista repetindo exatamente a opção correta / a frase completada; o `audio` da escuta é um trecho dito antes pelo mesmo personagem; trechos curtos com tradução natural em português do Brasil; personalidade e jeito de falar de cada participante; evitar as situações recentes; usar as palavras de reforço; até 14 palavras por frase; sotaque/ortografia americanos) e o pedido do usuário (tema, cenário, situações possíveis, vocabulário-alvo, participantes, situações recentes, reforço). Na 2ª/3ª tentativa, acrescentar "A tentativa anterior foi reprovada por: …" com os erros. Incluir a história-base do café como **exemplo de formato** (apenas formato, pedindo situação diferente). Testes: o texto contém as regras, os participantes, as situações recentes e os erros anteriores quando houver.
- [ ] **Passo 5: `GeradorDeHistoriasGemini`** (temperatura 0,9) e **`RevisorDeHistoriasGemini`** (temperatura 0,2; schema `{ problemas: [{ gravidade: "erro"|"sugestao", passo: int, descricao: string }] }`; instrução: revisor de inglês A2 que só marca `erro` para gramática errada, frase não natural para um nativo americano, tradução errada ou que muda o sentido, opção correta ambígua ou mais de uma opção correta, conteúdo inadequado; descrições em português). DI (`AddHttpClient`, `Configure<OpcoesDoGemini>`). Commit: "Adiciona o cliente do Gemini com o prompt, o schema e o revisor".

---

### Tarefa 5: Endpoint, testes de API e teste real

- [ ] **Passo 1:** `POST /api/temas/{codigo}/historias` no `HistoriasController` → 201 `ResultadoDaGeracaoDto` com `Location: /api/historias/{id}` em caso de sucesso; 422 com o resultado quando as 3 tentativas falharem; 404 tema inexistente; 503 `GeracaoIndisponivel` (mensagem amigável). `GET /api/temas/{codigo}/proxima-historia` passa o usuário atual.
- [ ] **Passo 2: `FabricaDaApi`** troca `IGeradorDeHistorias` e `IRevisorDeHistorias` por dublês públicos (`GeradorDeHistoriasFalso` com fila de respostas; padrão = JSON da história-base do café com outro título) e define `Gemini:Chave` vazia — os testes nunca chamam o Gemini. Testes (`GeracaoApiTestes`, coleção "Api", independentes de ordem): gerar café → 201, depois `proxima-historia` devolve a gerada (id diferente de 1); jogar (POST tentativa) → próxima volta a ser a base; 3 respostas inválidas → 422 e a próxima continua a base; tema inexistente → 404; gerador indisponível → 503.
- [ ] **Passo 3: teste real com o Gemini** (a chave está no user-secrets do projeto da API; ambiente Development): subir a API com banco separado (`ConnectionStrings__Idioma` → `IdiomaVerificacao06`) e `Voz__PastaDosAudios` temporária; `POST /api/temas/cafe/historias`; anotar tempo, tentativas, erros de cada tentativa (consultar `RegistrosDeGeracao`), e se o `anyOf` foi aceito. Repetir até 3 gerações para ter noção da taxa de aprovação. Se a taxa for baixa por causa de uma regra mal calibrada, ajustar o prompt (não afrouxar a regra sem registrar no ADR). Ler a história gerada e conferir à mão que o inglês é natural e A2. Jogar a história gerada no navegador (Vite em porta própria; Edge headless via CDP; scripts em `C:\Users\NATANP~1\AppData\Local\Temp\claude\D--Projetos-ASP--NET-Idioma\05ee3940-e998-4e5e-a49e-cb0a439dee77\scratchpad\verif05\`) do início ao fim. **Nunca imprimir a chave** em logs, saídas ou relatórios. Ao final, parar tudo e apagar o banco `IdiomaVerificacao06` e a pasta temporária; guardar o JSON de uma história aprovada e os erros das reprovadas em `scratchpad\verif06\` para a documentação.
- [ ] **Passo 4:** commit (incluindo o `Idioma.Api.csproj` com `UserSecretsId`): "Adiciona o endpoint de geração de histórias".

---

### Tarefa 6: Documentação

- [ ] **ADR 011** "Geração de histórias com Gemini e validação em C#": modelo, saída estruturada (`anyOf` ou forma achatada, conforme o teste real), regras do validador e calibragem (14 palavras por frase), revisor com gravidade, tentativas e registro, intervalo entre chamadas, dados enviados ao Google (nenhum dado pessoal; plano gratuito pode usar os dados), gatilho manual até a 07, taxa de aprovação observada no teste real.
- [ ] **Spec:** §7.1–7.3 (o que foi decidido), §6.3 (`RegistroDeGeracao`), §6.4 (`POST /api/temas/{codigo}/historias`), §13.
- [ ] **Camadas:** Domínio (validador, serialização estrita, `RegistroDeGeracao`), Aplicação (`Geracao/*`, próxima história preferindo a gerada, Jogada), Infraestrutura (`Gemini/*`, configuração, migration), API (rota nova com exemplos de 201/422/503), `guias/configurar-ambiente.md` (como gravar a chave do Gemini no user-secrets, como gerar uma história com `Invoke-RestMethod`, onde ver os registros), glossário (Geração, Revisor, Registro de geração).
- [ ] Commit: "Documenta a geração de histórias com o Gemini".

---

### Tarefa 7: Verificação final, PR e merge

- [ ] `dotnet build`, `dotnet test`, `npm test --prefix web`, `npm run build --prefix web`.
- [ ] Descrição do PR `docs/planos/descricao-pr-entrega-06.md` (com a taxa de aprovação observada), push, `gh pr create --base main --title "Entrega 06: geração de histórias por IA"`, `gh pr merge --merge`.
