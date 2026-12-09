namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 da Consulta médica ("O que aconteceu": past continuous com passado simples, should; até 16 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDaConsultaAcidente
{
    public const string Titulo = "A queda na corrida";

    public const string Json = """
        {
          "titulo": "A fall in the park",
          "tituloPt": "A queda na corrida",
          "situacao": "contar uma queda durante a corrida",
          "passos": [
            { "tipo": "narracao", "texto": "No sábado, a Lia volta à clínica mancando. O Dr. Bennett está de plantão." },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "surpresa", "trechos": [
              { "en": "Lia, you're back!", "pt": "Lia, você voltou!" }, { "en": "What happened to your ankle?", "pt": "O que aconteceu com o seu tornozelo?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "I was running in the park", "pt": "Eu estava correndo no parque" }, { "en": "when a dog crossed in front of me.", "pt": "quando um cachorro passou na minha frente." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "surpresa", "trechos": [
              { "en": "Oh no!", "pt": "Ah, não!" }, { "en": "Did you fall?", "pt": "Você caiu?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "I tried to stop,", "pt": "Eu tentei parar," }, { "en": "but I fell and twisted my ankle.", "pt": "mas caí e torci o tornozelo." } ] },
            { "tipo": "compreensao", "termo": "twisted", "pergunta": "Why did Lia fall in the park?",
              "opcoes": ["A dog crossed in front of her.", "She was running in the rain.", "Her shoes were too old."], "correta": 0 },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "It looks swollen.", "pt": "Parece inchado." }, { "en": "Please sit down,", "pt": "Por favor, sente-se," }, { "en": "and I'll call Dr. Bennett.", "pt": "e eu vou chamar o Dr. Bennett." } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Hi, Lia.", "pt": "Oi, Lia." }, { "en": "Tell me exactly what you did", "pt": "Me conte exatamente o que você fez" }, { "en": "after the fall.", "pt": "depois da queda." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "First, I sat on a bench.", "pt": "Primeiro, eu sentei num banco." }, { "en": "Then I walked home slowly.", "pt": "Depois, fui para casa devagar." } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Did you put anything on it?", "pt": "Você colocou alguma coisa nele?" } ] },
            { "tipo": "suaVez", "termo": "ice", "pergunta": "Lia used a bag of frozen peas as ice. What should she answer?",
              "opcoes": ["Yes, I put ice on it for twenty minutes.", "Yes, I put my shoes on it.", "No, I was dancing all night."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "I put ice on it", "pt": "eu coloquei gelo" }, { "en": "for twenty minutes.", "pt": "por vinte minutos." } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Muito bem." }, { "en": "That was the right thing to do.", "pt": "Era a coisa certa a fazer." }, { "en": "You should get an x-ray,", "pt": "Você deveria fazer um raio-X," }, { "en": "just to be safe.", "pt": "só por segurança." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "An x-ray?", "pt": "Um raio-X?" }, { "en": "Do you think it's broken?", "pt": "Você acha que está quebrado?" } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Probably not.", "pt": "Provavelmente não." }, { "en": "But we should check,", "pt": "Mas a gente deveria verificar," }, { "en": "because it's very swollen.", "pt": "porque está muito inchado." } ] },
            { "tipo": "escuta", "termo": "should", "falante": "medico", "audio": "But we should check, because it's very swollen.",
              "pergunta": "Listen. Why does Dr. Bennett want an x-ray?", "opcoes": ["But we should check, because it's very swollen.", "But we should wait, because it's very late.", "But we should run, because it's very far."], "correta": 0 },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "The x-ray room is free now.", "pt": "A sala de raio-X está livre agora." }, { "en": "I'll take you there.", "pt": "Eu te levo lá." } ] },
            { "tipo": "completar", "termo": "watch out", "pergunta": "On the way to the x-ray room, Lia makes a joke. Complete Lia's line:",
              "textoAntes": "Next time I go running, I'll", "textoDepois": " for dogs!", "respostas": ["watch out"], "dica": "It means to be careful.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Next time I go running,", "pt": "Da próxima vez que eu for correr," }, { "en": "I'll watch out", "pt": "vou tomar cuidado" }, { "en": "for dogs!", "pt": "com cachorros!" } ] } },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "Good plan!", "pt": "Bom plano!" }, { "en": "And maybe run a little slower, too.", "pt": "E talvez correr um pouco mais devagar, também." } ] }
          ],
          "vocabulario": [
            { "en": "twisted", "pt": "torceu", "reforco": false },
            { "en": "was running", "pt": "estava correndo", "reforco": false },
            { "en": "ice", "pt": "gelo", "reforco": false },
            { "en": "should", "pt": "deveria", "reforco": false },
            { "en": "watch out", "pt": "tomar cuidado", "reforco": false },
            { "en": "swollen", "pt": "inchado", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A fall in the park",
          "tituloPt": "A queda na corrida",
          "situacao": "contar uma queda durante a corrida",
          "passos": [
            { "tipo": "narracao", "texto": "No sábado, o Noah volta à clínica mancando. O Dr. Bennett está de plantão." },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "surpresa", "trechos": [
              { "en": "Noah, you're back!", "pt": "Noah, você voltou!" }, { "en": "What happened to your ankle?", "pt": "O que aconteceu com o seu tornozelo?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "I was running in the park", "pt": "Eu estava correndo no parque" }, { "en": "when a dog crossed in front of me.", "pt": "quando um cachorro passou na minha frente." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "surpresa", "trechos": [
              { "en": "Oh no!", "pt": "Ah, não!" }, { "en": "Did you fall?", "pt": "Você caiu?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "I tried to stop,", "pt": "Eu tentei parar," }, { "en": "but I fell and twisted my ankle.", "pt": "mas caí e torci o tornozelo." } ] },
            { "tipo": "compreensao", "termo": "twisted", "pergunta": "Why did Noah fall in the park?",
              "opcoes": ["A dog crossed in front of him.", "He was running in the rain.", "His shoes were too old."], "correta": 0 },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "It looks swollen.", "pt": "Parece inchado." }, { "en": "Please sit down,", "pt": "Por favor, sente-se," }, { "en": "and I'll call Dr. Bennett.", "pt": "e eu vou chamar o Dr. Bennett." } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Hi, Noah.", "pt": "Oi, Noah." }, { "en": "Tell me exactly what you did", "pt": "Me conte exatamente o que você fez" }, { "en": "after the fall.", "pt": "depois da queda." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "First, I sat on a bench.", "pt": "Primeiro, eu sentei num banco." }, { "en": "Then I walked home slowly.", "pt": "Depois, fui para casa devagar." } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Did you put anything on it?", "pt": "Você colocou alguma coisa nele?" } ] },
            { "tipo": "suaVez", "termo": "ice", "pergunta": "Noah used a bag of frozen peas as ice. What should he answer?",
              "opcoes": ["Yes, I put ice on it for twenty minutes.", "Yes, I put my shoes on it.", "No, I was dancing all night."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "I put ice on it", "pt": "eu coloquei gelo" }, { "en": "for twenty minutes.", "pt": "por vinte minutos." } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Muito bem." }, { "en": "That was the right thing to do.", "pt": "Era a coisa certa a fazer." }, { "en": "You should get an x-ray,", "pt": "Você deveria fazer um raio-X," }, { "en": "just to be safe.", "pt": "só por segurança." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "An x-ray?", "pt": "Um raio-X?" }, { "en": "Do you think it's broken?", "pt": "Você acha que está quebrado?" } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "Probably not.", "pt": "Provavelmente não." }, { "en": "But we should check,", "pt": "Mas a gente deveria verificar," }, { "en": "because it's very swollen.", "pt": "porque está muito inchado." } ] },
            { "tipo": "escuta", "termo": "should", "falante": "medico", "audio": "But we should check, because it's very swollen.",
              "pergunta": "Listen. Why does Dr. Bennett want an x-ray?", "opcoes": ["But we should check, because it's very swollen.", "But we should wait, because it's very late.", "But we should run, because it's very far."], "correta": 0 },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "The x-ray room is free now.", "pt": "A sala de raio-X está livre agora." }, { "en": "I'll take you there.", "pt": "Eu te levo lá." } ] },
            { "tipo": "completar", "termo": "watch out", "pergunta": "On the way to the x-ray room, Noah makes a joke. Complete Noah's line:",
              "textoAntes": "Next time I go running, I'll", "textoDepois": " for dogs!", "respostas": ["watch out"], "dica": "It means to be careful.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Next time I go running,", "pt": "Da próxima vez que eu for correr," }, { "en": "I'll watch out", "pt": "vou tomar cuidado" }, { "en": "for dogs!", "pt": "com cachorros!" } ] } },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "Good plan!", "pt": "Bom plano!" }, { "en": "And maybe run a little slower, too.", "pt": "E talvez correr um pouco mais devagar, também." } ] }
          ],
          "vocabulario": [
            { "en": "twisted", "pt": "torceu", "reforco": false },
            { "en": "was running", "pt": "estava correndo", "reforco": false },
            { "en": "ice", "pt": "gelo", "reforco": false },
            { "en": "should", "pt": "deveria", "reforco": false },
            { "en": "watch out", "pt": "tomar cuidado", "reforco": false },
            { "en": "swollen", "pt": "inchado", "reforco": false }
          ]
        }
        """;
}
