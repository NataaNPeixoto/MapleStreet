namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Café ("Resolver": passado simples e "Could you...?", até 14 palavras por frase).
public static class HistoriaBaseDoCafeResolver
{
    public const string Titulo = "Uma manhã de erros";

    public const string Json = """
        {
          "titulo": "A morning of mistakes",
          "tituloPt": "Uma manhã de erros",
          "situacao": "receber a bebida errada e o troco errado",
          "passos": [
            { "tipo": "narracao", "texto": "Segunda-feira, hora do rush. O Maple Café está cheio, e o Marcus corre de um lado para o outro." },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "Here's your drink,", "pt": "Aqui está a sua bebida," }, { "en": "Lia.", "pt": "Lia." }, { "en": "Sorry", "pt": "Desculpa" }, { "en": "for the wait!", "pt": "pela demora!" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Thanks, but", "pt": "Obrigada, mas" }, { "en": "this is", "pt": "isto é" }, { "en": "hot chocolate.", "pt": "chocolate quente." }, { "en": "I ordered", "pt": "Eu pedi" }, { "en": "an iced coffee.", "pt": "um café gelado." } ] },
            { "tipo": "compreensao", "termo": "ordered", "pergunta": "Qual é o problema com a bebida da Lia?",
              "opcoes": ["Ela pediu um café gelado, mas recebeu chocolate quente", "A bebida chegou fria demais", "O Marcus esqueceu o pedido dela"], "correta": 0 },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh no,", "pt": "Ah, não," }, { "en": "you're right!", "pt": "você tem razão!" }, { "en": "I mixed up", "pt": "Eu troquei" }, { "en": "the orders.", "pt": "os pedidos." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "I'll make", "pt": "Vou fazer" }, { "en": "your iced coffee", "pt": "o seu café gelado" }, { "en": "right now.", "pt": "agora mesmo." } ] },
            { "tipo": "narracao", "texto": "Pouco depois, o café gelado fica pronto, e a Lia vai pagar." },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "That's four dollars,", "pt": "São quatro dólares," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Here's", "pt": "Aqui está" }, { "en": "a twenty.", "pt": "uma nota de vinte." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thanks!", "pt": "Obrigado!" }, { "en": "Here's your change:", "pt": "Aqui está o seu troco:" }, { "en": "six dollars.", "pt": "seis dólares." } ] },
            { "tipo": "escuta", "termo": "six dollars", "falante": "marcus", "audio": "six dollars",
              "pergunta": "Ouça e escolha quanto de troco o Marcus deu à Lia", "opcoes": ["sixteen dollars", "sixty dollars", "six dollars"], "correta": 2 },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Hmm, wait.", "pt": "Hum, espera." }, { "en": "I gave you", "pt": "Eu te dei" }, { "en": "twenty dollars.", "pt": "vinte dólares." } ] },
            { "tipo": "suaVez", "termo": "could you", "pergunta": "O troco certo é dezesseis dólares. O que a Lia deveria dizer ao Marcus?",
              "opcoes": ["Could you check my change, please?", "Could you make it a large, please?", "Keep the change, Marcus!"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Could you check", "pt": "Você poderia conferir" }, { "en": "my change,", "pt": "o meu troco," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh!", "pt": "Ah!" }, { "en": "You're right.", "pt": "Você tem razão." }, { "en": "Sixteen dollars,", "pt": "Dezesseis dólares," }, { "en": "not six.", "pt": "não seis." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "triste", "trechos": [
              { "en": "I'm so sorry.", "pt": "Me desculpa mesmo." }, { "en": "Two mistakes", "pt": "Dois erros" }, { "en": "in one morning!", "pt": "numa manhã só!" } ] },
            { "tipo": "completar", "termo": "it happens", "pergunta": "A Lia tranquiliza o Marcus. Complete a fala dela:",
              "textoAntes": "Don't worry. It", "textoDepois": "!", "respostas": ["happens"], "dica": "Em português: \"Acontece!\"",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Don't worry.", "pt": "Não se preocupe." }, { "en": "It happens!", "pt": "Acontece!" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Lia.", "pt": "Obrigado, Lia." }, { "en": "Your next coffee", "pt": "O seu próximo café" }, { "en": "is on me!", "pt": "é por minha conta!" } ] }
          ],
          "vocabulario": [
            { "en": "ordered", "pt": "pedi (passado de order)", "reforco": false },
            { "en": "mixed up", "pt": "troquei, confundi", "reforco": false },
            { "en": "six dollars", "pt": "seis dólares", "reforco": false },
            { "en": "could you", "pt": "você poderia", "reforco": false },
            { "en": "it happens", "pt": "acontece", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A morning of mistakes",
          "tituloPt": "Uma manhã de erros",
          "situacao": "receber a bebida errada e o troco errado",
          "passos": [
            { "tipo": "narracao", "texto": "Segunda-feira, hora do rush. O Maple Café está cheio, e o Marcus corre de um lado para o outro." },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "Here's your drink,", "pt": "Aqui está a sua bebida," }, { "en": "Noah.", "pt": "Noah." }, { "en": "Sorry", "pt": "Desculpa" }, { "en": "for the wait!", "pt": "pela demora!" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Thanks, but", "pt": "Obrigado, mas" }, { "en": "this is", "pt": "isto é" }, { "en": "hot chocolate.", "pt": "chocolate quente." }, { "en": "I ordered", "pt": "Eu pedi" }, { "en": "an iced coffee.", "pt": "um café gelado." } ] },
            { "tipo": "compreensao", "termo": "ordered", "pergunta": "Qual é o problema com a bebida do Noah?",
              "opcoes": ["Ele pediu um café gelado, mas recebeu chocolate quente", "A bebida chegou fria demais", "O Marcus esqueceu o pedido dele"], "correta": 0 },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh no,", "pt": "Ah, não," }, { "en": "you're right!", "pt": "você tem razão!" }, { "en": "I mixed up", "pt": "Eu troquei" }, { "en": "the orders.", "pt": "os pedidos." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "I'll make", "pt": "Vou fazer" }, { "en": "your iced coffee", "pt": "o seu café gelado" }, { "en": "right now.", "pt": "agora mesmo." } ] },
            { "tipo": "narracao", "texto": "Pouco depois, o café gelado fica pronto, e o Noah vai pagar." },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "That's four dollars,", "pt": "São quatro dólares," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Here's", "pt": "Aqui está" }, { "en": "a twenty.", "pt": "uma nota de vinte." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thanks!", "pt": "Obrigado!" }, { "en": "Here's your change:", "pt": "Aqui está o seu troco:" }, { "en": "six dollars.", "pt": "seis dólares." } ] },
            { "tipo": "escuta", "termo": "six dollars", "falante": "marcus", "audio": "six dollars",
              "pergunta": "Ouça e escolha quanto de troco o Marcus deu ao Noah", "opcoes": ["sixteen dollars", "sixty dollars", "six dollars"], "correta": 2 },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Hmm, wait.", "pt": "Hum, espera." }, { "en": "I gave you", "pt": "Eu te dei" }, { "en": "twenty dollars.", "pt": "vinte dólares." } ] },
            { "tipo": "suaVez", "termo": "could you", "pergunta": "O troco certo é dezesseis dólares. O que o Noah deveria dizer ao Marcus?",
              "opcoes": ["Could you check my change, please?", "Could you make it a large, please?", "Keep the change, Marcus!"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Could you check", "pt": "Você poderia conferir" }, { "en": "my change,", "pt": "o meu troco," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh!", "pt": "Ah!" }, { "en": "You're right.", "pt": "Você tem razão." }, { "en": "Sixteen dollars,", "pt": "Dezesseis dólares," }, { "en": "not six.", "pt": "não seis." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "triste", "trechos": [
              { "en": "I'm so sorry.", "pt": "Me desculpa mesmo." }, { "en": "Two mistakes", "pt": "Dois erros" }, { "en": "in one morning!", "pt": "numa manhã só!" } ] },
            { "tipo": "completar", "termo": "it happens", "pergunta": "O Noah tranquiliza o Marcus. Complete a fala dele:",
              "textoAntes": "Don't worry. It", "textoDepois": "!", "respostas": ["happens"], "dica": "Em português: \"Acontece!\"",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Don't worry.", "pt": "Não se preocupe." }, { "en": "It happens!", "pt": "Acontece!" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Noah.", "pt": "Obrigado, Noah." }, { "en": "Your next coffee", "pt": "O seu próximo café" }, { "en": "is on me!", "pt": "é por minha conta!" } ] }
          ],
          "vocabulario": [
            { "en": "ordered", "pt": "pedi (passado de order)", "reforco": false },
            { "en": "mixed up", "pt": "troquei, confundi", "reforco": false },
            { "en": "six dollars", "pt": "seis dólares", "reforco": false },
            { "en": "could you", "pt": "você poderia", "reforco": false },
            { "en": "it happens", "pt": "acontece", "reforco": false }
          ]
        }
        """;
}
