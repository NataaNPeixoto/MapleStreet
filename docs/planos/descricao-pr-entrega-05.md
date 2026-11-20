## O que foi entregue

- **Voz neural local (Kokoro-82M):** as falas são sintetizadas pela própria API, sem conta nem cota, com o modelo `onnx-community/Kokoro-82M-v1.0-ONNX-timestamped` (fp16, ~156 MB, Apache-2.0) via ONNX Runtime e peças da KokoroSharp (MIT). Substitui a Azure prevista na spec (ADR 010): o cadastro da Microsoft não funcionou.
- **Boca sincronizada de verdade:** a API devolve o tempo de cada fonema; o front converte fonemas em visemas do kit e troca a boca pelo `currentTime` do áudio. O trecho falado é destacado pelos limites de palavra (com compensação de números e travessões).
- **API:** `POST /api/audios` (gera ou devolve do cache; 400 texto/voz inválidos; 503 enquanto a voz prepara) e `GET /api/audios/{hash}` (WAV, cache imutável, suporte a `Range`).
- **Cache em disco** por hash (voz + velocidade + texto) em `%LOCALAPPDATA%\Idioma\audios`, gravação atômica.
- **Modelo baixado em segundo plano** ao subir a API (sem bloquear o startup); enquanto não está pronto, a história usa a voz do navegador.
- **Pré-carga** dos áudios da história ao abrir; **"Devagar"** (0,75×) gerado sob demanda.
- Vozes do elenco no banco (`Personagem.Voz`): Lia `af_heart`, Marcus `am_michael`, Oliver `am_adam`, Grace `af_sarah`, Priya `af_nicole`, Theo `af_sky` e figurantes.
- Documentação: ADR 010 (ADR 003 substituído), spec atualizada, camadas e guia de ambiente.

## Ajustes feitos nas revisões

- Arquivos de código em pastas `Audios/` estavam fora do git (regra do `.gitignore` sem âncora + Git do Windows sem diferenciar caixa) — corrigido.
- Pedidos iguais simultâneos davam 500 ao gravar — agora mantém o arquivo existente.
- Texto impronunciável/voz inexistente viram 400 sem gravar; download com timeout e limpeza do parcial.
- Fala que nunca começava travava o "Continuar" — agora cai na voz do navegador após 8 s; destaque de palavra alinhado com números.

## Testes

- Backend: 126 testes (o modelo real não é carregado nos testes; `GeradorDeVozFalso`).
- Front: 201 testes.
- No Edge com o modelo real (banco separado): áudio do servidor, ~74–82 trocas de boca por história, "Continuar" só no fim do áudio, "Devagar" com `lento: true`, e fallback com a voz desligada.
- Medidas: síntese ~2 s por fala (3–3,7 s a primeira), cache ~70 ms, API com ~1 GB de RAM com o modelo.

## Como testar

1. `dotnet run --project src/Idioma.Api` (na primeira vez baixa o modelo; aguarde o log "Voz pronta") e `npm run dev --prefix web`.
2. Abrir `http://localhost:5173/`, jogar o Café e testar "Devagar".

Plano: `docs/planos/2026-11-20-entrega-05-voz.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
