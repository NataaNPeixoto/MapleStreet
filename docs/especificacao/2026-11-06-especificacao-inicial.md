# Especificação inicial — app de prática de inglês (modo Stories)

**Data:** 2026-11-06
**Situação:** em revisão
**Origem:** brainstorm de 2026-11-05/06 (decisões, protótipos e conceitos visuais)

> **Atualização (2026-12-07):** a progressão dentro de cada lugar (3 degraus com metas de linguagem crescentes), os lugares novos do A2 e os próximos níveis estão em [2026-12-07-progressao-e-niveis.md](2026-12-07-progressao-e-niveis.md); onde houver conflito, vale aquele documento. A partir da entrega 15, o tema deixa de ter situações, vocabulário e metas de conclusão próprios: eles ficam nos degraus (ver [ADR 017](../decisoes/017-degraus-dentro-dos-lugares.md)).

---

## 1. Visão geral

Aplicação web pessoal para praticar inglês por meio de **histórias interativas**, inspirada no modo *Stories* do Duolingo, sem copiá-lo. Personagens fixos vivem situações do dia a dia; o aluno acompanha o diálogo, ouve cada fala, consulta a tradução de qualquer trecho e responde interações ao longo da história.

O diferencial em relação ao conteúdo estático é que **as histórias são geradas por IA dentro de trilhos**: o cenário, os personagens e as metas de vocabulário são definidos pelo projeto, e a IA escreve o diálogo, as opções e as traduções. As palavras que o aluno erra voltam nas histórias seguintes.

### Princípios

- **Custo zero para uso pessoal.** Plano gratuito do Gemini e voz neural local (Kokoro, sem conta nem cota — ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)); execução local.
- **Pronúncia em primeiro lugar.** Vozes neurais de boa qualidade; o áudio é o centro da experiência.
- **Ritmo do aluno.** Nada avança sozinho: cada fala espera o aluno.
- **Entregas graduais.** O projeto cresce em entregas pequenas, cada uma utilizável, documentada e testada.
- **Tudo em português.** Código, banco, documentação e schema da IA em português (ver §12).

---

## 2. Escopo do MVP

**Completo desde a entrega 08** (`entrega/08-temas-a2`): os 4 temas do A2 são jogáveis, cada um com cenário, figurantes e história-base própria, e o B1 já aparece na tela inicial como próximo nível (ver §13).

| Entra | Fica para depois |
|---|---|
| Nível A2 com 4 temas: Café, Restaurante, Saúde e farmácia, Trabalho | Outros níveis e temas (Mercado é o próximo) |
| Modo Stories com 4 tipos de interação | Aba "Revisar" como modo separado |
| Geração com Gemini + validação + revisor + histórias-base | Recuperação de senha, e-mail e exclusão de conta (o login com conta chegou na entrega 13, ver §13) |
| Reserva de 1 história pronta por tema, gerada em segundo plano | Publicação na nuvem |
| Voz neural local (Kokoro) com cache, visemas e "devagar" sob demanda — ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md), em vigor desde 2026-11-20 (a decisão original era Azure AI Speech, [ADR 003](../decisoes/003-voz-azure-com-cache.md)) | Mapa ilustrado da rua na tela inicial |
| Progresso por tema, acerto, XP e palavras para reforçar | Reconhecimento de fala do aluno |
| Tela inicial com cards por tema + Histórico | Ofensiva (streak), conquistas, ranking |
| 6 personagens fixos em SVG + figurantes do kit | Outros sotaques (a partir de B1) |

---

## 3. Experiência do usuário

### 3.1 Tela inicial (layout "cards por tema")

- Cabeçalho: nível atual (ex.: `A2`), XP total, quantidade de palavras para reforçar.
- Cartão **Continuar** em destaque: próxima história pronta do tema em andamento, com os personagens que participam.
- Cartão do nível: barra de progresso e "N de 4 temas concluídos".
- Grade de temas: cada card mostra ícone, nome, barra de progresso, histórias concluídas/mínimo e acerto médio. Todos os temas do nível atual ficam disponíveis (escolha livre).
- Próximo nível aparece bloqueado, com a condição para liberar.
- Barra inferior: Início, Histórico (Revisar e Perfil ficam para depois).

### 3.2 Tela da história (layout híbrido)

- **Topo:** botão de sair, barra de progresso da história, botão "Devagar".
- **Palco:** faixa com os personagens da cena, animados, sobre um fundo ilustrado do tema. Quem fala recebe uma etiqueta com o nome, mexe a boca (lip sync) e gesticula. Os personagens se olham quando não estão falando.
- **Histórico de falas:** rola como um chat. A posição de cada personagem no histórico acompanha a posição no palco. A fala atual fica destacada; cada fala tem botão de ouvir de novo; cada trecho sublinhado mostra a tradução ao passar o mouse (desktop) ou tocar (celular); o trecho sendo falado fica marcado.
- **Rodapé:** um único botão principal cujo papel muda conforme o estado (Começar, Continuar, Verificar, Recomeçar).

