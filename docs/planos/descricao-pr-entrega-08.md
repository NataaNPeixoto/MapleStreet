## O que foi entregue

- **Restaurante, Saúde e farmácia e Trabalho jogáveis**, como o Café — com isso o MVP da spec (§2) está completo.
- **Quatro figurantes** desenhados com o kit, sem camadas novas: Ben (garçom), Mr. Lee (farmacêutico), Maya (colega) e Mrs. Carter (chefe). A vitrine mostra os 10.
- **Cenários em CSS** do restaurante, da farmácia e do estúdio; palco com 3 personagens (`data-atores`/`data-lugar`) e móveis conforme o papel de cada um (balcão só na frente do farmacêutico; mesa na frente de quem janta; garçom em pé).
- **Ordem do elenco** na API: protagonista, não figurantes, figurantes.
- **Histórias-base** escritas à mão: "A table for two" (alergia a amendoim, pedir a conta), "A bad headache" (febre, posologia) e "First day at the studio" (primeiro dia, reunião e prazo). Todas passam no validador.
- **Reserva nos 4 temas.**
- **Nível B1** no seed e cartão do próximo nível: "em breve" bloqueado ou liberado quando os 4 temas do A2 forem concluídos.
- Documentação: spec (MVP concluído), camadas, guia de personagem com exemplo de figurante.

## Verificação

- As 3 histórias novas jogadas do início ao fim em 1280×800 e 390×844, com voz Kokoro em todas as falas (figurantes incluídos) e boca sincronizada, sem exceções, tentativas registradas.
- Backend: 283 testes. Front: 212 testes.

## Como testar

1. `dotnet run --project src/Idioma.Api` e `npm run dev --prefix web`.
2. Abrir `http://localhost:5173/` e jogar os 4 temas.

Plano: `docs/planos/2026-11-21-entrega-08-temas-a2.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
