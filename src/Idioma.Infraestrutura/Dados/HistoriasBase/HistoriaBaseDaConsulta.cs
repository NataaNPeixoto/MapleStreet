namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 da Consulta médica ("Sintomas": present perfect com for/since; até 14 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDaConsulta
{
    public const string Titulo = "Dor de cabeça desde segunda";

    public const string Json = """
        {
          "titulo": "A headache since Monday",
          "tituloPt": "Dor de cabeça desde segunda",
          "situacao": "explicar uma dor de cabeça que não passa",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia está com dor de cabeça há dias e vai à clínica da Maple Avenue. A enfermeira Dana faz a triagem." },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "Hi, Lia. I'm Dana.", "pt": "Oi, Lia. Eu sou a Dana." }, { "en": "What brings you in today?", "pt": "O que te traz aqui hoje?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "I've had a terrible headache", "pt": "Estou com uma dor de cabeça terrível" }, { "en": "since Monday.", "pt": "desde segunda." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "I'm sorry.", "pt": "Sinto muito." }, { "en": "Have you had a fever too?", "pt": "Você teve febre também?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Yes, a little.", "pt": "Sim, um pouco." }, { "en": "It started on Sunday night.", "pt": "Começou no domingo à noite." } ] },
            { "tipo": "compreensao", "termo": "since", "pergunta": "Since when has Lia had a headache?",
              "opcoes": ["Since Monday.", "Since Sunday morning.", "Since last month."], "correta": 0 },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "On a scale of one to ten,", "pt": "Numa escala de um a dez," }, { "en": "how bad is the pain?", "pt": "quão forte é a dor?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "I'd say seven.", "pt": "Eu diria sete." }, { "en": "It's worse in the morning.", "pt": "É pior de manhã." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Certo." }, { "en": "Are you allergic to any medicine?", "pt": "Você tem alergia a algum remédio?" } ] },
            { "tipo": "suaVez", "termo": "allergic", "pergunta": "Lia can't take aspirin. What should she answer?",
              "opcoes": ["Yes, I'm allergic to aspirin.", "No, I take aspirin every day.", "Yes, I'm allergic to cats."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "I'm allergic", "pt": "eu tenho alergia" }, { "en": "to aspirin.", "pt": "a aspirina." } ] } },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "Thanks.", "pt": "Obrigada." }, { "en": "I'll write that down.", "pt": "Vou anotar isso." }, { "en": "The doctor will see you in a minute.", "pt": "O médico já vai te atender." } ] },
            { "tipo": "escuta", "termo": "in a minute", "falante": "enfermeira", "audio": "The doctor will see you in a minute.",
              "pergunta": "Listen. What did Dana tell Lia?", "opcoes": ["The doctor will see you in a minute.", "The doctor will see you in an hour.", "The doctor will call you in a minute."], "correta": 0 },
            { "tipo": "fala", "falante": "medico", "emocao": "surpresa", "trechos": [
              { "en": "Hello, Lia.", "pt": "Olá, Lia." }, { "en": "I'm Dr. Bennett.", "pt": "Eu sou o Dr. Bennett." }, { "en": "How are you feeling?", "pt": "Como você está se sentindo?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Not great, Doctor.", "pt": "Não muito bem, doutor." }, { "en": "I haven't slept well", "pt": "Eu não tenho dormido bem" }, { "en": "all week.", "pt": "a semana toda." } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Have you been looking at screens", "pt": "Você tem olhado muito para telas" }, { "en": "a lot lately?", "pt": "ultimamente?" } ] },
            { "tipo": "completar", "termo": "a day", "pergunta": "Lia explains her new routine. Complete Lia's line:",
              "textoAntes": "Yes, I've worked on my laptop for ten hours a", "textoDepois": ".", "respostas": ["day"], "dica": "Think of twenty-four hours.",
              "falaSeguinte": { "falante": "lia", "emocao": "triste", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "I've worked on my laptop", "pt": "eu tenho trabalhado no notebook" }, { "en": "for ten hours a day.", "pt": "dez horas por dia." } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "That explains it.", "pt": "Isso explica." }, { "en": "Your eyes need a break.", "pt": "Seus olhos precisam de uma pausa." } ] }
          ],
          "vocabulario": [
            { "en": "since", "pt": "desde", "reforco": false },
            { "en": "I've had", "pt": "eu estou com / eu tive", "reforco": false },
            { "en": "allergic", "pt": "alérgica", "reforco": false },
            { "en": "in a minute", "pt": "em um minuto", "reforco": false },
            { "en": "a day", "pt": "por dia", "reforco": false },
            { "en": "fever", "pt": "febre", "reforco": false },
            { "en": "scale", "pt": "escala", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A headache since Monday",
          "tituloPt": "Dor de cabeça desde segunda",
          "situacao": "explicar uma dor de cabeça que não passa",
          "passos": [
            { "tipo": "narracao", "texto": "O Noah está com dor de cabeça há dias e vai à clínica da Maple Avenue. A enfermeira Dana faz a triagem." },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "Hi, Noah. I'm Dana.", "pt": "Oi, Noah. Eu sou a Dana." }, { "en": "What brings you in today?", "pt": "O que te traz aqui hoje?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "I've had a terrible headache", "pt": "Estou com uma dor de cabeça terrível" }, { "en": "since Monday.", "pt": "desde segunda." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "I'm sorry.", "pt": "Sinto muito." }, { "en": "Have you had a fever too?", "pt": "Você teve febre também?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Yes, a little.", "pt": "Sim, um pouco." }, { "en": "It started on Sunday night.", "pt": "Começou no domingo à noite." } ] },
            { "tipo": "compreensao", "termo": "since", "pergunta": "Since when has Noah had a headache?",
              "opcoes": ["Since Monday.", "Since Sunday morning.", "Since last month."], "correta": 0 },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "On a scale of one to ten,", "pt": "Numa escala de um a dez," }, { "en": "how bad is the pain?", "pt": "quão forte é a dor?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "I'd say seven.", "pt": "Eu diria sete." }, { "en": "It's worse in the morning.", "pt": "É pior de manhã." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Certo." }, { "en": "Are you allergic to any medicine?", "pt": "Você tem alergia a algum remédio?" } ] },
            { "tipo": "suaVez", "termo": "allergic", "pergunta": "Noah can't take aspirin. What should he answer?",
              "opcoes": ["Yes, I'm allergic to aspirin.", "No, I take aspirin every day.", "Yes, I'm allergic to cats."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "I'm allergic", "pt": "eu tenho alergia" }, { "en": "to aspirin.", "pt": "a aspirina." } ] } },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "Thanks.", "pt": "Obrigada." }, { "en": "I'll write that down.", "pt": "Vou anotar isso." }, { "en": "The doctor will see you in a minute.", "pt": "O médico já vai te atender." } ] },
            { "tipo": "escuta", "termo": "in a minute", "falante": "enfermeira", "audio": "The doctor will see you in a minute.",
              "pergunta": "Listen. What did Dana tell Noah?", "opcoes": ["The doctor will see you in a minute.", "The doctor will see you in an hour.", "The doctor will call you in a minute."], "correta": 0 },
            { "tipo": "fala", "falante": "medico", "emocao": "surpresa", "trechos": [
              { "en": "Hello, Noah.", "pt": "Olá, Noah." }, { "en": "I'm Dr. Bennett.", "pt": "Eu sou o Dr. Bennett." }, { "en": "How are you feeling?", "pt": "Como você está se sentindo?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Not great, Doctor.", "pt": "Não muito bem, doutor." }, { "en": "I haven't slept well", "pt": "Eu não tenho dormido bem" }, { "en": "all week.", "pt": "a semana toda." } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Have you been looking at screens", "pt": "Você tem olhado muito para telas" }, { "en": "a lot lately?", "pt": "ultimamente?" } ] },
            { "tipo": "completar", "termo": "a day", "pergunta": "Noah explains his new routine. Complete Noah's line:",
              "textoAntes": "Yes, I've worked on my laptop for ten hours a", "textoDepois": ".", "respostas": ["day"], "dica": "Think of twenty-four hours.",
              "falaSeguinte": { "falante": "noah", "emocao": "triste", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "I've worked on my laptop", "pt": "eu tenho trabalhado no notebook" }, { "en": "for ten hours a day.", "pt": "dez horas por dia." } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "That explains it.", "pt": "Isso explica." }, { "en": "Your eyes need a break.", "pt": "Seus olhos precisam de uma pausa." } ] }
          ],
          "vocabulario": [
            { "en": "since", "pt": "desde", "reforco": false },
            { "en": "I've had", "pt": "eu estou com / eu tive", "reforco": false },
            { "en": "allergic", "pt": "alérgico", "reforco": false },
            { "en": "in a minute", "pt": "em um minuto", "reforco": false },
            { "en": "a day", "pt": "por dia", "reforco": false },
            { "en": "fever", "pt": "febre", "reforco": false },
            { "en": "scale", "pt": "escala", "reforco": false }
          ]
        }
        """;
}
