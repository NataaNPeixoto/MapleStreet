namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Trabalho ("Pedir ajuda": presente contínuo e "Can you show me...?";
/// até 12 palavras por frase).
public static class HistoriaBaseDoTrabalhoPedirAjuda
{
    public const string Titulo = "Você pode me mostrar?";

    public const string Json = """
        {
          "titulo": "Can you show me?",
          "tituloPt": "Você pode me mostrar?",
          "situacao": "pedir ajuda com um programa novo",
          "passos": [
            { "tipo": "narracao", "texto": "Segunda semana da Lia no estúdio. A Mrs. Carter pediu um cartaz novo, e a Lia está usando um programa que não conhece." },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Hey, Lia!", "pt": "Oi, Lia!" }, { "en": "What are you", "pt": "No que você está" }, { "en": "working on?", "pt": "trabalhando?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "I'm making", "pt": "Estou fazendo" }, { "en": "a poster", "pt": "um cartaz" }, { "en": "for the bakery.", "pt": "para a padaria." }, { "en": "But I'm stuck.", "pt": "Mas estou travada." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "Oh no.", "pt": "Ah, não." }, { "en": "What's the problem?", "pt": "Qual é o problema?" } ] },
            { "tipo": "suaVez", "termo": "show me", "pergunta": "A Lia não sabe mudar as cores no programa. O que ela deveria pedir à Maya?",
              "opcoes": ["Can you show me how to change the colors?", "Can you send me the bakery's address?", "Can you make me a coffee?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "Can you show me", "pt": "Você pode me mostrar" }, { "en": "how to change", "pt": "como mudar" }, { "en": "the colors?", "pt": "as cores?" } ] } },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Sure!", "pt": "Claro!" }, { "en": "Click here,", "pt": "Clica aqui," }, { "en": "on the little brush.", "pt": "no pincelzinho." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "Now choose", "pt": "Agora escolhe" }, { "en": "a color", "pt": "uma cor" }, { "en": "and press Enter.", "pt": "e aperta Enter." } ] },
            { "tipo": "escuta", "termo": "the little brush", "falante": "colega", "audio": "the little brush",
              "pergunta": "Ouça e escolha onde a Lia deve clicar", "opcoes": ["the little box", "the big button", "the little brush"], "correta": 2 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Oh,", "pt": "Ah," }, { "en": "it's working now!", "pt": "agora está funcionando!" }, { "en": "Thanks, Maya.", "pt": "Valeu, Maya." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "surpresa", "trechos": [
              { "en": "No problem.", "pt": "Imagina." }, { "en": "Hey,", "pt": "Ei," }, { "en": "Mrs. Carter", "pt": "a Mrs. Carter" }, { "en": "is coming.", "pt": "está vindo." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Lia,", "pt": "Lia," }, { "en": "how's the poster", "pt": "como está o cartaz" }, { "en": "going?", "pt": "indo?" }, { "en": "The bakery", "pt": "A padaria" }, { "en": "is calling me.", "pt": "está me ligando." } ] },
            { "tipo": "compreensao", "termo": "calling", "pergunta": "Por que a Mrs. Carter quer saber do cartaz?",
              "opcoes": ["A padaria está ligando para ela", "Ela quer mudar as cores do cartaz", "A Maya reclamou da Lia"], "correta": 0 },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Can you show me", "pt": "Você pode me mostrar" }, { "en": "after lunch?", "pt": "depois do almoço?" } ] },
            { "tipo": "completar", "termo": "almost ready", "pergunta": "Complete a resposta da Lia à chefe:",
              "textoAntes": "It's almost", "textoDepois": ". I'm changing the colors now.", "respostas": ["ready"], "dica": "Em português: \"pronto\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "It's almost ready.", "pt": "Está quase pronto." }, { "en": "I'm changing", "pt": "Estou mudando" }, { "en": "the colors now.", "pt": "as cores agora." } ] } },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Great.", "pt": "Ótimo." }, { "en": "See you", "pt": "Até" }, { "en": "after lunch, then.", "pt": "depois do almoço, então." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "You're getting good", "pt": "Você está ficando boa" }, { "en": "at this!", "pt": "nisso!" } ] }
          ],
          "vocabulario": [
            { "en": "working on", "pt": "trabalhando em", "reforco": false },
            { "en": "stuck", "pt": "travado, empacado", "reforco": false },
            { "en": "show me", "pt": "me mostrar", "reforco": false },
            { "en": "the little brush", "pt": "o pincelzinho", "reforco": false },
            { "en": "calling", "pt": "ligando", "reforco": false },
            { "en": "almost ready", "pt": "quase pronto", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Can you show me?",
          "tituloPt": "Você pode me mostrar?",
          "situacao": "pedir ajuda com um programa novo",
          "passos": [
            { "tipo": "narracao", "texto": "Segunda semana do Noah no estúdio. A Mrs. Carter pediu um cartaz novo, e o Noah está usando um programa que não conhece." },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Hey, Noah!", "pt": "Oi, Noah!" }, { "en": "What are you", "pt": "No que você está" }, { "en": "working on?", "pt": "trabalhando?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "I'm making", "pt": "Estou fazendo" }, { "en": "a poster", "pt": "um cartaz" }, { "en": "for the bakery.", "pt": "para a padaria." }, { "en": "But I'm stuck.", "pt": "Mas estou travado." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "Oh no.", "pt": "Ah, não." }, { "en": "What's the problem?", "pt": "Qual é o problema?" } ] },
            { "tipo": "suaVez", "termo": "show me", "pergunta": "O Noah não sabe mudar as cores no programa. O que ele deveria pedir à Maya?",
              "opcoes": ["Can you show me how to change the colors?", "Can you send me the bakery's address?", "Can you make me a coffee?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "Can you show me", "pt": "Você pode me mostrar" }, { "en": "how to change", "pt": "como mudar" }, { "en": "the colors?", "pt": "as cores?" } ] } },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Sure!", "pt": "Claro!" }, { "en": "Click here,", "pt": "Clica aqui," }, { "en": "on the little brush.", "pt": "no pincelzinho." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "Now choose", "pt": "Agora escolhe" }, { "en": "a color", "pt": "uma cor" }, { "en": "and press Enter.", "pt": "e aperta Enter." } ] },
            { "tipo": "escuta", "termo": "the little brush", "falante": "colega", "audio": "the little brush",
              "pergunta": "Ouça e escolha onde o Noah deve clicar", "opcoes": ["the little box", "the big button", "the little brush"], "correta": 2 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Oh,", "pt": "Ah," }, { "en": "it's working now!", "pt": "agora está funcionando!" }, { "en": "Thanks, Maya.", "pt": "Valeu, Maya." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "surpresa", "trechos": [
              { "en": "No problem.", "pt": "Imagina." }, { "en": "Hey,", "pt": "Ei," }, { "en": "Mrs. Carter", "pt": "a Mrs. Carter" }, { "en": "is coming.", "pt": "está vindo." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Noah,", "pt": "Noah," }, { "en": "how's the poster", "pt": "como está o cartaz" }, { "en": "going?", "pt": "indo?" }, { "en": "The bakery", "pt": "A padaria" }, { "en": "is calling me.", "pt": "está me ligando." } ] },
            { "tipo": "compreensao", "termo": "calling", "pergunta": "Por que a Mrs. Carter quer saber do cartaz?",
              "opcoes": ["A padaria está ligando para ele", "Ele quer mudar as cores do cartaz", "A Maya reclamou do Noah"], "correta": 0 },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Can you show me", "pt": "Você pode me mostrar" }, { "en": "after lunch?", "pt": "depois do almoço?" } ] },
            { "tipo": "completar", "termo": "almost ready", "pergunta": "Complete a resposta do Noah à chefe:",
              "textoAntes": "It's almost", "textoDepois": ". I'm changing the colors now.", "respostas": ["ready"], "dica": "Em português: \"pronto\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "It's almost ready.", "pt": "Está quase pronto." }, { "en": "I'm changing", "pt": "Estou mudando" }, { "en": "the colors now.", "pt": "as cores agora." } ] } },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Great.", "pt": "Ótimo." }, { "en": "See you", "pt": "Até" }, { "en": "after lunch, then.", "pt": "depois do almoço, então." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "You're getting good", "pt": "Você está ficando boa" }, { "en": "at this!", "pt": "nisso!" } ] }
          ],
          "vocabulario": [
            { "en": "working on", "pt": "trabalhando em", "reforco": false },
            { "en": "stuck", "pt": "travado, empacado", "reforco": false },
            { "en": "show me", "pt": "me mostrar", "reforco": false },
            { "en": "the little brush", "pt": "o pincelzinho", "reforco": false },
            { "en": "calling", "pt": "ligando", "reforco": false },
            { "en": "almost ready", "pt": "quase pronto", "reforco": false }
          ]
        }
        """;
}
