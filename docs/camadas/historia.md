# Tela da história (`web/src/historia/`)

A página `historia.html` busca a história na API — a próxima história de um tema (`?tema=<codigo>`) ou uma história específica para rejogar, aberta a partir do Histórico (`?id=<id>`, ver [front.md](front.md)) — e a conduz passo a passo: palco com o interior da loja e os personagens animados, a conversa (histórico das falas) com rolagem e um rodapé com um único botão (ver [ADR 006](../decisoes/006-tela-da-historia-hibrida.md)). Ao fim, registra a tentativa na API (ver "Resumo e registro da tentativa" abaixo).

## Arquivos

| Arquivo | Responsabilidade |
|---|---|
| `motor.ts` | Sequência de passos, respostas e placar. Não conhece tela, voz nem animação |
| `voz.ts` | Escolha da voz do navegador por personagem e tempo estimado de cada palavra (usado pelo fallback) |
| `fonemas.ts` | Fonema (IPA do Misaki) → visema do kit; início de cada palavra falada |
| `precarga.ts` | `PrecargaDeAudios`: fila de pedidos de áudio ao servidor, um por vez |
| `fala.ts` | `Narrador`: toca o áudio Kokoro do servidor (boca pelos fonemas) ou, em fallback, a Web Speech API |
| `sons.ts` | Sons curtos de acerto e erro, sintetizados com a Web Audio API |
| `cenarios.ts` | Interior de cada loja (café, bistrô, farmácia, estúdio, mercado, estação e a loja genérica): peças SVG, janela com o céu da hora e o móvel da frente (`CENARIOS`, `cenarioDoTema`) |
| `cenarios-avenida.ts` | Interiores da Maple Avenue (B1, entrega 17): recepção do hotel, sala de reunião da agência, consultório e a sala vazia do apartamento (`CENARIOS_DA_AVENIDA`, espalhado em `CENARIOS`) |
| `cenarios-heights.ts` | Interiores da Maple Heights (B2, entrega 18): a redação, o salão da associação, a sala de reunião envidraçada e a sala do cineclube (`CENARIOS_DA_HEIGHTS`, espalhado em `CENARIOS`) |
| `pecas-do-palco.ts` | Peças comuns dos interiores: o embrulho `SVG`, as `DEFINICOES` (gradientes, inclusive o vidro fosco `pi-fosco`), `ceuDaJanela` e `luminaria` |
| `palco.ts` | Personagens lado a lado: protagonista à esquerda, demais à direita |
| `elenco.ts` | `elencoDaHistoria`: o palco usa o elenco **da história** — um falante que saiu do tema entra como convidado do kit e quem não fala sai do palco ([ADR 020](../decisoes/020-elenco-exclusivo-por-lugar.md)) |
| `elementos.ts` | Monta abertura, narração, fala, interação e o carimbo "certo!"/"quase!" |
| `resumo.ts` | O resumo "Conta fechada!": cupom, cartão fidelidade, "Pra levar no bolso" (`montarResumo` e as contas puras `textoDoAvanco`, `cupomDaLoja`, `itensDoCupom`, `contarFalas`, `graosDoCartao`, `palavrasParaLevar`, `textoDoResumo`) |
| `tela.ts` | `TelaDaHistoria`: orquestra motor, palco, narrador e elementos |
| `aviso.ts` | Aviso antes de rejogar uma história já jogada (`montarAvisoDeRejogar`, `textoDoAvisoDeRejogar`, `doTema`) |
| `../historia.ts`, `../../historia.html` | Ponto de entrada da página (terceira entrada do Vite) |

## Fluxo

0. **Aviso de rejogar** (desde 2026-12-05, só pelo tema — `?tema=`): se a API disser que a próxima história já foi jogada (`jaJogada`), antes de começar aparece um diálogo por cima da tela, com a fachada da loja (a mesma da rua, `fachadaDoTema` de `rua/predios.ts`). Com uma nova em preparo (`novaEmPreparo`): "Quase pronta!" — "A próxima história do {tema} está quase pronta. Quer jogar de novo esta enquanto isso?"; sem: "Esta você já conhece" — "Você já jogou esta história. Estamos preparando uma nova — quer jogar de novo esta enquanto isso?" ("do Café", "da Saúde e farmácia": `doTema`). Botões "Jogar de novo" (fecha e segue para o "Começar") e "Voltar à rua" (link para `/`). Aberto pelo Histórico (`?id=`), nunca aparece: `historia.ts` só passa `avisarSeJaJogada` sem `id` (e a API devolve os dois campos falsos pelo id). A dinâmica do jogo não muda.
1. **Abertura** com o título; botão "Começar".
2. **Narração**: aparece no histórico; "Continuar" liberado na hora.
3. **Fala**: aparece no histórico e é dita no palco (expressão da fala, boca, trecho destacado, braço gesticulando). "Continuar" só libera quando o áudio termina.
4. **Interação**: o cartão entra no histórico e o botão vira "Verificar", liberado quando há resposta. Ao verificar: o cartão ganha o carimbo "certo!" ou "quase!", o rodapé fica verde ("Muito bem!") ou vermelho ("Quase!" e a resposta certa), a protagonista comemora ou lamenta e um som toca. Em "Sua vez" e "Completar", a fala seguinte é encenada antes de liberar o "Continuar"; nas demais, o "Continuar" só libera quando nada mais está tocando (ex.: o áudio da escuta verificada antes de terminar).
5. **Resumo** ("Conta fechada!", por cima da tela): o destaque "Degrau concluído! Próximo: …" ou "Lugar concluído!" quando a tentativa avançou no lugar, o cupom da loja com as falas ouvidas, cada interação certa ou a revisar, os acertos e o XP, o cartão fidelidade e "Pra levar no bolso"; "Voltar pra rua" e "Pedir de novo" (a mesma história, `historia.html?id=`).

