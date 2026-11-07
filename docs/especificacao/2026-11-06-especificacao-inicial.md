# Especificação inicial — app de prática de inglês (modo Stories)

**Data:** 2026-11-06
**Situação:** em revisão
**Origem:** brainstorm de 2026-11-05/06 (decisões, protótipos e conceitos visuais)

---

## 1. Visão geral

Aplicação web pessoal para praticar inglês por meio de **histórias interativas**, inspirada no modo *Stories* do Duolingo, sem copiá-lo. Personagens fixos vivem situações do dia a dia; o aluno acompanha o diálogo, ouve cada fala, consulta a tradução de qualquer trecho e responde interações ao longo da história.

O diferencial em relação ao conteúdo estático é que **as histórias são geradas por IA dentro de trilhos**: o cenário, os personagens e as metas de vocabulário são definidos pelo projeto, e a IA escreve o diálogo, as opções e as traduções. As palavras que o aluno erra voltam nas histórias seguintes.

### Princípios

- **Custo zero para uso pessoal.** Somente planos gratuitos (Gemini, Azure Speech F0) e execução local.
- **Pronúncia em primeiro lugar.** Vozes neurais de boa qualidade; o áudio é o centro da experiência.
- **Ritmo do aluno.** Nada avança sozinho: cada fala espera o aluno.
- **Entregas graduais.** O projeto cresce em entregas pequenas, cada uma utilizável, documentada e testada.
- **Tudo em português.** Código, banco, documentação e schema da IA em português (ver §12).

---

## 2. Escopo do MVP

| Entra | Fica para depois |
|---|---|
| Nível A2 com 4 temas: Café, Restaurante, Saúde e farmácia, Trabalho | Outros níveis e temas (Mercado é o próximo) |
| Modo Stories com 4 tipos de interação | Aba "Revisar" como modo separado |
| Geração com Gemini + validação + revisor + histórias-base | Login (o usuário único já existe no banco) |
| Reserva de 1 história pronta por tema, gerada em segundo plano | Publicação na Azure (App Service F1 + Azure SQL) |
| Voz neural Azure com cache, visemas e "devagar" sob demanda | Mapa ilustrado da rua na tela inicial |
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
| Restaurante | Lia, Oliver, garçom (figurante) | Reservar mesa, cardápio, pedir entrada e prato, alergia, pedir a conta, gorjeta |
| Saúde e farmácia | Lia, Priya, farmacêutico (figurante) | Descrever sintomas, comprar remédio, posologia, horários |
| Trabalho | Lia, colega e chefe (figurantes) | Primeiro dia, apresentar-se, pedir ajuda, marcar reunião, rotina |

### 4.2 Conclusão de tema e de nível

- Um tema é concluído com **pelo menos 3 histórias** e **acerto médio ≥ 80%** nas histórias do tema (valores configuráveis por tema).
- Um nível é concluído quando **todos os seus temas** estão concluídos; isso libera o próximo nível.

### 4.3 Reforço de palavras

- Cada interação está ligada a um termo de vocabulário. Cada termo exibido ou cobrado é registrado por usuário (vezes visto, vezes errado, última vez).
- Na geração da próxima história, até **5 termos mais fracos** do usuário entram no prompt como obrigatórios.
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
- **Lip sync:** no app real, guiado pelos visemas com tempo exato enviados pela Azure; nas entregas anteriores à 05, estimado pelo texto.
- O Canva é usado só para conceito visual; o SVG é a arte final.

### 5.3 Vozes

Cada personagem tem uma voz neural Azure em inglês americano escolhida no início da entrega 05 (as vozes "Natural" do Edge correspondem às vozes neurais da Azure e podem ser usadas para escolher). Figurantes usam vozes da mesma lista.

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
    I[Idioma.Infraestrutura<br/>EF Core, Gemini, Azure Speech, arquivos]
    R[[ServicoDeReserva<br/>segundo plano]]
    DB[(SQL Server<br/>Express/LocalDB)]
    F[(Pasta de áudio<br/>MP3 + visemas)]
  end
  G[Gemini API]
  S[Azure AI Speech F0]

  W -- HTTP/JSON --> A
  A --> AP --> D
  AP --> I
  R --> AP
  I --> DB
  I --> F
  I --> G
  I --> S
