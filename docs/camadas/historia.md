# Tela da história (`web/src/historia/`)

A página `historia.html` busca a história na API — a próxima história de um tema (`?tema=<codigo>`) ou uma história específica para rejogar, aberta a partir do Histórico (`?id=<id>`, ver [front.md](front.md)) — e a conduz passo a passo: palco com os personagens animados no topo, histórico das falas com rolagem e um rodapé com um único botão (ver [ADR 006](../decisoes/006-tela-da-historia-hibrida.md)). Ao fim, registra a tentativa na API (ver "Resumo e registro da tentativa" abaixo).

## Arquivos

| Arquivo | Responsabilidade |
|---|---|
| `motor.ts` | Sequência de passos, respostas e placar. Não conhece tela, voz nem animação |
| `voz.ts` | Escolha da voz do navegador por personagem e tempo estimado de cada palavra (usado pelo fallback) |
| `fonemas.ts` | Fonema (IPA do Misaki) → visema do kit; início de cada palavra falada |
| `precarga.ts` | `PrecargaDeAudios`: fila de pedidos de áudio ao servidor, um por vez |
| `fala.ts` | `Narrador`: toca o áudio Kokoro do servidor (boca pelos fonemas) ou, em fallback, a Web Speech API |
| `sons.ts` | Sons curtos de acerto e erro, sintetizados com a Web Audio API |
| `cenarios.ts` | Cenário de cada tema (café, restaurante, saúde e farmácia, trabalho) |
| `palco.ts` | Personagens lado a lado: protagonista à esquerda, demais à direita |
| `elementos.ts` | Monta abertura, narração, fala, interação e resumo |
| `tela.ts` | `TelaDaHistoria`: orquestra motor, palco, narrador e elementos |
| `../historia.ts`, `../../historia.html` | Ponto de entrada da página (terceira entrada do Vite) |

## Fluxo

1. **Abertura** com o título; botão "Começar".
2. **Narração**: aparece no histórico; "Continuar" liberado na hora.
3. **Fala**: aparece no histórico e é dita no palco (expressão da fala, boca, trecho destacado, braço gesticulando). "Continuar" só libera quando o áudio termina.
4. **Interação**: o cartão entra no histórico e o botão vira "Verificar", liberado quando há resposta. Ao verificar: o rodapé fica verde ou vermelho, a protagonista comemora ou lamenta, um som toca e, no erro, a resposta certa aparece. Em "Sua vez" e "Completar", a fala seguinte é encenada antes de liberar o "Continuar".
5. **Resumo**: acertos, XP ganho e os termos errados (que voltarão nas próximas histórias a partir da entrega 07); "Voltar ao início".

## Motor (`motor.ts`)

`MotorDaHistoria` guarda só o índice do passo atual e as respostas já dadas; não toca em DOM. `avancar()` lança erro se a interação atual ainda não foi respondida; `responder()` lança erro se o passo não é uma interação ou já foi respondido.

`verificarResposta` trata as quatro interações:

- **Compreensão**, **Sua vez**, **Escuta**: a resposta certa é o índice `correta`; em "Sua vez" o resultado inclui a `falaSeguinte` a encenar.
- **Completar**: a resposta digitada passa por `normalizarResposta` (minúsculas, acentos removidos via `normalize('NFD')`, apóstrofos curvos unificados em `'`, dígitos preservados, demais símbolos trocados por espaço) e é comparada com as `respostas` normalizadas da mesma forma; uma resposta vazia nunca é considerada correta. A frase completa de exibição (`respostaCerta`) junta `textoAntes` + resposta + `textoDepois`, inserindo um espaço antes de `textoDepois` quando ele começa com letra ou dígito (`comEspacoSeNecessario`), para não colar palavras (ex.: "are" + "today." → "are today.").

## Resumo e registro da tentativa

Ao chegar ao fim da história (`TelaDaHistoria.finalizar`/`salvarTentativa`), a tela monta a lista de respostas a partir de `motor.respostas` (cada `RespostaRegistrada` guarda a `resposta` dada, de tipo `opcao` ou `texto`) e chama `registrarTentativa(historiaId, { iniciadaEm, respostas })` — `POST /api/historias/{id}/tentativas` (ver [api.md](../api.md) e [aplicacao.md](../aplicacao.md)). `iniciadaEm` é o instante em que o aluno clicou em "Começar" pela primeira vez.

