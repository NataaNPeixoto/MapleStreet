# Camada de domínio (`Idioma.Dominio`)

Contém as entidades do negócio. Não referencia nenhum outro projeto nem pacote.

## Entidades

| Entidade | O que representa |
|---|---|
| `Nivel` | Um nível da escala CEFR (ex.: A2). `Regras` descreve, em texto, os limites de gramática e vocabulário que a IA deve respeitar. |
| `Tema` | Um cenário dentro de um nível (Café, Restaurante...). Guarda descrição, cenário, situações possíveis e vocabulário-alvo (um item por linha), além das metas de conclusão: `MinimoDeHistorias` e `AcertoMinimo` (0,80 = 80%). `Ordem` define a posição do tema na tela inicial. |
| `Personagem` | Um personagem que fala nas histórias. `Personalidade` e `JeitoDeFalar` entram no prompt da IA. `Figurante` diferencia o elenco fixo de personagens de apoio (garçom, farmacêutico...). `Voz` guarda o nome da voz Kokoro (ex. `af_heart`), preenchida desde a entrega 05 (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)). |
| `TemaPersonagem` | Quem participa de cada tema; `Protagonista` marca quem conduz a história (a Lia em todos os temas do A2). |
| `Usuario` | Quem estuda. Por enquanto existe só o usuário 1; o login vem depois. |
| `Historia` | Uma história de um tema. `Conteudo` guarda o JSON do roteiro (ver abaixo); `Origem` diz se é `Base` (escrita à mão) ou `Gerada` (pela IA, a partir da entrega 06); `Situacao` em que ponto do ciclo está (`Gerando`, `Pronta`, `Jogada`, `Descartada`); `UsuarioId` é nulo nas histórias-base, que servem a qualquer usuário. |
| `Tentativa` | Uma vez em que o usuário jogou uma história até o fim: quando começou (`IniciadaEm`) e terminou (`ConcluidaEm`), quantos acertos de quantas interações (`Acertos`/`TotalDeInteracoes`), o XP ganho (`XpGanho`) e a lista de `Respostas`. `Acerto` (calculada, não mapeada pelo EF) é de 0 a 1; uma história sem interações conta como acerto total. |
| `RespostaDaTentativa` | Uma resposta dentro de uma tentativa: o índice do passo (`IndiceDoPasso`), o que foi respondido (`RespostaDada`: o índice da opção ou o texto digitado, sempre guardado como texto) e se estava `Correta`. |
| `PalavraDoUsuario` | Quantas vezes o usuário viu (`VezesVista`) e errou (`VezesErrada`) um termo do vocabulário, e quando foi a última vez (`UltimaVez`). `PrecisaDeReforco` (calculada) é verdadeira com ao menos um erro e taxa de erro (`VezesErrada`/`VezesVista`) de pelo menos `TaxaDeErroParaReforco` (25%). `NormalizarTermo` deixa o termo em minúsculas e sem espaços nas pontas, para usar como chave. |
| `RegistroDeGeracao` | Uma tentativa de gerar uma história com a IA, aprovada ou não (desde a entrega 06, ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)). `NumeroDaTentativa` vai de 1 a 3 dentro de uma mesma geração; `Erros` guarda um problema por linha (erros da validação ou do revisor, e sugestões com o prefixo "Sugestão:"), cortado em `TamanhoMaximoDosErros` (4000 caracteres); `HistoriaId` só é preenchido na tentativa aprovada. |

## Conteúdo da história

`ConteudoDaHistoria` (`Historias/ConteudoDaHistoria.cs`) é o roteiro de uma história: título em inglês e português, a situação e as listas de `Passos` e `Vocabulario`. É um **modelo de valor**, não uma entidade do EF — o mesmo formato que a IA vai produzir na entrega 06 — e por isso pode sair da Aplicação dentro do `HistoriaDto`, sem violar a regra de que entidades não saem da Aplicação.

