# 021 — Dois protagonistas

**Situação:** aceita (2026-12-09), entrega 20 — [plano](../planos/2026-12-09-entrega-20-dois-protagonistas.md). Especificação: [2026-12-09-dois-protagonistas.md](../especificacao/2026-12-09-dois-protagonistas.md). Ajusta a regra do elenco exclusivo ([ADR 020](020-elenco-exclusivo-por-lugar.md)) e a voz por personagem ([ADR 010](010-voz-local-com-kokoro.md)).

## Contexto

Até a entrega 19, toda história tinha a mesma protagonista, a Lia. O usuário pediu dois protagonistas, à escolha: o segundo é um homem, o **Noah**; a escolha acontece ao criar a conta e pode ser trocada depois pelo menu, sem perder progresso. As contas existentes ficam com a Lia.

O gênero está nos textos (she/her, "obrigada", "bem-vinda", "a Lia", "ela"), então trocar o nome não basta: cada história-base precisa de uma versão do Noah. E a regra de progresso "2 histórias distintas por degrau" não pode ser cumprida jogando a mesma história duas vezes, uma com cada protagonista.

## Decisão

### O Noah é um personagem protagonista

- `Personagens` ganha o **Noah** (Id 29, código `noah`, 24 anos, designer recém-chegado à Maple Street, `Figurante = false`), protagonista nos **14 temas** (`TemasPersonagens.Protagonista = true`), como a Lia.
- A regra do ADR 020 passa a ser: **os protagonistas participam de todos os temas; qualquer outro personagem participa de um tema só** (`ElencoDosTemasTestes`). "Protagonista" é um dado (a participação), não um código fixo: o `PUT` aceita qualquer personagem que seja protagonista em algum tema.
- `Personagem.Genero` (`Feminino`/`Masculino`) para os 29 personagens: o prompt diz o gênero e os pronomes do protagonista (e dos demais participantes). Uma coluna no personagem, em vez de um catálogo no código, porque o gênero é um atributo do personagem e o prompt já monta o elenco a partir do banco.
- Os cenários dos temas e as personalidades que citavam a Lia ("colega de apartamento da Lia", "a Lia se candidata…") passam a dizer **"o protagonista"**; a descrição do tema Trabalho (que aparece na tela) fica neutra. O prompt diz quem é o protagonista e o gênero dele.

### O protagonista fica no `Usuario`

- `Usuario.ProtagonistaId` (FK → `Personagens`, `Restrict`, **padrão 1 = Lia** no banco) e `Usuario.EscolhaDeProtagonistaPendente` (**padrão `false`**).
- No `Usuario` (domínio), e não na `ContaDeUsuario` (Identity): o protagonista decide qual versão servir e para quem gerar, como o nível atual, e os casos de uso da Aplicação não enxergam a conta.
- **Contas existentes:** a migration acrescenta as duas colunas com os padrões, então ficam com a Lia e **não são perguntadas** — sem `UPDATE` à mão. A conta criada a partir desta entrega (inclusive a primeira, que herda o usuário 1) nasce com a escolha pendente; o `GET /api/inicio` diz `escolheuProtagonista: false` e o front mostra a tela de escolha. A pendência foi modelada "ao contrário" (pendente, e não "escolheu") justamente para o padrão do banco valer para as contas antigas sem script.

### Uma história por protagonista, ligada à original