**Avanço:** o botão **Continuar só é liberado quando o áudio da fala termina**. Nada avança automaticamente.

**Interações** (uma de cada tipo por história):

| Tipo | Como funciona |
|---|---|
| Compreensão | Pergunta em português sobre o que aconteceu, com opções em português |
| Sua vez | O aluno escolhe, em inglês, o que o protagonista deve responder; a fala escolhida corretamente é encenada em seguida |
| Escuta | Um personagem fala um trecho; o aluno escolhe, entre opções em inglês, o que ouviu (pode ouvir de novo) |
| Completar | Frase com lacuna para digitar; a fala completa é encenada em seguida |

**Feedback:** ao verificar, o rodapé fica verde ("Muito bem!") ou vermelho ("Resposta certa: …"), o protagonista comemora ou fica triste e toca um som curto. Em caso de erro, a resposta correta é mostrada e a história segue.

**Fim da história:** acertos, XP ganho e as palavras que voltarão nas próximas histórias.

**Responsividade:** no celular a tela ocupa a tela toda (palco com cerca de um terço da altura, respeitando as áreas seguras); no desktop vira um cartão centralizado.

### 3.3 Histórico

Lista das histórias já jogadas por tema, com data e acerto. Qualquer uma pode ser reaberta e rejogada (o áudio já está em cache).

---

## 4. Conteúdo pedagógico

### 4.1 Níveis e temas

A progressão segue a escala **CEFR** (A1 → C2) como espinha dorsal. Dentro de cada nível há temas de escolha livre. O nível define regras objetivas para a IA; o tema define o cenário.

**Regras do A2** (entram no prompt e na validação):
- Tempos verbais: presente simples e contínuo, passado simples, *going to*, *can/could*, *would like*.
- Frases com no máximo ~12 palavras.
- Vocabulário do cotidiano (lista de referência A2, ver §15) mais o vocabulário-alvo do tema.

**Temas do A2 no MVP:**

| Tema | Participantes | Situações possíveis |
|---|---|---|
| Café | Lia, Marcus | Pedir no balcão, perguntar recomendação, pagar, conversa rápida |
| Restaurante | Lia, Oliver, garçom Ben (figurante) | Reservar mesa, cardápio, pedir entrada e prato, alergia, pedir a conta, gorjeta |
| Saúde e farmácia | Lia, Priya, farmacêutico Mr. Lee (figurante) | Descrever sintomas, comprar remédio, posologia, horários |
| Trabalho | Lia, colega Maya e chefe Mrs. Carter (figurantes) | Primeiro dia, apresentar-se, pedir ajuda, marcar reunião, rotina |

As histórias-base de cada tema (escritas à mão, ver §7.3 e [infraestrutura.md](../camadas/infraestrutura.md)): Café ("A first coffee on Maple Street"); Restaurante ("A table for two" — Oliver comenta a batata, a alergia a amendoim da Lia, pedir a conta); Saúde e farmácia ("A bad headache" — febre, posologia "two tablets every six hours"); Trabalho ("First day at the studio" — Maya ajuda a Lia no primeiro dia, Mrs. Carter marca uma reunião às dez e um prazo na sexta).

### 4.2 Conclusão de tema e de nível

- Um tema é concluído com **pelo menos 3 histórias** e **acerto médio ≥ 80%** nas histórias do tema (valores configuráveis por tema).
- Um nível é concluído quando **todos os seus temas** estão concluídos; isso libera o próximo nível.

### 4.3 Reforço de palavras

- Cada interação está ligada a um termo de vocabulário. Cada termo exibido ou cobrado é registrado por usuário (vezes visto, vezes errado, última vez).
- Na geração da próxima história, até **5 termos mais fracos** do usuário (`PrecisaDeReforco`: já errado ao menos uma vez e taxa de erro ≥ 25%) entram no prompt como obrigatórios — os de maior taxa de erro primeiro, depois os vistos há mais tempo (`SelecionarPalavrasDeReforco`, desde a entrega 07, [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)). O validador reprova a história se menos da metade (arredondando para cima) dessas palavras não aparecer nas falas em inglês.
- XP: 10 por história concluída + 5 por acerto.

---

## 5. Personagens

### 5.1 Elenco fixo (Maple Street)

Todos moram no mesmo prédio, na fictícia Maple Street. Todos falam com **sotaque americano** no MVP.

| Personagem | Quem é | Personalidade |
|---|---|---|
| Lia (24) | Designer recém-chegada à cidade; protagonista | Curiosa, animada, meio atrapalhada |
| Oliver (32) | Colega de apartamento da Lia, cozinheiro amador | Sarcástico mas gentil |
| Grace (63) | Vizinha aposentada, ex-comissária de bordo | Contadora de histórias, viajada |
| Theo (10) | Neto da Grace | Pergunta tudo, fala simples e direto |
| Priya (29) | Médica residente | Prática, rápida, gentil no aperto |
| Marcus (47) | Dono do café da esquina | Caloroso, fofoqueiro, conhece todo mundo |