`Passo` é uma hierarquia de registros, serializada pelo campo `tipo` (`[JsonPolymorphic]`/`[JsonDerivedType]`): `narracao` (`PassoDeNarracao`), `fala` (`PassoDeFala`) e as quatro interações `compreensao` (`PassoDeCompreensao`), `suaVez` (`PassoSuaVez`), `escuta` (`PassoDeEscuta`) e `completar` (`PassoDeCompletar`). `Emocao` é serializada em minúsculas (`neutra`, `feliz`, `triste`, `confusa`, `surpresa`).

`SerializacaoDaHistoria.Ler`/`Escrever` fazem a ida e volta com `System.Text.Json`. As opções usam `AllowOutOfOrderMetadataProperties = true` porque a IA não garante que o `tipo` venha antes das demais propriedades do passo. Um `tipo` desconhecido sempre gera `JsonException` (o .NET lança `NotSupportedException`, que é relançada como `JsonException` para manter um único tipo de erro de contrato).

**Leitura estrita (desde a entrega 06, ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)):** `RespectNullableAnnotations = true` e `RespectRequiredConstructorParameters = true` fazem um campo obrigatório ausente (ex. `falaSeguinte`, `trechos`, `opcoes`) virar `JsonException` em vez de ficar `null` em silêncio — importante porque a IA, diferente de código C#, não é obrigada a preencher todo campo do contrato. `Emocao` usa `ConversorDeEmocao` (`JsonStringEnumConverter<Emocao>(allowIntegerValues: false)`): `"emocao": 3` também é rejeitado, porque um número não diz nada sobre a emoção.

## Regras

### `VerificadorDeRespostas` (`Historias/VerificadorDeRespostas.cs`)

Confere uma resposta a partir do conteúdo da história. É a mesma conferência que o front faz em `web/src/historia/motor.ts` (`verificarResposta`/`normalizarResposta`), repetida no servidor porque o que vale para o XP, o progresso e as palavras de reforço é sempre a conferência do servidor — ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md).

- `EhInteracao` reconhece os quatro passos de interação (`PassoDeCompreensao`, `PassoSuaVez`, `PassoDeEscuta`, `PassoDeCompletar`); `TermoDa` devolve o termo de vocabulário de cada um.
- `Normalizar` deixa o texto em minúsculas, remove os acentos — só as marcas combinantes U+0300–U+036F (a mesma faixa do `normalize('NFD')` usado no front; outras marcas Unicode não caem nessa faixa e acabam trocadas por espaço na limpeza seguinte) —, unifica as variantes de apóstrofo (`‘`, `’`, `ʼ`, `` ` ``, `´`) em `'` e troca por espaço qualquer caractere que não seja letra, dígito, apóstrofo ou espaço, colapsando espaços repetidos.
- `EstaCorreta` compara o índice da opção escolhida com `Correta` nas três interações de opção; no "completar", normaliza o texto digitado e confere se bate com alguma das `Respostas` aceitas (também normalizadas) — uma resposta vazia nunca é aceita. Chamar com um passo que não é interação lança `ArgumentException`.

### `ValidadorDeHistoria` (`Historias/ValidadorDeHistoria.cs`)

Desde a entrega 06 (ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)): confere se uma história gerada pela IA pode virar **Pronta**. `Validar(ConteudoDaHistoria, ContextoDaValidacao)` devolve a lista de erros em português (vazia = aprovada); cada mensagem cita o passo (`"Passo 7: ..."`), porque essas mensagens vão para o `RegistroDeGeracao` e, na tentativa seguinte, voltam para o Gemini como motivo da reprovação. `ContextoDaValidacao` traz os códigos dos participantes do tema, o código do protagonista, as palavras de reforço pedidas e `MaximoDePalavrasPorFrase` (`MaximoDePalavrasPorFrasePadrao` = **14**, a mesma constante citada em `MontadorDoPrompt.InstrucaoDoGerador` na Infraestrutura — as duas nunca podem divergir).