- **Sucesso:** o resumo (`montarResumo`) usa os números devolvidos pelo servidor — acertos, total de interações, termos errados e XP ganho —, porque é a conferência do servidor que vale para o progresso, não o placar do motor no navegador (ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md)). O rodapé fica verde com "História concluída!" e o botão vira "Voltar ao início".
- **Erro** (ex.: a API não respondeu): o resumo usa os números do motor, sem XP (`montarResumo` sem o quarto argumento). O rodapé fica vermelho com "Não foi possível salvar o resultado." e o botão vira "Tentar de novo", que chama `salvarTentativa` de novo. Antes de mostrar o novo resumo, o anterior é removido (`mostrarResumo`), para não duplicar o card na tela.
- **Limitação conhecida:** esse reenvio não é idempotente — se o primeiro `POST` chegou a ser processado pelo servidor mas a resposta se perdeu no caminho, "Tentar de novo" grava a mesma história jogada uma segunda vez. Não há confirmação nem deduplicação; ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md).

## Voz (`fonemas.ts`, `precarga.ts` e `fala.ts`)

Desde a entrega 05, as falas tocam com a voz neural Kokoro, gerada no servidor (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [infraestrutura.md](infraestrutura.md)); a voz do navegador vira **fallback** para quando o áudio do servidor não está disponível.

### Fonemas → visemas (`fonemas.ts`)

`visemaDoFonema(simbolo)` mapeia cada fonema IPA devolvido pelo fonemizador Misaki (usado pelo Kokoro no servidor) para um visema do kit de personagens (ver [personagens.md](personagens.md)): vogais abertas e os ditongos que começam abertos (`a ɑ æ ʌ ɐ`, `I`/`W`) → `'A'`; vogais médias/fechadas, schwas e o ditongo `eɪ` (`e ɛ ə ɪ i ɚ ɜ`, `A`) → `'E'`; vogais arredondadas médias e os ditongos `oʊ`/`ɔɪ` (`o ɔ ɒ`, `O`/`Y`) → `'O'`; vogais arredondadas fechadas e `w` → `'U'`; `m b p` (lábios fechados) → `'X'`; `f v` (lábio nos dentes) → `'F'`; as demais consoantes → `'L'`. Marcas de tonicidade/alongamento (`ˈ ˌ ː`), espaços e pontuação não mudam a boca.

- `linhaDosVisemas(fonemas)`: as mudanças de visema ao longo do áudio (só quando o visema muda), terminando com `'X'` no fim do último fonema; uma pausa de pelo menos 0,15 s entre sons também fecha a boca.
- `inicioDasPalavras(fonemas)`: o tempo de início de cada palavra falada (primeiro fonema pronunciável depois de um espaço).
- `alinharPalavras(quantidadeFalada, escritas)`: o fonemizador nem sempre fala uma palavra por palavra escrita — números se expandem ("$5" → "five dollars") e travessões/reticências soltos não geram som. Esta função casa o índice de cada palavra **falada** com a palavra **escrita** correspondente, para o destaque de trecho (ver [front.md](front.md)) não escorregar; quando as contagens não batem, distribui as palavras do meio em proporção, mantendo alinhadas as de antes do primeiro número e depois do último.

### Pré-carga (`precarga.ts`)

`PrecargaDeAudios` pede ao servidor, em fila, os áudios da história — o servidor sintetiza **um de cada vez** (`GeradorDeVozKokoro`, ver [infraestrutura.md](infraestrutura.md)), então o front respeita essa ordem. `enfileirar(texto, personagem, lento)` pré-carrega sem que ninguém espere (chamado por `TelaDaHistoria.precarregarAudios` para todas as falas da história, ao abrir, em velocidade normal); `obter(...)` é para a fala que vai tocar agora — se já estava na fila de pré-carga, pula para a frente. As respostas ficam memoizadas por `personagem|velocidade|texto`. Depois de um `503` (`VozIndisponivelErro`), a fila descarta os pedidos de pré-carga pendentes (cada um daria 503 de novo) e só volta a pedir ao servidor passados 10 s; um pedido explícito (`obter`) tenta de novo mesmo durante essa pausa.

### `Narrador` (`fala.ts`)

