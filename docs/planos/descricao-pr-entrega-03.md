## O que foi entregue

- **História no banco:** entidade `Historia` com o conteúdo em JSON no contrato do spec §7.2 (`ConteudoDaHistoria`, passos polimórficos pelo campo `tipo`), migration `AdicionaHistorias` com a história-base do café.
- **API:** `GET /api/temas/{codigo}/proxima-historia` (caso de uso `ObterProximaHistoria`; 404 quando o tema ainda não tem história).
- **Tela da história** em `historia.html?tema=<codigo>` (`web/src/historia/`): palco com Lia e Marcus animados, histórico das falas com tradução por trecho (mouse, toque ou teclado), botão de ouvir de novo, "Devagar", as 4 interações (compreensão, sua vez, escuta, completar), rodapé verde/vermelho com reação da protagonista e som, resumo final.
- **Voz provisória do navegador** com lip sync (Web Speech API) até a entrega 05.
- Os cards da tela inicial abrem a história do tema.
- Documentação: `docs/camadas/historia.md` e atualizações em domínio, aplicação, infraestrutura, API, front, glossário e `CLAUDE.md`.

## Ajustes feitos nas revisões

- A seed da história normaliza o final de linha: sem isso, um clone novo (CRLF) acusava mudanças pendentes no modelo e a API não subia.
- Completar: aceita apóstrofo curvo e acentos, não aceita resposta vazia.
- Voz: a fala não termina antes do áudio quando a voz demora a começar, não trava se o navegador não avisar o fim, e "ouvir de novo" não libera o Continuar no meio de uma fala.
- Botão principal à prova de duplo clique; Enter verifica o completar; estilos dos botões iguais ao protótipo.
- Acessibilidade: tradução dos trechos para leitor de tela, opções com `aria-pressed`, mensagem do rodapé anunciada.

## Testes

- Backend: 19 testes (serialização do conteúdo, história-base, caso de uso, API em coleção xUnit).
- Front: 90 testes (motor, voz, Narrador com dublê da Web Speech API, palco, elementos, tela inicial).
- Revisão final no Edge: história do café jogada do início ao fim em 1280×800 e 390×844 (toque), com erros e acertos, sem erros no console.

## Como testar

1. `dotnet run --project src/Idioma.Api` e `npm run dev --prefix web`.
2. Abrir `http://localhost:5173/`, clicar no card **Café** e jogar a história (de preferência no Edge, que tem as vozes "Natural").

Plano: `docs/planos/2026-11-07-entrega-03-tela-historia.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

https://claude.ai/code/session_01KF1WR5cqXN6hLN7RJHfQqf
