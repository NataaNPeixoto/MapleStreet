# 003 — Voz neural da Azure com cache

**Situação:** aceita (2026-11-06). Substituído pelo [ADR 010](010-voz-local-com-kokoro.md) em 2026-11-20 — a conta Microsoft necessária para a Azure AI Speech não pôde ser criada (verificação nunca chega); a voz passou a ser o Kokoro-82M rodando localmente.

## Contexto
Pronúncia é central no estudo; vozes robóticas atrapalham. O projeto precisa de custo zero.

## Decisão
Azure AI Speech no plano gratuito (F0), com voz neural por personagem. Cada fala é sintetizada uma única vez e guardada em disco, com os visemas, sob a chave voz + texto + velocidade. A versão lenta só é gerada quando pedida.

## Alternativas consideradas
- **Voz do navegador (Web Speech API):** grátis e sem backend, mas a qualidade varia por navegador e aparelho; as vozes boas só existem no Edge.
- **Google Cloud TTS:** qualidade parecida, mas sem visemas com tempo, o que dificulta o lip sync.

## Consequências
- Voz consistente em qualquer navegador e no celular.
- Visemas permitem lip sync exato nos personagens.
- O cache faz a cota gratuita durar e torna o replay gratuito.
- Dependência da Azure: trocar de provedor de voz depois exige gerar o áudio de novo.
- O áudio de toda a história é gerado antes de ela ficar pronta, gastando cota mesmo que o aluno não chegue a jogá-la.