`falar(personagem, texto, opcoes)` recebe também `codigoDoFalante` (para o servidor escolher a voz) e `aoMudarDePalavra`. Com pré-carga e código do falante, tenta nesta ordem:

1. `precarga.obter(texto, codigo, lento)`, com **tempo-limite de 8 s** — se estourar, ou qualquer passo seguinte falhar antes de o áudio começar a tocar (erro, `play()` rejeitado por autoplay bloqueado), cai para a voz do navegador (`falarComVozDoNavegador`, mantida como estava até a entrega 04); a síntese continua em segundo plano e fica no cache mesmo assim.
2. Toca o áudio (`new Audio(enderecoDoAudio(hash))`); quando `play()` resolve, `personagem.comecarAFalar()` e um laço de `requestAnimationFrame` lê `audio.currentTime` e aplica `linhaDosVisemas`/`inicioDasPalavras` (com `alinharPalavras` para achar a posição da palavra escrita).
3. Termina no `ended` (ou `error`/`interromper`): para o laço, `pararDeFalar()`, `aoMudarDePalavra(-1)`; uma vigia (`duracao * 1000 + 3000` ms) encerra a fala mesmo que o evento `ended` nunca chegue.

`interromper()` pausa o áudio atual (ou cancela a síntese do navegador) e resolve a fala interrompida — contrato igual ao de antes da entrega 05 (uma fala por vez).

### Voz do navegador (fallback)

`escolherVoz` prefere as vozes "Natural"/"Neural" em inglês com o nome preferido do personagem (`PERFIS_DE_VOZ`), depois o gênero pelo nome da voz, depois qualquer voz em inglês. `falarComVozDoNavegador` move a boca pelos limites de palavra do navegador (`onboundary`) quando eles vêm, ou por um tempo estimado (`planejarPalavras`) quando não vêm, com os mesmos três mecanismos de segurança de antes da entrega 05: a fala cai para a simulação por tempo se `onstart` não disparar em 1,5 s ou nunca informar limites de palavra; uma vigia encerra a fala mesmo sem `onend`/`onerror`; um erro antes de começar também cai para a simulação.

### Limitações conhecidas

- Pausas curtas entre fonemas quase não dão tempo de a boca fechar visivelmente.
- Um áudio descartado da pré-carga por causa de um `503` não volta a ser pedido sozinho — só quando alguém chamar `obter` por ele de novo (ex.: a fala realmente tocar).
- O botão "Devagar" pode cair na voz do navegador se a síntese sob demanda (sem pré-carga) passar dos 8 s de tempo-limite.

## Interações (`elementos.ts`)

| Tipo | Resposta | Verificação |
|---|---|---|
| Compreensão | Opção em português | Índice igual ao `correta` |
| Sua vez | Fala em inglês | Índice igual ao `correta`; depois encena `falaSeguinte` |
| Escuta | Opção em inglês, depois de ouvir o `audio` (toca sozinho e pelo botão "Ouvir") | Índice igual ao `correta` |
| Completar | Texto digitado | Igual a uma das `respostas`, ignorando maiúsculas, acentos e pontuação; depois encena `falaSeguinte` |

Os botões de opção marcam `aria-pressed` conforme a seleção. O campo de "Completar" tem `aria-label` e o autocomplete/autocapitalize desligados.

## Tradução por trecho

Cada trecho de fala (`montarFala`) tem a tradução guardada em `data-traducao` (mostrada ao passar o mouse, tocar ou focar pelo teclado, ver `TelaDaHistoria.ligarTraducao`) e, para quem usa leitor de tela, um `<span class="sr-only">` com a tradução ligado ao trecho por `aria-describedby`.

## Palco (`palco.ts`)

`Palco` recebe os participantes da história já na ordem que a API manda (protagonista, depois os não figurantes, depois os figurantes — `OrdemDoElenco` na Aplicação, ver [aplicacao.md](aplicacao.md)); uma ordenação estável só garante o protagonista primeiro. Valida que todos têm ficha no kit de personagens (se faltar uma, nenhum ator é criado) e monta um `<svg>` por personagem sobre o cenário do tema (`CENARIOS[codigoDoTema]`, de `cenarios.ts`). O protagonista fica à esquerda e gesticula com o braço direito; os demais ficam à direita (`--posicao` crescente) e gesticulam com o esquerdo.

