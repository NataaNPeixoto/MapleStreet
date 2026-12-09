# Idioma (Maple Street) — documentação

App pessoal para praticar inglês com histórias interativas (modo *Stories*), geradas por IA dentro de trilhos definidos pelo projeto: o Gemini escreve a história num schema fixo, validada em C# e revisada por uma segunda chamada de IA antes de ficar pronta para o aluno (ver [ADR 011](decisoes/011-geracao-de-historias-com-gemini.md)). Jogar uma história até o fim conta para o progresso: o servidor confere as respostas de novo e o progresso é calculado das tentativas, sem uma tabela própria (ver [ADR 009](decisoes/009-progresso-calculado-das-tentativas.md)). Desde a entrega 15, cada lugar tem 3 degraus com metas de linguagem crescentes; só o degrau atual recebe histórias, e a IA escreve para a meta e o limite de palavras dele (ver [ADR 017](decisoes/017-degraus-dentro-dos-lugares.md) e [especificacao/2026-12-07-progressao-e-niveis.md](especificacao/2026-12-07-progressao-e-niveis.md)). Ao terminar uma história, a próxima do mesmo tema já fica pronta em segundo plano — gerada, validada e com o áudio de cada fala já sintetizado — reforçando as palavras que o aluno mais erra (ver [ADR 012](decisoes/012-reserva-em-segundo-plano.md)). As falas tocam com voz neural gerada localmente pelo Kokoro, com a boca sincronizada pelos fonemas reais do áudio (ver [ADR 010](decisoes/010-voz-local-com-kokoro.md)). Na interface o produto se chama **Maple Street** e segue a identidade "Mundo vivo": a tela inicial é a própria rua, com o céu e as luzes da hora do dia, lojas que abrem (uma por tema) e os moradores do elenco na calçada (ver [ADR 016](decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md), que substitui o [ADR 014](decisoes/014-identidade-visual-rua-ilustrada.md)); o código continua `Idioma.*`. Desde a entrega 13, cada pessoa entra com a própria conta (nome de usuário e senha, cookie de sessão); a primeira conta criada herda o progresso de antes das contas (ver [ADR 015](decisoes/015-contas-com-identity-e-cookie.md)). A especificação completa está em [especificacao/2026-11-06-especificacao-inicial.md](especificacao/2026-11-06-especificacao-inicial.md).

**O MVP (spec §2) está completo desde a entrega 08:** os 4 temas do A2 (Café, Restaurante, Saúde e farmácia, Trabalho) são jogáveis do início ao fim, cada um com cenário próprio, os 10 personagens do kit (6 fixos + 4 figurantes) e uma história-base escrita à mão; o nível B1 já aparece na tela inicial como próximo nível, "em breve".

**Desde a entrega 16, o A2 tem 6 lugares** — aos 4 do MVP somam-se o **Mercado** (Grace e a caixa Rosa; degraus Encontrar, Quantidades, No caixa) e a **Estação** (Theo e o bilheteiro Frank; degraus Passagem, Direções, Atraso) —, com 18 degraus, uma história-base escrita à mão por degrau e 12 personagens no kit (6 fixos + 6 figurantes). O B1 só libera com os 6 lugares concluídos.

**Desde a entrega 17, concluir o A2 leva ao B1 — a Maple Avenue** ([ADR 018](decisoes/018-niveis-e-recuo-da-ajuda.md)): `POST /api/nivel/avancar` sobe o aluno de nível; os lugares do A2 continuam abertos (`GET /api/inicio?nivel=A2`). O B1 tem 4 lugares — **Hotel** (o hóspede Walter e a recepcionista Sofia), **Entrevista de emprego** (a assistente Chloe e Mr. Hayes), **Consulta médica** (o Dr. Bennett e a enfermeira Dana) e **Alugar apartamento** (o Leo, que vai dividir o apartamento com a Lia, e o proprietário Mr. Russo; elenco da entrega 19) —, 12 degraus (frases até 14/16/18 palavras) e 12 histórias-base. A ajuda diminui: perguntas em inglês, tradução escondida, escuta da frase inteira e histórias de 10 a 16 falas. Na rua, o portal com o caminhão de mudança convida para a Maple Avenue ("A Maple Avenue abriu!"), uma cena curta faz a mudança e um seletor de bairro no topo leva de volta à Maple Street; a avenida tem fachadas, interiores, figurantes (16 personagens no kit) e cupons próprios.