## Motor (`motor.ts`)

`MotorDaHistoria` guarda só o índice do passo atual e as respostas já dadas; não toca em DOM. `avancar()` lança erro se a interação atual ainda não foi respondida; `responder()` lança erro se o passo não é uma interação ou já foi respondido.

**Opções embaralhadas (entrega 18):** com `sorteio` (a página passa `Math.random` em `OpcoesDaTela.sorteio`), o motor embaralha as opções de cada interação (Fisher–Yates) e acompanha a `correta`: nas histórias-base a certa vinha quase sempre primeiro (112 de 126 perguntas) e dava para acertar sem ler. `motor.conteudo` já vem na ordem sorteada; a API continua recebendo o índice do conteúdo original (`indiceOriginal(indiceDoPasso, indice)`, usado ao montar a tentativa), então o backend confere como antes. Sem `sorteio` (os testes), a ordem é a do conteúdo.

`verificarResposta` trata as quatro interações:

- **Compreensão**, **Sua vez**, **Escuta**: a resposta certa é o índice `correta`; em "Sua vez" o resultado inclui a `falaSeguinte` a encenar.
- **Completar**: a resposta digitada passa por `normalizarResposta` (minúsculas, acentos removidos via `normalize('NFD')`, apóstrofos curvos unificados em `'`, dígitos preservados, demais símbolos trocados por espaço) e é comparada com as `respostas` normalizadas da mesma forma; uma resposta vazia nunca é considerada correta. A frase completa de exibição (`respostaCerta`) junta `textoAntes` + resposta + `textoDepois`, inserindo um espaço antes de `textoDepois` quando ele começa com letra ou dígito (`comEspacoSeNecessario`), para não colar palavras (ex.: "are" + "today." → "are today.").

## Resumo e registro da tentativa

Ao chegar ao fim da história (`TelaDaHistoria.finalizar`/`salvarTentativa`), a tela monta a lista de respostas a partir de `motor.respostas` (cada `RespostaRegistrada` guarda a `resposta` dada, de tipo `opcao` ou `texto`) e chama `registrarTentativa(historiaId, { iniciadaEm, respostas })` — `POST /api/historias/{id}/tentativas` (ver [api.md](../api.md) e [aplicacao.md](../aplicacao.md)). `iniciadaEm` é o instante em que o aluno clicou em "Começar" pela primeira vez.

- **Sucesso:** o resumo (`montarResumo`, em `resumo.ts`) usa os números devolvidos pelo servidor — acertos, total de interações, termos errados e XP ganho —, porque é a conferência do servidor que vale para o progresso, não o placar do motor no navegador (ver [ADR 009](../decisoes/009-progresso-calculado-das-tentativas.md)). Depois do registro, a tela pede `GET /api/inicio` só para ler o `xpTotal` da conta (cartão fidelidade); se essa chamada falhar, o cartão usa só o XP desta história. O resumo traz "Voltar pra rua" (`/`) e "Pedir de novo" (`historia.html?id=<id>`, sem o aviso de rejogar).
- **Erro** (ex.: a API não respondeu): o resumo usa os números do motor, sem XP (total "—", sem carimbo nem cartão), com o aviso `role="alert"` "Não foi possível salvar o resultado." e o botão "Tentar de novo", que chama `salvarTentativa` de novo (o botão fica "Salvando…" e não aceita um segundo clique). O resumo anterior é removido antes de mostrar o novo (`mostrarResumo`), para não duplicar.
- **O que o resumo mostra** (tudo de dados reais): título e loja por tema (`cupomDaLoja`: "Conta *fechada!*"/Maple Café, "Mesa *servida!*"/Bistro, "Receita *na mão!*"/Pharmacy, "Reunião *encerrada!*"/Studio 5, "Compra *feita!*"/Fresh Market (carimbo PAGO), "Bilhete *na mão!*"/Maple Station (carimbo VÁLIDO; desde a entrega 16); o nome da loja tem uma margem dos dois lados para nunca passar por baixo do carimbo — num cupom estreito, quebra em duas linhas); tema futuro: "História *concluída!*" com o nome do tema); a frase na voz de morador, na terceira pessoa (`textoDoResumo`: "Zero tropeço. Marcus entendeu tudo de primeira." / "Um tropeço no caminho. O que escapou volta nas próximas histórias — Marcus não se importa de repetir."); a dupla (protagonista e quem atende, do kit, felizes; quem atende acena); o cupom com o título da história e a hora, "Falas ouvidas" (`contarFalas`), uma linha por interação com o termo e "✓ certo"/"✕ revisar" (`itensDoCupom`, pelos termos errados do servidor), "Acertos: X de N", "Total da visita +XP" e o carimbo da loja (PAGO/PRONTO/FEITO); o **cartão fidelidade** (`graosDoCartao`): um grão a cada 10 XP, dez por cartão — com o XP total, o cartão atual (o resto de 100) e os grãos que vieram desta história (animação de "furar"); sem ele, só o XP desta história; e **"Pra levar no bolso"** (`palavrasParaLevar`): o vocabulário da história, com os termos errados marcados "volta nas próximas" (um termo errado fora do vocabulário entra no fim).
- **Degrau e lugar concluídos** (entrega 15): o servidor devolve no resultado `degrauConcluido`, `proximoDegrau` e `lugarConcluido`; a tela passa os três ao resumo (`avanco`) e `textoDoAvanco` escolhe o destaque — "**Degrau concluído!**" com "Próximo: Escolher" (ou "{degrau} ficou pra trás." sem próximo) e "**Lugar concluído!**" ("Todos os degraus do Café estão feitos…") quando o lugar fechou. Vai logo abaixo da frase do resumo, como uma plaquinha mostarda pregada torta no céu (verde no lugar concluído), com a etiqueta "✓ {degrau}"; `role="status"` (anunciado ao abrir) e sem animação com movimento reduzido. Sem avanço, ou com o registro falhando, não aparece.
- **Acessibilidade:** o resumo é uma `section` com `aria-labelledby` no título, que recebe o foco ao abrir; o resto da tela fica `inert` e o Enter global do botão principal é ignorado enquanto ele está aberto. O cartão fidelidade é uma imagem com rótulo ("Cartão fidelidade: 4 de 10 grãos, 4 nesta visita").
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

