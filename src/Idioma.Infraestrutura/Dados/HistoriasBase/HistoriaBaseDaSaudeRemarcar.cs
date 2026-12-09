namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 de Saúde e farmácia ("Remarcar e aconselhar": should, have to, passado simples;
/// até 14 palavras por frase).
public static class HistoriaBaseDaSaudeRemarcar
{
    public const string Titulo = "Uma consulta nova";

    public const string Json = """
        {
          "titulo": "A new appointment",
          "tituloPt": "Uma consulta nova",
          "situacao": "remarcar uma consulta e seguir um conselho",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia tem consulta na clínica do bairro amanhã às nove, mas a Mrs. Carter marcou uma reunião no mesmo horário. Ela pede conselho à Priya." },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Priya,", "pt": "Priya," }, { "en": "I have", "pt": "eu tenho" }, { "en": "a doctor's appointment", "pt": "uma consulta médica" }, { "en": "tomorrow at nine.", "pt": "amanhã às nove." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "But I have to be", "pt": "Mas eu tenho que estar" }, { "en": "at work", "pt": "no trabalho" }, { "en": "for a meeting.", "pt": "para uma reunião." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Easy.", "pt": "Fácil." }, { "en": "You should call", "pt": "Você deveria ligar" }, { "en": "the clinic", "pt": "para a clínica" }, { "en": "and reschedule.", "pt": "e remarcar." } ] },
            { "tipo": "compreensao", "termo": "reschedule", "pergunta": "O que a Priya aconselha a Lia a fazer?",
              "opcoes": ["Ligar para a clínica e remarcar a consulta", "Faltar à reunião do trabalho", "Ir à consulta sem avisar ninguém"], "correta": 0 },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Is it for", "pt": "É por causa da" }, { "en": "your back pain?", "pt": "sua dor nas costas?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Yes.", "pt": "É." }, { "en": "It hurt a lot", "pt": "Doeu muito" }, { "en": "last night.", "pt": "ontem à noite." }, { "en": "I didn't sleep well.", "pt": "Eu não dormi bem." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Then you shouldn't", "pt": "Então você não deveria" }, { "en": "carry heavy bags", "pt": "carregar sacolas pesadas" }, { "en": "this week.", "pt": "esta semana." } ] },
            { "tipo": "escuta", "termo": "carry heavy bags", "falante": "priya", "audio": "carry heavy bags",
              "pergunta": "Ouça e escolha o que a Lia não deveria fazer esta semana", "opcoes": ["eat heavy food", "carry heavy bags", "carry her laptop"], "correta": 1 },
            { "tipo": "narracao", "texto": "No dia seguinte, a Lia passa na farmácia para comprar uma bolsa térmica para as costas." },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Hello, Lia.", "pt": "Olá, Lia." }, { "en": "How's your back", "pt": "Como estão as suas costas" }, { "en": "today?", "pt": "hoje?" } ] },
            { "tipo": "suaVez", "termo": "rescheduled", "pergunta": "A Lia conta ao Mr. Lee o que fez. O que ela deveria dizer?",
              "opcoes": ["Still sore. I rescheduled my appointment for Friday.", "Much better. I carried heavy bags all day.", "I'd like a large coffee, please."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Still sore.", "pt": "Ainda doendo." }, { "en": "I rescheduled", "pt": "Eu remarquei" }, { "en": "my appointment", "pt": "a minha consulta" }, { "en": "for Friday.", "pt": "para sexta-feira." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Que bom." }, { "en": "Until then,", "pt": "Até lá," }, { "en": "use this heat pad", "pt": "use esta bolsa térmica" }, { "en": "twice a day.", "pt": "duas vezes por dia." } ] },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "So,", "pt": "Então," }, { "en": "how many times a day", "pt": "quantas vezes por dia" }, { "en": "do you use it?", "pt": "você usa?" } ] },
            { "tipo": "completar", "termo": "twice", "pergunta": "Complete a resposta da Lia ao Mr. Lee:",
              "textoAntes": "I have to use it", "textoDepois": "a day.", "respostas": ["twice"], "dica": "Em português: \"duas vezes\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I have to", "pt": "Eu tenho que" }, { "en": "use it", "pt": "usar" }, { "en": "twice a day.", "pt": "duas vezes por dia." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "feliz", "trechos": [
              { "en": "Exactly.", "pt": "Exatamente." }, { "en": "And you should rest", "pt": "E você deveria descansar" }, { "en": "this weekend.", "pt": "neste fim de semana." }, { "en": "Feel better!", "pt": "Melhoras!" } ] }
          ],
          "vocabulario": [
            { "en": "appointment", "pt": "consulta (horário marcado)", "reforco": false },
            { "en": "reschedule", "pt": "remarcar", "reforco": false },
            { "en": "carry heavy bags", "pt": "carregar sacolas pesadas", "reforco": false },
            { "en": "rescheduled", "pt": "remarquei (passado de reschedule)", "reforco": false },
            { "en": "twice", "pt": "duas vezes", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A new appointment",
          "tituloPt": "Uma consulta nova",
          "situacao": "remarcar uma consulta e seguir um conselho",
          "passos": [
            { "tipo": "narracao", "texto": "O Noah tem consulta na clínica do bairro amanhã às nove, mas a Mrs. Carter marcou uma reunião no mesmo horário. Ele pede conselho à Priya." },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Priya,", "pt": "Priya," }, { "en": "I have", "pt": "eu tenho" }, { "en": "a doctor's appointment", "pt": "uma consulta médica" }, { "en": "tomorrow at nine.", "pt": "amanhã às nove." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "But I have to be", "pt": "Mas eu tenho que estar" }, { "en": "at work", "pt": "no trabalho" }, { "en": "for a meeting.", "pt": "para uma reunião." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Easy.", "pt": "Fácil." }, { "en": "You should call", "pt": "Você deveria ligar" }, { "en": "the clinic", "pt": "para a clínica" }, { "en": "and reschedule.", "pt": "e remarcar." } ] },
            { "tipo": "compreensao", "termo": "reschedule", "pergunta": "O que a Priya aconselha o Noah a fazer?",
              "opcoes": ["Ligar para a clínica e remarcar a consulta", "Faltar à reunião do trabalho", "Ir à consulta sem avisar ninguém"], "correta": 0 },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Is it for", "pt": "É por causa da" }, { "en": "your back pain?", "pt": "sua dor nas costas?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Yes.", "pt": "É." }, { "en": "It hurt a lot", "pt": "Doeu muito" }, { "en": "last night.", "pt": "ontem à noite." }, { "en": "I didn't sleep well.", "pt": "Eu não dormi bem." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Then you shouldn't", "pt": "Então você não deveria" }, { "en": "carry heavy bags", "pt": "carregar sacolas pesadas" }, { "en": "this week.", "pt": "esta semana." } ] },
            { "tipo": "escuta", "termo": "carry heavy bags", "falante": "priya", "audio": "carry heavy bags",
              "pergunta": "Ouça e escolha o que o Noah não deveria fazer esta semana", "opcoes": ["eat heavy food", "carry heavy bags", "carry his laptop"], "correta": 1 },
            { "tipo": "narracao", "texto": "No dia seguinte, o Noah passa na farmácia para comprar uma bolsa térmica para as costas." },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Hello, Noah.", "pt": "Olá, Noah." }, { "en": "How's your back", "pt": "Como estão as suas costas" }, { "en": "today?", "pt": "hoje?" } ] },
            { "tipo": "suaVez", "termo": "rescheduled", "pergunta": "O Noah conta ao Mr. Lee o que fez. O que ele deveria dizer?",
              "opcoes": ["Still sore. I rescheduled my appointment for Friday.", "Much better. I carried heavy bags all day.", "I'd like a large coffee, please."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Still sore.", "pt": "Ainda doendo." }, { "en": "I rescheduled", "pt": "Eu remarquei" }, { "en": "my appointment", "pt": "a minha consulta" }, { "en": "for Friday.", "pt": "para sexta-feira." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Que bom." }, { "en": "Until then,", "pt": "Até lá," }, { "en": "use this heat pad", "pt": "use esta bolsa térmica" }, { "en": "twice a day.", "pt": "duas vezes por dia." } ] },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "So,", "pt": "Então," }, { "en": "how many times a day", "pt": "quantas vezes por dia" }, { "en": "do you use it?", "pt": "você usa?" } ] },
            { "tipo": "completar", "termo": "twice", "pergunta": "Complete a resposta do Noah ao Mr. Lee:",
              "textoAntes": "I have to use it", "textoDepois": "a day.", "respostas": ["twice"], "dica": "Em português: \"duas vezes\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I have to", "pt": "Eu tenho que" }, { "en": "use it", "pt": "usar" }, { "en": "twice a day.", "pt": "duas vezes por dia." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "feliz", "trechos": [
              { "en": "Exactly.", "pt": "Exatamente." }, { "en": "And you should rest", "pt": "E você deveria descansar" }, { "en": "this weekend.", "pt": "neste fim de semana." }, { "en": "Feel better!", "pt": "Melhoras!" } ] }
          ],
          "vocabulario": [
            { "en": "appointment", "pt": "consulta (horário marcado)", "reforco": false },
            { "en": "reschedule", "pt": "remarcar", "reforco": false },
            { "en": "carry heavy bags", "pt": "carregar sacolas pesadas", "reforco": false },
            { "en": "rescheduled", "pt": "remarquei (passado de reschedule)", "reforco": false },
            { "en": "twice", "pt": "duas vezes", "reforco": false }
          ]
        }
        """;
}