15 regras, na ordem em que o código as aplica: (1) título/tituloPt/situacao preenchidos; (2) começa com narração, termina com fala, nunca duas interações seguidas; (3) exatamente 4 interações, uma de cada tipo; (4) 8 a 14 falas (`fala` + `falaSeguinte`); (5) todo falante é participante do tema, e a `falaSeguinte` de "sua vez"/"completar" é do protagonista; (6) toda fala tem ao menos 1 trecho, com `en`/`pt` preenchidos; (7) interações de opção têm de 2 a 4 opções não vazias e sem repetição (`VerificadorDeRespostas.Normalizar`), e `correta` dentro do intervalo; (8) `termo` (≤ 100 caracteres) e o vocabulário (`en` ≤ 100, `pt` ≤ 200) preenchidos; (9) o `audio` da escuta aparece, como palavras inteiras, numa fala **anterior** do mesmo falante — e a opção correta da escuta precisa ser o próprio `audio` (correção desta entrega: antes bastava ser "parecido"); (10) no "completar", `textoAntes + respostas[0] + textoDepois` (com o mesmo espaçamento do front, `comEspacoSeNecessario`) é igual ao texto da `falaSeguinte`; (11) em "sua vez", a `falaSeguinte` repete exatamente a opção correta; (12) nível: cada frase do texto em inglês tem no máximo `MaximoDePalavrasPorFrase` palavras; (13) reforço: se houver palavras pedidas, ao menos metade (arredondando para cima) aparece nas falas; (14) narração em português preenchida (≤ 300 caracteres); (15) narração, perguntas e dicas falam dos personagens em terceira pessoa, pelo nome — "você" nelas é erro (misturava o aluno com a personagem, ex. "Marcus pergunta se você quer… O que a Lia deveria responder?"); nas traduções das falas "você" continua permitido, porque é o personagem falando.

Dois pontos de atenção na contagem de palavras (regra 12) e na busca por palavras inteiras (regras 9 e 13), ambas via `VerificadorDeRespostas.Normalizar` e a expressão `[\p{L}\p{N}]+(?:['’][\p{L}\p{N}]+)*`: uma contração (`don't`) conta como **uma** palavra; um hífen **não** é reconhecido como parte da palavra, então `well-known` conta como **duas** — limitação conhecida, registrada no [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md). Um passo nulo dentro de `passos` (a IA pode devolver isso) gera um erro de validação por passo em vez de `NullReferenceException`, e interrompe a validação ali (os índices dos passos seguintes ficariam sem sentido); o mesmo vale para uma `falaSeguinte` ausente.

### `RegrasDeProgresso` (`Progresso/RegrasDeProgresso.cs`)

- `CalcularXp(acertos)` = `XpPorHistoria` (10) + `XpPorAcerto` (5) × acertos.
- `CalcularProgressoDoTema(tentativasDoTema, minimoDeHistorias, acertoMinimo)` devolve `ProgressoDoTema(HistoriasConcluidas, AcertoMedio, Concluido)`: agrupa as tentativas recebidas por `HistoriaId` e fica só com a mais recente de cada uma (`ConcluidaEm` decrescente); `HistoriasConcluidas` é o número de histórias distintas; `AcertoMedio` é a média do `Acerto` dessas últimas tentativas, **arredondada a 4 casas decimais** (`Math.Round(..., 4)`) antes de comparar com o mínimo; `Concluido` exige `HistoriasConcluidas >= minimoDeHistorias` **e** `AcertoMedio >= acertoMinimo`. Sem tentativas, devolve `(0, null, false)`.

Nenhuma dessas classes acessa banco ou qualquer outra camada; são funções puras, testadas em `tests/Idioma.Testes/Dominio/VerificadorDeRespostasTestes.cs`, `RegrasDeProgressoTestes.cs` e `ValidadorDeHistoriaTestes.cs` (a história-base do café passa sem erros; um teste por regra, violando-a a partir de uma cópia válida).