Os botões de opção marcam `aria-pressed` conforme a seleção. As opções ficam uma por linha; três opções vão lado a lado só quando todas têm até 18 letras (`cabemEmTresColunas`, que põe a classe `opcoes-tres`) e a caixa da interação tem 600 px ou mais (container query) — frases mais longas quebravam em duas linhas numa coluna de ~220 px no tablet. O campo de "Completar" tem `aria-label` e o autocomplete/autocapitalize desligados.

## Tradução por trecho

Cada trecho de fala (`montarFala`) tem a tradução guardada em `data-traducao` (mostrada ao passar o mouse, tocar ou focar pelo teclado, ver `TelaDaHistoria.ligarTraducao`) e, para quem usa leitor de tela, um `<span class="sr-only">` com a tradução ligado ao trecho por `aria-describedby`. Esses spans são `position: absolute`; o `.historico` tem `position: relative` para contê-los — sem isso eles escapavam da área de rolagem, esticavam o documento e, no celular, a página inteira rolava além do histórico (entrega 10).


## Ajuda do nível (entrega 17)

Cada `Historia` traz `nivel` (`codigo`, `nome`, `bairro`) e `ajuda` — a do nível **da história** (uma do A2 rejogada no B1 mantém a ajuda do A2), ver [ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md). A tela recua a ajuda assim (sem `ajuda`, vale a do A2):

| Campo | A2 (falso) | Verdadeiro (B1 hoje: perguntas, tradução e escuta; o Devagar travado fica para o B2) |
|---|---|---|
| `traducaoEscondida` | tocar, passar o mouse ou focar o trecho mostra a tradução (`data-traducao` + `sr-only`) | o trecho não tem tradução, foco nem `aria-describedby` (classe `trecho-sem-traducao`; só acende quando é dito); cada fala ganha o botão **"ver tradução"** (`aria-expanded`, `aria-controls`) que mostra/esconde a fala inteira em português (`.fala-traducao`, `lang="pt-BR"`) |
| `devagarSoDepoisDeOuvir` | "Devagar" sempre livre | a cada fala nova (e no áudio da escuta) o "Devagar" fica `aria-disabled`, tracejado, com `title` e `aria-describedby` ("Ouça a fala uma vez para liberar o Devagar") e a fala toca na velocidade normal; destrava quando ela termina |
| `perguntasEmIngles` | nada muda | o texto já vem em inglês do servidor; a pergunta, as opções da compreensão e a dica do Complete ganham `lang="en"` (leitor de tela com a pronúncia certa) |
| `escutaFraseInteira` | escuta de 2–5 palavras | opções da escuta sempre uma por linha (`opcoes-frases`, nunca três colunas), com a letra alinhada no alto da frase |

A abertura mostra o bairro ("Maple Avenue · Hotel") e a dica muda com a ajuda (`dicaDaAbertura`). O seletor de tradução da tela (`ligarTraducao`) só reage a `.trecho[data-traducao]`.

**Ajuda do B2 (entrega 18, [ADR 019](../decisoes/019-b2-maple-heights.md)).** Os campos novos são opcionais no tipo (`traducaoSoNoResumo`, `escutaFalaInteira`, `narracaoEmIngles`) e a tela os lê por `ajudaCompleta` (`api/ajuda.ts`), que trata os ausentes como `false`. Eles se somam aos do B1, com precedência:

