namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Trabalho ("Reuniões e prazos": passado simples, going to, dias e horas;
/// até 14 palavras por frase).
public static class HistoriaBaseDoTrabalhoReunioes
{
    public const string Titulo = "O prazo de sexta";

    public const string Json = """
        {
          "titulo": "The Friday deadline",
          "tituloPt": "O prazo de sexta",
          "situacao": "contar o que fez ontem e combinar um prazo",
          "passos": [
            { "tipo": "narracao", "texto": "Quarta-feira, nove da manhã. A Mrs. Carter chama a Lia e a Maya para uma reunião rápida sobre o projeto da padaria." },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Good morning.", "pt": "Bom dia." }, { "en": "So,", "pt": "Então," }, { "en": "what did you do", "pt": "o que vocês fizeram" }, { "en": "yesterday?", "pt": "ontem?" } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "I finished", "pt": "Eu terminei" }, { "en": "the logo", "pt": "o logo" }, { "en": "and sent it", "pt": "e mandei" }, { "en": "to the bakery.", "pt": "para a padaria." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "And you,", "pt": "E você," }, { "en": "Lia?", "pt": "Lia?" } ] },
            { "tipo": "suaVez", "termo": "finished", "pergunta": "A Lia terminou o cartaz ontem. O que ela deveria responder?",
              "opcoes": ["I finished the poster yesterday afternoon.", "I'm going to start the poster next month.", "I didn't come to work yesterday."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "I finished", "pt": "Eu terminei" }, { "en": "the poster", "pt": "o cartaz" }, { "en": "yesterday afternoon.", "pt": "ontem à tarde." } ] } },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Excellent.", "pt": "Excelente." }, { "en": "Now we're going to", "pt": "Agora nós vamos" }, { "en": "make the menu.", "pt": "fazer o cardápio." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "The bakery needs it", "pt": "A padaria precisa dele" }, { "en": "by Friday", "pt": "até sexta-feira" }, { "en": "at three o'clock.", "pt": "às três horas." } ] },
            { "tipo": "escuta", "termo": "at three o'clock", "falante": "chefe", "audio": "at three o'clock",
              "pergunta": "Ouça e escolha o horário do prazo", "opcoes": ["at two o'clock", "at three o'clock", "at ten o'clock"], "correta": 1 },
            { "tipo": "fala", "falante": "colega", "emocao": "surpresa", "trechos": [
              { "en": "This Friday?", "pt": "Nesta sexta?" }, { "en": "That's only", "pt": "Só faltam" }, { "en": "two days!", "pt": "dois dias!" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Don't worry.", "pt": "Não se preocupa." }, { "en": "I'm going to", "pt": "Eu vou" }, { "en": "work on it", "pt": "trabalhar nisso" }, { "en": "today.", "pt": "hoje." } ] },
            { "tipo": "compreensao", "termo": "going to", "pergunta": "O que a Lia promete fazer?",
              "opcoes": ["Trabalhar no cardápio hoje", "Pedir mais prazo à padaria", "Fazer o cardápio só na sexta"], "correta": 0 },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "Let's meet again", "pt": "Vamos nos reunir de novo" }, { "en": "on Thursday", "pt": "na quinta-feira" }, { "en": "to check it.", "pt": "para conferir." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "What time", "pt": "Que horário" }, { "en": "works for you,", "pt": "é bom para você," }, { "en": "Lia?", "pt": "Lia?" } ] },
            { "tipo": "completar", "termo": "in the morning", "pergunta": "A Lia sugere um horário. Complete a fala dela:",
              "textoAntes": "How about Thursday at ten in the", "textoDepois": "?", "respostas": ["morning"], "dica": "Em português: \"de manhã\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "How about", "pt": "Que tal" }, { "en": "Thursday at ten", "pt": "quinta às dez" }, { "en": "in the morning?", "pt": "de manhã?" } ] } },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "Thursday at ten.", "pt": "Quinta às dez." }, { "en": "Good job,", "pt": "Bom trabalho," }, { "en": "both of you.", "pt": "vocês duas." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Coffee first?", "pt": "Um café antes?" }, { "en": "The menu", "pt": "O cardápio" }, { "en": "can wait", "pt": "pode esperar" }, { "en": "five minutes!", "pt": "cinco minutos!" } ] }
          ],
          "vocabulario": [
            { "en": "finished", "pt": "terminei (passado de finish)", "reforco": false },
            { "en": "by Friday", "pt": "até sexta-feira", "reforco": false },
            { "en": "at three o'clock", "pt": "às três horas", "reforco": false },
            { "en": "going to", "pt": "vou, vai (futuro com going to)", "reforco": false },
            { "en": "in the morning", "pt": "de manhã", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The Friday deadline",
          "tituloPt": "O prazo de sexta",
          "situacao": "contar o que fez ontem e combinar um prazo",
          "passos": [
            { "tipo": "narracao", "texto": "Quarta-feira, nove da manhã. A Mrs. Carter chama o Noah e a Maya para uma reunião rápida sobre o projeto da padaria." },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Good morning.", "pt": "Bom dia." }, { "en": "So,", "pt": "Então," }, { "en": "what did you do", "pt": "o que vocês fizeram" }, { "en": "yesterday?", "pt": "ontem?" } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "I finished", "pt": "Eu terminei" }, { "en": "the logo", "pt": "o logo" }, { "en": "and sent it", "pt": "e mandei" }, { "en": "to the bakery.", "pt": "para a padaria." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "And you,", "pt": "E você," }, { "en": "Noah?", "pt": "Noah?" } ] },
            { "tipo": "suaVez", "termo": "finished", "pergunta": "O Noah terminou o cartaz ontem. O que ele deveria responder?",
              "opcoes": ["I finished the poster yesterday afternoon.", "I'm going to start the poster next month.", "I didn't come to work yesterday."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "I finished", "pt": "Eu terminei" }, { "en": "the poster", "pt": "o cartaz" }, { "en": "yesterday afternoon.", "pt": "ontem à tarde." } ] } },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Excellent.", "pt": "Excelente." }, { "en": "Now we're going to", "pt": "Agora nós vamos" }, { "en": "make the menu.", "pt": "fazer o cardápio." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "The bakery needs it", "pt": "A padaria precisa dele" }, { "en": "by Friday", "pt": "até sexta-feira" }, { "en": "at three o'clock.", "pt": "às três horas." } ] },
            { "tipo": "escuta", "termo": "at three o'clock", "falante": "chefe", "audio": "at three o'clock",
              "pergunta": "Ouça e escolha o horário do prazo", "opcoes": ["at two o'clock", "at three o'clock", "at ten o'clock"], "correta": 1 },
            { "tipo": "fala", "falante": "colega", "emocao": "surpresa", "trechos": [
              { "en": "This Friday?", "pt": "Nesta sexta?" }, { "en": "That's only", "pt": "Só faltam" }, { "en": "two days!", "pt": "dois dias!" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Don't worry.", "pt": "Não se preocupa." }, { "en": "I'm going to", "pt": "Eu vou" }, { "en": "work on it", "pt": "trabalhar nisso" }, { "en": "today.", "pt": "hoje." } ] },
            { "tipo": "compreensao", "termo": "going to", "pergunta": "O que o Noah promete fazer?",
              "opcoes": ["Trabalhar no cardápio hoje", "Pedir mais prazo à padaria", "Fazer o cardápio só na sexta"], "correta": 0 },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "Let's meet again", "pt": "Vamos nos reunir de novo" }, { "en": "on Thursday", "pt": "na quinta-feira" }, { "en": "to check it.", "pt": "para conferir." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "What time", "pt": "Que horário" }, { "en": "works for you,", "pt": "é bom para você," }, { "en": "Noah?", "pt": "Noah?" } ] },
            { "tipo": "completar", "termo": "in the morning", "pergunta": "O Noah sugere um horário. Complete a fala dele:",
              "textoAntes": "How about Thursday at ten in the", "textoDepois": "?", "respostas": ["morning"], "dica": "Em português: \"de manhã\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "How about", "pt": "Que tal" }, { "en": "Thursday at ten", "pt": "quinta às dez" }, { "en": "in the morning?", "pt": "de manhã?" } ] } },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "Thursday at ten.", "pt": "Quinta às dez." }, { "en": "Good job,", "pt": "Bom trabalho," }, { "en": "both of you.", "pt": "vocês duas." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Coffee first?", "pt": "Um café antes?" }, { "en": "The menu", "pt": "O cardápio" }, { "en": "can wait", "pt": "pode esperar" }, { "en": "five minutes!", "pt": "cinco minutos!" } ] }
          ],
          "vocabulario": [
            { "en": "finished", "pt": "terminei (passado de finish)", "reforco": false },
            { "en": "by Friday", "pt": "até sexta-feira", "reforco": false },
            { "en": "at three o'clock", "pt": "às três horas", "reforco": false },
            { "en": "going to", "pt": "vou, vai (futuro com going to)", "reforco": false },
            { "en": "in the morning", "pt": "de manhã", "reforco": false }
          ]
        }
        """;
}
