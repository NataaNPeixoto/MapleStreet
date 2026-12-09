namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 da Entrevista de emprego ("Preparar": present perfect com for/since; até 14 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDaEntrevista
{
    public const string Titulo = "Ensaio no saguão";

    public const string Json = """
        {
          "titulo": "Practice in the lobby",
          "tituloPt": "Ensaio no saguão",
          "situacao": "ensaiar a apresentação antes da entrevista",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia chega cedo à Avenue Creative para a entrevista. No saguão, a Chloe, assistente da agência, recebe os candidatos." },
            { "tipo": "fala", "falante": "assistente", "emocao": "surpresa", "trechos": [
              { "en": "Hi, you must be Lia!", "pt": "Oi, você deve ser a Lia!" }, { "en": "You're here early.", "pt": "Você chegou cedo." }, { "en": "Are you nervous?", "pt": "Está nervosa?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "A little.", "pt": "Um pouco." }, { "en": "I've never had an interview", "pt": "Eu nunca fiz uma entrevista" }, { "en": "in English before.", "pt": "em inglês antes." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Let's practice.", "pt": "Vamos praticar." }, { "en": "Pretend I'm the director.", "pt": "Finge que eu sou o diretor." }, { "en": "Tell me about yourself.", "pt": "Fale sobre você." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Tá bom." }, { "en": "I'm a graphic designer from Brazil.", "pt": "Sou designer gráfica, do Brasil." }, { "en": "I've lived here since March.", "pt": "Moro aqui desde março." } ] },
            { "tipo": "compreensao", "termo": "since", "pergunta": "When did Lia move to the city?",
              "opcoes": ["In March.", "Last week.", "Three years ago."], "correta": 0 },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Good!", "pt": "Boa!" }, { "en": "And how long have you worked", "pt": "E há quanto tempo você trabalha" }, { "en": "as a designer?", "pt": "como designer?" } ] },
            { "tipo": "suaVez", "termo": "I've worked", "pergunta": "Lia has five years of experience. What should she answer?",
              "opcoes": ["I've worked as a designer for five years.", "I worked as a designer five years ago.", "I'm going to work as a designer in five years."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I've worked", "pt": "Eu trabalho" }, { "en": "as a designer", "pt": "como designer" }, { "en": "for five years.", "pt": "há cinco anos." } ] } },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "Now show me your portfolio.", "pt": "Agora me mostra o seu portfólio." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Here it is.", "pt": "Aqui está." }, { "en": "I'm going to start", "pt": "Vou começar" }, { "en": "with my best project.", "pt": "pelo meu melhor projeto." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Smart choice.", "pt": "Boa escolha." }, { "en": "Start with your strongest work.", "pt": "Comece pelo seu trabalho mais forte." } ] },
            { "tipo": "escuta", "termo": "strongest", "falante": "assistente", "audio": "Start with your strongest work.",
              "pergunta": "Listen. What did Chloe tell Lia?", "opcoes": ["Start with your strongest work.", "Start with your newest work.", "Start with your longest work."], "correta": 0 },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "Lia Santos?", "pt": "Lia Santos?" }, { "en": "Hi, I'm Daniel Hayes.", "pt": "Oi, eu sou o Daniel Hayes." }, { "en": "So, why did you apply", "pt": "Então, por que você se candidatou" }, { "en": "for this position?", "pt": "a esta vaga?" } ] },
            { "tipo": "completar", "termo": "apply", "pergunta": "Mr. Hayes asks why Lia wants the job. Complete Lia's answer:",
              "textoAntes": "I love your work, so I decided to", "textoDepois": ".", "respostas": ["apply"], "dica": "It means to ask for a job in a formal way.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "I love your work,", "pt": "Eu adoro o trabalho de vocês," }, { "en": "so I decided", "pt": "então decidi" }, { "en": "to apply.", "pt": "me candidatar." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "Great answer.", "pt": "Ótima resposta." }, { "en": "Let's go to my office.", "pt": "Vamos para a minha sala." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Good luck, Lia!", "pt": "Boa sorte, Lia!" }, { "en": "You'll be fine.", "pt": "Vai dar tudo certo." }, { "en": "Just be yourself.", "pt": "É só ser você mesma." } ] }
          ],
          "vocabulario": [
            { "en": "since", "pt": "desde", "reforco": false },
            { "en": "I've worked", "pt": "eu trabalho (há um tempo)", "reforco": false },
            { "en": "strongest", "pt": "mais forte", "reforco": false },
            { "en": "apply", "pt": "candidatar-se", "reforco": false },
            { "en": "nervous", "pt": "nervosa", "reforco": false },
            { "en": "portfolio", "pt": "portfólio", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Practice in the lobby",
          "tituloPt": "Ensaio no saguão",
          "situacao": "ensaiar a apresentação antes da entrevista",
          "passos": [
            { "tipo": "narracao", "texto": "O Noah chega cedo à Avenue Creative para a entrevista. No saguão, a Chloe, assistente da agência, recebe os candidatos." },
            { "tipo": "fala", "falante": "assistente", "emocao": "surpresa", "trechos": [
              { "en": "Hi, you must be Noah!", "pt": "Oi, você deve ser o Noah!" }, { "en": "You're here early.", "pt": "Você chegou cedo." }, { "en": "Are you nervous?", "pt": "Está nervoso?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "A little.", "pt": "Um pouco." }, { "en": "I've never had an interview", "pt": "Eu nunca fiz uma entrevista" }, { "en": "in English before.", "pt": "em inglês antes." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Let's practice.", "pt": "Vamos praticar." }, { "en": "Pretend I'm the director.", "pt": "Finge que eu sou o diretor." }, { "en": "Tell me about yourself.", "pt": "Fale sobre você." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Tá bom." }, { "en": "I'm a graphic designer from Brazil.", "pt": "Sou designer gráfico, do Brasil." }, { "en": "I've lived here since March.", "pt": "Moro aqui desde março." } ] },
            { "tipo": "compreensao", "termo": "since", "pergunta": "When did Noah move to the city?",
              "opcoes": ["In March.", "Last week.", "Three years ago."], "correta": 0 },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Good!", "pt": "Boa!" }, { "en": "And how long have you worked", "pt": "E há quanto tempo você trabalha" }, { "en": "as a designer?", "pt": "como designer?" } ] },
            { "tipo": "suaVez", "termo": "I've worked", "pergunta": "Noah has five years of experience. What should he answer?",
              "opcoes": ["I've worked as a designer for five years.", "I worked as a designer five years ago.", "I'm going to work as a designer in five years."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I've worked", "pt": "Eu trabalho" }, { "en": "as a designer", "pt": "como designer" }, { "en": "for five years.", "pt": "há cinco anos." } ] } },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "Now show me your portfolio.", "pt": "Agora me mostra o seu portfólio." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Here it is.", "pt": "Aqui está." }, { "en": "I'm going to start", "pt": "Vou começar" }, { "en": "with my best project.", "pt": "pelo meu melhor projeto." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Smart choice.", "pt": "Boa escolha." }, { "en": "Start with your strongest work.", "pt": "Comece pelo seu trabalho mais forte." } ] },
            { "tipo": "escuta", "termo": "strongest", "falante": "assistente", "audio": "Start with your strongest work.",
              "pergunta": "Listen. What did Chloe tell Noah?", "opcoes": ["Start with your strongest work.", "Start with your newest work.", "Start with your longest work."], "correta": 0 },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "Noah Santos?", "pt": "Noah Santos?" }, { "en": "Hi, I'm Daniel Hayes.", "pt": "Oi, eu sou o Daniel Hayes." }, { "en": "So, why did you apply", "pt": "Então, por que você se candidatou" }, { "en": "for this position?", "pt": "a esta vaga?" } ] },
            { "tipo": "completar", "termo": "apply", "pergunta": "Mr. Hayes asks why Noah wants the job. Complete Noah's answer:",
              "textoAntes": "I love your work, so I decided to", "textoDepois": ".", "respostas": ["apply"], "dica": "It means to ask for a job in a formal way.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "I love your work,", "pt": "Eu adoro o trabalho de vocês," }, { "en": "so I decided", "pt": "então decidi" }, { "en": "to apply.", "pt": "me candidatar." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "Great answer.", "pt": "Ótima resposta." }, { "en": "Let's go to my office.", "pt": "Vamos para a minha sala." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Good luck, Noah!", "pt": "Boa sorte, Noah!" }, { "en": "You'll be fine.", "pt": "Vai dar tudo certo." }, { "en": "Just be yourself.", "pt": "É só ser você mesmo." } ] }
          ],
          "vocabulario": [
            { "en": "since", "pt": "desde", "reforco": false },
            { "en": "I've worked", "pt": "eu trabalho (há um tempo)", "reforco": false },
            { "en": "strongest", "pt": "mais forte", "reforco": false },
            { "en": "apply", "pt": "candidatar-se", "reforco": false },
            { "en": "nervous", "pt": "nervoso", "reforco": false },
            { "en": "portfolio", "pt": "portfólio", "reforco": false }
          ]
        }
        """;
}
