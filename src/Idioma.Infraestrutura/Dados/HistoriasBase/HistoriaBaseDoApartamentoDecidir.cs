namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 de Alugar apartamento ("Decidir": opinião, should, going to, past continuous; até 16 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDoApartamentoDecidir
{
    public const string Titulo = "Cozinha grande ou perto do metrô?";

    public const string Json = """
        {
          "titulo": "A big kitchen or close to the subway?",
          "tituloPt": "Cozinha grande ou perto do metrô?",
          "situacao": "decidir entre dois apartamentos",
          "passos": [
            { "tipo": "narracao", "texto": "À noite, num café, a Lia e o Leo comparam o apartamento da Maple Avenue com outro, menor, perto do metrô." },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "I think the Maple Avenue apartment", "pt": "Eu acho que o apartamento da Maple Avenue" }, { "en": "is perfect.", "pt": "é perfeito." }, { "en": "That balcony is a dream!", "pt": "Aquela varanda é um sonho!" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "It's beautiful,", "pt": "É lindo," }, { "en": "but the other one is closer", "pt": "mas o outro é mais perto" }, { "en": "to the subway.", "pt": "do metrô." }, { "en": "My commute would be shorter.", "pt": "Meu trajeto seria mais curto." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "neutra", "trechos": [
              { "en": "In my opinion,", "pt": "Na minha opinião," }, { "en": "a big balcony is more important", "pt": "uma varanda grande é mais importante" }, { "en": "than a short commute.", "pt": "que um trajeto curto." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Maybe.", "pt": "Talvez." }, { "en": "But can we afford", "pt": "Mas a gente consegue pagar" }, { "en": "two thousand a month?", "pt": "dois mil por mês?" } ] },
            { "tipo": "compreensao", "termo": "afford", "pergunta": "What is Lia worried about?",
              "opcoes": ["The rent might be too expensive.", "The kitchen is too small.", "The neighbors are too noisy."], "correta": 0 },
            { "tipo": "fala", "falante": "inquilino", "emocao": "neutra", "trechos": [
              { "en": "If we split it, it's a thousand each.", "pt": "Se a gente dividir, dá mil para cada um." }, { "en": "That's only a little more than I pay now.", "pt": "É só um pouco mais do que eu pago agora." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "True.", "pt": "É verdade." }, { "en": "While we were looking at the kitchen,", "pt": "Enquanto a gente olhava a cozinha," }, { "en": "I noticed the big windows too.", "pt": "eu reparei nas janelas grandes também." } ] },
            { "tipo": "suaVez", "termo": "should", "pergunta": "Lia is starting to like the idea. What should she say?",
              "opcoes": ["You're right. I think we should take it.", "You're right. We should never move.", "You're right. Let's stay here forever."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "You're right.", "pt": "Você tem razão." }, { "en": "I think", "pt": "Eu acho que" }, { "en": "we should take it.", "pt": "a gente deveria ficar com ele." } ] } },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Yes!", "pt": "Isso!" }, { "en": "I'm going to call Mr. Russo right now.", "pt": "Vou ligar para o Mr. Russo agora mesmo." } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Hello, Leo!", "pt": "Alô, Leo!" }, { "en": "Have you made a decision?", "pt": "Vocês já decidiram?" } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "We have.", "pt": "Já." }, { "en": "We're going to take the apartment!", "pt": "A gente vai ficar com o apartamento!" } ] },
            { "tipo": "escuta", "termo": "going to", "falante": "inquilino", "audio": "We're going to take the apartment!",
              "pergunta": "Listen. What did Leo tell Mr. Russo?", "opcoes": ["We're going to take the apartment!", "We're going to look at the apartment!", "We're going to paint the apartment!"], "correta": 0 },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Wonderful!", "pt": "Maravilha!" }, { "en": "Come by on Saturday", "pt": "Passem aqui no sábado" }, { "en": "to sign the lease.", "pt": "para assinar o contrato." } ] },
            { "tipo": "completar", "termo": "pros and cons", "pergunta": "After the call, Lia laughs with Leo. Complete Lia's line:",
              "textoAntes": "We spent an hour on the", "textoDepois": ", and the balcony won!", "respostas": ["pros and cons"], "dica": "It means the good and bad points of something.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "We spent an hour", "pt": "A gente passou uma hora" }, { "en": "on the pros and cons,", "pt": "nos prós e contras," }, { "en": "and the balcony won!", "pt": "e a varanda ganhou!" } ] } },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Of course it did.", "pt": "Claro que ganhou." }, { "en": "I'm going to write", "pt": "Vou compor" }, { "en": "a song about that balcony.", "pt": "uma música sobre aquela varanda." } ] }
          ],
          "vocabulario": [
            { "en": "afford", "pt": "ter dinheiro para pagar", "reforco": false },
            { "en": "should", "pt": "deveria", "reforco": false },
            { "en": "going to", "pt": "vai (plano)", "reforco": false },
            { "en": "pros and cons", "pt": "prós e contras", "reforco": false },
            { "en": "commute", "pt": "trajeto até o trabalho", "reforco": false },
            { "en": "in my opinion", "pt": "na minha opinião", "reforco": false },
            { "en": "while", "pt": "enquanto", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A big kitchen or close to the subway?",
          "tituloPt": "Cozinha grande ou perto do metrô?",
          "situacao": "decidir entre dois apartamentos",
          "passos": [
            { "tipo": "narracao", "texto": "À noite, num café, o Noah e o Leo comparam o apartamento da Maple Avenue com outro, menor, perto do metrô." },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "I think the Maple Avenue apartment", "pt": "Eu acho que o apartamento da Maple Avenue" }, { "en": "is perfect.", "pt": "é perfeito." }, { "en": "That balcony is a dream!", "pt": "Aquela varanda é um sonho!" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "It's beautiful,", "pt": "É lindo," }, { "en": "but the other one is closer", "pt": "mas o outro é mais perto" }, { "en": "to the subway.", "pt": "do metrô." }, { "en": "My commute would be shorter.", "pt": "Meu trajeto seria mais curto." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "neutra", "trechos": [
              { "en": "In my opinion,", "pt": "Na minha opinião," }, { "en": "a big balcony is more important", "pt": "uma varanda grande é mais importante" }, { "en": "than a short commute.", "pt": "que um trajeto curto." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Maybe.", "pt": "Talvez." }, { "en": "But can we afford", "pt": "Mas a gente consegue pagar" }, { "en": "two thousand a month?", "pt": "dois mil por mês?" } ] },
            { "tipo": "compreensao", "termo": "afford", "pergunta": "What is Noah worried about?",
              "opcoes": ["The rent might be too expensive.", "The kitchen is too small.", "The neighbors are too noisy."], "correta": 0 },
            { "tipo": "fala", "falante": "inquilino", "emocao": "neutra", "trechos": [
              { "en": "If we split it, it's a thousand each.", "pt": "Se a gente dividir, dá mil para cada um." }, { "en": "That's only a little more than I pay now.", "pt": "É só um pouco mais do que eu pago agora." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "True.", "pt": "É verdade." }, { "en": "While we were looking at the kitchen,", "pt": "Enquanto a gente olhava a cozinha," }, { "en": "I noticed the big windows too.", "pt": "eu reparei nas janelas grandes também." } ] },
            { "tipo": "suaVez", "termo": "should", "pergunta": "Noah is starting to like the idea. What should he say?",
              "opcoes": ["You're right. I think we should take it.", "You're right. We should never move.", "You're right. Let's stay here forever."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "You're right.", "pt": "Você tem razão." }, { "en": "I think", "pt": "Eu acho que" }, { "en": "we should take it.", "pt": "a gente deveria ficar com ele." } ] } },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Yes!", "pt": "Isso!" }, { "en": "I'm going to call Mr. Russo right now.", "pt": "Vou ligar para o Mr. Russo agora mesmo." } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Hello, Leo!", "pt": "Alô, Leo!" }, { "en": "Have you made a decision?", "pt": "Vocês já decidiram?" } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "We have.", "pt": "Já." }, { "en": "We're going to take the apartment!", "pt": "A gente vai ficar com o apartamento!" } ] },
            { "tipo": "escuta", "termo": "going to", "falante": "inquilino", "audio": "We're going to take the apartment!",
              "pergunta": "Listen. What did Leo tell Mr. Russo?", "opcoes": ["We're going to take the apartment!", "We're going to look at the apartment!", "We're going to paint the apartment!"], "correta": 0 },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Wonderful!", "pt": "Maravilha!" }, { "en": "Come by on Saturday", "pt": "Passem aqui no sábado" }, { "en": "to sign the lease.", "pt": "para assinar o contrato." } ] },
            { "tipo": "completar", "termo": "pros and cons", "pergunta": "After the call, Noah laughs with Leo. Complete Noah's line:",
              "textoAntes": "We spent an hour on the", "textoDepois": ", and the balcony won!", "respostas": ["pros and cons"], "dica": "It means the good and bad points of something.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "We spent an hour", "pt": "A gente passou uma hora" }, { "en": "on the pros and cons,", "pt": "nos prós e contras," }, { "en": "and the balcony won!", "pt": "e a varanda ganhou!" } ] } },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Of course it did.", "pt": "Claro que ganhou." }, { "en": "I'm going to write", "pt": "Vou compor" }, { "en": "a song about that balcony.", "pt": "uma música sobre aquela varanda." } ] }
          ],
          "vocabulario": [
            { "en": "afford", "pt": "ter dinheiro para pagar", "reforco": false },
            { "en": "should", "pt": "deveria", "reforco": false },
            { "en": "going to", "pt": "vai (plano)", "reforco": false },
            { "en": "pros and cons", "pt": "prós e contras", "reforco": false },
            { "en": "commute", "pt": "trajeto até o trabalho", "reforco": false },
            { "en": "in my opinion", "pt": "na minha opinião", "reforco": false },
            { "en": "while", "pt": "enquanto", "reforco": false }
          ]
        }
        """;
}
