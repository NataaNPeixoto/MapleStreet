# Tela da história (`web/src/historia/`)

A página `historia.html?tema=<codigo>` busca a próxima história do tema na API e a conduz passo a passo: palco com os personagens animados no topo, histórico das falas com rolagem e um rodapé com um único botão (ver [ADR 006](../decisoes/006-tela-da-historia-hibrida.md)).

## Arquivos

| Arquivo | Responsabilidade |
|---|---|
| `motor.ts` | Sequência de passos, respostas e placar. Não conhece tela, voz nem animação |
| `voz.ts` | Escolha da voz do navegador por personagem e tempo estimado de cada palavra |
| `fala.ts` | `Narrador`: faz um personagem falar com a Web Speech API, mexendo a boca |
| `sons.ts` | Sons curtos de acerto e erro, sintetizados com a Web Audio API |
| `cenarios.ts` | Cenário de cada tema (hoje, o café) |
| `palco.ts` | Personagens lado a lado: protagonista à esquerda, demais à direita |
| `elementos.ts` | Monta abertura, narração, fala, interação e resumo |
| `tela.ts` | `TelaDaHistoria`: orquestra motor, palco, narrador e elementos |
| `../historia.ts`, `../../historia.html` | Ponto de entrada da página (terceira entrada do Vite) |

## Fluxo

1. **Abertura** com o título; botão "Começar".
2. **Narração**: aparece no histórico; "Continuar" liberado na hora.
3. **Fala**: aparece no histórico e é dita no palco (expressão da fala, boca, trecho destacado, braço gesticulando). "Continuar" só libera quando o áudio termina.
4. **Interação**: o cartão entra no histórico e o botão vira "Verificar", liberado quando há resposta. Ao verificar: o rodapé fica verde ou vermelho, a protagonista comemora ou lamenta, um som toca e, no erro, a resposta certa aparece. Em "Sua vez" e "Completar", a fala seguinte é encenada antes de liberar o "Continuar".
5. **Resumo**: acertos e os termos errados (que voltarão nas próximas histórias a partir da entrega 07); "Voltar ao início".

## Motor (`motor.ts`)

`MotorDaHistoria` guarda só o índice do passo atual e as respostas já dadas; não toca em DOM. `avancar()` lança erro se a interação atual ainda não foi respondida; `responder()` lança erro se o passo não é uma interação ou já foi respondido.

`verificarResposta` trata as quatro interações:

- **Compreensão**, **Sua vez**, **Escuta**: a resposta certa é o índice `correta`; em "Sua vez" o resultado inclui a `falaSeguinte` a encenar.
- **Completar**: a resposta digitada passa por `normalizarResposta` (minúsculas, acentos removidos via `normalize('NFD')`, apóstrofos curvos unificados em `'`, dígitos preservados, demais símbolos trocados por espaço) e é comparada com as `respostas` normalizadas da mesma forma; uma resposta vazia nunca é considerada correta. A frase completa de exibição (`respostaCerta`) junta `textoAntes` + resposta + `textoDepois`, inserindo um espaço antes de `textoDepois` quando ele começa com letra ou dígito (`comEspacoSeNecessario`), para não colar palavras (ex.: "are" + "today." → "are today.").

## Voz (provisória, `voz.ts` e `fala.ts`)

Até a entrega 05, a voz é a do navegador. `escolherVoz` prefere as vozes "Natural"/"Neural" em inglês com o nome preferido do personagem (`PERFIS_DE_VOZ`), depois o gênero pelo nome da voz, depois qualquer voz em inglês.

O `Narrador` faz um personagem falar e mover a boca, com uma única fala ativa por vez (uma nova chamada interrompe a anterior). Quando o navegador informa os limites das palavras (`onboundary`), a boca e o trecho destacado seguem esses limites; quando não informa, seguem o tempo estimado por `planejarPalavras`. Para cobrir os dois casos e os erros da Web Speech API, o `Narrador` tem três mecanismos de segurança:

- Se a voz não disparar `onstart` dentro de 1,5 s, ou disparar mas nunca informar limites de palavra, a fala cai para a simulação por tempo.
- Uma vez que a voz começou de verdade, uma vigia encerra a fala mesmo que `onend`/`onerror` nunca cheguem (evita travar o "Continuar" por falha do navegador).
- Um erro antes de a fala começar (voz momentaneamente indisponível) também cai para a simulação, em vez de travar.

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

`Palco` recebe os participantes da história, ordena o protagonista primeiro, valida que todos têm ficha no kit de personagens (se faltar uma, nenhum ator é criado) e monta um `<svg>` por personagem sobre o cenário do tema. O protagonista fica à esquerda e gesticula com o braço direito; os demais ficam à direita e gesticulam com o esquerdo.

## `TelaDaHistoria` (`tela.ts`)

Monta o HTML da tela (barra superior, palco, histórico, rodapé, balão de tradução) dentro da raiz recebida e orquestra motor, palco e narrador conforme o fluxo acima.

Regras do botão principal e da rolagem:

- **Enter** aciona o botão principal de qualquer lugar da página, inclusive de dentro do campo do "Completar" (que mostra "concluir" no teclado virtual, `enterkeyhint="done"`); botões e links mantêm o próprio Enter.
- Cliques no botão principal nos primeiros 350 ms depois de ele mudar de papel são ignorados: o segundo clique de um duplo clique em "Verificar" não pula o resultado.
- O "Continuar" de uma fala só libera quando não há nenhuma fala em andamento: se o aluno tocar "ouvir de novo" numa fala anterior enquanto a atual é dita, o botão espera essa repetição terminar.
- O histórico rola até o fim ao receber um elemento e também quando o rodapé muda (no celular a mensagem de acerto/erro ocupa uma linha própria e encolhe o histórico).
- A mensagem do rodapé tem `role="status"`, para ser anunciada por leitores de tela. Como o `Palco` mede os pontos de giro dos personagens a partir do `<svg>` já renderizado (regra do kit, ver [personagens.md](personagens.md)), o construtor exige que a raiz já esteja anexada e visível no documento (`raiz.isConnected`); caso contrário lança erro.

## Testes

- `motor.test.ts`, `voz.test.ts`: lógica pura, ambiente Node.
- `palco.test.ts`, `elementos.test.ts`: happy-dom (o palco com o GSAP substituído por um dublê).
- `fala.test.ts`: happy-dom, com a Web Speech API substituída por um dublê — cobre a simulação por tempo, a vigia de fim e a queda para simulação em erro.
- A `TelaDaHistoria` depende do navegador (voz real, animação) e é conferida jogando a história.
