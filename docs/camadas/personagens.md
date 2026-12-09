# Kit de personagens (`web/src/personagens/`)

Os personagens são desenhados em SVG no próprio código e animados com GSAP (ver [ADR 004](../decisoes/004-personagens-em-svg-com-gsap.md)). Um **esqueleto comum** recebe uma **ficha** por personagem: o esqueleto sabe piscar, falar, mudar de expressão e gesticular; a ficha diz como o personagem é.

O kit tem 16 fichas (12 até a entrega 16): os 6 personagens fixos (`lia`, `oliver`, `grace`, `theo`, `priya`, `marcus`) e os 6 figurantes dos lugares do A2 — desde a entrega 08, `garcom` (Ben, restaurante), `farmaceutico` (Mr. Lee, saúde e farmácia), `colega` (Maya, trabalho) e `chefe` (Mrs. Carter, trabalho); desde a entrega 16, `caixa` (Rosa, mercado: coque alto com lenço verde, camiseta listrada de vermelho sob o avental oliva do Fresh Market, crachá) e `bilheteiro` (Frank, estação: quepe e colete cor de ameixa com botões dourados, camisa azul-clara, gravata, cabelo e bigode grisalhos — o bigode e o quepe usam `sobreRosto` e `cabeloFrontal`). Um **figurante** é um personagem de apoio: aparece só no tema a que pertence, montado com o mesmo esqueleto e as mesmas 5 expressões do elenco fixo, sem nenhuma camada nova — óculos (Mr. Lee, Mrs. Carter) usam a camada `sobreRosto` já existente; brincos (Maya, Mrs. Carter) usam `brincos`; as rugas de testa do Mr. Lee reaproveitam `sobRosto` (até então só usada para barba, ver [guias/criar-um-personagem.md](../guias/criar-um-personagem.md)). A vitrine (`/vitrine.html`) lista as 12 fichas. Grace e Theo, até a entrega 15 só vizinhos na rua, entram em lugares desde a entrega 16: a Grace no mercado e o Theo na estação.

**Maple Avenue (entrega 17, ver [ADR 018](../decisoes/018-niveis-e-recuo-da-ajuda.md)):** o kit passou a 16 fichas com os 4 figurantes do B1, um por lugar, com voz americana ainda não usada — sem camada nova, no mesmo esqueleto: `recepcionista` (Sofia, hotel, `af_aoede`: blazer bordô do hotel com botões dourados, lenço de seda mostarda, crachá, saia lápis e coque baixo — o coque fica na `nuca`), `entrevistador` (Mr. Hayes, entrevista de emprego, `am_puck`: diretor de criação descolado, blazer caramelo sobre gola alta grafite, óculos redondos de tartaruga em `sobreRosto`, topete grisalho e barba curta em `sobRosto`, tênis brancos), `enfermeira` (Dana, consulta médica, `af_nova`: pijama cirúrgico azul-petróleo com gola em V, estetoscópio e crachá no `frenteDoTronco`, rabo de cavalo castanho-claro na `nuca`) e `proprietario` (Mr. Russo, alugar apartamento, `am_liam`: senhor falante, colete de tweed oliva sobre camisa social rosada, gravata vinho, careca — `rosto` próprio um pouco mais alto e o brilho da testa em `sobRosto` —, laterais grisalhas, sobrancelhas grossas e bigodão; a neutra dele é o sorriso torto, por `expressoesProprias`). Os moradores fixos ganharam lugares: Grace no hotel, Marcus na entrevista, Priya na consulta e Oliver no apartamento (até a entrega 19, que os trocou por personagens exclusivos). A vitrine lista as 16 fichas.

**Maple Heights (entrega 18, ver [ADR 019](../decisoes/019-b2-maple-heights.md)):** o seed ganhou os 4 figurantes do B2, um por lugar — `editora` (Nora, editora da *Heights Gazette*, `af_river`), `presidente` (Mr. Okafor, presidente da associação de moradores, `bm_george` — a única voz britânica, fonemizada em `en-us`), `gerente` (Kenji, gerente de projeto, `am_echo`) e `programadora` (Ruby, programadora do cineclube, `af_alloy`) —, e os moradores ganharam lugares: Theo no jornal, Mrs. Carter na associação, Oliver no escritório e Priya no cineclube (até a entrega 19). As fichas ficaram no mesmo esqueleto, sem camada nova (o kit tem 20 fichas e a vitrine lista todas): `editora` (Nora: cardigã azul-marinho sobre blusa branca, crachá de imprensa vermelho no cordão, lápis no bolso e atrás da orelha, óculos de leitura vermelhos em `sobreRosto`, chanel grisalho com uma mecha branca), `presidente` (Mr. Okafor: terno cinza-chumbo com colete, gravata-borboleta verde e dourada, broche da associação, cabelo grisalho curto, barba branca em `sobRosto`; a neutra dele é o sorriso torto), `gerente` (Kenji: colete acolchoado grafite sobre camisa azul-clara, crachá azul, óculos retangulares de aro fino, cabelo preto com risca de lado, chino cáqui e tênis) e `programadora` (Ruby: jaqueta de veludo cotelê ferrugem sobre blusa listrada, broche de rolo de filme, argolas douradas, cabelo ruivo cacheado com franja, saia midi verde e botinhas).

