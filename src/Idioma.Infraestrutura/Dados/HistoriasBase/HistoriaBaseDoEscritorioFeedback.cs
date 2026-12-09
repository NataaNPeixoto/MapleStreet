namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Escritório ("Dar feedback": modais no passado como could have, might have e should have; até 22 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoEscritorioFeedback
{
    public const string Titulo = "Poderia ter sido melhor";

    public const string Json = """
        {
          "titulo": "It could have been better",
          "tituloPt": "Poderia ter sido melhor",
          "situacao": "receber o feedback depois do lançamento",
          "passos": [
            { "tipo": "narracao", "texto": "The shopping list was launched last week. Kenji has read the user reviews and wants to talk about what went well and what didn't." },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "First, the good news:", "pt": "Primeiro, a boa notícia:" }, { "en": "users love the new shopping list.", "pt": "os usuários adoram a lista de compras nova." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "I knew they would!", "pt": "Eu sabia que eles iam adorar!" } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "However,", "pt": "Mas" }, { "en": "a few reviews mention the menu.", "pt": "algumas avaliações falam do menu." }, { "en": "Some users couldn't find the list at all.", "pt": "Alguns usuários nem conseguiram achar a lista." } ] },
            { "tipo": "compreensao", "termo": "reviews", "pergunta": "What problem do some reviews mention?",
              "opcoes": ["Some users couldn't find the list.", "The app was too expensive.", "The recipes were too long."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "That's my fault.", "pt": "A culpa é minha." }, { "en": "I should have tested the menu", "pt": "Eu devia ter testado o menu" }, { "en": "with more people.", "pt": "com mais gente." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Don't be too hard on yourself.", "pt": "Não seja tão dura consigo mesma." }, { "en": "You did great work,", "pt": "Você fez um ótimo trabalho," }, { "en": "but the button could have been bigger.", "pt": "mas o botão podia ter sido maior." } ] },
            { "tipo": "suaVez", "termo": "might have", "pergunta": "Lia is thinking about why users missed the button. What should she say?",
              "opcoes": ["The color might have been too light.", "The users might have been on vacation.", "The button was eaten by the cat."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "The color might have been", "pt": "A cor pode ter sido" }, { "en": "too light.", "pt": "clara demais." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "neutra", "trechos": [
              { "en": "Or we could have added", "pt": "Ou a gente podia ter colocado" }, { "en": "a short tutorial", "pt": "um tutorial curto" }, { "en": "the first time the app opens.", "pt": "na primeira vez que o app abre." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Exactly.", "pt": "Exatamente." }, { "en": "That's the kind of thinking", "pt": "Esse é o tipo de raciocínio" }, { "en": "I like to hear.", "pt": "que eu gosto de ouvir." } ] },
            { "tipo": "escuta", "termo": "could have been", "falante": "gerente", "audio": "Don't be too hard on yourself. You did great work, but the button could have been bigger.",
              "pergunta": "Listen. What did Kenji say to Lia?", "opcoes": ["Don't be too hard on yourself. You did great work, but the button could have been bigger.", "Don't be too hard on yourself. You did good work, but the button could have been brighter.", "Don't be so hard on Ava. You did great work, but the menu could have been bigger."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Thanks, Kenji.", "pt": "Obrigada, Kenji." }, { "en": "Next time,", "pt": "Da próxima vez," }, { "en": "I'll ask for feedback earlier.", "pt": "vou pedir opinião mais cedo." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "And one more thing:", "pt": "E mais uma coisa:" }, { "en": "the launch email might have been", "pt": "o e-mail do lançamento talvez tenha sido" }, { "en": "a little too long.", "pt": "um pouco longo demais." } ] },
            { "tipo": "completar", "termo": "should have", "pergunta": "Lia agrees about the email. Complete her line:",
              "textoAntes": "You're right. We", "textoDepois": " kept it shorter.", "respostas": ["should have"], "dica": "It is used for a mistake in the past.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "You're right.", "pt": "Você tem razão." }, { "en": "We should have kept it shorter.", "pt": "A gente devia ter feito mais curto." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "In my defense,", "pt": "Em minha defesa," }, { "en": "I only wrote half of it!", "pt": "eu só escrevi metade!" } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Ha!", "pt": "Ha!" }, { "en": "Well, it could have been worse.", "pt": "Bom, podia ter sido pior." }, { "en": "Good job, both of you.", "pt": "Bom trabalho, vocês dois." } ] }
          ],
          "vocabulario": [
            { "en": "reviews", "pt": "avaliações", "reforco": false },
            { "en": "might have", "pt": "pode ter", "reforco": false },
            { "en": "could have been", "pt": "podia ter sido", "reforco": false },
            { "en": "should have", "pt": "devia ter", "reforco": false },
            { "en": "tutorial", "pt": "tutorial", "reforco": false },
            { "en": "too hard on yourself", "pt": "duro demais consigo mesmo", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "It could have been better",
          "tituloPt": "Poderia ter sido melhor",
          "situacao": "receber o feedback depois do lançamento",
          "passos": [
            { "tipo": "narracao", "texto": "The shopping list was launched last week. Kenji has read the user reviews and wants to talk about what went well and what didn't." },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "First, the good news:", "pt": "Primeiro, a boa notícia:" }, { "en": "users love the new shopping list.", "pt": "os usuários adoram a lista de compras nova." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "I knew they would!", "pt": "Eu sabia que eles iam adorar!" } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "However,", "pt": "Mas" }, { "en": "a few reviews mention the menu.", "pt": "algumas avaliações falam do menu." }, { "en": "Some users couldn't find the list at all.", "pt": "Alguns usuários nem conseguiram achar a lista." } ] },
            { "tipo": "compreensao", "termo": "reviews", "pergunta": "What problem do some reviews mention?",
              "opcoes": ["Some users couldn't find the list.", "The app was too expensive.", "The recipes were too long."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "That's my fault.", "pt": "A culpa é minha." }, { "en": "I should have tested the menu", "pt": "Eu devia ter testado o menu" }, { "en": "with more people.", "pt": "com mais gente." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Don't be too hard on yourself.", "pt": "Não seja tão duro consigo mesmo." }, { "en": "You did great work,", "pt": "Você fez um ótimo trabalho," }, { "en": "but the button could have been bigger.", "pt": "mas o botão podia ter sido maior." } ] },
            { "tipo": "suaVez", "termo": "might have", "pergunta": "Noah is thinking about why users missed the button. What should he say?",
              "opcoes": ["The color might have been too light.", "The users might have been on vacation.", "The button was eaten by the cat."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "The color might have been", "pt": "A cor pode ter sido" }, { "en": "too light.", "pt": "clara demais." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "neutra", "trechos": [
              { "en": "Or we could have added", "pt": "Ou a gente podia ter colocado" }, { "en": "a short tutorial", "pt": "um tutorial curto" }, { "en": "the first time the app opens.", "pt": "na primeira vez que o app abre." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Exactly.", "pt": "Exatamente." }, { "en": "That's the kind of thinking", "pt": "Esse é o tipo de raciocínio" }, { "en": "I like to hear.", "pt": "que eu gosto de ouvir." } ] },
            { "tipo": "escuta", "termo": "could have been", "falante": "gerente", "audio": "Don't be too hard on yourself. You did great work, but the button could have been bigger.",
              "pergunta": "Listen. What did Kenji say to Noah?", "opcoes": ["Don't be too hard on yourself. You did great work, but the button could have been bigger.", "Don't be too hard on yourself. You did good work, but the button could have been brighter.", "Don't be so hard on Ava. You did great work, but the menu could have been bigger."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Thanks, Kenji.", "pt": "Obrigado, Kenji." }, { "en": "Next time,", "pt": "Da próxima vez," }, { "en": "I'll ask for feedback earlier.", "pt": "vou pedir opinião mais cedo." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "And one more thing:", "pt": "E mais uma coisa:" }, { "en": "the launch email might have been", "pt": "o e-mail do lançamento talvez tenha sido" }, { "en": "a little too long.", "pt": "um pouco longo demais." } ] },
            { "tipo": "completar", "termo": "should have", "pergunta": "Noah agrees about the email. Complete his line:",
              "textoAntes": "You're right. We", "textoDepois": " kept it shorter.", "respostas": ["should have"], "dica": "It is used for a mistake in the past.",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "You're right.", "pt": "Você tem razão." }, { "en": "We should have kept it shorter.", "pt": "A gente devia ter feito mais curto." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "In my defense,", "pt": "Em minha defesa," }, { "en": "I only wrote half of it!", "pt": "eu só escrevi metade!" } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Ha!", "pt": "Ha!" }, { "en": "Well, it could have been worse.", "pt": "Bom, podia ter sido pior." }, { "en": "Good job, both of you.", "pt": "Bom trabalho, vocês dois." } ] }
          ],
          "vocabulario": [
            { "en": "reviews", "pt": "avaliações", "reforco": false },
            { "en": "might have", "pt": "pode ter", "reforco": false },
            { "en": "could have been", "pt": "podia ter sido", "reforco": false },
            { "en": "should have", "pt": "devia ter", "reforco": false },
            { "en": "tutorial", "pt": "tutorial", "reforco": false },
            { "en": "too hard on yourself", "pt": "duro demais consigo mesmo", "reforco": false }
          ]
        }
        """;
}
