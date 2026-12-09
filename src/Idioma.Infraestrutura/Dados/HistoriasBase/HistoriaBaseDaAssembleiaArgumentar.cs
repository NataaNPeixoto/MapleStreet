namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 da Assembleia ("Argumentar": condicional do 2º tipo, unless, as long as; até 20 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDaAssembleiaArgumentar
{
    public const string Titulo = "Se a rua fosse só de pedestres";

    public const string Json = """
        {
          "titulo": "If the street were for walking",
          "tituloPt": "Se a rua fosse só de pedestres",
          "situacao": "defender a rua só para pedestres no fim de semana",
          "passos": [
            { "tipo": "narracao", "texto": "At this week's meeting, Mr. Okafor presents a bold plan: closing Hill Street to cars on weekends. Mrs. Kim isn't convinced, but Lia likes the idea." },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "If Hill Street were closed to cars on weekends,", "pt": "Se a Hill Street fosse fechada para carros nos fins de semana," }, { "en": "families could walk and shop safely.", "pt": "as famílias poderiam passear e fazer compras com segurança." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "confusa", "trechos": [
              { "en": "But if the street were closed,", "pt": "Mas se a rua fosse fechada," }, { "en": "where would the delivery trucks go?", "pt": "para onde iriam os caminhões de entrega?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "They could deliver early,", "pt": "Eles poderiam entregar cedo," }, { "en": "before ten.", "pt": "antes das dez." }, { "en": "Many cities do that already.", "pt": "Muitas cidades já fazem isso." } ] },
            { "tipo": "compreensao", "termo": "were closed", "pergunta": "What is Mrs. Kim worried about?",
              "opcoes": ["Where the delivery trucks would go.", "How much the plan would cost.", "Who would clean the street."], "correta": 0 },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Exactly, Lia.", "pt": "Exatamente, Lia." }, { "en": "Trucks would be allowed in", "pt": "Os caminhões poderiam entrar" }, { "en": "as long as they left by ten.", "pt": "desde que saíssem até as dez." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "I wouldn't support it", "pt": "Eu não apoiaria" }, { "en": "unless the shop owners agree too.", "pt": "a não ser que os donos das lojas concordem também." }, { "en": "It's their business, after all.", "pt": "O negócio é deles, afinal." } ] },
            { "tipo": "suaVez", "termo": "unless", "pergunta": "Lia wants to answer Mrs. Kim's concern. What should she say?",
              "opcoes": ["If the shops sold more, I think they'd agree.", "If it rained, I would stay home.", "The shops are closed on Sundays."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "If the shops sold more,", "pt": "Se as lojas vendessem mais," }, { "en": "I think they'd agree.", "pt": "acho que eles concordariam." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "That's a good point.", "pt": "Bem lembrado." }, { "en": "The bakery on the corner", "pt": "A padaria da esquina" }, { "en": "doubled its sales", "pt": "dobrou as vendas" }, { "en": "during the street festival.", "pt": "durante a festa de rua." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "surpresa", "trechos": [
              { "en": "Did it really?", "pt": "Sério mesmo?" }, { "en": "I didn't know that.", "pt": "Eu não sabia disso." } ] },
            { "tipo": "escuta", "termo": "wouldn't support", "falante": "moradora", "audio": "I wouldn't support it unless the shop owners agree too. It's their business, after all.",
              "pergunta": "Listen. What did Mrs. Kim say about the shop owners?", "opcoes": ["I wouldn't support it unless the shop owners agree too. It's their business, after all.", "I would support it unless the shop owners disagree. It's their decision, after all.", "I wouldn't support it if the shop owners agree too. It's their street, after all."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "So what if we tried it", "pt": "Então e se a gente testasse" }, { "en": "for one month first?", "pt": "por um mês primeiro?" } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "All right.", "pt": "Está bem." }, { "en": "I'd agree to a trial month,", "pt": "Eu concordaria com um mês de teste," }, { "en": "but only with the shop owners' support.", "pt": "mas só com o apoio dos donos das lojas." } ] },
            { "tipo": "completar", "termo": "as long as", "pergunta": "Lia sums up Mrs. Kim's opinion. Complete her line:",
              "textoAntes": "So Mrs. Kim agrees,", "textoDepois": " the shop owners say yes.", "respostas": ["as long as", "if"], "dica": "It means \"only if\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "So Mrs. Kim agrees,", "pt": "Então a Mrs. Kim concorda," }, { "en": "as long as the shop owners", "pt": "desde que os donos das lojas" }, { "en": "say yes.", "pt": "digam sim." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Then I'll talk to the shop owners", "pt": "Então vou conversar com os donos das lojas" }, { "en": "this week.", "pt": "esta semana." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "And if they said yes,", "pt": "E se eles dissessem sim," }, { "en": "I'd be the first one", "pt": "eu seria a primeira" }, { "en": "walking down Hill Street!", "pt": "a descer a Hill Street a pé!" } ] }
          ],
          "vocabulario": [
            { "en": "were closed", "pt": "fosse fechada", "reforco": false },
            { "en": "unless", "pt": "a não ser que", "reforco": false },
            { "en": "wouldn't support", "pt": "não apoiaria", "reforco": false },
            { "en": "as long as", "pt": "desde que", "reforco": false },
            { "en": "trial month", "pt": "mês de teste", "reforco": false },
            { "en": "delivery trucks", "pt": "caminhões de entrega", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "If the street were for walking",
          "tituloPt": "Se a rua fosse só de pedestres",
          "situacao": "defender a rua só para pedestres no fim de semana",
          "passos": [
            { "tipo": "narracao", "texto": "At this week's meeting, Mr. Okafor presents a bold plan: closing Hill Street to cars on weekends. Mrs. Kim isn't convinced, but Noah likes the idea." },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "If Hill Street were closed to cars on weekends,", "pt": "Se a Hill Street fosse fechada para carros nos fins de semana," }, { "en": "families could walk and shop safely.", "pt": "as famílias poderiam passear e fazer compras com segurança." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "confusa", "trechos": [
              { "en": "But if the street were closed,", "pt": "Mas se a rua fosse fechada," }, { "en": "where would the delivery trucks go?", "pt": "para onde iriam os caminhões de entrega?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "They could deliver early,", "pt": "Eles poderiam entregar cedo," }, { "en": "before ten.", "pt": "antes das dez." }, { "en": "Many cities do that already.", "pt": "Muitas cidades já fazem isso." } ] },
            { "tipo": "compreensao", "termo": "were closed", "pergunta": "What is Mrs. Kim worried about?",
              "opcoes": ["Where the delivery trucks would go.", "How much the plan would cost.", "Who would clean the street."], "correta": 0 },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Exactly, Noah.", "pt": "Exatamente, Noah." }, { "en": "Trucks would be allowed in", "pt": "Os caminhões poderiam entrar" }, { "en": "as long as they left by ten.", "pt": "desde que saíssem até as dez." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "I wouldn't support it", "pt": "Eu não apoiaria" }, { "en": "unless the shop owners agree too.", "pt": "a não ser que os donos das lojas concordem também." }, { "en": "It's their business, after all.", "pt": "O negócio é deles, afinal." } ] },
            { "tipo": "suaVez", "termo": "unless", "pergunta": "Noah wants to answer Mrs. Kim's concern. What should he say?",
              "opcoes": ["If the shops sold more, I think they'd agree.", "If it rained, I would stay home.", "The shops are closed on Sundays."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "If the shops sold more,", "pt": "Se as lojas vendessem mais," }, { "en": "I think they'd agree.", "pt": "acho que eles concordariam." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "That's a good point.", "pt": "Bem lembrado." }, { "en": "The bakery on the corner", "pt": "A padaria da esquina" }, { "en": "doubled its sales", "pt": "dobrou as vendas" }, { "en": "during the street festival.", "pt": "durante a festa de rua." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "surpresa", "trechos": [
              { "en": "Did it really?", "pt": "Sério mesmo?" }, { "en": "I didn't know that.", "pt": "Eu não sabia disso." } ] },
            { "tipo": "escuta", "termo": "wouldn't support", "falante": "moradora", "audio": "I wouldn't support it unless the shop owners agree too. It's their business, after all.",
              "pergunta": "Listen. What did Mrs. Kim say about the shop owners?", "opcoes": ["I wouldn't support it unless the shop owners agree too. It's their business, after all.", "I would support it unless the shop owners disagree. It's their decision, after all.", "I wouldn't support it if the shop owners agree too. It's their street, after all."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "So what if we tried it", "pt": "Então e se a gente testasse" }, { "en": "for one month first?", "pt": "por um mês primeiro?" } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "All right.", "pt": "Está bem." }, { "en": "I'd agree to a trial month,", "pt": "Eu concordaria com um mês de teste," }, { "en": "but only with the shop owners' support.", "pt": "mas só com o apoio dos donos das lojas." } ] },
            { "tipo": "completar", "termo": "as long as", "pergunta": "Noah sums up Mrs. Kim's opinion. Complete his line:",
              "textoAntes": "So Mrs. Kim agrees,", "textoDepois": " the shop owners say yes.", "respostas": ["as long as", "if"], "dica": "It means \"only if\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "So Mrs. Kim agrees,", "pt": "Então a Mrs. Kim concorda," }, { "en": "as long as the shop owners", "pt": "desde que os donos das lojas" }, { "en": "say yes.", "pt": "digam sim." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Then I'll talk to the shop owners", "pt": "Então vou conversar com os donos das lojas" }, { "en": "this week.", "pt": "esta semana." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "And if they said yes,", "pt": "E se eles dissessem sim," }, { "en": "I'd be the first one", "pt": "eu seria a primeira" }, { "en": "walking down Hill Street!", "pt": "a descer a Hill Street a pé!" } ] }
          ],
          "vocabulario": [
            { "en": "were closed", "pt": "fosse fechada", "reforco": false },
            { "en": "unless", "pt": "a não ser que", "reforco": false },
            { "en": "wouldn't support", "pt": "não apoiaria", "reforco": false },
            { "en": "as long as", "pt": "desde que", "reforco": false },
            { "en": "trial month", "pt": "mês de teste", "reforco": false },
            { "en": "delivery trucks", "pt": "caminhões de entrega", "reforco": false }
          ]
        }
        """;
}
