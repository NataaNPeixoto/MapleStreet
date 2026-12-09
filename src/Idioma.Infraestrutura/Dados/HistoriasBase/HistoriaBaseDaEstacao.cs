namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 da Estação ("Passagem": bilhete, one-way/round-trip, horas; até 10 palavras por frase).
public static class HistoriaBaseDaEstacao
{
    public const string Titulo = "Dois bilhetes para o centro";

    public const string Json = """
        {
          "titulo": "Two tickets downtown",
          "tituloPt": "Dois bilhetes para o centro",
          "situacao": "comprar ida e volta",
          "passos": [
            { "tipo": "narracao", "texto": "Sábado de manhã. A Grace pediu para a Lia levar o Theo ao museu de ciências, no centro. Os dois chegam à estação da Maple Street." },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "Can we take the train?", "pt": "A gente pode ir de trem?" }, { "en": "I love trains!", "pt": "Eu adoro trem!" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Yes!", "pt": "Sim!" }, { "en": "But first,", "pt": "Mas primeiro" }, { "en": "we need tickets.", "pt": "a gente precisa de bilhetes." } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "Good morning.", "pt": "Bom dia." }, { "en": "Where are you going today?", "pt": "Para onde vocês vão hoje?" } ] },
            { "tipo": "suaVez", "termo": "round-trip", "pergunta": "A Lia e o Theo vão ao centro e voltam à tarde. O que a Lia deveria pedir ao Frank?",
              "opcoes": ["Two round-trip tickets downtown, please.", "Two one-way tickets downtown, please.", "One coffee to go, please."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Two round-trip tickets", "pt": "Dois bilhetes de ida e volta" }, { "en": "downtown, please.", "pt": "para o centro, por favor." } ] } },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "One adult and one child.", "pt": "Um adulto e uma criança." }, { "en": "That's twelve dollars.", "pt": "São doze dólares." } ] },
            { "tipo": "fala", "falante": "theo", "emocao": "confusa", "trechos": [
              { "en": "Why is my ticket", "pt": "Por que o meu bilhete" }, { "en": "cheaper?", "pt": "é mais barato?" } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "feliz", "trechos": [
              { "en": "Kids pay half price,", "pt": "Criança paga meia," }, { "en": "young man.", "pt": "rapazinho." } ] },
            { "tipo": "compreensao", "termo": "half price", "pergunta": "Por que o bilhete do Theo é mais barato?",
              "opcoes": ["Criança paga metade do preço", "O Theo vai só de ida", "O trem do Theo é mais lento"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "When's the next train?", "pt": "Quando sai o próximo trem?" } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "The next train leaves", "pt": "O próximo trem sai" }, { "en": "at ten fifteen.", "pt": "às dez e quinze." }, { "en": "Platform two.", "pt": "Plataforma dois." } ] },
            { "tipo": "escuta", "termo": "at ten fifteen", "falante": "bilheteiro", "audio": "at ten fifteen",
              "pergunta": "Ouça e escolha a hora do próximo trem", "opcoes": ["at ten fifty", "at two fifteen", "at ten fifteen"], "correta": 2 },
            { "tipo": "fala", "falante": "theo", "emocao": "surpresa", "trechos": [
              { "en": "That's in five minutes!", "pt": "É daqui a cinco minutos!" }, { "en": "Can we run?", "pt": "A gente pode correr?" } ] },
            { "tipo": "completar", "termo": "platform", "pergunta": "O Theo quer correr. Complete a fala da Lia sobre de onde o trem sai:",
              "textoAntes": "Don't run, Theo. Our train is on", "textoDepois": "two.", "respostas": ["platform"], "dica": "Em português: \"plataforma\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Don't run, Theo.", "pt": "Não corre, Theo." }, { "en": "Our train is", "pt": "O nosso trem está" }, { "en": "on platform two.", "pt": "na plataforma dois." } ] } },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "feliz", "trechos": [
              { "en": "Have fun", "pt": "Divirtam-se" }, { "en": "at the museum!", "pt": "no museu!" } ] }
          ],
          "vocabulario": [
            { "en": "round-trip", "pt": "ida e volta", "reforco": false },
            { "en": "one-way", "pt": "só de ida", "reforco": false },
            { "en": "half price", "pt": "metade do preço, meia", "reforco": false },
            { "en": "next train", "pt": "próximo trem", "reforco": false },
            { "en": "at ten fifteen", "pt": "às dez e quinze", "reforco": false },
            { "en": "platform", "pt": "plataforma", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Two tickets downtown",
          "tituloPt": "Dois bilhetes para o centro",
          "situacao": "comprar ida e volta",
          "passos": [
            { "tipo": "narracao", "texto": "Sábado de manhã. A Grace pediu para o Noah levar o Theo ao museu de ciências, no centro. Os dois chegam à estação da Maple Street." },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "Can we take the train?", "pt": "A gente pode ir de trem?" }, { "en": "I love trains!", "pt": "Eu adoro trem!" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Yes!", "pt": "Sim!" }, { "en": "But first,", "pt": "Mas primeiro" }, { "en": "we need tickets.", "pt": "a gente precisa de bilhetes." } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "Good morning.", "pt": "Bom dia." }, { "en": "Where are you going today?", "pt": "Para onde vocês vão hoje?" } ] },
            { "tipo": "suaVez", "termo": "round-trip", "pergunta": "O Noah e o Theo vão ao centro e voltam à tarde. O que o Noah deveria pedir ao Frank?",
              "opcoes": ["Two round-trip tickets downtown, please.", "Two one-way tickets downtown, please.", "One coffee to go, please."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Two round-trip tickets", "pt": "Dois bilhetes de ida e volta" }, { "en": "downtown, please.", "pt": "para o centro, por favor." } ] } },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "One adult and one child.", "pt": "Um adulto e uma criança." }, { "en": "That's twelve dollars.", "pt": "São doze dólares." } ] },
            { "tipo": "fala", "falante": "theo", "emocao": "confusa", "trechos": [
              { "en": "Why is my ticket", "pt": "Por que o meu bilhete" }, { "en": "cheaper?", "pt": "é mais barato?" } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "feliz", "trechos": [
              { "en": "Kids pay half price,", "pt": "Criança paga meia," }, { "en": "young man.", "pt": "rapazinho." } ] },
            { "tipo": "compreensao", "termo": "half price", "pergunta": "Por que o bilhete do Theo é mais barato?",
              "opcoes": ["Criança paga metade do preço", "O Theo vai só de ida", "O trem do Theo é mais lento"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "When's the next train?", "pt": "Quando sai o próximo trem?" } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "The next train leaves", "pt": "O próximo trem sai" }, { "en": "at ten fifteen.", "pt": "às dez e quinze." }, { "en": "Platform two.", "pt": "Plataforma dois." } ] },
            { "tipo": "escuta", "termo": "at ten fifteen", "falante": "bilheteiro", "audio": "at ten fifteen",
              "pergunta": "Ouça e escolha a hora do próximo trem", "opcoes": ["at ten fifty", "at two fifteen", "at ten fifteen"], "correta": 2 },
            { "tipo": "fala", "falante": "theo", "emocao": "surpresa", "trechos": [
              { "en": "That's in five minutes!", "pt": "É daqui a cinco minutos!" }, { "en": "Can we run?", "pt": "A gente pode correr?" } ] },
            { "tipo": "completar", "termo": "platform", "pergunta": "O Theo quer correr. Complete a fala do Noah sobre de onde o trem sai:",
              "textoAntes": "Don't run, Theo. Our train is on", "textoDepois": "two.", "respostas": ["platform"], "dica": "Em português: \"plataforma\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Don't run, Theo.", "pt": "Não corre, Theo." }, { "en": "Our train is", "pt": "O nosso trem está" }, { "en": "on platform two.", "pt": "na plataforma dois." } ] } },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "feliz", "trechos": [
              { "en": "Have fun", "pt": "Divirtam-se" }, { "en": "at the museum!", "pt": "no museu!" } ] }
          ],
          "vocabulario": [
            { "en": "round-trip", "pt": "ida e volta", "reforco": false },
            { "en": "one-way", "pt": "só de ida", "reforco": false },
            { "en": "half price", "pt": "metade do preço, meia", "reforco": false },
            { "en": "next train", "pt": "próximo trem", "reforco": false },
            { "en": "at ten fifteen", "pt": "às dez e quinze", "reforco": false },
            { "en": "platform", "pt": "plataforma", "reforco": false }
          ]
        }
        """;
}