**Elenco exclusivo por lugar (entrega 19, ver [ADR 020](../decisoes/020-elenco-exclusivo-por-lugar.md)):** só a Lia participa de mais de um lugar; os personagens do A2 ficam nos lugares deles, e os 8 papéis do B1 e do B2 que repetiam personagens do A2 passaram para 8 personagens novos, um por lugar (não figurantes, como quem substituem: no palco ficam no meio, e o figurante do lugar na ponta). O kit tem **28 fichas** e a vitrine lista todas. As fichas novas usam o mesmo esqueleto, sem camada nova:

- `hospede` (Walter, hotel, `am_santa`): chapéu-panamá de palha com fita marrom no `cabeloFrontal`, colete de viagem cáqui cheio de bolsos sobre camisa verde-água de manga curta, câmera antiga no peito, laterais brancas na `nuca`, bigode branco em `sobreRosto`, botas de caminhada.
- `assistente` (Chloe, entrevista, `bf_alice`): blusa coral de manga curta, prancheta com a lista do dia, crachá azul da agência, chanel loiro com franja reta, brincos de pérola, saia lápis preta.
- `medico` (Dr. Bennett, consulta, `bm_daniel`): jaleco branco de mangas compridas sobre camisa azul-clara e gravata azul-petróleo, estetoscópio, canetas no bolso, crachá, têmporas grisalhas, barba curta grisalha em `sobRosto`.
- `inquilino` (Leo, apartamento, `bm_fable`): jaqueta jeans sobre camiseta com uma nota musical, alça de violão no peito e o braço do violão atrás do ombro (`costas`), cabelo preto cacheado, tênis vermelhos.
- `estagiario` (Sam, jornal, `bm_lewis`): moletom verde-limão com capuz, crachá de imprensa no cordão laranja, bloquinho no bolso, cabelo castanho-claro bagunçado, sardas em `sobRosto`, tênis brancos.
- `moradora` (Mrs. Kim, associação, `bf_isabella`): cardigã verde-azulado sobre blusa creme, colar de pérolas, broche, óculos gatinho vinho com correntinha em `sobreRosto`, cabelo curto grisalho e cacheado.
- `socia` (Ava, escritório, `bf_emma`): blazer verde-esmeralda sobre blusa preta, colar dourado, tablet com uma receita aberta, rabo de cavalo preto alto (nas `costas`), sapatilhas douradas.
- `cinefila` (Zoe, cineclube, `bf_lily`): boina ameixa, gola alta preta, broche de ingresso de cinema, óculos escuros na gola, cabelo castanho-escuro comprido e ondulado, calça de veludo mostarda.

**Dois protagonistas (entrega 20, ver [ADR 021](../decisoes/021-dois-protagonistas.md)):** o seed ganhou o **Noah** (Id 29, `noah`, 24 anos, designer recém-chegado à Maple Street — o mesmo papel da Lia, homem), protagonista nos 14 lugares, com a voz **`am_fenrir+am_puck`** (uma mistura 50/50 de duas vozes masculinas americanas do Kokoro, porque as 28 vozes em inglês já estavam em uso; ver o [ADR 010](../decisoes/010-voz-local-com-kokoro.md)). Cada história tem um protagonista só — o da conta, escolhido depois do cadastro e trocado pelo menu —, e a API manda no `personagens` só ele (nunca os dois). Todo personagem do seed ganhou `Genero` (para o prompt). O kit ganhou a **ficha `noah`** (**29 fichas**; a vitrine lista todas, o Noah logo depois da Lia), no mesmo esqueleto e na mesma escala da Lia, sem camada nova: camisa de flanela xadrez cor de tijolo, aberta e de mangas compridas (`mangaLonga`, punho vinho), sobre camiseta clara com uma casinha desenhada; o **acessório de mudança** (como a ecobag da Lia) é a mochila azul-grafite — o corpo e uma planta saindo por cima do ombro nas `costas`, as alças com fivelas e o chaveiro da casa nova (chave dourada e etiqueta mostarda em forma de casa) no `frenteDoTronco`; cabelo preto com topete ondulado, sobrancelhas marcadas, a neutra com o sorriso de canto (`expressoesProprias`), jeans grafite com a barra dobrada, meias claras e tênis verde-oliva.