| Campo | Falso | Verdadeiro (B2) |
|---|---|---|
| `traducaoSoNoResumo` (vale sobre `traducaoEscondida`) | a ajuda do B1 ou do A2 | nenhuma tradução na história: nem ao tocar, nem o "ver tradução" (`montarFala` com `traducaoSoNoResumo`); o **resumo** ganha a seção **"A conversa traduzida"** (`falasTraduzidas`: as falas e as falas seguintes de "Sua vez" e "Completar", na ordem, com o nome de quem fala, o inglês em `lang="en"` e o `pt` dos trechos em `lang="pt-BR"`), uma lista ordenada com título (`aria-labelledby`), numa coluna só (a conversa se lê de cima para baixo) |
| `devagarSoDepoisDeOuvir` | Devagar livre | já pronto desde a entrega 17 e conferido no B2: `aria-disabled` até a fala (ou o áudio da escuta) tocar uma vez |
| `escutaFalaInteira` (vale sobre `escutaFraseInteira`) | opções da escuta pela regra do B1 | opções uma por linha (`.opcoes-frases`) e quebrando linha sem estourar a caixa no celular (`.opcoes-falas`); o botão diz "Ouvir a fala" |
| `narracaoEmIngles` | narração sem `lang` (português) | `lang="en"` na narração (`montarNarracao(texto, true)`) |

A dica da abertura do B2 diz que "aqui é tudo em inglês: a tradução das falas fica guardada para o resumo, no fim" (sem falar em "ver tradução") e mantém a do Devagar.

Os cupons dos lugares do B2: **Heights Gazette** ("Matéria *publicada!*", carimbo CAPA), **Residents' Hall** ("Assembleia *encerrada!*", VOTO), **Heights Hub** ("Reunião *encerrada!*", FEITO) e **Heights Cine** ("Sessão *encerrada!*", FIM) — os carimbos "NA CAPA" e "VOTADO" encostavam no nome da loja no desktop e viraram palavras curtas.

Os cupons do resumo dos lugares do B1: **Avenue Hotel** ("Check-in *feito!*", carimbo VIP), **Avenue Creative** ("Entrevista *encerrada!*", FEITO), **Avenue Clinic** ("Consulta *encerrada!*", ALTA) e **Apartamento 12** ("Contrato *assinado!*", CHAVE; era FECHADO, que encostava no nome no desktop) — carimbos curtos para não encostar no nome da loja.

## Protagonista da história (entrega 20)

Desde a entrega 20 ([ADR 021](../decisoes/021-dois-protagonistas.md)), a `HistoriaDto` traz `protagonista` (`{ codigo, nome }`: a Lia ou o Noah) e `personagens` com só esse protagonista. As versões do Noah das histórias-base (ids 2001–2042) têm o falante `noah` e os textos no masculino; o áudio do `noah` sai da voz misturada `am_fenrir+am_puck`. No front, o palco e o resumo seguem o protagonista **da história** (não o da conta: rejogar pelo Histórico uma história jogada com a Lia mostra a Lia): o kit tem a ficha `noah`, o `Palco` põe o protagonista à esquerda (o Noah gesticula e comemora como a Lia), o resumo mostra a dupla Noah e Marcus e o nome acessível do palco diz "Café, com Noah e Marcus". `elencoDaHistoria` também garante que `historia.protagonista` fique marcado e em primeiro no elenco (entra pela ficha do kit se faltar); com o elenco certo, a história volta igual. A voz de reserva do navegador (`PERFIS_DE_VOZ`) tem um perfil masculino para o `noah`. Os textos da história já vêm no gênero certo da API; os textos fixos da tela não citam o protagonista.

## Palco (`palco.ts`)

`Palco` recebe os participantes da história já na ordem que a API manda (protagonista, depois os não figurantes, depois os figurantes — `OrdemDoElenco` na Aplicação, ver [aplicacao.md](aplicacao.md)); uma ordenação estável só garante o protagonista primeiro. Valida que todos têm ficha no kit de personagens (se faltar uma, nenhum ator é criado) e monta um `<svg>` por personagem dentro do interior da loja do tema (`cenarioDoTema`, de `cenarios.ts`; tema sem interior próprio → loja genérica, `palco-generico`). O protagonista fica à esquerda e gesticula com o braço direito; os demais ficam à direita (`--posicao` crescente) e gesticulam com o esquerdo.

A raiz do palco ganha `data-atores` (quantos personagens, usado pelo CSS para apertar o layout com 3) e cada ator ganha `data-lugar` — `esquerda` (protagonista), `meio` ou `ponta` (o último, sempre o figurante do tema) —, usado pelo CSS para posicionar o móvel de atendimento na frente de quem interage: só na frente do farmacêutico na farmácia (ponta), na frente de quem janta no restaurante (protagonista e meio, com o garçom em pé do lado), na frente dos dois da direita no estúdio e, desde a entrega 16, só na frente da Rosa no mercado (o caixa) e do Frank na estação (o guichê), ambos na ponta.

### Interiores (`cenarios.ts` e `historia.css`)

Desde a etapa 2 da entrega 14 ([ADR 016](../decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md)), o palco é o **interior de cada loja** da Maple Street, no estilo do protótipo `prototipos/mundo-vivo.html` (que só desenhava o café; os outros três seguem a mesma linguagem):

