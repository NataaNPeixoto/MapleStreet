namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Hotel ("Passeios": condicionais do 1º e do 2º tipo, opinião; até 18 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDoHotelPasseios
{
    public const string Titulo = "Se fizer sol amanhã";

    public const string Json = """
        {
          "titulo": "If it's sunny tomorrow",
          "tituloPt": "Se fizer sol amanhã",
          "situacao": "pedir dicas de passeio na recepção",
          "passos": [
            { "tipo": "narracao", "texto": "É sábado, o último dia da Lia no hotel. Ela e o Walter pedem à Sofia ideias de passeio." },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Good morning, you two!", "pt": "Bom dia, vocês dois!" }, { "en": "Are you going to do", "pt": "Vocês vão fazer" }, { "en": "any sightseeing today?", "pt": "algum passeio hoje?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Yes, but we can't decide.", "pt": "Sim, mas não conseguimos decidir." }, { "en": "What do you recommend?", "pt": "O que você recomenda?" } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "neutra", "trechos": [
              { "en": "If it's sunny,", "pt": "Se fizer sol," }, { "en": "you should take the boat tour", "pt": "vocês deveriam fazer o passeio de barco" }, { "en": "on the river.", "pt": "no rio." }, { "en": "It's beautiful in the morning.", "pt": "É lindo de manhã." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "confusa", "trechos": [
              { "en": "But the forecast says", "pt": "Mas a previsão diz" }, { "en": "it's going to rain", "pt": "que vai chover" }, { "en": "this afternoon.", "pt": "hoje à tarde." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "neutra", "trechos": [
              { "en": "Then I'd suggest the art museum.", "pt": "Então eu sugeriria o museu de arte." }, { "en": "If it rains,", "pt": "Se chover," }, { "en": "you'll still have a great time.", "pt": "vocês vão se divertir mesmo assim." } ] },
            { "tipo": "compreensao", "termo": "forecast", "pergunta": "Why does Sofia suggest the art museum?",
              "opcoes": ["Because it might rain later.", "Because the boat tour is closed.", "Because Walter loves paintings."], "correta": 0 },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "In my opinion,", "pt": "Na minha opinião," }, { "en": "the boat tour is worth it.", "pt": "o passeio de barco vale a pena." }, { "en": "We can go early,", "pt": "A gente pode ir cedo," }, { "en": "before the rain.", "pt": "antes da chuva." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "I agree.", "pt": "Concordo." }, { "en": "If we leave at nine,", "pt": "Se a gente sair às nove," }, { "en": "we'll be back by noon.", "pt": "vamos estar de volta ao meio-dia." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "I'll book two tickets", "pt": "Vou reservar dois ingressos" }, { "en": "for the boat at nine thirty.", "pt": "para o barco das nove e meia." } ] },
            { "tipo": "escuta", "termo": "book", "falante": "recepcionista", "audio": "I'll book two tickets for the boat at nine thirty.",
              "pergunta": "Listen. What did Sofia offer to do?", "opcoes": ["I'll book two tickets for the boat at nine thirty.", "I'll book two tickets for the bus at nine thirty.", "I'll book two rooms for the night at nine thirty."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "And if it rains", "pt": "E se chover" }, { "en": "in the afternoon,", "pt": "à tarde," }, { "en": "we'll go to the museum.", "pt": "a gente vai ao museu." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "If I were young again,", "pt": "Se eu fosse jovem de novo," }, { "en": "I'd do both tours in one day!", "pt": "eu faria os dois passeios num dia só!" }, { "en": "But first, I'm going to buy an umbrella.", "pt": "Mas antes, vou comprar um guarda-chuva." } ] },
            { "tipo": "suaVez", "termo": "if I were you", "pergunta": "Walter is going to buy an umbrella. What should Lia say?",
              "opcoes": ["Good idea. If I were you, I'd take a raincoat too.", "Good idea. If I were you, I'd stay in bed.", "Good idea. If I were you, I'd sell the tickets."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Good idea.", "pt": "Boa ideia." }, { "en": "If I were you,", "pt": "Se eu fosse você," }, { "en": "I'd take a raincoat too.", "pt": "eu levaria uma capa de chuva também." } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "There's a shop", "pt": "Tem uma loja" }, { "en": "next to the hotel.", "pt": "ao lado do hotel." }, { "en": "Have a wonderful day!", "pt": "Tenham um ótimo dia!" } ] },
            { "tipo": "completar", "termo": "worth it", "pergunta": "That night, Lia tells Sofia about the tour. Complete Lia's line:",
              "textoAntes": "The boat tour was amazing. It was totally", "textoDepois": "!", "respostas": ["worth it"], "dica": "It means the tour was good enough for the time and money.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "The boat tour was amazing.", "pt": "O passeio de barco foi incrível." }, { "en": "It was totally", "pt": "Valeu totalmente" }, { "en": "worth it!", "pt": "a pena!" } ] } },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "And we got back to the hotel", "pt": "E a gente voltou para o hotel" }, { "en": "just before the rain.", "pt": "logo antes da chuva." }, { "en": "Perfect timing!", "pt": "Na hora certa!" } ] }
          ],
          "vocabulario": [
            { "en": "forecast", "pt": "previsão do tempo", "reforco": false },
            { "en": "book", "pt": "reservar", "reforco": false },
            { "en": "if I were you", "pt": "se eu fosse você", "reforco": false },
            { "en": "worth it", "pt": "vale a pena", "reforco": false },
            { "en": "sightseeing", "pt": "passeio turístico", "reforco": false },
            { "en": "in my opinion", "pt": "na minha opinião", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "If it's sunny tomorrow",
          "tituloPt": "Se fizer sol amanhã",
          "situacao": "pedir dicas de passeio na recepção",
          "passos": [
            { "tipo": "narracao", "texto": "É sábado, o último dia do Noah no hotel. Ele e o Walter pedem à Sofia ideias de passeio." },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Good morning, you two!", "pt": "Bom dia, vocês dois!" }, { "en": "Are you going to do", "pt": "Vocês vão fazer" }, { "en": "any sightseeing today?", "pt": "algum passeio hoje?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Yes, but we can't decide.", "pt": "Sim, mas não conseguimos decidir." }, { "en": "What do you recommend?", "pt": "O que você recomenda?" } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "neutra", "trechos": [
              { "en": "If it's sunny,", "pt": "Se fizer sol," }, { "en": "you should take the boat tour", "pt": "vocês deveriam fazer o passeio de barco" }, { "en": "on the river.", "pt": "no rio." }, { "en": "It's beautiful in the morning.", "pt": "É lindo de manhã." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "confusa", "trechos": [
              { "en": "But the forecast says", "pt": "Mas a previsão diz" }, { "en": "it's going to rain", "pt": "que vai chover" }, { "en": "this afternoon.", "pt": "hoje à tarde." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "neutra", "trechos": [
              { "en": "Then I'd suggest the art museum.", "pt": "Então eu sugeriria o museu de arte." }, { "en": "If it rains,", "pt": "Se chover," }, { "en": "you'll still have a great time.", "pt": "vocês vão se divertir mesmo assim." } ] },
            { "tipo": "compreensao", "termo": "forecast", "pergunta": "Why does Sofia suggest the art museum?",
              "opcoes": ["Because it might rain later.", "Because the boat tour is closed.", "Because Walter loves paintings."], "correta": 0 },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "In my opinion,", "pt": "Na minha opinião," }, { "en": "the boat tour is worth it.", "pt": "o passeio de barco vale a pena." }, { "en": "We can go early,", "pt": "A gente pode ir cedo," }, { "en": "before the rain.", "pt": "antes da chuva." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "I agree.", "pt": "Concordo." }, { "en": "If we leave at nine,", "pt": "Se a gente sair às nove," }, { "en": "we'll be back by noon.", "pt": "vamos estar de volta ao meio-dia." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "I'll book two tickets", "pt": "Vou reservar dois ingressos" }, { "en": "for the boat at nine thirty.", "pt": "para o barco das nove e meia." } ] },
            { "tipo": "escuta", "termo": "book", "falante": "recepcionista", "audio": "I'll book two tickets for the boat at nine thirty.",
              "pergunta": "Listen. What did Sofia offer to do?", "opcoes": ["I'll book two tickets for the boat at nine thirty.", "I'll book two tickets for the bus at nine thirty.", "I'll book two rooms for the night at nine thirty."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "And if it rains", "pt": "E se chover" }, { "en": "in the afternoon,", "pt": "à tarde," }, { "en": "we'll go to the museum.", "pt": "a gente vai ao museu." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "If I were young again,", "pt": "Se eu fosse jovem de novo," }, { "en": "I'd do both tours in one day!", "pt": "eu faria os dois passeios num dia só!" }, { "en": "But first, I'm going to buy an umbrella.", "pt": "Mas antes, vou comprar um guarda-chuva." } ] },
            { "tipo": "suaVez", "termo": "if I were you", "pergunta": "Walter is going to buy an umbrella. What should Noah say?",
              "opcoes": ["Good idea. If I were you, I'd take a raincoat too.", "Good idea. If I were you, I'd stay in bed.", "Good idea. If I were you, I'd sell the tickets."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Good idea.", "pt": "Boa ideia." }, { "en": "If I were you,", "pt": "Se eu fosse você," }, { "en": "I'd take a raincoat too.", "pt": "eu levaria uma capa de chuva também." } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "There's a shop", "pt": "Tem uma loja" }, { "en": "next to the hotel.", "pt": "ao lado do hotel." }, { "en": "Have a wonderful day!", "pt": "Tenham um ótimo dia!" } ] },
            { "tipo": "completar", "termo": "worth it", "pergunta": "That night, Noah tells Sofia about the tour. Complete Noah's line:",
              "textoAntes": "The boat tour was amazing. It was totally", "textoDepois": "!", "respostas": ["worth it"], "dica": "It means the tour was good enough for the time and money.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "The boat tour was amazing.", "pt": "O passeio de barco foi incrível." }, { "en": "It was totally", "pt": "Valeu totalmente" }, { "en": "worth it!", "pt": "a pena!" } ] } },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "And we got back to the hotel", "pt": "E a gente voltou para o hotel" }, { "en": "just before the rain.", "pt": "logo antes da chuva." }, { "en": "Perfect timing!", "pt": "Na hora certa!" } ] }
          ],
          "vocabulario": [
            { "en": "forecast", "pt": "previsão do tempo", "reforco": false },
            { "en": "book", "pt": "reservar", "reforco": false },
            { "en": "if I were you", "pt": "se eu fosse você", "reforco": false },
            { "en": "worth it", "pt": "vale a pena", "reforco": false },
            { "en": "sightseeing", "pt": "passeio turístico", "reforco": false },
            { "en": "in my opinion", "pt": "na minha opinião", "reforco": false }
          ]
        }
        """;
}
