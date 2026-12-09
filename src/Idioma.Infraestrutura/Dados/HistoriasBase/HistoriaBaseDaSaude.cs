namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o tema Saúde e farmácia: reserva de segurança quando a IA não entrega.
public static class HistoriaBaseDaSaude
{
    public const string Titulo = "Uma dor de cabeça chata";

    public const string Json = """
        {
          "titulo": "A bad headache",
          "tituloPt": "Uma dor de cabeça chata",
          "situacao": "entender a posologia",
          "passos": [
            { "tipo": "narracao", "texto": "Lia acorda com dor de cabeça e se sentindo quente. No corredor do prédio, ela encontra a Priya, a vizinha médica." },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Morning, Lia.", "pt": "Bom dia, Lia." }, { "en": "Are you okay?", "pt": "Você está bem?" }, { "en": "You look tired.", "pt": "Você parece cansada." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Not really.", "pt": "Não muito." }, { "en": "I have a headache,", "pt": "Estou com dor de cabeça," }, { "en": "and I feel hot.", "pt": "e estou me sentindo quente." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Let me check.", "pt": "Deixa eu ver." }, { "en": "Hmm,", "pt": "Hum," }, { "en": "you have", "pt": "você está com" }, { "en": "a low fever.", "pt": "uma febre baixa." } ] },
            { "tipo": "compreensao", "termo": "fever", "pergunta": "O que a Priya descobriu?",
              "opcoes": ["A Lia está com uma febre baixa", "A Lia precisa ir ao hospital agora", "A Lia não tem nada"], "correta": 0 },
            { "tipo": "fala", "falante": "priya", "emocao": "feliz", "trechos": [
              { "en": "Don't worry.", "pt": "Não se preocupe." }, { "en": "Get some medicine", "pt": "Compre um remédio" }, { "en": "at the pharmacy", "pt": "na farmácia" }, { "en": "and rest today.", "pt": "e descanse hoje." } ] },
            { "tipo": "narracao", "texto": "Na farmácia da esquina, Mr. Lee está atrás do balcão." },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Hello.", "pt": "Olá." }, { "en": "How can I", "pt": "Como posso" }, { "en": "help you?", "pt": "ajudar?" } ] },
            { "tipo": "suaVez", "termo": "headache", "pergunta": "O que a Lia deveria dizer ao Mr. Lee?",
              "opcoes": ["I have a headache and a fever.", "I'd like a cinnamon latte.", "I have a meeting at ten."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "triste", "trechos": [
                { "en": "I have a headache", "pt": "Estou com dor de cabeça" }, { "en": "and a fever.", "pt": "e febre." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Certo." }, { "en": "These are for", "pt": "Estes são para" }, { "en": "fever and pain.", "pt": "febre e dor." }, { "en": "Take two tablets", "pt": "Tome dois comprimidos" }, { "en": "every six hours.", "pt": "a cada seis horas." } ] },
            { "tipo": "escuta", "termo": "every six hours", "falante": "farmaceutico", "audio": "every six hours",
              "pergunta": "Ouça e escolha de quanto em quanto tempo a Lia deve tomar o remédio", "opcoes": ["every two hours", "six times a day", "every six hours"], "correta": 2 },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Let's check.", "pt": "Vamos conferir." }, { "en": "How many tablets", "pt": "Quantos comprimidos" }, { "en": "do you take?", "pt": "você toma?" } ] },
            { "tipo": "completar", "termo": "tablets", "pergunta": "Complete a resposta da Lia:",
              "textoAntes": "I take two", "textoDepois": "every six hours.", "respostas": ["tablets"], "dica": "Em português: \"comprimidos\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I take two tablets", "pt": "Eu tomo dois comprimidos" }, { "en": "every six hours.", "pt": "a cada seis horas." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "feliz", "trechos": [
              { "en": "That's right.", "pt": "Isso mesmo." }, { "en": "And drink", "pt": "E beba" }, { "en": "lots of water.", "pt": "bastante água." }, { "en": "Feel better soon!", "pt": "Melhoras!" } ] },
            { "tipo": "narracao", "texto": "À noite, a Priya bate na porta da Lia para saber como ela está." },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "How are you", "pt": "Como você está" }, { "en": "feeling now?", "pt": "se sentindo agora?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Much better,", "pt": "Bem melhor," }, { "en": "thanks!", "pt": "obrigada!" }, { "en": "The fever is gone.", "pt": "A febre passou." } ] }
          ],
          "vocabulario": [
            { "en": "fever", "pt": "febre", "reforco": false },
            { "en": "headache", "pt": "dor de cabeça", "reforco": false },
            { "en": "every six hours", "pt": "a cada seis horas", "reforco": false },
            { "en": "tablets", "pt": "comprimidos", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A bad headache",
          "tituloPt": "Uma dor de cabeça chata",
          "situacao": "entender a posologia",
          "passos": [
            { "tipo": "narracao", "texto": "Noah acorda com dor de cabeça e se sentindo quente. No corredor do prédio, ele encontra a Priya, a vizinha médica." },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Morning, Noah.", "pt": "Bom dia, Noah." }, { "en": "Are you okay?", "pt": "Você está bem?" }, { "en": "You look tired.", "pt": "Você parece cansado." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Not really.", "pt": "Não muito." }, { "en": "I have a headache,", "pt": "Estou com dor de cabeça," }, { "en": "and I feel hot.", "pt": "e estou me sentindo quente." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Let me check.", "pt": "Deixa eu ver." }, { "en": "Hmm,", "pt": "Hum," }, { "en": "you have", "pt": "você está com" }, { "en": "a low fever.", "pt": "uma febre baixa." } ] },
            { "tipo": "compreensao", "termo": "fever", "pergunta": "O que a Priya descobriu?",
              "opcoes": ["O Noah está com uma febre baixa", "O Noah precisa ir ao hospital agora", "O Noah não tem nada"], "correta": 0 },
            { "tipo": "fala", "falante": "priya", "emocao": "feliz", "trechos": [
              { "en": "Don't worry.", "pt": "Não se preocupe." }, { "en": "Get some medicine", "pt": "Compre um remédio" }, { "en": "at the pharmacy", "pt": "na farmácia" }, { "en": "and rest today.", "pt": "e descanse hoje." } ] },
            { "tipo": "narracao", "texto": "Na farmácia da esquina, Mr. Lee está atrás do balcão." },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Hello.", "pt": "Olá." }, { "en": "How can I", "pt": "Como posso" }, { "en": "help you?", "pt": "ajudar?" } ] },
            { "tipo": "suaVez", "termo": "headache", "pergunta": "O que o Noah deveria dizer ao Mr. Lee?",
              "opcoes": ["I have a headache and a fever.", "I'd like a cinnamon latte.", "I have a meeting at ten."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "triste", "trechos": [
                { "en": "I have a headache", "pt": "Estou com dor de cabeça" }, { "en": "and a fever.", "pt": "e febre." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Certo." }, { "en": "These are for", "pt": "Estes são para" }, { "en": "fever and pain.", "pt": "febre e dor." }, { "en": "Take two tablets", "pt": "Tome dois comprimidos" }, { "en": "every six hours.", "pt": "a cada seis horas." } ] },
            { "tipo": "escuta", "termo": "every six hours", "falante": "farmaceutico", "audio": "every six hours",
              "pergunta": "Ouça e escolha de quanto em quanto tempo o Noah deve tomar o remédio", "opcoes": ["every two hours", "six times a day", "every six hours"], "correta": 2 },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Let's check.", "pt": "Vamos conferir." }, { "en": "How many tablets", "pt": "Quantos comprimidos" }, { "en": "do you take?", "pt": "você toma?" } ] },
            { "tipo": "completar", "termo": "tablets", "pergunta": "Complete a resposta do Noah:",
              "textoAntes": "I take two", "textoDepois": "every six hours.", "respostas": ["tablets"], "dica": "Em português: \"comprimidos\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I take two tablets", "pt": "Eu tomo dois comprimidos" }, { "en": "every six hours.", "pt": "a cada seis horas." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "feliz", "trechos": [
              { "en": "That's right.", "pt": "Isso mesmo." }, { "en": "And drink", "pt": "E beba" }, { "en": "lots of water.", "pt": "bastante água." }, { "en": "Feel better soon!", "pt": "Melhoras!" } ] },
            { "tipo": "narracao", "texto": "À noite, a Priya bate na porta do Noah para saber como ele está." },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "How are you", "pt": "Como você está" }, { "en": "feeling now?", "pt": "se sentindo agora?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Much better,", "pt": "Bem melhor," }, { "en": "thanks!", "pt": "obrigado!" }, { "en": "The fever is gone.", "pt": "A febre passou." } ] }
          ],
          "vocabulario": [
            { "en": "fever", "pt": "febre", "reforco": false },
            { "en": "headache", "pt": "dor de cabeça", "reforco": false },
            { "en": "every six hours", "pt": "a cada seis horas", "reforco": false },
            { "en": "tablets", "pt": "comprimidos", "reforco": false }
          ]
        }
        """;
}