| Tema | Parede e piso | Peças | Móvel da frente |
|---|---|---|---|
| Café | creme, rodapé e tábuas de madeira | janela, prateleira com potes e xícaras, quadro "today" com preços, duas luminárias | balcão de madeira na frente do Marcus (ponta), que fica um pouco mais alto, atrás dele |
| Bistrô (restaurante) | creme com lambri vinho, piso escuro | janela em arco, dois quadros, prateleira de garrafas, luminária sobre a mesa | mesa com toalha xadrez, vela, prato e taça na frente de quem janta (protagonista e meio); o garçom (ponta) em pé à direita, por cima |
| Farmácia (saúde) | azulejos verde-água | janela, cruz verde que acende, prateleiras de caixinhas, luminária | balcão branco com faixa verde, sacolinha e caixa registradora só na frente do farmacêutico (ponta) |
| Estúdio (trabalho) | parede clara, piso de madeira | janelão com a cidade, quadro de post-its com gráfico, duas luminárias | mesa com monitor e caneca na frente dos dois da direita |
| Mercado (entrega 16) | creme com faixa oliva, piso de ladrilho | janela com toldo listrado, placa "AISLE 3" pendurada, prateleiras de frutas, latas e caixas, luminária | o caixa (esteira escura, frente oliva) com sacola de compras e registradora só na frente da Rosa (ponta) |
| Estação (entrega 16) | azulejo creme sobre lambri ameixa, piso de pedra | janela em arco com o céu da hora e o trem azul na plataforma, quadro "DEPARTURES" com as linhas em forma (sem texto pequeno), relógio de parede, luminária | o guichê (madeira e ameixa, filete dourado) com a impressora e bilhetes só na frente do Frank (ponta) |
| Hotel (B1, entrega 17) | papel de parede creme com bolinhas douradas, lambri bordô e carpete listrado | janela em arco com cortinas, quadro de chaves numeradas, três relógios do mundo, lustre | balcão de mármore bordô com filete dourado, sineta e livro de hóspedes só na frente da Sofia (ponta) |
| Entrevista (B1) | parede clara, rodapé grafite, piso de cimento | janelão com a cidade, mural de referências (paleta, foto, post-its), planta alta, duas luminárias | mesa comprida de reunião (notebook, portfólio, copo d'água) na frente de todos — entrevista é conversa de mesa |
| Consulta (B1) | azul-claro com lambri e filete azul, piso claro | janela com a metade de baixo de vidro fosco, tabela de letras, pôster do coração, armário de vidro, luminária | mesa branca com faixa azul, prancheta e medidor de pressão só na frente da Dana (ponta) |
| Apartamento (B1) | parede nua com as marcas dos quadros que saíram, rodapé branco, piso de tacos | porta da varanda (grade e vaso), placa "FOR RENT" encostada, lâmpada pelada | caixas de mudança no canto, na frente do Mr. Russo (ponta) |
| Jornal (B2, entrega 18) | parede verde-clara, rodapé verde, piso de tacos escuros | janelão com a cidade, mural de primeiras páginas, relógio do fechamento ("DEADLINE"), pilhas de jornal no chão, duas luminárias | mesa da editora (máquina de escrever, provas, lápis) só na frente da ponta |
| Assembleia (B2) | parede creme com lambri azul e filete dourado, piso de madeira | janela em arco, bandeirolas, bandeira da associação, quadro de avisos "VOTE!", luminária | mesa da diretoria verde (sineta, jarra d'água, pauta) só na frente da ponta (o elenco vem `lia, presidente, chefe`: a Mrs. Carter fica na ponta) |
| Escritório (B2) | parede clara, rodapé grafite, piso cinza | parede de vidro com a vista, tela com o gráfico de barras, quadro branco com a curva subindo, planta, duas luminárias | mesa de vidro comprida (notebook, café, relatório) na frente de todos — reunião é conversa de mesa |
| Cineclube (B2) | parede vinho escura, filete dourado, carpete listrado | a tela entre cortinas de veludo, o facho do projetor, arandelas que acendem, janelinha alta com o céu da hora | a fileira de poltronas na frente de todos |

- **Peças soltas:** cada peça é um SVG com o próprio `viewBox` (sem deformar) posicionado com unidades do palco — o `.palco` é um container de tamanho (`container-type: size`) e as larguras são `min(<n>cqw, <m>cqh)` —, então nada some nem estica no palco estreito (celular em pé), largo (tablet) ou quase quadrado (desktop, celular deitado). Os móveis da frente (`.cenario-movel`) usam `preserveAspectRatio="none"` (são faixas lisas) e os objetos sobre eles são SVGs à parte.
- **Hora do dia:** a janela mostra o céu da hora — o gradiente usa os tokens `--ceu-1…4` direto no `stop-color`, com o sol (de manhã mais baixo), a lua crescente e estrelas à noite, e a silhueta da rua com as janelas acesas (`--fundo`, `--fundo-janela`). O interior e os móveis recebem `filter: var(--interior)` (nenhum de manhã e à tarde, sépia leve no fim de tarde, mais escuro à noite) e as luminárias brilham com `opacity: var(--lampadas)` (0,15 → 1 à noite); os personagens, um tom mais leve (`--interior-gente`). Esses tokens ficam no topo de `historia.css`.
- **Atores:** caixas com a proporção do recorte (320 × 345), centradas por `--centro` (com 2 personagens, 26 % e 74 %; com 3, 17 %, 51 % e 84 %) e com altura `min(90cqh, 50cqw)` (`45cqw` com 3; no desktop, `min(66cqh, 41cqw)`/`min(62cqh, 38cqw)`). O nome do falante aparece numa pílula escura sobre a cabeça.
- **Camadas:** protagonista `z-index: 3`, os da direita 1; o balcão do café e da farmácia, a mesa do estúdio, o caixa do mercado e o guichê da estação, 2 (cobrem só quem está atrás deles); a mesa do bistrô, 4, com o garçom em 5; na farmácia, no mercado e na estação quem está no meio (a cliente, a Grace, o Theo) fica em 3, na frente do móvel.
- O nome acessível do palco descreve a cena ("Cena: Café, com Lia e Marcus", `descreverCena`); todo o cenário é `aria-hidden`.

**Limitação conhecida:** no estúdio, a mesa de trabalho fica na frente dos dois personagens da direita (Maya e Mrs. Carter); a expressão "surpresa" da Maya (mãos no rosto) atrás da mesa fica visualmente estranha — aceito por ora.

## `TelaDaHistoria` (`tela.ts`)

Monta o HTML da tela (barra superior, palco, histórico, rodapé, balão de tradução) dentro da raiz recebida e orquestra motor, palco e narrador conforme o fluxo acima.

Regras do botão principal e da rolagem:

- **Enter** aciona o botão principal de qualquer lugar da página, inclusive de dentro do campo do "Completar" (que mostra "concluir" no teclado virtual, `enterkeyhint="done"`); botões e links mantêm o próprio Enter.
- Cliques no botão principal nos primeiros 350 ms depois de ele mudar de papel são ignorados: o segundo clique de um duplo clique em "Verificar" não pula o resultado.
- O "Continuar" de uma fala só libera quando não há nenhuma fala em andamento: se o aluno tocar "ouvir de novo" numa fala anterior enquanto a atual é dita, o botão espera essa repetição terminar.
- O histórico rola até o fim ao receber um elemento e também quando o rodapé muda (no celular a mensagem de acerto/erro ocupa uma linha própria e encolhe o histórico).
- A mensagem do rodapé tem `role="status"`, para ser anunciada por leitores de tela. Como o `Palco` mede os pontos de giro dos personagens a partir do `<svg>` já renderizado (regra do kit, ver [personagens.md](personagens.md)), o construtor exige que a raiz já esteja anexada e visível no documento (`raiz.isConnected`); caso contrário lança erro.

## Visual (`historia.css`)

Desde a etapa 2 da entrega 14 a tela segue a direção "Mundo vivo" ([ADR 016](../decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md)): `historia.ts` importa `visual/base.css` (tokens por hora, fontes Young Serif/Shrikhand/Schibsted Grotesk, `.botao`) e liga o `RelogioDaRua` (`?hora=`, a escolha guardada na rua ou o relógio). Só a aparência mudou; o fluxo, os tempos e a acessibilidade continuam os mesmos.

- **Barra do topo:** "x" (`botao-sair`, 44 px, "Sair da história e voltar pra rua"), o lugar e o degrau da história ("**Café** · Degrau 2 de 3 · Escolher", de `historia.tema`, `historia.degrau` e `tema.totalDeDegraus`; até duas linhas no celular estreito, sem passar da altura dos botões; no celular deitado, uma linha ao lado do progresso) sobre o progresso mostarda e a pílula "Devagar" (escura quando ligada, `aria-pressed="true"`).
- **Palco:** o interior da loja (ver acima), com contorno de tinta (roxo à noite) e cantos de 26 px (32 px no desktop).
- **Abertura:** "Maple Street · {tema}" (olho no acento) e o título em Young Serif.
- **Narração:** centralizada, em itálico, entre "~" mostarda.
- **Falas:** balões com contorno e sombra de tinta — protagonista à esquerda (amarelo, canto inferior esquerdo reto), os demais à direita (verde) —, nome em maiúsculas dentro do balão, o texto em Young Serif marcado `lang="en"`; o botão de ouvir é um círculo verde-placa ao lado do balão; a fala atual ganha um halo mostarda; o trecho sendo dito fica com fundo amarelo (karaokê).
- **Interação:** cartão com a pílula do tipo (Compreensão, Sua vez, Escuta, Complete), a pergunta e as opções como **balões de fala** (canto inferior esquerdo reto) com a letra A/B/C decorativa; em "Sua vez" e "Escuta" o texto da opção é `lang="en"`. Selecionada: contorno e sombra na cor do texto; verificada: a certa verde com ✓, a errada escolhida vermelha, riscada, com ✕. O **carimbo** "certo!"/"quase!" (Shrikhand, girado, `aria-hidden`) cai no canto do cartão. O "Complete" é uma linha em Young Serif com o campo sublinhado.
- **Rodapé ("bandeja"):** o botão principal é o `.botao` da base (pílula com a costura do toldo e a seta), largura toda; no acerto a bandeja fica verde-clara com o ícone ✓, "Muito bem!" e "Essa ficou certinha."; no erro, vermelho-clara com ✕, "Quase!" e "Resposta certa: “…” — essa volta nas próximas histórias."; o botão acompanha a cor.
- **Tradução:** o balãozinho escuro sobre o trecho (mouse, toque, foco), como antes.
- **Resumo:** por cima da tela (`.resumo`, `position: absolute; inset: 0`, rola por dentro), com o céu da hora atrás; no celular, uma coluna (cabeça, dupla, cupom, "Pra levar no bolso", botões); no desktop, duas (cabeça, dupla e palavras à esquerda; cupom à direita); no celular deitado, palavras e cupom lado a lado, sem a dupla. O cupom "imprime" ao entrar e o carimbo e os grãos novos caem em seguida (sem animação com `prefers-reduced-motion`).
- **Erro ao abrir a história:** `.erro-pagina` da base com a marca, o lote em obra (`fachadaDaObra`), "Esta loja não abriu", a mensagem e "Voltar pra rua".

## Responsividade (`historia.css`)

A tela ocupa `100dvh` e só o histórico rola; a página nunca rola (`scrollHeight == innerHeight`).

| Faixa | Layout |
|---|---|
| Celular em pé e tablet (< 900 px de largura, ou altura ≤ 520 px em retrato) | Coluna única em grade: barra, palco (`clamp(190px, 36dvh, 360px)`), conversa, rodapé; a mensagem do rodapé fica numa linha própria, acima do botão de largura toda |
| Desktop (≥ 900 px de largura **e** > 520 px de altura) | Duas colunas (1,15fr / 0,85fr, mínimo 360 px): palco à esquerda ocupando a altura toda; conversa e a bandeja (cartão com borda) à direita; barra atravessando as duas. Atores menores (`min(66cqh, 41cqw)`) para ver a loja em volta |
| Celular deitado (`orientation: landscape` e altura ≤ 520 px) | Grade de duas colunas (45/55): palco à esquerda; conversa e bandeja à direita; barra compacta atravessando as duas. Balões, opções, carimbo e bandeja mais compactos. As regras de desktop não valem aqui |

Na entrega 11, com o palco virando cartão (margem e borda), a página continuou sem rolar (`scrollHeight == innerHeight`) na abertura, na fala, na interação, no acerto, no erro e no resumo dos 4 temas em 390×844 e 844×390, e do café também em 360×740, 768×1024 e 1366×800.

**Aviso de rejogar** (`mostrarAvisoDeRejogar`): `role="dialog"` com `aria-modal`, `aria-labelledby` (título) e `aria-describedby` (texto); abre com o foco em "Jogar de novo"; enquanto aberto, os outros filhos da raiz ficam `inert` (fora do foco e dos cliques) e o Enter global do botão principal é ignorado; Esc fecha como "Jogar de novo"; ao fechar, o foco vai para o "Começar". No CSS (`.aviso-rejogar`), cobre a `.tela-historia` (que ganhou `position: relative`) com `position: absolute; inset: 0` — nunca estica a página; em pé, a fachada fica em cima e os botões empilhados; no celular deitado, o cartão vira duas colunas (fachada à esquerda, botões lado a lado); a entrada (sobe 12 px) some com `prefers-reduced-motion`. Conferido no Edge (2026-12-05) em 390×844, 844×390 e 1366×800, com os dois textos: `scrollHeight == innerHeight` em todos.

Medidas conferidas no Edge (entrega 10), na primeira interação do café: 360×740 → palco 266, histórico 331, rodapé 87; 390×844 → 304/397/87; 768×1024 → 320/542/74; 844×390 → barra 40, palco 350, histórico 290, rodapé 60; 740×360 → 320/260/60; 932×430 → 390/330/60.

Na etapa 2 da entrega 14 (Mundo vivo), conferido no Edge headless com uma API e um banco próprios de verificação, jogando as 4 histórias-base inteiras em 390×844, 844×390 e 1366×800, de manhã e à noite (ver "Conferência visual da etapa 2" no fim do arquivo).

## Testes

- `motor.test.ts`, `voz.test.ts`, `fonemas.test.ts`: lógica pura, ambiente Node.
- `elementos.test.ts` também cobre a letra decorativa das opções, o texto das opções sem HTML, o carimbo "certo!"/"quase!" (uma vez, decorativo, também no Complete) e o `lang="en"` das falas e das opções de "Sua vez".
- `resumo.test.ts` (happy-dom): o cupom de cada loja e da genérica, as linhas por interação pelos termos errados do servidor, a contagem de falas, o cartão fidelidade (com e sem XP total, virando o cartão, cartão cheio), "Pra levar no bolso", a frase sem "você", o resumo com os números do servidor, os links "Voltar pra rua"/"Pedir de novo" (`?id=`), o resumo sem salvar (sem XP, cartão e carimbo; aviso e "Tentar de novo"), o texto da API sem HTML e a dupla do kit.
- `palco.test.ts`, `elementos.test.ts`: happy-dom (o palco com o GSAP substituído por um dublê). `palco.test.ts` cobre, para os 6 lugares do A2, o interior certo (janela com o céu da hora, luminária, peça própria, o móvel da frente fora do interior, tudo `aria-hidden`), a loja genérica de um tema sem interior e, com 3 participantes, `data-atores="3"` e o `data-lugar` do figurante na ponta.
- `precarga.test.ts`: `fetch` falso — memoização, ordem de um pedido por vez, prioridade de `obter` sobre a fila, pausa depois de um `503` e que o erro não "envenena" o cache (uma nova tentativa funciona).
- `fala.test.ts`: happy-dom, com `Audio` e a Web Speech API substituídos por dublês — cobre o áudio do servidor (visemas na ordem, `ended`, erro cai no navegador, `play()` rejeitado cai no navegador), a simulação por tempo do navegador, a vigia de fim e a queda para simulação em erro.
- Entrega 15: `tela.test.ts` confere a barra com o lugar e o degrau (escapados) e o destaque no resumo depois do registro (com e sem avanço); `resumo.test.ts`, `textoDoAvanco` (degrau com próximo, lugar concluído, sem avanço) e o destaque montado (`role="status"`, etiqueta do degrau, plaquinha verde do lugar, nome escapado).
- `tela.test.ts`: happy-dom, com narrador, palco, pré-carga e sons dublês — o "Continuar" da escuta verificada com o áudio tocando só libera quando o áudio termina; sem nada tocando, libera na hora. Desde 2026-12-05, também o aviso de rejogar: os dois textos, o diálogo acessível com o foco em "Jogar de novo" e o resto inerte, "Jogar de novo" fechando e a história começando, "Voltar à rua" levando a `/`, Esc, e que não aparece sem `jaJogada` nem sem `avisarSeJaJogada` (Histórico); e `doTema`. Desde a etapa 2: o rodapé do acerto ("Muito bem!", carimbo "certo!") e do erro ("Quase!" com a resposta certa), o nome do palco (`descreverCena`) e o resumo — números do servidor e cartão com o XP total, foco no título e resto `inert`; sem `GET /api/inicio`, o cartão só com o XP da história; registro com erro → placar do motor e "Tentar de novo" trocando o resumo sem duplicar; Enter ignorado com o resumo aberto.
- Entrega 17 (B1): `elementos.test.ts` cobre a fala com a tradução escondida (trechos sem tradução nem foco, "ver tradução" com `aria-expanded`/`aria-controls` revelando e escondendo a fala inteira, destaque da palavra dita intacto), a dica da abertura, o `lang="en"` da pergunta/opções/dica com perguntas em inglês e as opções da escuta da frase inteira uma por linha; `tela.test.ts`, a abertura com o bairro, o trecho que não mostra tradução no B1 (e mostra no A2), o "Devagar" travado até a fala terminar de tocar (clique ignorado, `aria-disabled`, `aria-describedby`) e livre sem essa ajuda, e `doTema` dos lugares da avenida; `palco.test.ts`, os 4 interiores da avenida; `resumo.test.ts`, os cupons do B1.
- Entrega 18 (B2): `elementos.test.ts` cobre a fala sem tradução nem "ver tradução" com a tradução só no resumo, a dica da abertura do B2, o `lang="en"` da narração e a escuta da fala inteira (opções `.opcoes-falas`, "Ouvir a fala"); `tela.test.ts`, uma história do B2 (narração em inglês, trecho sem tradução, nada em português na conversa, Devagar travado até ouvir); `palco.test.ts`, os 4 interiores da Heights; `resumo.test.ts`, os cupons do B2, `falasTraduzidas` e a seção "A conversa traduzida" (só no B2).
- `estilos.test.ts`: lê `historia.css` e `visual/base.css` (`?raw`; o `vite.config.ts` libera o CSS no Vitest) e confere as regras que mantêm a página sem rolagem (`.historico` contendo os `.sr-only`), o layout de paisagem, o de desktop (duas colunas, só com altura > 520 px), o resumo absoluto com rolagem própria, o palco como container de tamanho com os atores medidos em `cqh`/`cqw`, as luzes e o céu por hora e o movimento reduzido; desde 2026-12-05, que o aviso de rejogar é absoluto dentro da tela (`inset: 0`) e tem o layout de duas colunas no celular deitado. O layout em si é conferido no navegador nos tamanhos da tabela acima.
- O restante da `TelaDaHistoria` depende do navegador (voz real, animação) e é conferida jogando a história — com a API tendo o modelo Kokoro pronto (áudio do servidor) e sem ele (`Voz:Habilitada = false`, fallback do navegador).

### Conferência visual da etapa 2 (entrega 14)

Edge headless (CDP) com uma API e um banco próprios de verificação, jogando as 4 histórias-base inteiras em 390×844, 844×390 e 1366×800, de manhã e à noite (24 partidas; a partir da segunda de cada tema, com o aviso "Esta você já conhece"): 273 medições — abertura, primeira fala, cada tipo de interação antes e depois de verificar (acerto e erro), aviso e resumo — todas com `scrollHeight == innerHeight` e `scrollWidth == innerWidth`. Uma passada curta com a voz Kokoro ligada (café, 390×844, fim de tarde) conferiu o áudio do servidor tocando, a boca e o karaokê acompanhando e o "Continuar" liberado só no fim do áudio; as demais partidas usaram o fallback do navegador (`Voz:Habilitada = false`, para poupar memória).
