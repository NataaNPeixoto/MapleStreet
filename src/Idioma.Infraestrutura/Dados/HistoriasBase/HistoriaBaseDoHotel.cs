namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 do Hotel ("Check-in": present perfect, will; até 14 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDoHotel
{
    public const string Titulo = "Três noites no Avenue Hotel";

    public const string Json = """
        {
          "titulo": "Three nights at the Avenue Hotel",
          "tituloPt": "Três noites no Avenue Hotel",
          "situacao": "fazer o check-in com reserva",
          "passos": [
            { "tipo": "narracao", "texto": "O apartamento da Lia está em pintura. Ela chega ao Avenue Hotel com uma mala; no balcão também está o Walter, um hóspede que já viajou o mundo todo." },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Good evening,", "pt": "Boa noite," }, { "en": "and welcome to the Avenue Hotel.", "pt": "e bem-vinda ao Avenue Hotel." }, { "en": "How can I help you?", "pt": "Como posso ajudar?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Hi!", "pt": "Oi!" }, { "en": "I've booked a room", "pt": "Eu reservei um quarto" }, { "en": "for three nights.", "pt": "para três noites." }, { "en": "My name is Lia Santos.", "pt": "Meu nome é Lia Santos." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "neutra", "trechos": [
              { "en": "Let me check.", "pt": "Deixa eu ver." }, { "en": "Yes, a single room until Friday.", "pt": "Sim, um quarto de solteiro até sexta." }, { "en": "Have you stayed with us before?", "pt": "Você já se hospedou conosco antes?" } ] },
            { "tipo": "compreensao", "termo": "I've booked", "pergunta": "How many nights is Lia going to stay at the hotel?",
              "opcoes": ["Three nights.", "Two nights.", "One week."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "No, this is my first time.", "pt": "Não, é a minha primeira vez." }, { "en": "My apartment is being painted.", "pt": "Meu apartamento está sendo pintado." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "I've stayed in hotels", "pt": "Eu já me hospedei em hotéis" }, { "en": "all over the world.", "pt": "no mundo inteiro." }, { "en": "This one looks lovely!", "pt": "Este parece uma graça!" } ] },
            { "tipo": "suaVez", "termo": "breakfast included", "pergunta": "Lia wants to know about the morning meal. What should she ask?",
              "opcoes": ["Is breakfast included?", "Is the pool open at night?", "Where is the train station?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "Is breakfast", "pt": "O café da manhã" }, { "en": "included?", "pt": "está incluído?" } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Yes, it is.", "pt": "Sim, está." }, { "en": "Breakfast is from seven to ten", "pt": "O café da manhã é das sete às dez" }, { "en": "on the first floor.", "pt": "no primeiro andar." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "neutra", "trechos": [
              { "en": "Lia, ask for a room", "pt": "Lia, pede um quarto" }, { "en": "with a view.", "pt": "com vista." }, { "en": "Trust me, it's worth it.", "pt": "Confia em mim, vale a pena." } ] },
            { "tipo": "escuta", "termo": "first floor", "falante": "recepcionista", "audio": "Breakfast is from seven to ten on the first floor.",
              "pergunta": "Listen. What did Sofia say about breakfast?", "opcoes": ["Breakfast is from seven to ten on the first floor.", "Breakfast is from seven to nine on the fourth floor.", "Breakfast is from eight to ten on the first floor."], "correta": 0 },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "I'll give you room 512.", "pt": "Vou te dar o quarto 512." }, { "en": "It has a view", "pt": "Ele tem vista" }, { "en": "of the park.", "pt": "para o parque." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Perfect!", "pt": "Perfeito!" }, { "en": "Thank you so much.", "pt": "Muito obrigada." } ] },
            { "tipo": "completar", "termo": "key card", "pergunta": "Sofia gives Lia a small plastic card. Complete Lia's question:",
              "textoAntes": "Is this my", "textoDepois": "?", "respostas": ["key card"], "dica": "It opens the door of her room.",
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "Is this my", "pt": "Este é o meu" }, { "en": "key card?", "pt": "cartão do quarto?" } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Yes, it is.", "pt": "Sim, é." }, { "en": "Enjoy your stay,", "pt": "Aproveite a estadia," }, { "en": "and have a lovely evening!", "pt": "e tenha uma ótima noite!" } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "Checking in is easy.", "pt": "Fazer o check-in é fácil." }, { "en": "I'm in room 510, by the way.", "pt": "Eu estou no quarto 510, aliás." } ] }
          ],
          "vocabulario": [
            { "en": "I've booked", "pt": "eu reservei", "reforco": false },
            { "en": "breakfast included", "pt": "café da manhã incluído", "reforco": false },
            { "en": "first floor", "pt": "primeiro andar", "reforco": false },
            { "en": "key card", "pt": "cartão do quarto", "reforco": false },
            { "en": "worth it", "pt": "vale a pena", "reforco": false },
            { "en": "have you stayed", "pt": "você já se hospedou", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Three nights at the Avenue Hotel",
          "tituloPt": "Três noites no Avenue Hotel",
          "situacao": "fazer o check-in com reserva",
          "passos": [
            { "tipo": "narracao", "texto": "O apartamento do Noah está em pintura. Ele chega ao Avenue Hotel com uma mala; no balcão também está o Walter, um hóspede que já viajou o mundo todo." },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Good evening,", "pt": "Boa noite," }, { "en": "and welcome to the Avenue Hotel.", "pt": "e bem-vindo ao Avenue Hotel." }, { "en": "How can I help you?", "pt": "Como posso ajudar?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Hi!", "pt": "Oi!" }, { "en": "I've booked a room", "pt": "Eu reservei um quarto" }, { "en": "for three nights.", "pt": "para três noites." }, { "en": "My name is Noah Santos.", "pt": "Meu nome é Noah Santos." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "neutra", "trechos": [
              { "en": "Let me check.", "pt": "Deixa eu ver." }, { "en": "Yes, a single room until Friday.", "pt": "Sim, um quarto de solteiro até sexta." }, { "en": "Have you stayed with us before?", "pt": "Você já se hospedou conosco antes?" } ] },
            { "tipo": "compreensao", "termo": "I've booked", "pergunta": "How many nights is Noah going to stay at the hotel?",
              "opcoes": ["Three nights.", "Two nights.", "One week."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "No, this is my first time.", "pt": "Não, é a minha primeira vez." }, { "en": "My apartment is being painted.", "pt": "Meu apartamento está sendo pintado." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "I've stayed in hotels", "pt": "Eu já me hospedei em hotéis" }, { "en": "all over the world.", "pt": "no mundo inteiro." }, { "en": "This one looks lovely!", "pt": "Este parece uma graça!" } ] },
            { "tipo": "suaVez", "termo": "breakfast included", "pergunta": "Noah wants to know about the morning meal. What should he ask?",
              "opcoes": ["Is breakfast included?", "Is the pool open at night?", "Where is the train station?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "Is breakfast", "pt": "O café da manhã" }, { "en": "included?", "pt": "está incluído?" } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Yes, it is.", "pt": "Sim, está." }, { "en": "Breakfast is from seven to ten", "pt": "O café da manhã é das sete às dez" }, { "en": "on the first floor.", "pt": "no primeiro andar." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "neutra", "trechos": [
              { "en": "Noah, ask for a room", "pt": "Noah, pede um quarto" }, { "en": "with a view.", "pt": "com vista." }, { "en": "Trust me, it's worth it.", "pt": "Confia em mim, vale a pena." } ] },
            { "tipo": "escuta", "termo": "first floor", "falante": "recepcionista", "audio": "Breakfast is from seven to ten on the first floor.",
              "pergunta": "Listen. What did Sofia say about breakfast?", "opcoes": ["Breakfast is from seven to ten on the first floor.", "Breakfast is from seven to nine on the fourth floor.", "Breakfast is from eight to ten on the first floor."], "correta": 0 },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "I'll give you room 512.", "pt": "Vou te dar o quarto 512." }, { "en": "It has a view", "pt": "Ele tem vista" }, { "en": "of the park.", "pt": "para o parque." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Perfect!", "pt": "Perfeito!" }, { "en": "Thank you so much.", "pt": "Muito obrigado." } ] },
            { "tipo": "completar", "termo": "key card", "pergunta": "Sofia gives Noah a small plastic card. Complete Noah's question:",
              "textoAntes": "Is this my", "textoDepois": "?", "respostas": ["key card"], "dica": "It opens the door of his room.",
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "Is this my", "pt": "Este é o meu" }, { "en": "key card?", "pt": "cartão do quarto?" } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Yes, it is.", "pt": "Sim, é." }, { "en": "Enjoy your stay,", "pt": "Aproveite a estadia," }, { "en": "and have a lovely evening!", "pt": "e tenha uma ótima noite!" } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "Checking in is easy.", "pt": "Fazer o check-in é fácil." }, { "en": "I'm in room 510, by the way.", "pt": "Eu estou no quarto 510, aliás." } ] }
          ],
          "vocabulario": [
            { "en": "I've booked", "pt": "eu reservei", "reforco": false },
            { "en": "breakfast included", "pt": "café da manhã incluído", "reforco": false },
            { "en": "first floor", "pt": "primeiro andar", "reforco": false },
            { "en": "key card", "pt": "cartão do quarto", "reforco": false },
            { "en": "worth it", "pt": "vale a pena", "reforco": false },
            { "en": "have you stayed", "pt": "você já se hospedou", "reforco": false }
          ]
        }
        """;
}
