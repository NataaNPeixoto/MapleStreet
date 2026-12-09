namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Mercado ("Quantidades": how much/many, a dozen, a bag of, preços; até 12 palavras por frase).
public static class HistoriaBaseDoMercadoQuantidades
{
    public const string Titulo = "Panquecas para quatro";

    public const string Json = """
        {
          "titulo": "Pancakes for four",
          "tituloPt": "Panquecas para quatro",
          "situacao": "comprar ingredientes para uma receita",
          "passos": [
            { "tipo": "narracao", "texto": "A Grace vai fazer panquecas para o Theo e três amigos dele. Ela e a Lia voltam ao Fresh Market para comprar o que falta." },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Pancakes for four kids!", "pt": "Panquecas para quatro crianças!" }, { "en": "We need eggs, milk,", "pt": "Precisamos de ovos, leite" }, { "en": "and some blueberries.", "pt": "e alguns mirtilos." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "How many eggs", "pt": "De quantos ovos" }, { "en": "do we need?", "pt": "a gente precisa?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "neutra", "trechos": [
              { "en": "Six eggs are enough.", "pt": "Seis ovos bastam." }, { "en": "So,", "pt": "Então," }, { "en": "half a dozen.", "pt": "meia dúzia." } ] },
            { "tipo": "compreensao", "termo": "half a dozen", "pergunta": "Quantos ovos a Grace diz que bastam?",
              "opcoes": ["Seis", "Doze", "Quatro"], "correta": 0 },
            { "tipo": "narracao", "texto": "Na banca de frutas, os mirtilos estão sem etiqueta de preço. A Rosa está repondo as caixinhas." },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Hi again, Lia!", "pt": "Oi de novo, Lia!" }, { "en": "Looking for something?", "pt": "Procurando alguma coisa?" } ] },
            { "tipo": "suaVez", "termo": "how much", "pergunta": "A Lia quer saber o preço dos mirtilos. O que ela deveria perguntar à Rosa?",
              "opcoes": ["How much are the blueberries?", "How many blueberries are there?", "Where are the blueberries?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "How much are", "pt": "Quanto custam" }, { "en": "the blueberries?", "pt": "os mirtilos?" } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "They're four dollars a box.", "pt": "Custam quatro dólares a caixinha." }, { "en": "Two boxes are", "pt": "Duas caixinhas saem por" }, { "en": "seven dollars.", "pt": "sete dólares." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Two boxes, then.", "pt": "Duas caixinhas, então." }, { "en": "The kids eat a lot!", "pt": "As crianças comem muito!" } ] },
            { "tipo": "escuta", "termo": "four dollars a box", "falante": "caixa", "audio": "four dollars a box",
              "pergunta": "Ouça e escolha quanto custa uma caixinha de mirtilos", "opcoes": ["four dollars a box", "two dollars a box", "four dollars a pound"], "correta": 0 },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "Do you need", "pt": "Vocês precisam" }, { "en": "a bag of flour too?", "pt": "de um pacote de farinha também?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Hmm,", "pt": "Hum," }, { "en": "I'm not sure.", "pt": "não tenho certeza." }, { "en": "Grace, how much flour", "pt": "Grace, quanta farinha" }, { "en": "do you have?", "pt": "você tem?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "neutra", "trechos": [
              { "en": "Only a little.", "pt": "Só um pouquinho." }, { "en": "Let's buy a small bag.", "pt": "Vamos comprar um pacote pequeno." } ] },
            { "tipo": "completar", "termo": "a bag of", "pergunta": "A Grace tem pouca farinha. Complete o pedido da Lia à Rosa:",
              "textoAntes": "We need a", "textoDepois": "of flour, please.", "respostas": ["bag"], "dica": "Em português: \"um pacote de\" é \"a ... of\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "We need a bag", "pt": "Precisamos de um pacote" }, { "en": "of flour, please.", "pt": "de farinha, por favor." } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Here you go.", "pt": "Aqui está." }, { "en": "Eggs, milk, blueberries, and flour.", "pt": "Ovos, leite, mirtilos e farinha." }, { "en": "Enjoy the pancakes!", "pt": "Bom proveito com as panquecas!" } ] }
          ],
          "vocabulario": [
            { "en": "how many", "pt": "quantos", "reforco": false },
            { "en": "half a dozen", "pt": "meia dúzia", "reforco": false },
            { "en": "how much", "pt": "quanto (custa) / quanto de", "reforco": false },
            { "en": "four dollars a box", "pt": "quatro dólares a caixinha", "reforco": false },
            { "en": "a bag of", "pt": "um pacote de", "reforco": false },
            { "en": "enough", "pt": "suficiente / bastar", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Pancakes for four",
          "tituloPt": "Panquecas para quatro",
          "situacao": "comprar ingredientes para uma receita",
          "passos": [
            { "tipo": "narracao", "texto": "A Grace vai fazer panquecas para o Theo e três amigos dele. Ela e o Noah voltam ao Fresh Market para comprar o que falta." },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Pancakes for four kids!", "pt": "Panquecas para quatro crianças!" }, { "en": "We need eggs, milk,", "pt": "Precisamos de ovos, leite" }, { "en": "and some blueberries.", "pt": "e alguns mirtilos." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "How many eggs", "pt": "De quantos ovos" }, { "en": "do we need?", "pt": "a gente precisa?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "neutra", "trechos": [
              { "en": "Six eggs are enough.", "pt": "Seis ovos bastam." }, { "en": "So,", "pt": "Então," }, { "en": "half a dozen.", "pt": "meia dúzia." } ] },
            { "tipo": "compreensao", "termo": "half a dozen", "pergunta": "Quantos ovos a Grace diz que bastam?",
              "opcoes": ["Seis", "Doze", "Quatro"], "correta": 0 },
            { "tipo": "narracao", "texto": "Na banca de frutas, os mirtilos estão sem etiqueta de preço. A Rosa está repondo as caixinhas." },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Hi again, Noah!", "pt": "Oi de novo, Noah!" }, { "en": "Looking for something?", "pt": "Procurando alguma coisa?" } ] },
            { "tipo": "suaVez", "termo": "how much", "pergunta": "O Noah quer saber o preço dos mirtilos. O que ele deveria perguntar à Rosa?",
              "opcoes": ["How much are the blueberries?", "How many blueberries are there?", "Where are the blueberries?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "How much are", "pt": "Quanto custam" }, { "en": "the blueberries?", "pt": "os mirtilos?" } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "They're four dollars a box.", "pt": "Custam quatro dólares a caixinha." }, { "en": "Two boxes are", "pt": "Duas caixinhas saem por" }, { "en": "seven dollars.", "pt": "sete dólares." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Two boxes, then.", "pt": "Duas caixinhas, então." }, { "en": "The kids eat a lot!", "pt": "As crianças comem muito!" } ] },
            { "tipo": "escuta", "termo": "four dollars a box", "falante": "caixa", "audio": "four dollars a box",
              "pergunta": "Ouça e escolha quanto custa uma caixinha de mirtilos", "opcoes": ["four dollars a box", "two dollars a box", "four dollars a pound"], "correta": 0 },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "Do you need", "pt": "Vocês precisam" }, { "en": "a bag of flour too?", "pt": "de um pacote de farinha também?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Hmm,", "pt": "Hum," }, { "en": "I'm not sure.", "pt": "não tenho certeza." }, { "en": "Grace, how much flour", "pt": "Grace, quanta farinha" }, { "en": "do you have?", "pt": "você tem?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "neutra", "trechos": [
              { "en": "Only a little.", "pt": "Só um pouquinho." }, { "en": "Let's buy a small bag.", "pt": "Vamos comprar um pacote pequeno." } ] },
            { "tipo": "completar", "termo": "a bag of", "pergunta": "A Grace tem pouca farinha. Complete o pedido do Noah à Rosa:",
              "textoAntes": "We need a", "textoDepois": "of flour, please.", "respostas": ["bag"], "dica": "Em português: \"um pacote de\" é \"a ... of\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "We need a bag", "pt": "Precisamos de um pacote" }, { "en": "of flour, please.", "pt": "de farinha, por favor." } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Here you go.", "pt": "Aqui está." }, { "en": "Eggs, milk, blueberries, and flour.", "pt": "Ovos, leite, mirtilos e farinha." }, { "en": "Enjoy the pancakes!", "pt": "Bom proveito com as panquecas!" } ] }
          ],
          "vocabulario": [
            { "en": "how many", "pt": "quantos", "reforco": false },
            { "en": "half a dozen", "pt": "meia dúzia", "reforco": false },
            { "en": "how much", "pt": "quanto (custa) / quanto de", "reforco": false },
            { "en": "four dollars a box", "pt": "quatro dólares a caixinha", "reforco": false },
            { "en": "a bag of", "pt": "um pacote de", "reforco": false },
            { "en": "enough", "pt": "suficiente / bastar", "reforco": false }
          ]
        }
        """;
}
