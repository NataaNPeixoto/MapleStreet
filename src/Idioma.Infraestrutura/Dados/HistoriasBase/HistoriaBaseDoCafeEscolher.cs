namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Café ("Escolher": recomendação e comparativos, até 12 palavras por frase).
public static class HistoriaBaseDoCafeEscolher
{
    public const string Titulo = "Doce ou forte?";

    public const string Json = """
        {
          "titulo": "Sweet or strong?",
          "tituloPt": "Doce ou forte?",
          "situacao": "comparar duas bebidas novas",
          "passos": [
            { "tipo": "narracao", "texto": "Sábado de manhã. A Lia volta ao Maple Café, mas hoje ela quer experimentar algo diferente." },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Morning, Lia!", "pt": "Bom dia, Lia!" }, { "en": "The usual", "pt": "O de sempre," }, { "en": "cinnamon latte?", "pt": "latte de canela?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Hmm,", "pt": "Hum," }, { "en": "not today.", "pt": "hoje não." }, { "en": "I want", "pt": "Eu quero" }, { "en": "something new.", "pt": "algo novo." } ] },
            { "tipo": "suaVez", "termo": "recommend", "pergunta": "A Lia quer uma sugestão do Marcus. O que ela deveria dizer?",
              "opcoes": ["What would you recommend?", "See you tomorrow, Marcus!", "I don't like coffee."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "What would you", "pt": "O que você" }, { "en": "recommend?", "pt": "recomendaria?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "We have", "pt": "Temos" }, { "en": "two new drinks:", "pt": "duas bebidas novas:" }, { "en": "a honey latte", "pt": "um latte de mel" }, { "en": "and a mocha.", "pt": "e um mocha." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "The mocha", "pt": "O mocha" }, { "en": "is sweeter,", "pt": "é mais doce," }, { "en": "but the honey latte", "pt": "mas o latte de mel" }, { "en": "is lighter.", "pt": "é mais leve." } ] },
            { "tipo": "compreensao", "termo": "sweeter", "pergunta": "Segundo o Marcus, qual das bebidas novas é mais doce?",
              "opcoes": ["O mocha", "O latte de mel", "As duas são iguais"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Which one", "pt": "Qual deles" }, { "en": "is stronger?", "pt": "é mais forte?" } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "The mocha.", "pt": "O mocha." }, { "en": "It has", "pt": "Ele tem" }, { "en": "an extra shot", "pt": "uma dose extra" }, { "en": "of espresso.", "pt": "de espresso." } ] },
            { "tipo": "escuta", "termo": "an extra shot", "falante": "marcus", "audio": "an extra shot",
              "pergunta": "Ouça e escolha o que o mocha tem a mais", "opcoes": ["an extra cookie", "an extra shot", "a little sugar"], "correta": 1 },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "Would you like", "pt": "Você gostaria" }, { "en": "to try", "pt": "de provar" }, { "en": "a little first?", "pt": "um pouquinho antes?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Yes, please!", "pt": "Sim, por favor!" }, { "en": "Mmm,", "pt": "Hum," }, { "en": "it's really good.", "pt": "está muito bom." } ] },
            { "tipo": "completar", "termo": "better", "pergunta": "A Lia gostou do mocha. Complete a fala dela:",
              "textoAntes": "It's", "textoDepois": "than my usual latte.", "respostas": ["better"], "dica": "Em português: \"melhor\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "It's better", "pt": "É melhor" }, { "en": "than my usual latte.", "pt": "que o meu latte de sempre." } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Great choice!", "pt": "Ótima escolha!" }, { "en": "One mocha", "pt": "Um mocha" }, { "en": "coming right up.", "pt": "saindo já." } ] }
          ],
          "vocabulario": [
            { "en": "recommend", "pt": "recomendar", "reforco": false },
            { "en": "sweeter", "pt": "mais doce", "reforco": false },
            { "en": "which one", "pt": "qual (deles)", "reforco": false },
            { "en": "an extra shot", "pt": "uma dose extra (de café)", "reforco": false },
            { "en": "better", "pt": "melhor", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Sweet or strong?",
          "tituloPt": "Doce ou forte?",
          "situacao": "comparar duas bebidas novas",
          "passos": [
            { "tipo": "narracao", "texto": "Sábado de manhã. O Noah volta ao Maple Café, mas hoje ele quer experimentar algo diferente." },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Morning, Noah!", "pt": "Bom dia, Noah!" }, { "en": "The usual", "pt": "O de sempre," }, { "en": "cinnamon latte?", "pt": "latte de canela?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Hmm,", "pt": "Hum," }, { "en": "not today.", "pt": "hoje não." }, { "en": "I want", "pt": "Eu quero" }, { "en": "something new.", "pt": "algo novo." } ] },
            { "tipo": "suaVez", "termo": "recommend", "pergunta": "O Noah quer uma sugestão do Marcus. O que ele deveria dizer?",
              "opcoes": ["What would you recommend?", "See you tomorrow, Marcus!", "I don't like coffee."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "What would you", "pt": "O que você" }, { "en": "recommend?", "pt": "recomendaria?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "We have", "pt": "Temos" }, { "en": "two new drinks:", "pt": "duas bebidas novas:" }, { "en": "a honey latte", "pt": "um latte de mel" }, { "en": "and a mocha.", "pt": "e um mocha." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "The mocha", "pt": "O mocha" }, { "en": "is sweeter,", "pt": "é mais doce," }, { "en": "but the honey latte", "pt": "mas o latte de mel" }, { "en": "is lighter.", "pt": "é mais leve." } ] },
            { "tipo": "compreensao", "termo": "sweeter", "pergunta": "Segundo o Marcus, qual das bebidas novas é mais doce?",
              "opcoes": ["O mocha", "O latte de mel", "As duas são iguais"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Which one", "pt": "Qual deles" }, { "en": "is stronger?", "pt": "é mais forte?" } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "The mocha.", "pt": "O mocha." }, { "en": "It has", "pt": "Ele tem" }, { "en": "an extra shot", "pt": "uma dose extra" }, { "en": "of espresso.", "pt": "de espresso." } ] },
            { "tipo": "escuta", "termo": "an extra shot", "falante": "marcus", "audio": "an extra shot",
              "pergunta": "Ouça e escolha o que o mocha tem a mais", "opcoes": ["an extra cookie", "an extra shot", "a little sugar"], "correta": 1 },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "Would you like", "pt": "Você gostaria" }, { "en": "to try", "pt": "de provar" }, { "en": "a little first?", "pt": "um pouquinho antes?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Yes, please!", "pt": "Sim, por favor!" }, { "en": "Mmm,", "pt": "Hum," }, { "en": "it's really good.", "pt": "está muito bom." } ] },
            { "tipo": "completar", "termo": "better", "pergunta": "O Noah gostou do mocha. Complete a fala dele:",
              "textoAntes": "It's", "textoDepois": "than my usual latte.", "respostas": ["better"], "dica": "Em português: \"melhor\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "It's better", "pt": "É melhor" }, { "en": "than my usual latte.", "pt": "que o meu latte de sempre." } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Great choice!", "pt": "Ótima escolha!" }, { "en": "One mocha", "pt": "Um mocha" }, { "en": "coming right up.", "pt": "saindo já." } ] }
          ],
          "vocabulario": [
            { "en": "recommend", "pt": "recomendar", "reforco": false },
            { "en": "sweeter", "pt": "mais doce", "reforco": false },
            { "en": "which one", "pt": "qual (deles)", "reforco": false },
            { "en": "an extra shot", "pt": "uma dose extra (de café)", "reforco": false },
            { "en": "better", "pt": "melhor", "reforco": false }
          ]
        }
        """;
}