- `Historia.ProtagonistaId` (FK → `Personagens`, **padrão 1 = Lia**: toda história que já existe é da Lia) e `Historia.HistoriaOriginalId` (FK para `Historias`, nulo, `Restrict`).
- **Cada versão do Noah de uma história-base é uma história própria** (Ids **2001–2042**, `ProtagonistaId = 29`), com `HistoriaOriginalId` apontando para a da Lia. Correspondência, na ordem do seed: 2001–2004 ↔ 1–4; 2005–2012 ↔ 1001–1008; 2013–2018 ↔ 1101–1106; 2019–2030 ↔ 1201–1212; 2031–2042 ↔ 1301–1312.
- **Chave da história** (`RegrasDeProgresso.ChaveDaHistoria`) = `HistoriaOriginalId ?? Id`. O progresso do degrau conta histórias distintas pela chave, então as duas versões de uma base são **a mesma história**; `jaJogada` também usa a chave. Uma história gerada tem um protagonista só e nenhuma original (é a própria chave).
- **Próxima história e início:** a base do degrau **do protagonista da conta** (`ObterBaseDoDegrau(degrau, protagonista)`) e a gerada pronta do usuário **desse protagonista**. **Histórico:** cada tentativa aponta para a versão jogada (`Tentativa.HistoriaId`), então rejogar abre a mesma versão.
- `HistoriaDto.Protagonista` diz o protagonista da história; `personagens` (da história e dos lugares no início) traz só o protagonista em cena, nunca os dois.

### Versão do Noah escrita à mão

Cada classe de `Dados/HistoriasBase/` ganha `JsonDoNoah` ao lado do `Json` da Lia: mesmos passos, tipos, respostas certas e título; o falante `lia` vira `noah`; nome, pronomes em inglês (she/her → he/his/him) e concordância em português (a Lia → o Noah, ela → ele, obrigada → obrigado, bem-vinda → bem-vindo, cansada → cansado…) mudam onde se referem ao protagonista — as outras personagens femininas continuam no feminino. Testes: as 84 passam no validador; cada par corresponde passo a passo; nenhuma versão do Noah tem marca feminina da protagonista (com as exceções de outras personagens conferidas à mão).

### Geração, reserva e validador

- **Prompt:** o pedido leva só o protagonista da conta (o outro sai dos participantes e do `enum` de falantes do schema), com o gênero de cada participante. A instrução do sistema diz o nome, o gênero e os pronomes do protagonista ("he/him/his"; em português "o Noah", "ele", "obrigado", "bem-vindo") e monta os exemplos com o artigo e o pronome certos; o exemplo de formato é a versão do protagonista (café, hotel ou jornal). O revisor confere a concordância com o gênero do protagonista.
- **Validador, regra 19 (nova):** nenhum texto da história (títulos, situação, narração, falas, perguntas, opções, dicas, vocabulário) cita pelo nome **outro protagonista**. Com os falantes restritos ao elenco desta história e a `falaSeguinte` do protagonista pedido (que já existiam), isso garante que uma história do Noah não fala da Lia.
- **Reserva:** a reposição descarta as geradas prontas do usuário no lugar que sejam de outro degrau **ou de outro protagonista** e gera para o protagonista atual.
- **Troca** (`PUT /api/conta/protagonista`, caso de uso `EscolherProtagonista`): grava o protagonista e tira a pendência (`ExecuteUpdate`), descarta na hora todas as geradas prontas do usuário de outro protagonista e pede a reposição dos lugares do nível atual.

### Voz do Noah: mistura de duas vozes

- As 28 vozes em inglês do Kokoro-82M v1.0 já estão em uso. O KokoroSharp 0.8.4 tem `KokoroVoiceManager.Mix((voz, peso)…)`, que combina os vetores de estilo; o Noah fica com **`am_fenrir+am_puck`** (50/50), duas das vozes masculinas americanas de melhor nota do modelo, num timbre que não é o de nenhum personagem.
- O `GeradorDeVozKokoro.ObterVoz` entende `voz1+voz2` (pesos iguais) e `voz1*0.6+voz2*0.4`; cada mistura é montada uma vez e guardada em memória. Uma voz inexistente na mistura lança `TextoOuVozInvalidos` (400), como uma voz simples inexistente.
- **Cache:** o hash do áudio já é `voz|velocidade|texto`, com o nome completo da mistura, então o Noah tem áudios próprios e mudar a mistura invalida os antigos sem apagar nada.

### Front