**Na entrega 18, concluir o B1 leva ao B2 — a Maple Heights** ([ADR 019](decisoes/019-b2-maple-heights.md)): 4 lugares de opinião, trabalho e notícias — **Redação do jornal** (o estagiário Sam e a editora Nora), **Associação de moradores** (a moradora Mrs. Kim e o presidente Mr. Okafor), **Escritório** (a sócia Ava e o gerente Kenji) e **Cineclube** (a cinéfila Zoe e a programadora Ruby; elenco da entrega 19) —, 12 degraus (frases até 18/20/22 palavras) e 12 histórias-base. A ajuda diminui mais: narração em inglês, tradução só no resumo, "Devagar" só depois de ouvir, escuta de uma fala inteira e histórias de 12 a 18 falas. Depois do B2, o C1 (Maple Park) aparece "em breve". Na rua, a Heights é o bairro alto e moderno: torres de vidro, a vista da baía com a ponte, a redação da Heights Gazette, o salão da associação, o prédio de escritórios de vidro e o cineclube com a marquise de letras; no fim da história do B2, o resumo traz "A conversa traduzida". Ver o [plano](planos/2026-12-09-entrega-18-b2.md).

**Na entrega 19, o elenco ficou exclusivo por lugar** ([ADR 020](decisoes/020-elenco-exclusivo-por-lugar.md)): só a Lia participa de mais de um lugar. Os personagens do A2 voltaram só para os lugares deles, e 8 personagens novos assumiram os papéis do B1 e do B2 (Walter, Chloe, Dr. Bennett, Leo, Sam, Mrs. Kim, Ava e Zoe), com vozes próprias e as 24 histórias-base reescritas; o kit tem 28 fichas. Na rua da Avenue e da Heights, cada loja mostra só o próprio elenco, parado. Ver o [plano](planos/2026-12-09-entrega-19-elenco-exclusivo.md).

**Na entrega 20, a Maple Street ganhou um segundo protagonista, o Noah** ([ADR 021](decisoes/021-dois-protagonistas.md)): a conta nova escolhe quem vai se mudar (Lia ou Noah) e pode trocar depois pelo menu sem perder o progresso; as contas existentes ficam com a Lia. Cada uma das 42 histórias-base ganhou a versão do Noah (no masculino, ids 2001–2042), que conta como a mesma história no progresso; a geração e a reserva escrevem para o protagonista da conta; o Noah fala com uma voz misturada do Kokoro (`am_fenrir+am_puck`). No front, o Noah tem ficha própria no kit (com a mochila da mudança), a tela "Quem vai se mudar para a Maple Street?" aparece depois do cadastro e pelo menu da conta ("Trocar de protagonista"), o protagonista da conta fica diante da primeira casa da rua e a apresentação mostra os dois ([plano](planos/2026-12-09-entrega-20-dois-protagonistas.md)).

## Como rodar

Pré-requisitos e configuração: [guias/configurar-ambiente.md](guias/configurar-ambiente.md).

```powershell
dotnet run --project src/Idioma.Api      # API em http://localhost:5100
npm run dev --prefix web                 # front em http://localhost:5173
# a rua (tela inicial): http://localhost:5173/; histórico: http://localhost:5173/historico.html
# qualquer página aceita ?hora=manha|tarde|entardecer|noite para conferir a hora do dia
```

## Mapa da documentação

| Documento | Conteúdo |
|---|---|
| [arquitetura.md](arquitetura.md) | Camadas, dependências e o caminho de uma requisição |
| [camadas/dominio.md](camadas/dominio.md) | Entidades e regras de negócio |
| [camadas/aplicacao.md](camadas/aplicacao.md) | Casos de uso, DTOs e contratos com o mundo externo |
| [camadas/infraestrutura.md](camadas/infraestrutura.md) | Banco, EF Core, migrations e dados iniciais |
| [camadas/api.md](camadas/api.md) | Endpoints, configuração e inicialização |
| [camadas/front.md](camadas/front.md) | Estrutura do front, telas e testes |
| [camadas/personagens.md](camadas/personagens.md) | Kit de personagens: fichas, esqueleto, expressões, fala |
| [camadas/historia.md](camadas/historia.md) | Tela da história: motor, palco, voz, interações |
| [decisoes/](decisoes/) | Registro das decisões de arquitetura (ADRs) |
| [guias/](guias/) | Passo a passo de tarefas comuns |
| [planos/](planos/) | Planos de implementação de cada entrega |
| [glossario.md](glossario.md) | Termos do projeto |

## Convenções

- Todo identificador no código é em português, sem acento. Exceções: nomes impostos pelo framework (`Controller`, `DbContext`, `Program`) e o conteúdo em inglês ensinado pelo app.
- Uma branch por entrega (`entrega/NN-nome`), integrada na `main` por Pull Request.
- Uma entrega só termina com testes passando e esta documentação atualizada.