As fichas de personalidade e o jeito de falar de cada personagem entram no prompt da IA para manter a consistência entre histórias.

### 5.2 Kit de personagens (SVG + GSAP)

- Personagens desenhados em **SVG em camadas** no código e animados com **GSAP**; nada de imagens.
- **Esqueleto comum:** cabeça, olhos com pálpebras recortadas, pupilas que se movem, sobrancelhas, boca com formas de expressão e de fala (visemas), braços em dois segmentos posicionados por cinemática inversa, efeitos ("?" e linhas de surpresa).
- **5 expressões:** neutra, feliz, triste, confusa (mão no queixo), surpresa (mãos no rosto). Um personagem pode sobrescrever uma expressão (ex.: a neutra do Oliver é o meio sorriso irônico).
- **Animações de base:** respiração, piscadas aleatórias, olhar; gesto de fala; reações de acerto (pulo com confete) e erro (balançar a cabeça).
- **Ficha por personagem:** cores de pele e detalhes, cabelo, roupas, acessórios, escala, posição dos ombros, braço que gesticula, sobreposições de expressão.
- **Figurantes:** saem do mesmo esqueleto trocando a ficha.
- **Lip sync:** no app real, guiado pelos visemas com tempo exato calculados a partir dos fonemas que o Kokoro devolve (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)); nas entregas anteriores à 05, estimado pelo texto.
- O Canva é usado só para conceito visual; o SVG é a arte final.

### 5.3 Vozes

Cada personagem tem uma voz neural do Kokoro em inglês americano, escolhida na entrega 05 (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)): Lia `af_heart`, Oliver `am_adam`, Grace `af_sarah`, Theo `af_sky`, Priya `af_nicole`, Marcus `am_michael`; os figurantes do kit usam vozes da mesma lista — garçom Ben `am_eric`, farmacêutico Mr. Lee `am_onyx`, colega Maya `af_jessica`, chefe Mrs. Carter `af_kore`. Trocar a voz de um personagem depois é só mudar o seed (`PersonagemConfiguracao`) e gerar uma nova migration (ou um `UPDATE` direto no banco local); como o hash do cache de áudio inclui a voz, o áudio antigo simplesmente deixa de ser usado.

---

## 6. Arquitetura

### 6.1 Visão geral

```mermaid
flowchart LR
  subgraph Navegador
    W[Front TypeScript + Vite<br/>telas, kit de personagens, motor da história]
  end
  subgraph Local
    A[Idioma.Api<br/>ASP.NET Core]
    AP[Idioma.Aplicacao<br/>casos de uso]
    D[Idioma.Dominio<br/>entidades e regras]
    I[Idioma.Infraestrutura<br/>EF Core, Gemini, voz Kokoro local, arquivos]
    R[[ServicoDeReserva<br/>segundo plano]]
    DB[(SQL Server<br/>Express/LocalDB)]
    F[(Pasta de áudio<br/>WAV + fonemas)]
    K[(Modelo Kokoro-82M<br/>ONNX, local)]
  end
  G[Gemini API]

  W -- HTTP/JSON --> A
  A --> AP --> D
  AP --> I
  R --> AP
  I --> DB
  I --> F
  I --> G
  I --> K
```

### 6.2 Solução .NET

| Projeto | Responsabilidade | Depende de |
|---|---|---|
| `Idioma.Dominio` | Entidades, enums, regras puras (conclusão de tema, cálculo de XP, seleção de palavras fracas) | — |
| `Idioma.Aplicacao` | Casos de uso, DTOs, interfaces de serviços externos (`IGeradorDeHistorias`, `IGeradorDeVoz`), validador de histórias | Dominio |
| `Idioma.Infraestrutura` | `IdiomaDbContext` e migrations, repositórios, cliente Gemini, gerador de voz Kokoro (ONNX Runtime local), armazenamento de áudio em disco | Aplicacao, Dominio |
| `Idioma.Api` | Controllers, configuração, injeção de dependência, `ServicoDeReserva` (hosted service) | Aplicacao, Infraestrutura |
| `Idioma.Testes` | Testes de unidade (Dominio, Aplicacao) e de integração (Api) | todos |

O front fica em `web/` (Vite + TypeScript, sem framework de UI), com as pastas `personagens/` (kit e fichas), `historia/` (motor e interações), `telas/` (início, história, histórico), `api/` (cliente HTTP) e `audio/`. Bibliotecas: GSAP (animação) e Floating UI (tooltips); o áudio usa `HTMLAudioElement`.

Em desenvolvimento, o Vite faz proxy de `/api` para a API. Para testes no celular, o Vite escuta na rede local e repassa `/api` para a API, que continua escutando só em `localhost`.

### 6.3 Modelo de dados