A raiz do palco ganha `data-atores` (quantos personagens, usado pelo CSS para apertar o layout com 3) e cada ator ganha `data-lugar` — `esquerda` (protagonista), `meio` ou `ponta` (o último, sempre o figurante do tema) —, usado pelo CSS para posicionar o móvel de atendimento na frente de quem interage: só na frente do farmacêutico na farmácia (ponta), na frente de quem janta no restaurante (protagonista e meio, com o garçom em pé do lado) e na frente dos dois da direita no estúdio.

### Cenários (`cenarios.ts` e `historia.css`)

Desde a entrega 08, os 4 temas têm cenário próprio — marcação estática por tema (`CENARIOS`) estilizada em `historia.css` com a classe `palco-<tema>` para o fundo e elementos `cenario-*` com `position: absolute` e porcentagens, sem nenhuma arte do Canva (ver spec §15): café (balcão, quadro de cardápio, janela), restaurante (parede com quadros, janela noturna com lua, luminária e mesa com toalha e vela), saúde e farmácia (cruz verde, prateleiras de caixinhas coloridas e balcão) e trabalho (janelão, quadro de post-its e mesa com monitor).

Com 3 participantes (restaurante, saúde e trabalho — protagonista + 2), `.palco[data-atores="3"]` estreita cada ator para 42% da largura e centra os três em 17%/51%/84% do palco (em vez da divisão em duas metades usada com 2 personagens), para não se sobreporem demais nem no celular (390px) nem no desktop (1280px).

**Limitação conhecida:** no estúdio, a mesa de trabalho fica na frente dos dois personagens da direita (Maya e Mrs. Carter); a expressão "surpresa" da Maya (mãos no rosto) atrás da mesa fica visualmente estranha — aceito por ora, sem solução nesta entrega.

## `TelaDaHistoria` (`tela.ts`)

Monta o HTML da tela (barra superior, palco, histórico, rodapé, balão de tradução) dentro da raiz recebida e orquestra motor, palco e narrador conforme o fluxo acima.

Regras do botão principal e da rolagem:

- **Enter** aciona o botão principal de qualquer lugar da página, inclusive de dentro do campo do "Completar" (que mostra "concluir" no teclado virtual, `enterkeyhint="done"`); botões e links mantêm o próprio Enter.
- Cliques no botão principal nos primeiros 350 ms depois de ele mudar de papel são ignorados: o segundo clique de um duplo clique em "Verificar" não pula o resultado.
- O "Continuar" de uma fala só libera quando não há nenhuma fala em andamento: se o aluno tocar "ouvir de novo" numa fala anterior enquanto a atual é dita, o botão espera essa repetição terminar.
- O histórico rola até o fim ao receber um elemento e também quando o rodapé muda (no celular a mensagem de acerto/erro ocupa uma linha própria e encolhe o histórico).
- A mensagem do rodapé tem `role="status"`, para ser anunciada por leitores de tela. Como o `Palco` mede os pontos de giro dos personagens a partir do `<svg>` já renderizado (regra do kit, ver [personagens.md](personagens.md)), o construtor exige que a raiz já esteja anexada e visível no documento (`raiz.isConnected`); caso contrário lança erro.

## Testes

- `motor.test.ts`, `voz.test.ts`, `fonemas.test.ts`: lógica pura, ambiente Node.
- `palco.test.ts`, `elementos.test.ts`: happy-dom (o palco com o GSAP substituído por um dublê). `palco.test.ts` cobre, para os 4 temas, a montagem do cenário certo e, com 3 participantes, `data-atores="3"` e o `data-lugar` do figurante na ponta.
- `precarga.test.ts`: `fetch` falso — memoização, ordem de um pedido por vez, prioridade de `obter` sobre a fila, pausa depois de um `503` e que o erro não "envenena" o cache (uma nova tentativa funciona).
- `fala.test.ts`: happy-dom, com `Audio` e a Web Speech API substituídos por dublês — cobre o áudio do servidor (visemas na ordem, `ended`, erro cai no navegador, `play()` rejeitado cai no navegador), a simulação por tempo do navegador, a vigia de fim e a queda para simulação em erro.
- A `TelaDaHistoria` depende do navegador (voz real, animação) e é conferida jogando a história — com a API tendo o modelo Kokoro pronto (áudio do servidor) e sem ele (`Voz:Habilitada = false`, fallback do navegador).
