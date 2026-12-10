namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 da Consulta médica ("O tratamento": must/have to/should, condicionais; até 18 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDaConsultaTratamento
{
    public const string Titulo = "Repouso e gelo";

    public const string Json = """
        {
          "titulo": "Rest and ice",
          "tituloPt": "Repouso e gelo",
          "situacao": "entender a receita e os horários",
          "passos": [
            { "tipo": "narracao", "texto": "O raio-X não mostrou nada quebrado. Agora o Dr. Bennett explica o tratamento, e a Dana traz a receita." },
            { "tipo": "fala", "falante": "medico", "emocao": "feliz", "trechos": [
              { "en": "Good news, Lia.", "pt": "Boa notícia, Lia." }, { "en": "Nothing is broken,", "pt": "Nada está quebrado," }, { "en": "but the ankle is badly sprained.", "pt": "mas o tornozelo está bem torcido." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "What a relief!", "pt": "Que alívio!" }, { "en": "So what do I have to do?", "pt": "Então, o que eu tenho que fazer?" } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "You must rest", "pt": "Você precisa repousar" }, { "en": "for at least a week.", "pt": "por pelo menos uma semana." }, { "en": "And you have to keep your foot up", "pt": "E tem que manter o pé para cima" }, { "en": "when you sit.", "pt": "quando estiver sentada." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "A whole week?", "pt": "Uma semana inteira?" }, { "en": "But I've just started running again!", "pt": "Mas eu acabei de voltar a correr!" } ] },
            { "tipo": "compreensao", "termo": "must", "pergunta": "How long must Lia rest?",
              "opcoes": ["At least a week.", "Only two days.", "A whole month."], "correta": 0 },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "I know.", "pt": "Eu sei." }, { "en": "If you run too soon,", "pt": "Se você correr cedo demais," }, { "en": "the injury will get worse.", "pt": "a lesão vai piorar." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "Here's your prescription.", "pt": "Aqui está a sua receita." }, { "en": "Take one pill twice a day,", "pt": "Tome um comprimido duas vezes por dia," }, { "en": "with food.", "pt": "com comida." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "With food?", "pt": "Com comida?" }, { "en": "What happens if I take it", "pt": "O que acontece se eu tomar" }, { "en": "on an empty stomach?", "pt": "de estômago vazio?" } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "It might upset your stomach.", "pt": "Pode fazer mal ao estômago." }, { "en": "If I were you, I'd take it", "pt": "Se eu fosse você, tomaria" }, { "en": "after breakfast and dinner.", "pt": "depois do café da manhã e do jantar." } ] },
            { "tipo": "escuta", "termo": "if I were you", "falante": "enfermeira", "audio": "If I were you, I'd take it after breakfast and dinner.",
              "pergunta": "Listen. What did Dana suggest?", "opcoes": ["If I were you, I'd take it after breakfast and dinner.", "If I were you, I'd take it before breakfast and lunch.", "If I were you, I'd take it after lunch and dinner."], "correta": 0 },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "And put ice on it", "pt": "E coloque gelo" }, { "en": "three times a day.", "pt": "três vezes por dia." }, { "en": "Do you have any questions?", "pt": "Você tem alguma pergunta?" } ] },
            { "tipo": "suaVez", "termo": "if it gets worse", "pergunta": "Lia wants to know what to do in case the pain increases. What should she ask?",
              "opcoes": ["What should I do if it gets worse?", "Can I go dancing tonight?", "Where did you buy your shoes?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "What should I do", "pt": "O que eu devo fazer" }, { "en": "if it gets worse?", "pt": "se piorar?" } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "If the pain gets worse,", "pt": "Se a dor piorar," }, { "en": "come back right away.", "pt": "volte na hora." }, { "en": "Otherwise, I'll see you in two weeks.", "pt": "Senão, te vejo em duas semanas." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "I'll book your follow-up", "pt": "Vou marcar o seu retorno" }, { "en": "for the twentieth.", "pt": "para o dia vinte." } ] },
            { "tipo": "completar", "termo": "recover", "pergunta": "Lia thanks Dr. Bennett and Dana. Complete Lia's line:",
              "textoAntes": "Thank you both. I'll follow every instruction and", "textoDepois": " quickly.", "respostas": ["recover"], "dica": "It means to get better after an injury.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Thank you both.", "pt": "Obrigada aos dois." }, { "en": "I'll follow every instruction", "pt": "Vou seguir todas as instruções" }, { "en": "and recover quickly.", "pt": "e me recuperar rápido." } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "feliz", "trechos": [
              { "en": "That's the spirit.", "pt": "É assim que se fala." }, { "en": "And no running until I say so!", "pt": "E nada de correr até eu deixar!" } ] }
          ],
          "vocabulario": [
            { "en": "must", "pt": "precisa / deve", "reforco": false },
            { "en": "if I were you", "pt": "se eu fosse você", "reforco": false },
            { "en": "if it gets worse", "pt": "se piorar", "reforco": false },
            { "en": "recover", "pt": "recuperar-se", "reforco": false },
            { "en": "prescription", "pt": "receita", "reforco": false },
            { "en": "follow-up", "pt": "retorno", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Rest and ice",
          "tituloPt": "Repouso e gelo",
          "situacao": "entender a receita e os horários",
          "passos": [
            { "tipo": "narracao", "texto": "O raio-X não mostrou nada quebrado. Agora o Dr. Bennett explica o tratamento, e a Dana traz a receita." },
            { "tipo": "fala", "falante": "medico", "emocao": "feliz", "trechos": [
              { "en": "Good news, Noah.", "pt": "Boa notícia, Noah." }, { "en": "Nothing is broken,", "pt": "Nada está quebrado," }, { "en": "but the ankle is badly sprained.", "pt": "mas o tornozelo está bem torcido." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "surpresa", "trechos": [
              { "en": "What a relief!", "pt": "Que alívio!" }, { "en": "So what do I have to do?", "pt": "Então, o que eu tenho que fazer?" } ] },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "You must rest", "pt": "Você precisa repousar" }, { "en": "for at least a week.", "pt": "por pelo menos uma semana." }, { "en": "And you have to keep your foot up", "pt": "E tem que manter o pé para cima" }, { "en": "when you sit.", "pt": "quando estiver sentado." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "A whole week?", "pt": "Uma semana inteira?" }, { "en": "But I've just started running again!", "pt": "Mas eu acabei de voltar a correr!" } ] },
            { "tipo": "compreensao", "termo": "must", "pergunta": "How long must Noah rest?",
              "opcoes": ["At least a week.", "Only two days.", "A whole month."], "correta": 0 },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "I know.", "pt": "Eu sei." }, { "en": "If you run too soon,", "pt": "Se você correr cedo demais," }, { "en": "the injury will get worse.", "pt": "a lesão vai piorar." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "Here's your prescription.", "pt": "Aqui está a sua receita." }, { "en": "Take one pill twice a day,", "pt": "Tome um comprimido duas vezes por dia," }, { "en": "with food.", "pt": "com comida." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "With food?", "pt": "Com comida?" }, { "en": "What happens if I take it", "pt": "O que acontece se eu tomar" }, { "en": "on an empty stomach?", "pt": "de estômago vazio?" } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "neutra", "trechos": [
              { "en": "It might upset your stomach.", "pt": "Pode fazer mal ao estômago." }, { "en": "If I were you, I'd take it", "pt": "Se eu fosse você, tomaria" }, { "en": "after breakfast and dinner.", "pt": "depois do café da manhã e do jantar." } ] },
            { "tipo": "escuta", "termo": "if I were you", "falante": "enfermeira", "audio": "If I were you, I'd take it after breakfast and dinner.",
              "pergunta": "Listen. What did Dana suggest?", "opcoes": ["If I were you, I'd take it after breakfast and dinner.", "If I were you, I'd take it before breakfast and lunch.", "If I were you, I'd take it after lunch and dinner."], "correta": 0 },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "And put ice on it", "pt": "E coloque gelo" }, { "en": "three times a day.", "pt": "três vezes por dia." }, { "en": "Do you have any questions?", "pt": "Você tem alguma pergunta?" } ] },
            { "tipo": "suaVez", "termo": "if it gets worse", "pergunta": "Noah wants to know what to do in case the pain increases. What should he ask?",
              "opcoes": ["What should I do if it gets worse?", "Can I go dancing tonight?", "Where did you buy your shoes?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "What should I do", "pt": "O que eu devo fazer" }, { "en": "if it gets worse?", "pt": "se piorar?" } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "neutra", "trechos": [
              { "en": "If the pain gets worse,", "pt": "Se a dor piorar," }, { "en": "come back right away.", "pt": "volte na hora." }, { "en": "Otherwise, I'll see you in two weeks.", "pt": "Senão, te vejo em duas semanas." } ] },
            { "tipo": "fala", "falante": "enfermeira", "emocao": "feliz", "trechos": [
              { "en": "I'll book your follow-up", "pt": "Vou marcar o seu retorno" }, { "en": "for the twentieth.", "pt": "para o dia vinte." } ] },
            { "tipo": "completar", "termo": "recover", "pergunta": "Noah thanks Dr. Bennett and Dana. Complete Noah's line:",
              "textoAntes": "Thank you both. I'll follow every instruction and", "textoDepois": " quickly.", "respostas": ["recover"], "dica": "It means to get better after an injury.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Thank you both.", "pt": "Obrigado aos dois." }, { "en": "I'll follow every instruction", "pt": "Vou seguir todas as instruções" }, { "en": "and recover quickly.", "pt": "e me recuperar rápido." } ] } },
            { "tipo": "fala", "falante": "medico", "emocao": "feliz", "trechos": [
              { "en": "That's the spirit.", "pt": "É assim que se fala." }, { "en": "And no running until I say so!", "pt": "E nada de correr até eu deixar!" } ] }
          ],
          "vocabulario": [
            { "en": "must", "pt": "precisa / deve", "reforco": false },
            { "en": "if I were you", "pt": "se eu fosse você", "reforco": false },
            { "en": "if it gets worse", "pt": "se piorar", "reforco": false },
            { "en": "recover", "pt": "recuperar-se", "reforco": false },
            { "en": "prescription", "pt": "receita", "reforco": false },
            { "en": "follow-up", "pt": "retorno", "reforco": false }
          ]
        }
        """;
}
