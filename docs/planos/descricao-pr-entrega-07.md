## O que foi entregue

- **Reserva em segundo plano** (`ServicoDeReserva`): mantém 1 história gerada pronta por tema. Ao subir, prepara a do café; ao registrar uma tentativa, repõe a do tema jogado. Fila em memória com um consumidor, sem duplicar pedidos, reagendamento em 1/5/15 min quando o Gemini está indisponível.
- **Áudio antecipado:** a história aprovada já sai com os áudios das falas sintetizados (mesmo texto e falante que o front pré-carrega → mesmo cache).
- **Reforço:** até 5 palavras que o usuário mais erra entram no pedido como obrigatórias; o validador exige ao menos metade; o log registra quais foram pedidas.
- **Cartão "Continuar"** mostra a história gerada pronta.
- **Robustez:** a geração registra também falhas inesperadas; 429 de cota diária no modelo principal passa para o modelo reserva (cota própria).
- Documentação: ADR 012, spec §4.3/§7.4/§13, camadas e guia (logs da reserva, como desligá-la, cota).

## Teste real (Gemini + voz Kokoro, banco separado)

- Reserva do café pronta ~59 s após subir a API, com 12 áudios.
- Jogando e errando "small" e "muffin", a próxima ficou pronta ~65 s depois, com as duas palavras na fala, na escuta e na sua vez.
- Áudios da história nova servidos do cache em 6–9 ms.
- 2 de 2 reposições aprovadas na 1ª tentativa; uma 3ª bateu na cota diária e foi reagendada (motivo da reserva no 429).

## Testes

- Backend: 268 testes. Front: 201 testes.

## Como testar

1. `dotnet run --project src/Idioma.Api`, aguardar no log a reserva do café pronta.
2. `npm run dev --prefix web`, jogar o Café errando algumas respostas, voltar ao início: em cerca de 1 minuto a próxima está pronta e reforça os erros.

Plano: `docs/planos/2026-11-20-entrega-07-reserva-reforco.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