| Entidade | Campos principais |
|---|---|
| `Usuario` | Id, Nome, NivelAtualId, CriadoEm |
| `ContaDeUsuario` (Infraestrutura, ASP.NET Identity — desde a entrega 13) | Id, UsuarioId (único), UserName, NormalizedUserName, PasswordHash, LockoutEnd, AccessFailedCount... (tabela `Contas`, ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)) |
| `Nivel` | Id, Codigo (`A2`), Nome, Ordem, Regras (texto para o prompt) |
| `Tema` | Id, NivelId, Codigo, Nome, Descricao, Cenario, Situacoes, VocabularioAlvo, MinimoDeHistorias, AcertoMinimo, Ordem |
| `Personagem` | Id, Codigo, Nome, Personalidade, JeitoDeFalar, Voz (nome da voz Kokoro, ex. `af_heart`), Figurante |
| `TemaPersonagem` | TemaId, PersonagemId, Protagonista (chave composta) |
| `Historia` | Id, TemaId, UsuarioId, Origem (Gerada/Base), Situacao (Gerando/Pronta/Jogada/Descartada), Titulo, Conteudo (JSON), CriadaEm |
| `Tentativa` | Id, UsuarioId, HistoriaId, IniciadaEm, ConcluidaEm, Acertos, TotalDeInteracoes, XpGanho |
| `RespostaDaTentativa` | TentativaId, IndiceDoPasso, RespostaDada, Correta (chave composta) |
| `PalavraDoUsuario` | UsuarioId, Termo, Traducao, VezesVista, VezesErrada, UltimaVez (chave composta) |
| `RegistroDeGeracao` | Id, TemaId, UsuarioId, NumeroDaTentativa, Sucesso, Erros, DuracaoEmMs, HistoriaId (nulo se reprovada), CriadoEm |

O progresso de tema (histórias concluídas e acerto médio) é **calculado a partir das tentativas**, sem tabela própria. Níveis, temas e personagens entram por *seed*.

**Contas (entrega 13):** cada conta aponta para um `Usuario` (dono do progresso). A primeira conta criada herda o usuário 1 da *seed* (o progresso de antes das contas) e o renomeia para o nome de usuário; as seguintes criam um `Usuario` novo no A2.

**Áudio sem tabela própria:** a decisão original previa uma tabela `AudioGerado` (Hash, Voz, Texto, Velocidade, Caminho, Visemas, CriadoEm). Na implementação da entrega 05 (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)) isso virou **arquivos em disco**: `%LOCALAPPDATA%\Idioma\audios\<2 primeiros hex do hash>\<hash>.wav` + `.json` (duração e fonemas), sem linha nenhuma no banco — o hash (voz + velocidade + texto) já identifica o arquivo, e não há consulta que precise filtrar ou listar áudios.

### 6.4 API

Desde a entrega 13, toda rota exige sessão (cookie `idioma.sessao`) e responde `401` sem ela, sem redirecionar — menos as três de contas e sessão abaixo (ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md)).

| Método e rota | Descrição |
|---|---|
| `POST /api/contas` | Cria a conta (`{ nomeDeUsuario, senha }`) e abre a sessão: `201 { nome }`; `400` com os erros por campo; `409` nome em uso |
| `POST /api/sessao` | Entra (`{ nomeDeUsuario, senha, lembrar }`): `200 { nome }`; `401` usuário ou senha incorretos; `423` bloqueada (5 erros, 5 minutos) |
| `GET /api/sessao` | A sessão aberta: `200 { nome }` ou `401` |
| `DELETE /api/sessao` | Sai: `204` |
| `GET /api/inicio` | Nível atual, XP, palavras para reforçar, temas com progresso, próxima história sugerida |
| `GET /api/temas/{codigo}/proxima-historia` | História pronta da reserva (ou história-base se não houver) |
| `GET /api/historias/{id}` | Conteúdo completo de uma história, com o hash de áudio de cada fala |
| `POST /api/historias/{id}/tentativas` | Registra respostas e resultado; atualiza palavras do usuário; pede reposição da reserva |
| `GET /api/historico` | Histórias jogadas, por tema |
| `POST /api/audios` | Prepara (gera ou devolve do cache) o áudio de uma fala: hash do WAV, duração e fonemas com tempos; `400` se o texto ou a voz forem inválidos, `503` se a voz ainda não estiver pronta |
| `GET /api/audios/{hash}` | O WAV de um áudio já preparado (aceita `Range`, `206`); `404` se o hash for inválido ou não existir |
| `POST /api/temas/{codigo}/historias` | Gera agora uma história nova com o Gemini (síncrono, gatilho manual até a entrega 07 — ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)): `201` com `ResultadoDaGeracaoDto` e `Location: /api/historias/{id}` se alguma das até 3 tentativas aprovar; `422` com o mesmo DTO (`sucesso: false`) se as 3 reprovarem; `404` se o tema não existir; `503` se o Gemini estiver indisponível (sem chave, cota, erro HTTP ou tempo esgotado) |