### Elenco por lugar

| Nível | Lugar | Personagens (além do protagonista: a Lia ou o Noah) |
|---|---|---|
| A2 | Café | Marcus |
| A2 | Restaurante | Oliver, Ben (garçom) |
| A2 | Saúde e farmácia | Priya, Mr. Lee (farmacêutico) |
| A2 | Trabalho | Maya (colega), Mrs. Carter (chefe) |
| A2 | Mercado | Grace, Rosa (caixa) |
| A2 | Estação | Theo, Frank (bilheteiro) |
| B1 | Hotel | **Walter** (hóspede viajado), Sofia (recepcionista) |
| B1 | Entrevista de emprego | **Chloe** (assistente da agência), Mr. Hayes (diretor de criação) |
| B1 | Consulta médica | **Dr. Bennett** (médico), Dana (enfermeira) |
| B1 | Alugar apartamento | **Leo** (amigo que vai dividir o apartamento), Mr. Russo (proprietário) |
| B2 | Redação do jornal | **Sam** (repórter estagiário), Nora (editora) |
| B2 | Associação de moradores | **Mrs. Kim** (moradora antiga), Mr. Okafor (presidente) |
| B2 | Escritório | **Ava** (sócia no app de receitas), Kenji (gerente de projeto) |
| B2 | Cineclube | **Zoe** (amiga cinéfila), Ruby (programadora do cineclube) |

Em negrito, os personagens da entrega 19. Um teste no seed (`ElencoDosTemasTestes`) garante que a Lia e o Noah são os protagonistas de todos os temas, que ninguém mais é protagonista e que nenhum outro personagem participa de mais de um tema (entrega 20).

## Arquivos

| Arquivo | Responsabilidade |
|---|---|
| `tipos.ts` | Tipos do kit: ficha, expressão, formas de boca, visemas |
| `expressoes.ts` | As 5 expressões base e a mescla com o que a ficha sobrescreve |
| `visemas.ts` | Formato da boca para cada letra e a sequência de formatos de uma palavra |
| `cinematica.ts` | Cinemática inversa: os ângulos de ombro e cotovelo para a mão chegar a um ponto |
| `marcacao.ts` | Monta o SVG de uma ficha (chamado uma única vez, na montagem) |
| `personagem.ts` | Classe `Personagem`: anima um personagem montado num `<svg>` |
| `fichas/` | Uma ficha por personagem e o `ELENCO` |

## A ficha (`FichaDePersonagem`)

| Campo | O que define |
|---|---|
| `codigo`, `nome` | Identificação; o código é o mesmo da tabela `Personagens` do banco |
| `escala` | Tamanho relativo, a partir do chão (o Theo é 0,84) |
| `pele` | Cores da pele, pálpebra, orelha (também usada nas mãos), pescoço, nariz e bochecha |
| `sobrancelha` | Cor e espessura |
| `bracos` | Posição dos ombros, largura, cor da manga; `mangaLonga` e `punho` para mangas compridas |
| `expressoesProprias` | Ajustes numa expressão (a neutra do Oliver tem pálpebras baixas e sorriso torto) |
| `camadas` | Trechos de SVG próprios do personagem: pernas, costas, tronco, frente do tronco, nuca, rosto, brincos, sob o rosto, cabelo frontal, sobre o rosto |

A cena tem `viewBox="0 0 360 570"`, chão em y = 552, ombros em y = 262 e olhos em (152, 172) e (208, 172). As camadas precisam respeitar essas medidas para encaixar no esqueleto.

## O esqueleto

As peças são marcadas com `data-parte`: `corpo`, `pernas`, `tronco-superior`, `cabeca`, `boca`, `olho-esquerdo`/`olho-direito`, `pupila`, `palpebra`, `sobrancelha-esquerda`/`sobrancelha-direita`, `braco-*`/`antebraco-*`, `dedo`, `efeito-duvida`, `efeito-espanto`, `confete`, `sombra`. As formas de boca são marcadas com `data-boca` (`repouso`, `sorriso`, ..., `visema-A`...). Os recortes dos olhos usam ids com prefixo, para que vários personagens convivam na mesma página.

