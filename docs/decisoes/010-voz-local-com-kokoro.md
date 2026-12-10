# 010 — Voz neural local com Kokoro no lugar da Azure

**Situação:** aceita (2026-11-20)

## Contexto

O [ADR 003](003-voz-azure-com-cache.md) previa a Azure AI Speech (plano gratuito F0) como voz neural do projeto. Na prática, a conta Microsoft necessária nunca pôde ser criada: a verificação de identidade não chega. A entrega 05 continua precisando de voz neural por personagem e, principalmente, de visemas com o tempo exato de cada som para o lip sync — a voz do navegador (fallback usado até aqui) não informa isso de forma confiável em todos os navegadores.

Um spike (2026-11-20) confirmou que o modelo `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped` (variante "timestamped" do Kokoro-82M) devolve, numa única inferência, o áudio **e** a duração de cada fonema. A biblioteca `KokoroSharp` expõe peças reaproveitáveis (tokenização/fonemização via MisakiSharp, vozes, conversão de durações em tempos, corte de silêncio), mas o `KokoroWavSynthesizer` dela não aceita esse modelo — as entradas/saídas (`input_ids`, `durations`) têm nomes diferentes do que ele espera.

## Decisão

Voz neural **local**, rodando no próprio processo da API, sem conta nem cota:

- **Modelo:** `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped`, arquivo `onnx/model.onnx` (fp32, ~325 MB, licença Apache-2.0; até 2026-12 era o `onnx/model_fp16.onnx`, ~156 MB, trocado por gerar áudio mudo — ver "Áudio mudo" abaixo). Baixado uma única vez, em segundo plano, ao subir a API (`PreparadorDaVoz : BackgroundService`), para `%LOCALAPPDATA%\Idioma\modelos\` — nunca bloqueia o startup. O download tem timeout total de 30 min e aborta se passar 2 min sem receber nenhum byte novo; qualquer falha apaga o `.baixando` parcial. Se o modelo baixado não carregar (`InferenceSession`), o log orienta apagar o arquivo para forçar um novo download.
- **Biblioteca:** `KokoroSharp.CPU` 0.8.4 (MIT), que traz o `Microsoft.ML.OnnxRuntime` e o fonemizador `MisakiSharp` (Apache-2.0, sem depender do `espeak`/`espeak-ng`, que é GPL — importante para manter o projeto livre de dependências virais).
- **Síntese:** como o `KokoroWavSynthesizer` não serve, `GeradorDeVozKokoro` chama o ONNX Runtime diretamente, reaproveitando só as peças públicas do KokoroSharp: `Tokenizer` (fonemização), `KokoroVoiceManager` (estilo da voz), `PhonemeTimestamp.FromModelOutput` (duração → tempo de cada fonema) e `KokoroPlayback.PostProcessSamples` (corte do silêncio das pontas). O WAV (PCM16 mono 24 kHz) é montado à mão a partir das amostras (cabeçalho RIFF + clamp em ±1). Uma síntese por vez (`SemaphoreSlim(1,1)` em `GeradorDeVozKokoro`) — o modelo não foi pensado para concorrência.
- **Cache em disco:** cada áudio é identificado pelo SHA-256 de `voz|velocidade(0.00)|texto aparado`, guardado como `<2 primeiros hex>/<hash>.wav` + `.json` (duração e fonemas) em `%LOCALAPPDATA%\Idioma\audios\`, gravado atomicamente (arquivo temporário + `File.Move`). Pedidos iguais concorrentes mantêm o arquivo já gravado (o `File.Move` por cima falha silenciosamente nesse caso, no Windows). O hash é validado (`^[0-9a-f]{64}$`) tanto no caso de uso quanto no armazenamento, antes de tocar o disco.
- **Enquanto o modelo não está pronto** (baixando ou carregando), a API responde `503` e o front usa a voz do navegador — o mesmo comportamento que existia antes desta entrega, agora como fallback.
- **Front:** os fonemas (símbolos IPA do Misaki) viram visemas do kit (`web/src/historia/fonemas.ts`); o `Narrador` toca o WAV do servidor com `<audio>` e sincroniza a boca por `currentTime`; a tela pré-carrega os áudios de toda a história em fila (um pedido por vez, como o servidor sintetiza).

## Alternativas consideradas

- **Azure AI Speech (decisão original, ADR 003):** descartada — a conta Microsoft não pôde ser criada (verificação de identidade nunca chega).
- **Amazon Polly:** também exige cadastro com cartão de crédito e telefone, e o plano gratuito vale só por 12 meses (o projeto não tem prazo de validade).
- **Google Cloud TTS:** qualidade comparável, mas não devolve visemas com tempo — o lip sync exato seria perdido.
- **Voz do Gemini:** já usado para gerar as histórias, mas sem tempos por fonema.
- **Voz do navegador (Web Speech API):** mantida como fallback (ver [historia.md](../camadas/historia.md)), mas a qualidade varia por navegador/aparelho e não garante lip sync.

## Consequências

- **Memória:** com o modelo carregado, a API usa **~0,9–1 GB de RAM** (bem mais que os ~500 MB inicialmente estimados) — isso pesa na escolha de hospedagem quando o app for publicado (ver [ADR 008](008-banco-local-e-dados-iniciais.md) sobre a Azure SQL cogitada para o banco; a voz, se publicada, pode exigir pré-geração em vez de rodar sob demanda num plano pequeno).
- **Tempo de síntese** (medido no spike/entrega): carga do modelo ~2–4 s (uma vez, ao subir); síntese "fria" (primeira fala depois de carregar) ~3–3,7 s; "quente" (falas seguintes) ~1,6–2,6 s; do cache, ~70 ms. O tempo-limite de 8 s do `Narrador` (`web/src/historia/fala.ts`) cobre folgadamente o caso quente, mas uma fala fria/mais longa pode cair no fallback do navegador.
- **Modelo fora do repositório:** baixado na primeira execução (~325 MB); trocar de máquina/perfil refaz o download.
- **Licenças livres de ponta a ponta:** `KokoroSharp.CPU` (MIT), modelo Kokoro-82M (Apache-2.0) e `MisakiSharp` (Apache-2.0, sem o `espeak`/`espeak-ng` GPL) — ao contrário de soluções de TTS locais que dependem de `espeak-ng`, nada aqui restringe o uso do projeto.
- **Vozes misturadas** (entrega 20, [ADR 021](021-dois-protagonistas.md)): com as 28 vozes em inglês em uso, o Noah ganhou uma mistura (`am_fenrir+am_puck`, 50/50), feita com `KokoroVoiceManager.Mix` do KokoroSharp; o `GeradorDeVozKokoro` aceita `voz1+voz2` e `voz1*0.6+voz2*0.4` no campo `Voz`. A mistura entra no hash do cache pelo nome. Conferido com o fp32: 380 sínteses das falas do Noah, nenhuma muda.
- **Trocar a voz de um personagem** é só mudar o seed (`PersonagemConfiguracao`) e gerar uma nova migration (ou um `UPDATE` direto no banco local); como o hash do cache inclui a voz, o áudio antigo simplesmente deixa de ser usado — nada precisa ser apagado.
- **Limitações conhecidas:** pausas curtas entre fonemas quase não dão tempo de fechar a boca; um áudio descartado da pré-carga por causa de um `503` não é pedido de novo automaticamente; o botão "Devagar" pode cair na voz do navegador se a síntese sob demanda passar dos 8 s de tempo-limite.
- O [ADR 003](003-voz-azure-com-cache.md) fica **substituído por este ADR**.

## Áudio mudo (2026-12)

**Sintoma:** no celular, a fala do Marcus "That's four dollars." tocou sem som (texto e boca normais). O WAV do cache tinha cabeçalho válido e 2,075 s, mas todas as amostras eram 0; 5 dos WAVs do cache estavam assim.

**Causa (confirmada):** o modelo **fp16** (`onnx/model_fp16.onnx`) devolve, para algumas combinações de frase + voz + velocidade, uma saída `waveform` **inteira de NaN** (ex.: 49.800 de 49.800 amostras em "That's four dollars." com `am_michael` a 1,0). O `GeradorDeVozKokoro` convertia NaN em PCM16 com `Math.Clamp` + `(short)Math.Round`, o que dá 0 — um WAV "válido" e mudo, que ia para o cache. A saída é determinística: repetir dá o mesmo NaN. Nas 51 falas das 4 histórias-base, nas duas velocidades (102 sínteses), **9 saíram mudas** com o fp16. Não resolveram: velocidade 0,99 ou 1,01, trocar "." por "!" e desligar/reduzir as otimizações de grafo do ONNX Runtime (`ORT_DISABLE_ALL`, `BASIC`, `EXTENDED`). Mudar o texto ("That is four dollars.") ou a velocidade para 0,75 contornava esse caso, mas outros textos falham justamente a 0,75. O modelo **fp32** (`onnx/model.onnx`, mesmo repositório) não teve nenhum NaN: **0 de 102**.

**Correção:**

- **Modelo padrão passa a ser o fp32** (`Voz:UrlDoModelo` → `.../onnx/model.onnx`, ~325 MB). O `PreparadorDaVoz` baixa o arquivo novo sozinho na próxima subida (o nome do arquivo muda, então o caminho resolvido muda). O fp16 continua utilizável por configuração (`Voz:UrlDoModelo` ou `Voz:CaminhoDoModelo` apontando para o `model_fp16.onnx`) — protegido pelo item seguinte.
- **O gerador nunca devolve áudio mudo:** antes de montar o WAV, `VerificacaoDeAudio.AmostrasAudiveis` recusa qualquer NaN/infinito ou pico abaixo de 0,01 (a fala normal fica em 0,3–0,7) e lança `VozFalhouNoTexto`. Não há nova tentativa, porque a saída é determinística e os ajustes pequenos testados não mudam o resultado; carregar o fp32 como "reserva" do fp16 dobraria a memória. `PrepararAudio` converte em `ErroDeValidacao` (400) **sem guardar nada**: só aquela fala cai na voz do navegador. Não é `503` porque o `503` pausa a pré-carga do front e interrompe a pré-síntese da reserva.
- **O cache não devolve WAV mudo já gravado:** `ArmazenamentoDeAudiosEmDisco.ObterDados` confere o WAV (`VerificacaoDeAudio.WavAudivel`); se for mudo, apaga o JSON e o WAV e devolve nulo, e o áudio é gerado de novo. A verificação na leitura foi preferida a uma limpeza na subida: ela se corrige sozinha também para um WAV mudo que apareça depois (ex.: alguém voltar ao fp16), não varre a pasta inteira a cada subida e custa só a leitura de um arquivo de ~50–150 kB por pedido, pouco perto de uma síntese.

**Medidas** (mesma máquina, as 102 sínteses das histórias-base, processo isolado): fp32 — carga 1,4–2,5 s, ~600 MB logo após carregar, **~1,19 GB** de working set ao fim (privado ~1,5 GB), síntese média **~2,3 s** (0,4–9,5 s; o máximo foi a primeira síntese, fria); fp16 — carga 1,7–3,5 s, ~350 MB após carregar, **~0,91 GB** ao fim (privado ~1,44 GB), média **~3,2 s**. Ou seja, o fp32 custa ~270 MB a mais de RAM e dobra o download, mas não é mais lento na CPU (o fp16 é convertido para float durante a execução). Para "That's four dollars." isolada: ~0,94 s (fp32) e ~1,03 s (fp16).