---

## 7. Geração de histórias

### 7.1 Entrada enviada ao Gemini

- **Nível:** regras do A2 (§4.1); nesta entrega (§15), sem lista de vocabulário licenciada ainda, a única régua é o tamanho: no máximo 14 palavras por frase (`ValidadorDeHistoria.MaximoDePalavrasPorFrasePadrao`, ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)).
- **Tema:** cenário, situações possíveis, vocabulário-alvo, participantes com ficha de personalidade e jeito de falar.
- **Aluno:** até 5 palavras para reforçar (`PedidoDeGeracao.PalavrasDeReforco`, desde a entrega 07, [ADR 012](../decisoes/012-reserva-em-segundo-plano.md) — ver §4.3); últimas situações usadas no tema, para não repetir (`PedidoDeGeracao.SituacoesRecentes`).
- **Formato:** 8 a 14 falas, narração de abertura, exatamente 4 interações (uma de cada tipo), perguntas e opções de compreensão em português.

O pedido usa **saída estruturada** do Gemini (`responseJsonSchema`, schema montado por `SchemaDaHistoria`). Modelo: `gemini-3.8-flash`, configurável (`Gemini:Modelo`).

### 7.2 Schema da história

```json
{
  "titulo": "A first coffee on Maple Street",
  "tituloPt": "O primeiro café na Maple Street",
  "situacao": "pedir recomendação no balcão",
  "passos": [
    { "tipo": "narracao", "texto": "Lia entra pela primeira vez no café da esquina." },
    { "tipo": "fala", "falante": "marcus", "emocao": "feliz",
      "trechos": [ { "en": "Good morning!", "pt": "Bom dia!" }, { "en": "Welcome to Maple Café.", "pt": "Bem-vinda ao Maple Café." } ] },
    { "tipo": "compreensao", "termo": "neighborhood", "pergunta": "Por que o Marcus dá as boas-vindas ao bairro?",
      "opcoes": ["A Lia acabou de se mudar", "A Lia é a nova funcionária", "Hoje é o aniversário da Lia"], "correta": 0 },
    { "tipo": "suaVez", "termo": "recommend", "pergunta": "O que a Lia deveria responder?",
      "opcoes": ["Hmm... what do you recommend?", "I live on Maple Street.", "Good night!"], "correta": 0,
      "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [ { "en": "Hmm... what do you recommend?", "pt": "Hum... o que você recomenda?" } ] } },
    { "tipo": "escuta", "termo": "cinnamon latte", "falante": "marcus", "audio": "cinnamon latte",
      "pergunta": "Ouça e escolha o que o Marcus recomendou", "opcoes": ["chocolate milk", "cinnamon latte", "lemon tea"], "correta": 1 },
    { "tipo": "completar", "termo": "here you are", "pergunta": "Complete a fala da Lia:",
      "textoAntes": "Here you", "textoDepois": ".", "respostas": ["are"], "dica": "Em português: \"Aqui está.\"",
      "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Here you are.", "pt": "Aqui está." } ] } }
  ],
  "vocabulario": [ { "en": "neighborhood", "pt": "bairro", "reforco": true } ]
}
```

Emoções válidas: `neutra`, `feliz`, `triste`, `confusa`, `surpresa`. `falante` deve ser o código de um participante do tema. O schema (`SchemaDaHistoria.Montar`) descreve `passos` como um array de `anyOf` de 6 formas de objeto — uma por tipo de passo —, montado por pedido com os códigos dos participantes do tema; a aceitação desse `anyOf` pelo Gemini não foi confirmada numa chamada real ainda (ver "Pendências" no [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md)).

### 7.3 Validação (C#, em `Idioma.Dominio`, `ValidadorDeHistoria`)

Uma história só vira **Pronta** se passar em todas as regras (15 regras ao todo — a 15ª exige terceira pessoa, sem "você", na narração, nas perguntas e nas dicas — cada uma devolvendo mensagens em português que citam o passo):

1. **Estrutura:** desserializa no modelo (leitura estrita — campo obrigatório ausente ou `emocao` fora do texto vira erro de contrato); falantes existem no tema; emoções válidas; 8–14 falas; exatamente 4 interações, uma de cada tipo; começa com narração; termina com fala; nunca duas interações seguidas.
2. **Coerência:** trechos concatenados = texto da fala; `correta` dentro das opções, sem opções vazias ou repetidas; na escuta, a opção correta precisa ser o próprio `audio` (o que o aluno de fato ouve); o `audio` aparece, como palavras inteiras, numa fala anterior do mesmo falante; `textoAntes + resposta + textoDepois` (com o mesmo espaçamento do front) corresponde à `falaSeguinte` do completar; a `falaSeguinte` de "sua vez" repete exatamente a opção correta.
3. **Nível:** cada frase (texto em inglês de cada fala) tem no máximo 14 palavras (§7.1); uma contração conta como uma palavra, um hífen conta como duas (limitação conhecida, ver ADR 011).
4. **Reforço:** se houver palavras de reforço pedidas, ao menos metade (arredondando para cima) aparece no texto em inglês das falas.
5. **Revisor por IA:** segunda chamada ao Gemini que avalia gramática, naturalidade e correção das traduções e devolve uma lista de problemas com gravidade `erro` ou `sugestao`; só `erro` reprova — desvio consciente da versão original desta regra, registrado no [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md).

