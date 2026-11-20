# 010 — Voz neural local com Kokoro no lugar da Azure

**Situação:** aceita (2026-11-20)

## Contexto

O [ADR 003](003-voz-azure-com-cache.md) previa a Azure AI Speech (plano gratuito F0) como voz neural do projeto. Na prática, a conta Microsoft necessária nunca pôde ser criada: a verificação de identidade não chega. A entrega 05 continua precisando de voz neural por personagem e, principalmente, de visemas com o tempo exato de cada som para o lip sync — a voz do navegador (fallback usado até aqui) não informa isso de forma confiável em todos os navegadores.

Um spike (2026-11-20) confirmou que o modelo `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped` (variante "timestamped" do Kokoro-82M) devolve, numa única inferência, o áudio **e** a duração de cada fonema. A biblioteca `KokoroSharp` expõe peças reaproveitáveis (tokenização/fonemização via MisakiSharp, vozes, conversão de durações em tempos, corte de silêncio), mas o `KokoroWavSynthesizer` dela não aceita esse modelo — as entradas/saídas (`input_ids`, `durations`) têm nomes diferentes do que ele espera.

## Decisão

Voz neural **local**, rodando no próprio processo da API, sem conta nem cota:

- **Modelo:** `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped`, arquivo `onnx/model_fp16.onnx` (~156 MB, licença Apache-2.0). Baixado uma única vez, em segundo plano, ao subir a API (`PreparadorDaVoz : BackgroundService`), para `%LOCALAPPDATA%\Idioma\modelos\` — nunca bloqueia o startup. O download tem timeout total de 30 min e aborta se passar 2 min sem receber nenhum byte novo; qualquer falha apaga o `.baixando` parcial. Se o modelo baixado não carregar (`InferenceSession`), o log orienta apagar o arquivo para forçar um novo download.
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
- **Modelo fora do repositório:** baixado na primeira execução (~156 MB); trocar de máquina/perfil refaz o download.
- **Licenças livres de ponta a ponta:** `KokoroSharp.CPU` (MIT), modelo Kokoro-82M (Apache-2.0) e `MisakiSharp` (Apache-2.0, sem o `espeak`/`espeak-ng` GPL) — ao contrário de soluções de TTS locais que dependem de `espeak-ng`, nada aqui restringe o uso do projeto.
- **Trocar a voz de um personagem** é só mudar o seed (`PersonagemConfiguracao`) e gerar uma nova migration (ou um `UPDATE` direto no banco local); como o hash do cache inclui a voz, o áudio antigo simplesmente deixa de ser usado — nada precisa ser apagado.
- **Limitações conhecidas:** pausas curtas entre fonemas quase não dão tempo de fechar a boca; um áudio descartado da pré-carga por causa de um `503` não é pedido de novo automaticamente; o botão "Devagar" pode cair na voz do navegador se a síntese sob demanda passar dos 8 s de tempo-limite.
- O [ADR 003](003-voz-azure-com-cache.md) fica **substituído por este ADR**.