```

### 6.2 Solução .NET

| Projeto | Responsabilidade | Depende de |
|---|---|---|
| `Idioma.Dominio` | Entidades, enums, regras puras (conclusão de tema, cálculo de XP, seleção de palavras fracas) | — |
| `Idioma.Aplicacao` | Casos de uso, DTOs, interfaces de serviços externos (`IGeradorDeHistorias`, `ISintetizadorDeVoz`), validador de histórias | Dominio |
| `Idioma.Infraestrutura` | `IdiomaDbContext` e migrations, repositórios, cliente Gemini, cliente Azure Speech, armazenamento de áudio | Aplicacao, Dominio |
| `Idioma.Api` | Controllers, configuração, injeção de dependência, `ServicoDeReserva` (hosted service) | Aplicacao, Infraestrutura |
| `Idioma.Testes` | Testes de unidade (Dominio, Aplicacao) e de integração (Api) | todos |

O front fica em `web/` (Vite + TypeScript, sem framework de UI), com as pastas `personagens/` (kit e fichas), `historia/` (motor e interações), `telas/` (início, história, histórico), `api/` (cliente HTTP) e `audio/`. Bibliotecas: GSAP (animação) e Floating UI (tooltips); o áudio usa `HTMLAudioElement`.

Em desenvolvimento, o Vite faz proxy de `/api` para a API. Para testes no celular, o Vite escuta na rede local e repassa `/api` para a API, que continua escutando só em `localhost`.

### 6.3 Modelo de dados

| Entidade | Campos principais |
|---|---|
| `Usuario` | Id, Nome, NivelAtualId, CriadoEm |
| `Nivel` | Id, Codigo (`A2`), Nome, Ordem, Regras (texto para o prompt) |
| `Tema` | Id, NivelId, Codigo, Nome, Descricao, Cenario, Situacoes, VocabularioAlvo, MinimoDeHistorias, AcertoMinimo, Ordem |
| `Personagem` | Id, Codigo, Nome, Personalidade, JeitoDeFalar, VozAzure, Figurante |
| `TemaPersonagem` | TemaId, PersonagemId, Protagonista (chave composta) |
| `Historia` | Id, TemaId, UsuarioId, Origem (Gerada/Base), Situacao (Gerando/Pronta/Jogada/Descartada), Titulo, Conteudo (JSON), CriadaEm |
| `Tentativa` | Id, UsuarioId, HistoriaId, IniciadaEm, ConcluidaEm, Acertos, TotalDeInteracoes, XpGanho |
| `RespostaDaTentativa` | TentativaId, IndiceDoPasso, RespostaDada, Correta (chave composta) |
| `PalavraDoUsuario` | UsuarioId, Termo, Traducao, VezesVista, VezesErrada, UltimaVez (chave composta) |
| `AudioGerado` | Hash, Voz, Texto, Velocidade, Caminho, Visemas (JSON), CriadoEm |
| `RegistroDeGeracao` | Id, TemaId, NumeroDaTentativa, Sucesso, Erros, DuracaoEmMs, CriadoEm |

O progresso de tema (histórias concluídas e acerto médio) é **calculado a partir das tentativas**, sem tabela própria. Níveis, temas e personagens entram por *seed*.

### 6.4 API

| Método e rota | Descrição |
|---|---|
| `GET /api/inicio` | Nível atual, XP, palavras para reforçar, temas com progresso, próxima história sugerida |
| `GET /api/temas/{codigo}/proxima-historia` | História pronta da reserva (ou história-base se não houver) |
| `GET /api/historias/{id}` | Conteúdo completo de uma história, com o hash de áudio de cada fala |
| `POST /api/historias/{id}/tentativas` | Registra respostas e resultado; atualiza palavras do usuário; pede reposição da reserva |
| `GET /api/historico` | Histórias jogadas, por tema |
| `GET /api/audios/{hash}` | Arquivo MP3 |
| `GET /api/audios/{hash}/visemas` | Visemas com tempos |
| `POST /api/audios/lento` | Gera (ou devolve do cache) a versão lenta de uma fala |

---

## 7. Geração de histórias

### 7.1 Entrada enviada ao Gemini

- **Nível:** regras do A2 (§4.1).
- **Tema:** cenário, situações possíveis, vocabulário-alvo, participantes com ficha de personalidade e jeito de falar.
- **Aluno:** até 5 palavras para reforçar; últimas situações usadas no tema (para não repetir).
- **Formato:** 8 a 14 falas, narração de abertura, exatamente 4 interações (uma de cada tipo), perguntas e opções de compreensão em português.

O pedido usa **saída estruturada** do Gemini (schema JSON obrigatório). Modelo: o modelo *Flash* mais recente disponível no plano gratuito.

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

Emoções válidas: `neutra`, `feliz`, `triste`, `confusa`, `surpresa`. `falante` deve ser o código de um participante do tema.

### 7.3 Validação (C#, em `Idioma.Aplicacao`)

Uma história só vira **Pronta** se passar em todas as regras:

1. **Estrutura:** desserializa no modelo; falantes existem no tema; emoções válidas; 8–14 falas; exatamente 4 interações, uma de cada tipo; começa com narração; termina com fala; nunca duas interações seguidas.
2. **Coerência:** trechos concatenados = texto da fala; `correta` dentro das opções; opções sem repetição; o `audio` da escuta aparece numa fala anterior; `textoAntes + resposta + textoDepois` corresponde à `falaSeguinte` do completar.
3. **Nível:** frases dentro do limite de palavras; palavras fora da lista A2 só se estiverem no vocabulário-alvo do tema ou até um limite pequeno por história.
4. **Reforço:** ao menos parte das palavras de reforço pedidas aparece no texto.
5. **Revisor por IA:** segunda chamada ao Gemini que avalia gramática, naturalidade e correção das traduções e devolve uma lista de problemas; qualquer problema reprova.

Falha → nova geração, até **3 tentativas**. Cada tentativa fica em `RegistroDeGeracao`. Se todas falharem, o tema usa uma **história-base** escrita à mão (pelo menos uma por tema), então nunca falta história.

### 7.4 Reserva

- O `ServicoDeReserva` mantém **1 história Pronta por tema** para o usuário.
- Ao registrar uma tentativa, a API enfileira a reposição daquele tema; o serviço gera, valida, sintetiza o áudio e marca como Pronta.
- A fila respeita os limites por minuto do plano gratuito do Gemini (fila sequencial com espera entre chamadas).

---

## 8. Áudio

- **Azure AI Speech (F0)**, voz neural por personagem, via SSML.
- Cada fala é sintetizada **uma vez**: chave de cache = hash de voz + texto + velocidade. O MP3 fica em disco e os **visemas** (id e tempo) ficam em `AudioGerado`.
- O áudio de todas as falas de uma história é gerado antes de ela virar Pronta.
- **Devagar:** a versão lenta (SSML `prosody rate`) é gerada só na primeira vez que o aluno pede.
- O front toca o MP3 e anima a boca pelos visemas; o destaque de trechos usa os tempos de palavra.
- Até a entrega 05, o front usa a voz do navegador (`speechSynthesis`) com lip sync estimado.

---

## 9. Configuração e segredos

- Chaves do Gemini e da Azure ficam em **user-secrets** do .NET em desenvolvimento; nunca no repositório.
- `appsettings.json` guarda apenas valores não sensíveis (região da Azure, limites de geração, pasta de áudio, regras configuráveis).
- Connection string padrão para LocalDB/SQL Server Express.

---

## 10. Testes

- **Unidade (xUnit):** regras de domínio (conclusão de tema e nível, XP, seleção de palavras fracas) e **validador de histórias** (um caso por regra, com JSONs de exemplo válidos e inválidos).
- **Integração:** API com `WebApplicationFactory` e banco de teste; clientes Gemini e Azure substituídos por implementações falsas.
- **Front (Vitest):** motor da história (estados, avanço, verificação de respostas, normalização do completar).
- Testes de chamadas reais ao Gemini e à Azure ficam fora da suíte automática (execução manual).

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

As decisões do brainstorm viram os primeiros ADRs (entre eles: geração por IA com trilhos, reserva em segundo plano, voz Azure com cache, personagens em SVG + GSAP em vez de Rive, front em TypeScript em vez de Blazor, layout híbrido da tela da história).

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
| 05 | `entrega/05-voz-azure` | Azure Speech, cache, visemas, lip sync real, "devagar" sob demanda, escolha das vozes | Falas tocam com voz neural e boca sincronizada |
| 06 | `entrega/06-geracao-ia` | Cliente Gemini, schema, validador, revisor, tentativas, fallback para história-base | Uma história nova gerada pela IA passa na validação e é jogável |
| 07 | `entrega/07-reserva-reforco` | `ServicoDeReserva` e palavras fracas no prompt | Ao terminar uma história, a próxima fica pronta sem espera e reforça os erros |
| 08 | `entrega/08-temas-a2` | Restaurante, Saúde e Trabalho completos: fundos de cenário, figurantes, histórias-base | Os 4 temas do A2 jogáveis; concluir os 4 libera o B1 (bloqueado como "em breve") |

Cada entrega tem seu próprio plano de implementação, escrito antes de começar.

---

## 14. Riscos

| Risco | Mitigação |
|---|---|
| Mudança de limites ou regras do plano gratuito do Gemini | Cliente atrás de interface (`IGeradorDeHistorias`); reserva absorve lentidão; histórias-base garantem uso |
| No plano gratuito, o Google pode usar os dados enviados | Nenhum dado pessoal no prompt além das palavras de vocabulário |
| Qualidade irregular da IA | Schema obrigatório, validador, revisor por IA, até 3 tentativas, registro de falhas |
| Cota da Azure F0 | Cache por hash, versão lenta só sob demanda |
| Arte em SVG aquém do conceito do Canva | Estilo flat definido desde o início; kit validado no brainstorm |
| Crescimento de escopo | Escopo do MVP (§2) e entregas com critério de pronto |

---

## 15. Decisões em aberto

- **Nome do app.** "Idioma" é provisório (nome da pasta e dos projetos).
- **Lista de vocabulário A2 de referência.** Verificar licença antes de usar (candidatas: CEFR-J Wordlist, Oxford 3000). Até a entrega 06, a regra de nível usa só o limite de palavras por frase.
- **Vozes de cada personagem.** Escolhidas no início da entrega 05.
- **Fundos de cenário.** Conceito no Canva, arte final em SVG/CSS, na entrega 08 (o Café é feito na 03).

---

## 16. Referências

- Protótipos do brainstorm: `prototipos/` (tela da história, elenco em SVG, opções de tela inicial).
- Conceitos visuais do Canva: `conceitos/` (elenco, fichas de Lia, Oliver, Grace e Theo, elenco em SVG).