Falha → nova geração, até **3 tentativas** (`GerarHistoria`, em `Idioma.Aplicacao`). Cada tentativa fica em `RegistroDeGeracao`, incluindo os erros que voltam para o Gemini na tentativa seguinte. Se todas falharem, o tema usa uma **história-base** escrita à mão (pelo menos uma por tema), então nunca falta história. Desde a entrega 06, também pode ser acionada manualmente (`POST /api/temas/{codigo}/historias`, §6.4); desde a entrega 07, o gatilho normal é automático, pelo `ServicoDeReserva` (§7.4).

### 7.4 Reserva

Desde a entrega 07 (ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md)):

- O `ServicoDeReserva` (Infraestrutura, `BackgroundService` + `IFilaDeReserva`) mantém **1 história Pronta por tema** para o usuário, com fila em memória (um `Channel`, um único consumidor, sem duplicar o mesmo usuário+tema pendente).
- Ao terminar uma história (`RegistrarTentativa`, depois de salvar a tentativa e marcar a história jogada), a API enfileira a reposição daquele tema; `ReporReserva` (Aplicação) gera (`GerarHistoria`, com as palavras de reforço, §4.3), valida, revisa e, aprovada, **sintetiza de antemão o áudio de cada fala** (mesmo texto e falante que o front pré-carrega, para cair no mesmo cache). Se a história gerada já existir (`JaHavia`), só completa os áudios que faltarem.
- Ao subir a API, a reserva dos temas configurados (`Reserva:Temas`, padrão `["cafe"]`) para o usuário único é reposta automaticamente, depois de uma pequena espera (`Reserva:AtrasoAoIniciar`, 20 s) para o banco e a voz terminarem de subir.
- A fila respeita os limites por minuto do plano gratuito do Gemini (fila sequencial, um pedido por vez, com o mesmo intervalo mínimo entre chamadas do `ClienteGemini`). Uma geração indisponível (cota, rede, sem chave) reagenda o pedido com espera crescente (1, 5 e 15 min) antes de desistir até o próximo gatilho.
- `Reserva:Habilitada = false` desliga a reserva inteira (nenhuma geração automática).

---

## 8. Áudio

**Desde a entrega 05** (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md); a decisão original era Azure AI Speech, [ADR 003](../decisoes/003-voz-azure-com-cache.md)):

- **Kokoro-82M** (variante `timestamped`, modelo ONNX Apache-2.0) roda localmente na própria API via ONNX Runtime (`GeradorDeVozKokoro`), sem conta nem cota; baixado em segundo plano na primeira execução para `%LOCALAPPDATA%\Idioma\modelos\`.
- Cada fala é sintetizada **uma vez**: chave de cache = SHA-256 de voz + velocidade + texto. O WAV (PCM16 mono 24 kHz) e os **fonemas** (símbolo IPA + início/fim em segundos) ficam em disco, em `%LOCALAPPDATA%\Idioma\audios\<2 primeiros hex do hash>\<hash>.wav`/`.json` — sem tabela própria no banco.
- **Devagar:** a versão lenta (velocidade 0,75) é gerada só na primeira vez que o aluno pede (hash diferente da versão normal).
- O front (`Narrador`, `web/src/historia/fala.ts`) toca o WAV com `<audio>` e anima a boca convertendo cada fonema num visema do kit (`web/src/historia/fonemas.ts`); o destaque de trechos usa o início de cada palavra, calculado a partir dos fonemas.
- Enquanto o modelo está baixando ou carregando (ou se `Voz:Habilitada` for falso), a API responde `503` e o front cai para a voz do navegador (`speechSynthesis`) com lip sync estimado — o mesmo comportamento usado até a entrega 04. Isso também acontece se a síntese demorar mais que o tempo-limite de 8 s do `Narrador`.
- **Custo de memória:** com o modelo carregado, a API usa ~0,9–1 GB de RAM — relevante para a hospedagem, quando o app for publicado.

---

## 9. Configuração e segredos

- A chave do Gemini fica em **user-secrets** do .NET em desenvolvimento; nunca no repositório. A voz (Kokoro, desde a entrega 05, [ADR 010](../decisoes/010-voz-local-com-kokoro.md)) roda localmente e não usa nenhuma chave nem segredo.
- `appsettings.json` guarda apenas valores não sensíveis: limites de geração, a seção `Voz` (URL/caminho do modelo, pasta dos áudios, se a voz está habilitada) e regras configuráveis.
- Connection string padrão para LocalDB/SQL Server Express.

---

## 10. Testes

- **Unidade (xUnit):** regras de domínio (conclusão de tema e nível, XP, seleção de palavras fracas) e **validador de histórias** (um caso por regra, com JSONs de exemplo válidos e inválidos).
- **Integração:** API com `WebApplicationFactory` e banco de teste; cliente Gemini e gerador de voz (Kokoro) substituídos por implementações falsas — a voz real fica desligada (`Voz:Habilitada = false`) e nenhum teste automatizado baixa ou carrega o modelo.
- **Front (Vitest):** motor da história (estados, avanço, verificação de respostas, normalização do completar), conversão de fonemas em visemas, pré-carga de áudios e o `Narrador`.
- Testes de chamadas reais ao Gemini ficam fora da suíte automática (execução manual); o mesmo vale para a síntese real do Kokoro (o teste manual descrito no plano da entrega 05 cobre esse caminho).

---

## 11. Documentação

Escrita em português, dentro de `docs/`, **atualizada junto com o código**. Nenhuma entrega é concluída sem a documentação da camada afetada.

```
docs/
  README.md                 visão geral, como rodar, mapa da documentação
  arquitetura.md            camadas, diagrama e o caminho de uma requisição
  especificacao/            esta especificação e as próximas
  decisoes/                 ADRs: o que foi decidido, por quê, alternativas descartadas
  camadas/                  api, dominio, infraestrutura, geracao-de-historias, audio, front, personagens
  guias/                    configurar-ambiente, criar-um-tema, criar-um-personagem
  glossario.md              visema, reserva, palavra de reforço, CEFR...
