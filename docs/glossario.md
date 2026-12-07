# Glossário

| Termo | Significado |
|---|---|
| **CEFR** | Quadro Europeu Comum de Referência para Línguas: escala A1, A2, B1, B2, C1, C2. O app usa os níveis como espinha dorsal da progressão. |
| **Trilhos** | Os limites fixos que o projeto impõe à IA ao gerar uma história: cenário e situações do tema, personagens, regras do nível e vocabulário-alvo. |
| **Nível** | Um degrau da escala CEFR. Define regras de gramática e vocabulário para a IA. |
| **Tema** | Um cenário dentro de um nível (Café, Restaurante...), um "lugar" da rua. Os temas de um nível são de escolha livre. |
| **Degrau** | Desde a entrega 15: uma das 3 etapas de um lugar, em sequência (ex. café: Pedir, Escolher, Resolver), com meta de linguagem, situações, vocabulário e limite de palavras por frase próprios. Conclui com 2 histórias distintas e acerto médio ≥ 80%; o lugar conclui com os 3 (ver [ADR 017](decisoes/017-degraus-dentro-dos-lugares.md)). |
| **Degrau atual / degrau em jogo** | O atual é o primeiro degrau não concluído do lugar (os seguintes ficam bloqueados). O em jogo é o que recebe histórias: o atual ou, com o lugar concluído, o último. |
| **Maple Street** | A rua onde as histórias acontecem. Na tela inicial, cada tema é um "lugar" da rua (a rua do A2 tem 4 lugares). |
| **Fachada** | O desenho SVG da loja de um tema (Maple Café, Bistro, PHARMACY, STUDIO 5). Na rua, as fachadas grandes ficam em `web/src/rua/predios.ts` e a cor e a voz da loja em `web/src/rua/lojas.ts`; um tema sem fachada própria usa a loja genérica (ver [ADR 016](decisoes/016-identidade-visual-mundo-vivo-e-nome-maple-street.md)). A tela da história usa a mesma fachada no aviso de rejogar e, no palco, o **interior** da loja (`web/src/historia/cenarios.ts`). |
| **Hora do dia** | Manhã, tarde, fim de tarde ou noite: pelo relógio do aparelho, por `?hora=` ou pelo seletor do topo; troca as cores, o céu e as luzes de todas as telas (`web/src/visual/hora.ts`, ADR 016). |
| **Maple Street** | O nome do produto na interface e a rua onde ficam as lojas (temas); o código continua `Idioma.*`. |
| **História** | Um diálogo interativo entre personagens, com narração, falas e interações. |
| **Passo** | Cada momento de uma história: narração, fala ou interação. |
| **Interação** | Um momento em que o aluno responde: compreensão, sua vez, escuta ou completar. |
| **Motor da história** | A parte do front que sabe qual é o próximo passo, verifica as respostas e conta os acertos. |
| **Protagonista** | Quem conduz as histórias de um tema (a Lia, no A2). |
| **Figurante** | Personagem de apoio montado com o kit (garçom, farmacêutico, colega, chefe). |
| **Kit de personagens** | Esqueleto SVG comum (olhos, boca, braços, expressões) mais uma ficha por personagem. |
| **Visema** | Formato da boca correspondente a um som. Desde a entrega 05, o Kokoro devolve o fonema e o tempo exato de cada um, convertidos em visemas no front, o que permite o lip sync (ver [ADR 010](decisoes/010-voz-local-com-kokoro.md)). |
| **Fonema** | Um som da fala, identificado por um símbolo IPA do fonemizador Misaki, com o intervalo de tempo (início e fim, em segundos) em que soa no áudio gerado pelo Kokoro. |
| **Kokoro** | Modelo de voz neural (Kokoro-82M) que roda localmente, dentro da própria API, sem conta nem cota — gera o áudio de cada fala e a duração de cada fonema (ver [ADR 010](decisoes/010-voz-local-com-kokoro.md)). |
| **Reserva** | A história já gerada, validada e com áudio pronto que fica esperando o aluno em cada tema; mantida automaticamente pelo `ServicoDeReserva` em segundo plano, desde a entrega 07 (ver [ADR 012](decisoes/012-reserva-em-segundo-plano.md)). |
| **História-base** | História escrita à mão, usada quando a geração por IA falha. |
| **Geração** | O processo de pedir ao Gemini uma história nova, ler o JSON, validar e revisar, até 3 tentativas; cada tentativa fica registrada (ver **Registro de geração**). Desde a entrega 06, acionado manualmente por `POST /api/temas/{codigo}/historias`; a partir da entrega 07, automático pelo `ServicoDeReserva` (ver [ADR 011](decisoes/011-geracao-de-historias-com-gemini.md)). |
| **Revisor** | Segunda chamada ao Gemini que lê uma história já aprovada pelo `ValidadorDeHistoria` e aponta problemas de gramática, naturalidade ou tradução, cada um com gravidade `erro` (reprova a tentativa) ou `sugestao` (só vai para o registro) — ver [ADR 011](decisoes/011-geracao-de-historias-com-gemini.md). |
| **Registro de geração** | Uma linha da tabela `RegistrosDeGeracao` (entidade `RegistroDeGeracao`): o resultado de uma tentativa de gerar uma história — aprovada ou não, com os erros da validação/revisão e a duração —, usada também para alimentar o Gemini com o motivo da reprovação na tentativa seguinte (ver [ADR 011](decisoes/011-geracao-de-historias-com-gemini.md)). |
| **Tentativa** | Uma vez em que o aluno jogou uma história até o fim: quando começou e terminou, quantos acertos teve e o XP ganho. O progresso de um tema é calculado a partir das tentativas do usuário, sem uma tabela própria (ver [ADR 009](decisoes/009-progresso-calculado-das-tentativas.md)). |
| **XP** | Pontos de experiência ganhos ao terminar uma história: 10 pela história mais 5 por acerto. Somados, formam o XP total mostrado no cabeçalho da tela inicial. |
| **Palavra para reforçar** | Termo que o aluno já errou ao menos uma vez e cuja taxa de erro (vezes errada / vezes vista) é de pelo menos 25%. Desde a entrega 07, até 5 dessas palavras (as de maior taxa de erro, depois as vistas há mais tempo) entram como obrigatórias no pedido da próxima história gerada — `SelecionarPalavrasDeReforco`, ver [ADR 012](decisoes/012-reserva-em-segundo-plano.md). |
| **Conta** | O acesso de uma pessoa ao app: nome de usuário e senha (ASP.NET Identity, tabela `Contas`), ligado a um `Usuario`, dono do progresso. A primeira conta criada herda o usuário 1 — o progresso de antes das contas (ver [ADR 015](decisoes/015-contas-com-identity-e-cookie.md)). |
| **Sessão** | O cookie `idioma.sessao`, gravado ao criar a conta ou entrar e apagado ao sair; toda rota da API (menos cadastro, entrar e sair) exige uma sessão aberta e responde `401` sem ela. Com "lembrar de mim", dura 30 dias; sem, até fechar o navegador. |
| **Entrega** | Etapa do roteiro de desenvolvimento, com branch própria e critério de pronto. |
| **ADR** | Architecture Decision Record: registro de uma decisão de arquitetura, com motivo e alternativas. |