- **O gênero fica no front** (`web/src/util/protagonista.ts`): a API manda só `{ codigo, nome }`; `textosDoProtagonista` dá artigo e pronomes ("a Lia"/"o Noah", "ela"/"ele", "nova"/"novo"…) e `aplicarProtagonista` troca marcas nos textos fixos (`{o protagonista}`, `{do protagonista}`…), para nenhum texto existir em duas versões. Um protagonista novo precisa entrar ali (gênero e frase).
- **Escolha** (`telas/escolha.ts`): um diálogo modal por cima da rua, e não uma página própria — a conta nova cai na rua depois do cadastro e a escolha aparece ali quando `escolheuProtagonista` é falso; a troca pelo menu reaproveita o mesmo diálogo, com o atual marcado. Fechar a escolha inicial manda `lia` (fica com a Lia e não pergunta de novo); fechar a troca não chama a API. Trocar recarrega a rua, porque o elenco das lojas, a próxima história e a calçada mudam.
- **O protagonista na rua:** diante da primeira casa (a casa nova), em qualquer bairro; o outro protagonista nunca aparece. O palco e o resumo seguem o protagonista **da história**, não o da conta (rejogar mostra a versão jogada).
- **Apresentação pública e entrar** mostram os dois (não há sessão para saber qual).
- Detalhes em [front.md](../camadas/front.md#dois-protagonistas-entrega-20).

## Alternativas consideradas

- **Uma variante dentro do mesmo registro** (`Historia.ConteudoDoNoah`): as duas versões ficariam com o mesmo id (progresso e "já jogada" de graça), mas a tentativa teria de guardar a versão jogada, toda leitura de conteúdo teria de escolher a coluna, e as histórias geradas (sempre de um protagonista só) teriam uma coluna vazia ou o conteúdo na coluna "errada". Uma história por protagonista mantém "uma linha = uma história jogável", e a única regra nova é a chave `HistoriaOriginalId ?? Id`.
- **Ids das versões por fórmula** (ex. id + 20000), sem coluna: a ligação ficaria implícita e quebraria numa história-base futura fora da fórmula; a FK deixa a correspondência explícita e consultável.
- **Protagonista na `ContaDeUsuario`:** a Aplicação teria de consultar o Identity para servir uma história.
- **"Escolheu" com padrão `true` no banco:** o EF não grava o `false` de uma conta nova quando o banco tem padrão `true` (o valor padrão do CLR é tratado como "não informado"); a pendência com padrão `false` evita a armadilha e o script.
- **Trocar a voz de um figurante e dar a voz dele ao Noah:** mudaria a voz de um personagem que o usuário já conhece; a mistura não mexe em ninguém.
- **Trocar só o nome nas histórias** (por código, na hora de servir): os textos ficariam no feminino ("Obrigada", "Bem-vinda", "ela").

## Consequências

- `GET /api/inicio` ganhou `usuario.protagonista`, `usuario.escolheuProtagonista` e `protagonistas`; `HistoriaDto` ganhou `protagonista`; `personagens` deixou de trazer o outro protagonista. Rota nova: `PUT /api/conta/protagonista` (ver [api.md](../camadas/api.md)).
- A tabela `Historias` dobra a seed de bases (84). A identidade continua de 2043 depois da migration.
- Trocar de protagonista no meio de um degrau não perde nada: o progresso é da conta e as versões contam juntas; a reserva do outro protagonista é descartada (custa uma geração por lugar do nível atual).
- Uma história-base nova precisa nascer com a versão de cada protagonista (os testes do seed acusam a falta).
- **Verificado** (2026-12-09): as 380 sínteses das falas do Noah (190 falas, velocidades 1,0 e 0,75) com a voz misturada no modelo fp32 saíram todas audíveis (~2,2 s em média); numa cópia do banco real (`IdiomaCopia20`), as migrations das entregas 15 a 20 aplicaram juntas sem perder tentativas, respostas, palavras, registros nem contas, a conta existente ficou com a Lia e sem a tela de escolha, e uma conta nova escolheu o Noah e recebeu a base 2001.