```

As decisões do brainstorm viram os primeiros ADRs (entre eles: geração por IA com trilhos, reserva em segundo plano, voz Azure com cache — depois substituída pela voz Kokoro local, [ADR 010](../decisoes/010-voz-local-com-kokoro.md) —, personagens em SVG + GSAP em vez de Rive, front em TypeScript em vez de Blazor, layout híbrido da tela da história).

---

## 12. Convenções

- **Português em todo identificador:** classes, métodos, propriedades, variáveis, tabelas, colunas, rotas, arquivos e o schema JSON da IA, sem acentos (`GerarHistoria`, `PalavraDoUsuario`, `Tentativa.XpGanho`).
- **Exceções:** nomes impostos pelo framework (sufixo `Controller`, `DbContext`, `Program`), nomes de pacotes e o conteúdo em inglês que o app ensina.
- **Branches:** `main` sempre estável; uma branch por entrega (`entrega/NN-nome`), criada a partir da `main` atualizada.
- **Pull Requests:** cada entrega entra na `main` por PR no repositório **privado do GitHub**, com descrição do que foi entregue e como testar.
- **Pronto de uma entrega:** funciona de ponta a ponta, testes passando, documentação atualizada.
- Mensagens de commit em português.

---

## 13. Roteiro de entregas

| # | Branch | Entrega | Pronto quando |
|---|---|---|---|
| 01 | `entrega/01-fundacao` | Solução .NET em camadas, front Vite + TS, banco local com seed (usuário, A2, temas, personagens), `docs/` com arquitetura e ADRs | API e front sobem; `GET /api/inicio` responde com dados do banco |
| 02 | `entrega/02-kit-personagens` | Kit SVG portado para TypeScript, fichas dos 6 personagens, página vitrine | Os 6 personagens aparecem animados com as 5 expressões |
| 03 | `entrega/03-tela-historia` | Tela da história com uma história-base do Café servida pela API, 4 interações, voz do navegador | A história do café é jogável do início ao fim no desktop e no celular |
| 04 | `entrega/04-progresso` | Tentativas, acerto, XP, conclusão de tema, palavras do usuário, tela inicial em cards, Histórico | Jogar uma história atualiza a tela inicial e o histórico |
| 05 | `entrega/05-voz` | Voz Kokoro local (ADR 010, no lugar da Azure Speech do ADR 003), cache, fonemas/visemas, lip sync real, "devagar" sob demanda, escolha das vozes | Falas tocam com voz neural e boca sincronizada |
| 06 | `entrega/06-geracao-ia` | Cliente Gemini, schema, validador, revisor, tentativas, fallback para história-base, gatilho manual (`POST /api/temas/{codigo}/historias`) — ver [ADR 011](../decisoes/011-geracao-de-historias-com-gemini.md) | Uma história nova gerada pela IA passa na validação e é jogável |
| 07 | `entrega/07-reserva-reforco` | `ServicoDeReserva` (fila em segundo plano, áudio antecipado) e palavras fracas no prompt (`SelecionarPalavrasDeReforco`) — ver [ADR 012](../decisoes/012-reserva-em-segundo-plano.md) | Ao terminar uma história, a próxima fica pronta sem espera e reforça os erros |
| 08 | `entrega/08-temas-a2` | Restaurante, Saúde e Trabalho completos: fundos de cenário, figurantes, histórias-base | Os 4 temas do A2 jogáveis; concluir os 4 libera o B1 (bloqueado como "em breve") |
| 09 | `entrega/09-f5-unico` | Front na solução do Visual Studio (`Idioma.Web.esproj`) e F5 único no `Idioma.Api` com SpaProxy — ver [ADR 013](../decisoes/013-front-na-solucao-e-f5-unico.md) | F5 no `Idioma.Api` sobe o Vite e abre a tela inicial |
| 10 | `entrega/10-ajustes-front` | Ajustes de responsividade da tela da história: rolagem dupla no celular, layout do celular deitado, opções no tablet, balcão do café no celular, "Continuar" da escuta, favicon | A página da história não rola em nenhum tamanho de referência e o celular deitado é jogável |
| 11 | `entrega/11-visual-rua-ilustrada` | Identidade visual "Rua ilustrada" (direção escolhida entre três protótipos): paleta, Fraunces + Figtree, fachadas SVG por tema, tela inicial, história, histórico e vitrine — ver [ADR 014](../decisoes/014-identidade-visual-rua-ilustrada.md) | As telas seguem o protótipo escolhido em todos os tamanhos de referência, sem mudar o comportamento |
| 13 | `entrega/13-contas` | Contas com nome de usuário e senha (ASP.NET Identity + cookie `idioma.sessao`), todas as rotas da API exigindo sessão, a primeira conta herdando o progresso existente, reserva por usuário com conta; página de apresentação e de entrar/criar conta no front — ver [ADR 015](../decisoes/015-contas-com-identity-e-cookie.md) | Sem sessão a API responde 401 e o front leva à página de entrar; a primeira conta criada vê o progresso de antes; uma segunda conta começa do zero |
| 16 | `entrega/16-mercado-estacao` | Mercado e Estação no A2 (spec [2026-12-07](2026-12-07-progressao-e-niveis.md) §3; as entregas 14 e 15 estão naquela spec): 2 temas, figurantes Rosa e Frank, 6 degraus, 6 histórias-base, fachadas, interiores e cupons | Os 6 lugares do A2 jogáveis, cada um com 3 degraus; o B1 só libera com os 6 concluídos |

**Entregas 01 a 08 concluídas: o MVP (§2) está completo.** Os 4 temas do A2 são jogáveis do início ao fim, com cenário próprio, os 10 personagens do kit (6 fixos + 4 figurantes) e voz Kokoro em todas as falas; o nível B1 aparece na tela inicial como próximo nível, "em breve" (bloqueado ou liberado conforme os 4 temas do A2 estejam concluídos), sem conteúdo ainda.

Cada entrega tem seu próprio plano de implementação, escrito antes de começar.

---

## 14. Riscos

| Risco | Mitigação |
|---|---|
| Mudança de limites ou regras do plano gratuito do Gemini | Cliente atrás de interface (`IGeradorDeHistorias`); reserva absorve lentidão; histórias-base garantem uso |
| No plano gratuito, o Google pode usar os dados enviados | Nenhum dado pessoal no prompt além das palavras de vocabulário |
| Qualidade irregular da IA | Schema obrigatório, validador, revisor por IA, até 3 tentativas, registro de falhas |
| Desempenho da síntese de voz local (Kokoro) | Cache por hash, versão lenta só sob demanda, uma síntese por vez, fallback para a voz do navegador se a API não responder a tempo (ver [ADR 010](../decisoes/010-voz-local-com-kokoro.md)) |
| Arte em SVG aquém do conceito do Canva | Estilo flat definido desde o início; kit validado no brainstorm |
| Crescimento de escopo | Escopo do MVP (§2) e entregas com critério de pronto |

---

## 15. Decisões em aberto

- **Nome do app.** "Idioma" é provisório (nome da pasta e dos projetos).
- **Lista de vocabulário A2 de referência.** Verificar licença antes de usar (candidatas: CEFR-J Wordlist, Oxford 3000). Até a entrega 06, a regra de nível usa só o limite de palavras por frase.
- **Vozes de cada personagem.** Escolhidas no início da entrega 05.
- **Fundos de cenário.** ~~Conceito no Canva, arte final em SVG/CSS~~ — na prática (Café na entrega 03, Restaurante/Saúde e farmácia/Trabalho na 08), os cenários foram direto para marcação estática (`web/src/historia/cenarios.ts`) e CSS (`historia.css`), sem passar pelo Canva: o visual de cada um (parede com quadros e janela noturna no restaurante, balcão de farmácia com prateleiras no de saúde, estúdio com post-its no de trabalho) é simples o bastante para não precisar de um conceito visual antes.

---

## 16. Referências

- Protótipos do brainstorm: `prototipos/` (tela da história, elenco em SVG, opções de tela inicial).
- Conceitos visuais do Canva: `conceitos/` (elenco, fichas de Lia, Oliver, Grace e Theo, elenco em SVG).
