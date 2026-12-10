namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Cineclube ("Criticar": adjetivos em -ed e -ing, intensificadores; até 20 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoCineclubeCriticar
{
    public const string Titulo = "Chato ou fascinante?";

    public const string Json = """
        {
          "titulo": "Boring or fascinating?",
          "tituloPt": "Chato ou fascinante?",
          "situacao": "criticar o filme depois da sessão",
          "passos": [
            { "tipo": "narracao", "texto": "The lights come on after a long, slow film about a mountain village. Ruby looks thrilled, but Zoe, who has no patience for slow films, seems rather tired." },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Well?", "pt": "E aí?" }, { "en": "Wasn't that absolutely fascinating?", "pt": "Não foi absolutamente fascinante?" } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "triste", "trechos": [
              { "en": "Honestly,", "pt": "Sinceramente," }, { "en": "I was a bit bored.", "pt": "eu fiquei um pouco entediada." }, { "en": "Nothing happened for the first hour.", "pt": "Nada aconteceu na primeira hora." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "I wasn't bored,", "pt": "Eu não fiquei entediada," }, { "en": "but I was really confused", "pt": "mas fiquei bem confusa" }, { "en": "by the ending.", "pt": "com o final." } ] },
            { "tipo": "compreensao", "termo": "bored", "pergunta": "How did Zoe feel during the film?",
              "opcoes": ["She was a bit bored.", "She was very excited.", "She was frightened."], "correta": 0 },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "Confused?", "pt": "Confusa?" }, { "en": "I thought the ending was quite clear.", "pt": "Achei o final bem claro." }, { "en": "The old man finally goes home.", "pt": "O velho finalmente volta para casa." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "The photography was amazing,", "pt": "A fotografia era incrível," }, { "en": "I'll admit.", "pt": "admito." }, { "en": "But the story was rather disappointing.", "pt": "Mas a história foi bem decepcionante." } ] },
            { "tipo": "suaVez", "termo": "boring", "pergunta": "Lia wants to be fair to both friends. What should she say?",
              "opcoes": ["It wasn't boring, but it was a bit too long.", "It was bored, but it was a bit too long.", "It was the shortest film ever."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "It wasn't boring,", "pt": "Não foi chato," }, { "en": "but it was a bit too long.", "pt": "mas foi um pouco longo demais." } ] } },
            { "tipo": "fala", "falante": "programadora", "emocao": "neutra", "trechos": [
              { "en": "Too long?", "pt": "Longo demais?" }, { "en": "Slow films are supposed to be relaxing.", "pt": "Filmes lentos são para ser relaxantes." }, { "en": "The audience is meant to feel the time.", "pt": "O público é para sentir o tempo passar." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Well, I felt it.", "pt": "Bom, eu senti." }, { "en": "Every single minute of it!", "pt": "Cada minutinho!" } ] },
            { "tipo": "escuta", "termo": "disappointing", "falante": "cinefila", "audio": "The photography was amazing, I'll admit. But the story was rather disappointing.",
              "pergunta": "Listen. What did Zoe say about the film?", "opcoes": ["The photography was amazing, I'll admit. But the story was rather disappointing.", "The photography was amazing, I'll admit. But the story was rather disappointed.", "The photography was amusing, I'll admit. But the story was really disappointing."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "To be fair,", "pt": "Para ser justa," }, { "en": "the music was incredibly moving.", "pt": "a música era incrivelmente comovente." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Thank you!", "pt": "Obrigada!" }, { "en": "Finally,", "pt": "Finalmente," }, { "en": "someone who was paying attention.", "pt": "alguém que estava prestando atenção." } ] },
            { "tipo": "completar", "termo": "exhausted", "pergunta": "Lia stands up and stretches. Complete her line:",
              "textoAntes": "Now I'm", "textoDepois": ". Let's get something to eat.", "respostas": ["exhausted", "tired"], "dica": "It is a stronger word for \"very tired\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Now I'm exhausted.", "pt": "Agora estou exausta." }, { "en": "Let's get something to eat.", "pt": "Vamos comer alguma coisa." } ] } },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "That's the most exciting idea", "pt": "Essa é a ideia mais empolgante" }, { "en": "I've heard all night!", "pt": "que ouvi a noite toda!" } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Fine, fine.", "pt": "Tá bom, tá bom." }, { "en": "Next month,", "pt": "No mês que vem," }, { "en": "I'll choose something a little faster.", "pt": "escolho algo um pouco mais rápido." } ] }
          ],
          "vocabulario": [
            { "en": "bored", "pt": "entediado", "reforco": false },
            { "en": "boring", "pt": "chato", "reforco": false },
            { "en": "disappointing", "pt": "decepcionante", "reforco": false },
            { "en": "exhausted", "pt": "exausto", "reforco": false },
            { "en": "fascinating", "pt": "fascinante", "reforco": false },
            { "en": "rather", "pt": "bem, bastante", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Boring or fascinating?",
          "tituloPt": "Chato ou fascinante?",
          "situacao": "criticar o filme depois da sessão",
          "passos": [
            { "tipo": "narracao", "texto": "The lights come on after a long, slow film about a mountain village. Ruby looks thrilled, but Zoe, who has no patience for slow films, seems rather tired." },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Well?", "pt": "E aí?" }, { "en": "Wasn't that absolutely fascinating?", "pt": "Não foi absolutamente fascinante?" } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "triste", "trechos": [
              { "en": "Honestly,", "pt": "Sinceramente," }, { "en": "I was a bit bored.", "pt": "eu fiquei um pouco entediada." }, { "en": "Nothing happened for the first hour.", "pt": "Nada aconteceu na primeira hora." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "I wasn't bored,", "pt": "Eu não fiquei entediado," }, { "en": "but I was really confused", "pt": "mas fiquei bem confuso" }, { "en": "by the ending.", "pt": "com o final." } ] },
            { "tipo": "compreensao", "termo": "bored", "pergunta": "How did Zoe feel during the film?",
              "opcoes": ["She was a bit bored.", "She was very excited.", "She was frightened."], "correta": 0 },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "Confused?", "pt": "Confuso?" }, { "en": "I thought the ending was quite clear.", "pt": "Achei o final bem claro." }, { "en": "The old man finally goes home.", "pt": "O velho finalmente volta para casa." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "The photography was amazing,", "pt": "A fotografia era incrível," }, { "en": "I'll admit.", "pt": "admito." }, { "en": "But the story was rather disappointing.", "pt": "Mas a história foi bem decepcionante." } ] },
            { "tipo": "suaVez", "termo": "boring", "pergunta": "Noah wants to be fair to both friends. What should he say?",
              "opcoes": ["It wasn't boring, but it was a bit too long.", "It was bored, but it was a bit too long.", "It was the shortest film ever."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "It wasn't boring,", "pt": "Não foi chato," }, { "en": "but it was a bit too long.", "pt": "mas foi um pouco longo demais." } ] } },
            { "tipo": "fala", "falante": "programadora", "emocao": "neutra", "trechos": [
              { "en": "Too long?", "pt": "Longo demais?" }, { "en": "Slow films are supposed to be relaxing.", "pt": "Filmes lentos são para ser relaxantes." }, { "en": "The audience is meant to feel the time.", "pt": "O público é para sentir o tempo passar." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Well, I felt it.", "pt": "Bom, eu senti." }, { "en": "Every single minute of it!", "pt": "Cada minutinho!" } ] },
            { "tipo": "escuta", "termo": "disappointing", "falante": "cinefila", "audio": "The photography was amazing, I'll admit. But the story was rather disappointing.",
              "pergunta": "Listen. What did Zoe say about the film?", "opcoes": ["The photography was amazing, I'll admit. But the story was rather disappointing.", "The photography was amazing, I'll admit. But the story was rather disappointed.", "The photography was amusing, I'll admit. But the story was really disappointing."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "To be fair,", "pt": "Para ser justo," }, { "en": "the music was incredibly moving.", "pt": "a música era incrivelmente comovente." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Thank you!", "pt": "Obrigada!" }, { "en": "Finally,", "pt": "Finalmente," }, { "en": "someone who was paying attention.", "pt": "alguém que estava prestando atenção." } ] },
            { "tipo": "completar", "termo": "exhausted", "pergunta": "Noah stands up and stretches. Complete his line:",
              "textoAntes": "Now I'm", "textoDepois": ". Let's get something to eat.", "respostas": ["exhausted", "tired"], "dica": "It is a stronger word for \"very tired\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Now I'm exhausted.", "pt": "Agora estou exausto." }, { "en": "Let's get something to eat.", "pt": "Vamos comer alguma coisa." } ] } },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "That's the most exciting idea", "pt": "Essa é a ideia mais empolgante" }, { "en": "I've heard all night!", "pt": "que ouvi a noite toda!" } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Fine, fine.", "pt": "Tá bom, tá bom." }, { "en": "Next month,", "pt": "No mês que vem," }, { "en": "I'll choose something a little faster.", "pt": "escolho algo um pouco mais rápido." } ] }
          ],
          "vocabulario": [
            { "en": "bored", "pt": "entediado", "reforco": false },
            { "en": "boring", "pt": "chato", "reforco": false },
            { "en": "disappointing", "pt": "decepcionante", "reforco": false },
            { "en": "exhausted", "pt": "exausto", "reforco": false },
            { "en": "fascinating", "pt": "fascinante", "reforco": false },
            { "en": "rather", "pt": "bem, bastante", "reforco": false }
          ]
        }
        """;
}
