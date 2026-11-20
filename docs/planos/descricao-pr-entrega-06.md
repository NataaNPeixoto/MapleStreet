## O que foi entregue

- **Geração de histórias com o Gemini** "com trilhos" (spec §7): o pedido leva nível A2, tema, cenário, situações, vocabulário-alvo, participantes com personalidade e jeito de falar, e as situações recentes (para não repetir). Saída estruturada com `responseJsonSchema` (passos com `anyOf`, `falante` restrito aos participantes).
- **Validador em C#** com 14 regras (estrutura, 4 interações uma de cada tipo, 8–14 falas, coerência de sua vez/escuta/completar, até 14 palavras por frase, reforço), mensagens por passo devolvidas ao Gemini na tentativa seguinte. Leitura do JSON agora estrita.
- **Revisor por IA** (segunda chamada): só problemas de gravidade `erro` reprovam; sugestões ficam no registro.
- **Até 3 tentativas**, cada uma em `RegistrosDeGeracao`; se todas falharem, a história-base continua valendo.
- **História gerada aprovada** fica Pronta e é servida antes da base em `proxima-historia`; ao ser jogada vira Jogada.
- **`POST /api/temas/{codigo}/historias`** (201/422/404/503) — gatilho manual até a entrega 07.
- **Cliente Gemini**: uma chamada por vez, 7 s entre chamadas, chave só no cabeçalho, 429 com nova tentativa, e **modelo reserva** (`gemini-3.5-flash-lite`) quando o principal (`gemini-3.8-flash`) está sobrecarregado.
- Documentação: ADR 011, spec §6/§7/§13, camadas e guia (como gravar a chave e gerar uma história).

## Teste real

- Chave de projeto no plano gratuito (a primeira era de projeto pago sem crédito: HTTP 402).
- `gemini-2.5-flash` não existe para projetos novos; `gemini-3.8-flash` deu 503 de alta demanda em todas as chamadas — daí a reserva.
- 2 histórias geradas e aprovadas (8–31 s por geração), jogadas no navegador do início ao fim com a voz Kokoro, XP e histórico gravados. Os erros iniciais vinham de instrução fraca do prompt e foram corrigidos no prompt, sem afrouxar o validador.

## Ajustes feitos nas revisões

- A opção correta da escuta precisa ser o próprio áudio; passos nulos viram erro de validação em vez de 500.
- Prompt pede contrações e frases naturais de atendimento.

## Testes

- Backend: 229 testes (Gemini sempre com dublês). Front: 201 testes.

## Como testar

1. Chave gravada: `dotnet user-secrets set "Gemini:Chave" "..." --project src/Idioma.Api`.
2. `dotnet run --project src/Idioma.Api`, depois `Invoke-RestMethod -Method Post http://localhost:5100/api/temas/cafe/historias`.
3. `npm run dev --prefix web` e jogar o Café: a história gerada vem antes da base.

Plano: `docs/planos/2026-11-20-entrega-06-geracao-ia.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