A marcação é gerada uma vez. Depois, a classe só altera atributos e transformações das peças, sem remontar o SVG.

## Expressões

| Expressão | Sobrancelhas | Olhos | Boca | Gesto e efeito |
|---|---|---|---|---|
| Neutra | normais | abertos | repouso | — |
| Feliz | levantadas | abertos | sorriso | — |
| Triste | pontas internas para cima | pálpebras a 35% | tristeza | olhar para baixo |
| Confusa | uma sobe, outra desce | pálpebras a 12% | dúvida | mão esquerda no queixo, "?" |
| Surpresa | bem levantadas | 15% maiores | espanto | mãos no rosto, linhas de espanto |

## Braços

Cada braço tem dois segmentos (62 + 60). `calcularPoseDoBraco` recebe o ombro, um ponto-alvo e se o cotovelo deve ficar para dentro ou para fora, e devolve os ângulos. Os ângulos ficam presos a uma faixa por braço, para que a animação nunca gire o braço por trás do corpo.

## Fala

`animarPalavra(palavra, segundosPorLetra)` troca a boca pelos visemas estimados a partir das letras (`visemas.ts`) — usado pelo fallback da voz do navegador. Desde a entrega 05, quando a fala toca com o áudio do servidor (Kokoro), `mostrarBoca('visema-X')` é chamado direto com o visema de cada fonema real, no tempo exato (`web/src/historia/fonemas.ts`, ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md) e [historia.md](historia.md)) — mais preciso que a estimativa por letra. `comecarAFalar()` liga o gesto de fala no `bracoQueGesticula` e impede que mudanças de expressão tirem a boca de fala; `pararDeFalar()` volta à boca da expressão.

Gestos que usam as mãos (mão no queixo com o braço esquerdo gesticulando, mãos no rosto) e `comemorar()` interrompem o gesto de fala; ele só volta na próxima chamada de `comecarAFalar()`.

## API da classe `Personagem`

| Membro | Uso |
|---|---|
| `new Personagem(svg, ficha, prefixo?)` | Monta o personagem no `<svg>` (define o `viewBox` se não houver) e começa a respirar e piscar |
| `expressao` | Expressão atual |
| `definirExpressao(nome)` | Troca de expressão (sobrancelhas, olhos, boca, cabeça, braços, efeitos) |
| `definirOlharPadrao([x, y])` | Para onde o personagem olha quando a expressão não define (ex.: para o outro personagem) |
| `bracoQueGesticula` | `'esquerdo'` ou `'direito'`, conforme o lado do palco |
| `mostrarBoca(forma)` | Mostra uma forma de boca ou visema |
| `animarPalavra(palavra, segundosPorLetra)` | Lip sync de uma palavra |
| `comecarAFalar()` / `pararDeFalar()` | Liga e desliga o modo de fala |
| `comemorar()` / `lamentar()` | Reações a acerto e erro. Um novo `comemorar()` interrompe o pulo anterior. |
| `acenar(lado)` | Levanta a mão ao lado da cabeça e balança o antebraço (usado na página de apresentação e no entrar/criar conta). Com `prefers-reduced-motion`, a linha do tempo fica parada na pose inicial. |
| `destruir()` | Para timers e animações e limpa o `<svg>`. Depois de destruído, os métodos públicos não fazem nada. |

## Cuidados ao usar

- Monte o personagem num `<svg>` já visível na página: os pontos de giro das peças são calculados a partir do tamanho delas, e um elemento escondido (`display: none`) gera giros errados.
- Os testes da classe usam o GSAP substituído por um dublê; bugs de animação só aparecem no navegador. Depois de mudar `personagem.ts`, confira na vitrine.
- Ainda não há tratamento de `prefers-reduced-motion` (respiração e piscadas continuam ligadas).

## Vitrine

`http://localhost:5173/vitrine.html` mostra o elenco: troca de personagem, as 5 expressões, demonstração de fala (sem som) e as reações. É a forma de conferir o visual depois de qualquer mudança no kit. O botão de fala fica desativado enquanto a frase é demonstrada.

## Testes

- Funções puras (`expressoes`, `visemas`, `cinematica`, `marcacao`, `fichas`): Vitest em ambiente Node.
- `personagem.test.ts`: roda com happy-dom e com o GSAP substituído por um dublê; verifica o estado do SVG (peças montadas, boca visível) e o ciclo de vida, não a animação.
- A animação em si é conferida na vitrine.
