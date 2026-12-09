using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

/// Os 3 degraus de cada lugar do A2 (spec 2026-12-07 §2.3 e, para mercado e estação, §3) do B1 (§4.2, entrega 17) e do B2 (§4.4, entrega 18). O degrau 1 dos 4
/// primeiros lugares herdou o conteúdo que o tema tinha até a entrega 14 (situações e vocabulário), enxugado para o foco do degrau.
public sealed class DegrauConfiguracao : IEntityTypeConfiguration<Degrau>
{
    public void Configure(EntityTypeBuilder<Degrau> degrau)
    {
        degrau.ToTable("Degraus");
        degrau.HasKey(d => d.Id);
        degrau.Property(d => d.Nome).HasMaxLength(40).IsRequired();
        degrau.Property(d => d.MetaDeLinguagem).HasMaxLength(1000).IsRequired();
        degrau.Property(d => d.Situacoes).HasMaxLength(2000).IsRequired();
        degrau.Property(d => d.VocabularioAlvo).HasMaxLength(2000).IsRequired();
        degrau.Property(d => d.AcertoMinimo).HasPrecision(3, 2);
        degrau.HasIndex(d => new { d.TemaId, d.Ordem }).IsUnique();
        degrau.HasOne(d => d.Tema).WithMany(t => t.Degraus).HasForeignKey(d => d.TemaId);

        degrau.HasData(
            // Café
            Novo(1, temaId: 1, ordem: 1, "Pedir",
                "Pedir e pagar no balcão. Presente simples; \"I'd like...\" e \"Can I have...?\"; tamanhos (small, large); "
                + "\"for here or to go\"; números e preços em dólares (\"That's four dollars.\").",
                "pedir uma bebida no balcão\npedir algo para comer junto\nescolher o tamanho e se é para viagem\npagar e receber o troco\nconversa rápida sobre o bairro",
                "coffee\nlatte\ntea\nmuffin\nsmall\nlarge\nto go\nhere you are\nhow much\nchange"),
            Novo(2, temaId: 1, ordem: 2, "Escolher",
                "Pedir recomendação e comparar opções. \"What would you recommend?\", \"Would you like...?\", \"Which one...?\"; "
                + "comparativos (sweeter, stronger, cheaper than, better than); dizer o que prefere (\"I prefer...\").",
                "pedir uma recomendação ao Marcus\ncomparar duas bebidas\nescolher um doce da vitrine\nexperimentar o especial do dia\nescolher algo para levar para um amigo",
                "recommend\nspecial\nsweet\nsweeter\nstronger\ncheaper\nbetter than\nwhich one\nprefer\ntry"),
            Novo(3, temaId: 1, ordem: 3, "Resolver",
                "Resolver um problema com educação. Passado simples para contar o que aconteceu (\"I ordered...\", \"You gave me...\"); "
                + "pedidos educados com \"Could you...?\"; desculpas e respostas (\"I'm so sorry\", \"No problem\", \"It happens\").",
                "receber a bebida errada\nreceber o troco errado\na bebida chegou fria\nesquecer a carteira em casa\nderrubar o café no balcão",
                "mistake\nordered\nwrong\nchange\ncould you\ncold\ninstead\nreceipt\nsorry\nit happens"),

            // Restaurante
            Novo(4, temaId: 2, ordem: 1, "Pedir a mesa",
                "Reservar e pedir. \"A table for two\", \"Do you have a reservation?\"; \"I'll have...\" e \"I'd like...\"; "
                + "perguntas simples sobre o cardápio; presente simples.",
                "chegar e pedir uma mesa\nfazer uma reserva por telefone\nler o cardápio\npedir entrada e prato principal\npedir as bebidas",
                "reservation\ntable for two\nmenu\nstarter\nmain course\nI'll have\nwaiter\norder\nspecial\ndrink"),
            Novo(5, temaId: 2, ordem: 2, "Opinar",
                "Comentar a comida e pedir mais. Adjetivos (delicious, spicy, salty, cold); \"too\" e \"enough\" (\"too spicy\", "
                + "\"not hot enough\"); \"some\" e \"any\" (\"Can we have some more bread?\", \"We don't have any...\"); \"It tastes...\".",
                "comentar a comida\npedir mais pão ou água\ndizer que o prato está apimentado demais\nescolher a sobremesa\no Oliver critica o tempero",
                "delicious\ntastes\nspicy\nsalty\ntoo\nenough\nsome more\nany\ndessert\nbread"),
            Novo(6, temaId: 2, ordem: 3, "Reclamar e pagar",
                "Reclamar com educação e fechar a conta. Passado simples (\"We ordered...\", \"We asked for...\", \"We didn't order...\"); "
                + "\"Could we...?\" e \"Could you...?\"; alergia; pagar, dividir a conta e deixar gorjeta.",
                "chega o prato errado\navisar de uma alergia\no prato demora muito\nconferir a conta\ndividir a conta e deixar gorjeta",
                "allergic\nordered\nasked for\nwrong dish\ncheck\nbill\nsplit\ntip\ncould we\ncard"),

            // Saúde e farmácia
            Novo(7, temaId: 3, ordem: 1, "Sintomas",
                "Dizer como se sente. \"I have a headache / a fever / a cough\", \"It hurts\", \"My ... hurts\", \"I feel tired\"; "
                + "\"How are you feeling?\"; presente simples.",
                "descrever sintomas à Priya\npedir um remédio na farmácia\ndizer onde dói\nfalar de um resfriado\npedir conselho a uma vizinha médica",
                "headache\nfever\ncough\nsore throat\nit hurts\nfeel sick\ntired\nmedicine\npharmacy\nfeel better"),
            Novo(8, temaId: 3, ordem: 2, "Posologia",
                "Entender doses e horários. \"every\" (every six hours), \"once / twice a day\", \"before / after meals\"; "
                + "imperativo (\"Take...\", \"Don't take...\", \"Drink...\"); \"How often...?\" e \"How many...?\".",
                "entender a receita na farmácia\nperguntar quantas vezes por dia tomar\ntomar antes ou depois de comer\nsaber com o que não misturar o remédio\nconfirmar a dose com o farmacêutico",
                "take\nonce a day\ntwice a day\nevery\nbefore meals\nafter meals\ntablet\nprescription\nhow often\nfinish"),
            Novo(9, temaId: 3, ordem: 3, "Remarcar e aconselhar",
                "Mudar um horário e seguir conselhos. \"should\" e \"shouldn't\"; \"have to\"; passado simples para contar o que "
                + "aconteceu (\"It hurt\", \"I didn't sleep\"); remarcar (\"I rescheduled...\", \"Can I change...?\").",
                "remarcar uma consulta\npedir conselho à Priya\ncontar que não melhorou\nseguir um conselho de descanso\nligar para a clínica",
                "appointment\nreschedule\nshould\nshouldn't\nhave to\nrest\nlast night\nclinic\nadvice\ntwice"),

            // Trabalho
            Novo(10, temaId: 4, ordem: 1, "Apresentar-se",
                "Primeiro dia. Verbo \"to be\" (I'm, she's, we're); apresentar-se e apresentar alguém (\"This is...\", "
                + "\"Nice to meet you\"); rotina no presente simples (\"I start at nine\").",
                "primeiro dia de trabalho\napresentar-se aos colegas\nconhecer a chefe\nfalar da rotina\nencontrar a mesa e o computador",
                "colleague\nboss\ndesk\nnice to meet you\nteam\noffice\nmeeting\nstart\nevery day\nwelcome"),
            Novo(11, temaId: 4, ordem: 2, "Pedir ajuda",
                "Explicar o que está fazendo e pedir ajuda. Presente contínuo (\"I'm working on...\", \"It isn't working\"); "
                + "\"Can you show me...?\" e \"How do I...?\"; instruções curtas no imperativo (\"Click here\").",
                "pedir ajuda com um programa novo\nexplicar a tarefa que está fazendo\na impressora não funciona\nprocurar um arquivo\noferecer ajuda à Maya",
                "working on\nshow me\nhow do I\nfile\nfolder\nprinter\npassword\nclick\nstuck\nalmost ready"),
            Novo(12, temaId: 4, ordem: 3, "Reuniões e prazos",
                "Combinar reuniões e relatar o que foi feito. Passado simples (\"I finished...\", \"I sent...\"); \"going to\" "
                + "(\"I'm going to finish it today\"); dias da semana, datas e horas (\"by Friday at three o'clock\").",
                "marcar uma reunião\ncontar o que fez ontem\ncombinar um prazo\nadiar uma reunião\napresentar o projeto à chefe",
                "meeting\ndeadline\nfinished\nsent\ngoing to\nby Friday\nschedule\nat three o'clock\nnext week\nyesterday"),

            // Mercado (entrega 16)
            Novo(13, temaId: 5, ordem: 1, "Encontrar",
                "Achar as coisas no mercado. \"Where is...?\" e \"Where are...?\"; \"Is there...?\" e \"Are there...?\"; "
                + "\"there is / there are\"; lugares simples (aisle 3, on the top shelf, next to, at the back); comida do dia a dia.",
                "procurar os itens da lista de compras\nperguntar onde fica o leite e os ovos\nachar a padaria do mercado\nperguntar se tem um produto\nachar as frutas da estação",
                "where is\nwhere are\nthere is\nthere are\naisle\nshelf\nnext to\nat the back\neggs\nbread"),
            Novo(14, temaId: 5, ordem: 2, "Quantidades",
                "Falar de quantidades e preços. \"How much...?\" (incontáveis e preço) e \"How many...?\" (contáveis); "
                + "\"a kilo of\", \"a pound of\", \"a dozen\", \"a bag of\", \"a bottle of\"; \"a few\", \"a little\", \"enough\"; "
                + "preços (\"three dollars a pound\").",
                "comprar ingredientes para uma receita\nperguntar o preço das frutas\npedir uma quantidade no balcão de frios\ncontar quantos itens levar\ncomparar dois tamanhos de pacote",
                "how much\nhow many\na kilo of\na pound of\na dozen\na bag of\na bottle of\na few\na little\nenough"),
            Novo(15, temaId: 5, ordem: 3, "No caixa",
                "Pagar e resolver problemas no caixa. Passado simples (\"I bought...\", \"I paid...\", \"It was...\"); "
                + "pedidos com \"Can I...?\" (\"Can I pay by card?\", \"Can I exchange this?\"); sacola, recibo, troca e reembolso.",
                "pagar com cartão ou em dinheiro\ntrocar um produto vencido\no preço passou errado no caixa\npedir uma sacola\ndevolver algo que comprou ontem",
                "checkout\ncan I\npay by card\ncash\nreceipt\nbag\nexchange\nbought\nexpired\nrefund"),

            // Estação (entrega 16)
            Novo(16, temaId: 6, ordem: 1, "Passagem",
                "Comprar bilhete e perguntar horários. Horas (\"at ten fifteen\", \"at half past nine\"); \"one-way\" e "
                + "\"round-trip\" (americano; \"return\" no inglês britânico); \"When's the next train to...?\", "
                + "\"How much is a ticket?\"; números e preços.",
                "comprar um bilhete só de ida\ncomprar ida e volta\nperguntar o horário do próximo trem\nperguntar o preço do bilhete\nperguntar a plataforma",
                "ticket\none-way\nround-trip\nnext train\nplatform\nleaves at\nhalf past\nhow much\nschedule\nat ten fifteen"),
            Novo(17, temaId: 6, ordem: 2, "Direções",
                "Pedir e dar direções na estação e por perto. Imperativo (\"Turn left\", \"Go straight\", \"Take the stairs\"); "
                + "preposições de lugar (next to, across from, between, behind, in front of); \"How do I get to...?\" e \"Where's...?\".",
                "achar a plataforma certa\nprocurar o banheiro ou a lanchonete\nperguntar como chegar ao museu\nseguir as placas da estação\nexplicar o caminho a outra pessoa",
                "turn left\nturn right\ngo straight\ntake the stairs\nnext to\nacross from\nbetween\nbehind\nexit\nhow do I get to"),
            Novo(18, temaId: 6, ordem: 3, "Atraso",
                "Lidar com atraso e mudar de plano. Passado simples (\"We missed...\", \"It left at...\", \"They said...\"); "
                + "\"will\" para decisões na hora e previsões (\"I'll call Grace\", \"It will arrive at...\"); "
                + "\"delayed\", \"canceled\", \"instead\".",
                "o trem está atrasado\nperder o trem por pouco\no trem foi cancelado\nmudar de plano e pegar outro trem\navisar alguém do atraso",
                "delayed\ncanceled\nmissed\nlate\nwill\ninstead\nannouncement\nwait\nthe next one\non time"),

            // B1 — Maple Avenue (entrega 17). Limites 14, 16 e 18 palavras por frase.
            // Hotel
            Novo(19, temaId: 7, ordem: 1, "Check-in",
                "Fazer a reserva e o check-in. Present perfect (\"I've booked a room\", \"Have you stayed with us before?\"); "
                + "will e going to para planos e decisões (\"I'll take it\", \"I'm going to stay three nights\"); datas, preços, "
                + "o que está incluído (\"Is breakfast included?\").",
                "fazer o check-in com reserva\npedir um quarto mais tranquilo\nperguntar o que está incluído na diária\nmudar a data da saída\nperguntar sobre o café da manhã e o Wi-Fi",
                "booking\ncheck in\ncheck out\nkey card\nbreakfast included\nfloor\nview\nnight\nhave you ever\nI've booked", maximo: 14),
            Novo(20, temaId: 7, ordem: 2, "Reclamar",
                "Reclamar de um problema no quarto com educação. Past continuous com passado simples (\"I was trying to sleep "
                + "when the music started\"); should e must (\"You should call the front desk\", \"Guests must keep quiet after ten\"); "
                + "reclamação educada (\"I'm afraid...\", \"Would it be possible to...?\").",
                "barulho no quarto ao lado à noite\no chuveiro ficou frio no meio do banho\no ar-condicionado não funciona\nas toalhas não foram trocadas\npedir para trocar de quarto",
                "noise\ncomplaint\nI'm afraid\nwas trying\nwhen\nshould\nmust\nchange rooms\nfront desk\napologize", maximo: 16),
            Novo(21, temaId: 7, ordem: 3, "Passeios",
                "Pedir dicas e planejar passeios. Condicionais do 1º tipo (\"If it rains, we'll visit the museum\") e do 2º tipo "
                + "(\"If I were you, I'd take the boat tour\"); opinião e justificativa (\"I think..., because...\"); going to para planos.",
                "pedir dicas de passeio na recepção\nplanejar o dia conforme o tempo\ncomparar dois passeios\nreservar um tour\ncontar como foi o passeio",
                "tour\nsightseeing\nif it rains\nif I were you\nI'd\nworth it\ncrowded\nrecommend\nin my opinion\nbook a tour", maximo: 18),
            // Entrevista de emprego
            Novo(22, temaId: 8, ordem: 1, "Preparar",
                "Falar de si e da experiência. Present perfect com for e since (\"I've worked as a designer for three years\"); "
                + "passado simples para fatos fechados (\"I studied design in São Paulo\"); going to para planos.",
                "ensaiar a apresentação antes da entrevista\nfalar da experiência profissional\nexplicar por que quer a vaga\ncontar sobre o portfólio\ncombater o nervosismo antes de entrar",
                "experience\nfor\nsince\nI've worked\nportfolio\nskills\nnervous\napply\nposition\nteam", maximo: 14),
            Novo(23, temaId: 8, ordem: 2, "A entrevista",
                "Responder às perguntas da entrevista contando uma situação. Past continuous (\"I was working on a big project "
                + "when the client changed everything\"); have to e must para requisitos (\"You'd have to travel\", \"Designers must "
                + "meet deadlines\"); pontos fortes e fracos.",
                "contar um desafio no trabalho anterior\nfalar de pontos fortes e fracos\nexplicar como lida com prazos\nperguntar sobre a rotina da equipe\nresponder sobre trabalho em equipe",
                "deadline\nchallenge\nwas working\nstrength\nweakness\nhave to\nmust\nclient\nsolve\nproud", maximo: 16),
            Novo(24, temaId: 8, ordem: 3, "A proposta",
                "Responder a perguntas hipotéticas e negociar a proposta. Condicionais do 1º tipo (\"If I start in May, I'll...\") "
                + "e do 2º tipo (\"If I got the job, I'd...\"); will para promessas; opinião e justificativa.",
                "responder o que faria se fosse contratada\nnegociar a data de início\nperguntar sobre trabalho remoto\nreceber e avaliar a proposta\ncontar a novidade para um amigo",
                "offer\nsalary\nstart date\nif I got\nI would\nremote\nbenefits\naccept\nwill\nconsider", maximo: 18),
            // Consulta médica
            Novo(25, temaId: 9, ordem: 1, "Sintomas",
                "Contar os sintomas e há quanto tempo. Present perfect com for e since (\"I've had a headache since Monday\"), "
                + "\"Have you ever...?\"; passado simples (\"It started on Sunday\"); escala de dor.",
                "explicar uma dor de cabeça que não passa\ncontar há quanto tempo tem febre\nresponder às perguntas da triagem\nfalar de alergias e remédios que já toma\ndescrever a dor numa escala",
                "symptoms\nsince\nfor\nI've had\nhave you ever\nfever\nheadache\nallergic\nscale\nfeel", maximo: 14),
            Novo(26, temaId: 9, ordem: 2, "O que aconteceu",
                "Contar como aconteceu um acidente. Past continuous com passado simples (\"I was running in the park when I "
                + "fell\"); sequência (first, then, after that); should para conselhos.",
                "contar uma queda durante a corrida\nexplicar um corte na cozinha\ndescrever uma torção no tornozelo\ncontar o que fez logo depois do acidente\nresponder às perguntas da médica",
                "was running\nwhen\nfell\ntwisted\nankle\nswollen\nhurt\nthen\nshould\nx-ray", maximo: 16),
            Novo(27, temaId: 9, ordem: 3, "O tratamento",
                "Entender o tratamento e as recomendações. Must, have to e should (\"You must rest\", \"You have to take it with "
                + "food\"); condicionais do 1º tipo (\"If the pain gets worse, come back\") e do 2º tipo (\"If I were you, I'd stay home\"); will.",
                "entender a receita e os horários\nsaber o que não pode fazer\nperguntar quando pode voltar a correr\nmarcar o retorno\ncombinar o que fazer se piorar",
                "prescription\nrest\nmust\nhave to\nshould\nif it gets worse\nice\nfollow-up\nside effects\nrecover", maximo: 18),
            // Alugar apartamento
            Novo(28, temaId: 10, ordem: 1, "Visitar",
                "Visitar o apartamento e perguntar sobre ele. Present perfect (\"How long has it been empty?\", \"Have you "
                + "renovated the kitchen?\"); there is/there are; comparativos (bigger, quieter, closer to...).",
                "visitar um apartamento com varanda\nperguntar sobre a vizinhança\nperguntar o que foi reformado\ncomparar com o apartamento atual\nperguntar sobre as contas e o aluguel",
                "rent\nbalcony\nbedroom\nrenovated\nhow long has\nthere is\nbigger\nquieter\nneighborhood\nutilities", maximo: 14),
            Novo(29, temaId: 10, ordem: 2, "Decidir",
                "Comparar opções e dar opinião para decidir. Opinião e justificativa (\"I think..., because...\", \"In my opinion\"); "
                + "should; going to para a decisão; past continuous para contar a visita (\"While we were looking at the kitchen...\").",
                "decidir entre dois apartamentos\ndiscutir prós e contras com o Oliver\ncontar o que viram na visita\nfazer as contas do aluguel\nligar para o proprietário com a decisão",
                "pros and cons\nI think\nin my opinion\nshould\ngoing to\nwhile\nwas looking\ncommute\nafford\ndecide", maximo: 16),
            Novo(30, temaId: 10, ordem: 3, "O contrato",
                "Entender as regras e as condições do contrato. Must, have to e can't (\"You must pay by the fifth\", \"You can't "
                + "have pets\"); condicionais do 1º tipo (\"If you pay late, there will be a fee\") e do 2º tipo (\"If we had a "
                + "dog, we'd need a yard\"); will.",
                "ler as regras do contrato\nperguntar sobre animais de estimação\nnegociar o depósito\ncombinar a data da mudança\nperguntar o que acontece se atrasar o aluguel",
                "lease\ndeposit\nsign\nmust\nhave to\ncan't\nfee\nif you pay late\npets\nmove in", maximo: 18),
            // Redação do jornal (B2, entrega 18: 18, 20 e 22 palavras por frase)
            Novo(31, temaId: 11, ordem: 1, "Manchetes",
                "Contar o que aconteceu para a matéria. Voz passiva no presente, no passado e contínua (\"The bridge was closed\", "
                + "\"Nobody was hurt\", \"A new park is being built\", \"will be reopened\"); verbos de notícia (report, announce, confirm); "
                + "manchetes curtas e fatos conferidos.",
                "escrever a notícia de uma ponte fechada\nrelatar a inauguração de um parque\ncontar um pequeno incêndio no bairro\nescolher a manchete e a foto da capa\nconferir um fato antes de publicar",
                "headline\nwas closed\nwas found\nis being built\nwill be reopened\nreported\nannounced\nconfirmed\nfront page\ncaption", maximo: 18),
            Novo(32, temaId: 11, ordem: 2, "Entrevistar",
                "Relatar o que alguém disse. Reported speech com mudança de tempo (\"He said that he had heard...\", \"She told me "
                + "she would...\", \"I asked him whether...\"); perguntas indiretas; citações e fontes (\"on the record\", \"a quote\").",
                "relatar à editora o que uma testemunha disse\nentrevistar o dono de uma loja nova\nconferir uma citação com o entrevistado\npreparar perguntas para uma entrevista\ncontar o que a prefeitura respondeu",
                "said that\ntold me\nasked whether\nquote\nwitness\nclaimed\nexplained\non the record\nsource\ninterview", maximo: 20),
            Novo(33, temaId: 11, ordem: 3, "Publicar",
                "Revisar e decidir a matéria antes do fechamento. Past perfect (\"The repairs had already started\", \"By the time we "
                + "arrived, they had left\"); conectivos (however, although, despite, therefore); ouvir os dois lados e cortar o texto.",
                "decidir se a matéria sai hoje\ncorrigir um erro antes de imprimir\ncortar a matéria para caber na página\nconfirmar uma segunda fonte\nescolher entre duas manchetes",
                "had already\nby the time\nhowever\nalthough\ndespite\ntherefore\ndeadline\nedit\nfact-check\npublish", maximo: 22),
            // Associação de moradores
            Novo(34, temaId: 12, ordem: 1, "Opinar",
                "Dar e pedir opinião numa reunião. \"I'd say...\", \"As far as I'm concerned...\", \"In my view...\", agree/disagree "
                + "(\"I completely agree\", \"I see your point, but...\"), \"What do you think about...?\"; justificar com because e since.",
                "opinar sobre bancos novos na praça\ndiscutir o horário da coleta de lixo\nescolher a cor da fachada do prédio\npedir a opinião de um vizinho calado\nvotar a festa de fim de ano",
                "I'd say\nas far as I'm concerned\nin my view\nagree\ndisagree\nI see your point\nproposal\nvote\nneighbors\nshade", maximo: 18),
            Novo(35, temaId: 12, ordem: 2, "Argumentar",
                "Defender uma proposta. Condicional do 2º tipo (\"If the street were closed, families could...\"), unless, as long as, "
                + "provided that; antecipar objeções e responder com exemplos e números.",
                "defender a rua só para pedestres no fim de semana\npropor uma horta comunitária\nargumentar a favor de mais iluminação\nresponder a uma objeção sobre o custo\nsugerir um mês de teste",
                "if it were\nwould\ncould\nunless\nas long as\nprovided that\nconcern\ntrial\nsupport\ndelivery", maximo: 20),
            Novo(36, temaId: 12, ordem: 3, "Chegar a um acordo",
                "Ceder e decidir juntos. Should have (\"We should have asked everyone\"), condicional do 3º tipo (\"If we had voted first, "
                + "it wouldn't have happened\"); compromise, meet halfway, fair enough; registrar a decisão.",
                "chegar a um acordo depois de um teste que deu errado\nresolver uma briga sobre barulho\ndividir o custo de um conserto\nadmitir um erro da associação\nfechar a votação",
                "should have\nif we had\nwould have\ncompromise\nmeet halfway\nfair enough\ncomplaints\nagreed\nin favor\nlive with", maximo: 22),
            // Escritório
            Novo(37, temaId: 13, ordem: 1, "Apresentar",
                "Mostrar resultados numa reunião. Present perfect continuous (\"We've been testing the app since September\", "
                + "\"Downloads have been growing\"); números, tendências e comparações (almost, about, twice as many).",
                "apresentar os resultados do app ao gerente\nexplicar um gráfico de usuários\ncontar no que a equipe tem trabalhado\nmostrar um problema que vem acontecendo\nresumir o trimestre",
                "have been working\nhave been growing\nsince\nso far\nusers\ndownloads\nfeature\nresults\ncrashing\nimpressive", maximo: 18),
            Novo(38, temaId: 13, ordem: 2, "Negociar",
                "Negociar prazo, tarefas ou salário. Would rather (\"I'd rather wait than...\"), pedidos indiretos e educados (\"I was "
                + "wondering if...\", \"Would you mind if...?\", \"Could you possibly...?\"); propor e aceitar contrapropostas.",
                "pedir mais uma semana de prazo\nnegociar quem fica com cada tarefa\npedir um aumento com educação\ntrocar o dia de uma reunião\naceitar uma contraproposta",
                "would rather\nI was wondering if\nwould you mind\ncould you possibly\ndeadline\non time\nlaunch\nsplit the difference\ndeal\nupdate", maximo: 20),
            Novo(39, temaId: 13, ordem: 3, "Dar feedback",
                "Elogiar e criticar com tato. Modais no passado (\"could have been bigger\", \"might have been too light\", \"should have "
                + "tested\"); suavizadores (a little, a bit, maybe); aceitar uma crítica e propor melhorias.",
                "receber o feedback depois de um lançamento\ndar feedback a um colega com tato\nanalisar o que deu errado num projeto\nelogiar uma apresentação\nplanejar o que fazer diferente",
                "could have\nmight have\nshould have\nfeedback\nreviews\nimprove\nfault\nhard on yourself\ntutorial\ngood job", maximo: 22),
            // Cineclube
            Novo(40, temaId: 14, ordem: 1, "Recomendar",
                "Falar de filmes e livros e recomendar. Orações relativas (who, which, that, where, whose: \"a woman whose father "
                + "disappears\", \"the film that won the prize\"); gêneros, enredo e atores.",
                "escolher o filme do mês do cineclube\nrecomendar um livro a uma amiga\ndescrever o enredo sem contar o final\nfalar de um ator de que gosta\nmontar uma sessão dupla",
                "who\nwhich\nthat\nwhere\nwhose\ncomedy\nplot\nprize\ndirector\nrecommend", maximo: 18),
            Novo(41, temaId: 14, ordem: 2, "Criticar",
                "Criticar o filme depois da sessão. Adjetivos em -ed e -ing (bored/boring, confused/confusing, disappointed/disappointing), "
                + "intensificadores (absolutely, rather, quite, incredibly, a bit); concordar e discordar sobre gosto.",
                "criticar o filme depois da sessão\ncomparar o livro com o filme\ndefender um filme de que ninguém gostou\nescrever uma crítica curta\nreclamar de um final apressado",
                "bored\nboring\nconfused\nconfusing\ndisappointing\nfascinating\nexhausted\nabsolutely\nrather\nmoving", maximo: 20),
            Novo(42, temaId: 14, ordem: 3, "Discutir o final",
                "Deduzir o que aconteceu. Must have, can't have, might have e could have para o passado (\"It must have been the "
                + "sister\", \"It can't have been him\"); pistas, teorias e finais abertos.",
                "discutir o final de um filme de mistério\nexplicar uma cena confusa\ndescobrir quem é o culpado\ndefender uma teoria sobre o final\nimaginar o que aconteceu depois",
                "must have\nmust have been\ncan't have been\nmight have\ncould have\nclue\nscene\ntheory\nhandwriting\nmystery", maximo: 22));
    }

    /// Sem `maximo`, o limite do A2: 10, 12 e 14 palavras por frase nos degraus 1, 2 e 3. O B1 passa 14, 16 e 18; o B2, 18, 20 e 22.
    private static object Novo(int id, int temaId, int ordem, string nome, string meta, string situacoes, string vocabulario, int? maximo = null) => new
    {
        Id = id,
        TemaId = temaId,
        Ordem = ordem,
        Nome = nome,
        MetaDeLinguagem = meta,
        Situacoes = situacoes,
        VocabularioAlvo = vocabulario,
        MaximoDePalavrasPorFrase = maximo ?? 8 + 2 * ordem,
        MinimoDeHistorias = Degrau.MinimoDeHistoriasPadrao,
        AcertoMinimo = Degrau.AcertoMinimoPadrao,
    };
}
