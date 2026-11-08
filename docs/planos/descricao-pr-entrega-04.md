## O que foi entregue

- **Tentativas:** ao terminar uma história, o front envia as respostas e o servidor confere cada uma de novo a partir do conteúdo (mesma normalização do front), grava a tentativa e calcula o XP (10 por história + 5 por acerto).
- **Palavras do usuário:** cada termo visto ou cobrado é contado por usuário; um termo com erro e taxa de erro de pelo menos 25% entra em "para reforçar".
- **Progresso do tema**, calculado das tentativas (sem tabela própria): histórias distintas jogadas e acerto médio da última tentativa de cada uma (ADR 009).
- **API:** `POST /api/historias/{id}/tentativas`, `GET /api/historias/{id}`, `GET /api/historico` e `GET /api/inicio` ampliado (XP, palavras para reforçar, próxima história, progresso do nível e dos temas, personagens com código e nome).
- **Tela inicial em cards** (opção B do brainstorm): nível, XP e palavras para reforçar; cartão "Continuar" com o rosto dos personagens; progresso do nível; temas com progresso (os sem história aparecem "Em breve"); próximo nível bloqueado; barra inferior Início/Histórico.
- **Histórico:** histórias jogadas por tema, com data, acertos e XP, e "Jogar de novo".
- **Resumo da história** com o XP do servidor; se salvar falhar, "Tentar de novo".
- Documentação: ADR 009 e camadas atualizadas.

## Ajustes feitos nas revisões

- Normalização do C# alinhada exatamente à do front.
- Datas gravadas e devolvidas em UTC (o Histórico mostrava o dia seguinte para jogadas após 21h).
- Testes do cartão "Continuar" e do resultado da tentativa reforçados.

## Testes

- Backend: 70 testes. Front: 99 testes.
- Revisão final no Edge (1280×800 e 390×844, banco separado): início vazio → jogar o café → resumo com XP → início atualizado → Histórico → jogar de novo; falha ao salvar simulada com "Tentar de novo".

## Como testar

1. `dotnet run --project src/Idioma.Api` e `npm run dev --prefix web`.
2. Abrir `http://localhost:5173/`, jogar o Café, voltar ao início e abrir o Histórico.

Plano: `docs/planos/2026-11-07-entrega-04-progresso.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
