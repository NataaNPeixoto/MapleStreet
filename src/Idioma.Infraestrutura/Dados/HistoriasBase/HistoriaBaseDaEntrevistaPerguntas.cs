namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 da Entrevista de emprego ("A entrevista": past continuous, have to/must; até 16 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDaEntrevistaPerguntas
{
    public const string Titulo = "O prazo impossível";

    public const string Json = """
        {
          "titulo": "The impossible deadline",
          "tituloPt": "O prazo impossível",
          "situacao": "contar um desafio no trabalho anterior",
          "passos": [
            { "tipo": "narracao", "texto": "Na sala do Mr. Hayes, a entrevista começa. Ele quer saber como a Lia lida com pressão." },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "Tell me about a time", "pt": "Me conte sobre uma vez" }, { "en": "when something went wrong at work.", "pt": "em que algo deu errado no trabalho." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Sure.", "pt": "Claro." }, { "en": "I was working on a big campaign", "pt": "Eu estava trabalhando numa campanha grande" }, { "en": "when the client changed everything.", "pt": "quando o cliente mudou tudo." } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "surpresa", "trechos": [
              { "en": "Really?", "pt": "Sério?" }, { "en": "How much time did you have?", "pt": "Quanto tempo você tinha?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Only two days.", "pt": "Só dois dias." }, { "en": "The deadline was on Friday,", "pt": "O prazo era na sexta," }, { "en": "and it was already Wednesday.", "pt": "e já era quarta-feira." } ] },
            { "tipo": "compreensao", "termo": "deadline", "pergunta": "How much time did Lia have to finish the new campaign?",
              "opcoes": ["Two days.", "Two weeks.", "One month."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "So I talked to my team,", "pt": "Então eu conversei com a minha equipe," }, { "en": "and we worked late every night.", "pt": "e a gente trabalhou até tarde todas as noites." } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "And did you finish on time?", "pt": "E vocês terminaram a tempo?" } ] },
            { "tipo": "suaVez", "termo": "proud", "pergunta": "The client loved the result. What should Lia say?",
              "opcoes": ["Yes, we did. The client loved it, and I was really proud.", "No, we didn't. The client never called us again.", "Yes, but the client was very angry."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Yes, we did.", "pt": "Sim, terminamos." }, { "en": "The client loved it,", "pt": "O cliente adorou," }, { "en": "and I was really proud.", "pt": "e eu fiquei muito orgulhosa." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Muito bem." }, { "en": "In this job, you'd have to travel", "pt": "Neste trabalho, você teria que viajar" }, { "en": "twice a month.", "pt": "duas vezes por mês." }, { "en": "Designers must also meet tight deadlines.", "pt": "Os designers também precisam cumprir prazos apertados." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "That's fine with me.", "pt": "Por mim, tudo bem." }, { "en": "I enjoy traveling,", "pt": "Eu gosto de viajar," }, { "en": "and I work well under pressure.", "pt": "e trabalho bem sob pressão." } ] },
            { "tipo": "escuta", "termo": "have to", "falante": "entrevistador", "audio": "In this job, you'd have to travel twice a month.",
              "pergunta": "Listen. What did Mr. Hayes say about the job?", "opcoes": ["In this job, you'd have to travel twice a month.", "In this job, you'd have to travel twice a year.", "In this job, you'd have to work twice a week."], "correta": 0 },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "What would you say", "pt": "O que você diria que" }, { "en": "is your biggest weakness?", "pt": "é o seu maior ponto fraco?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Hmm, good question.", "pt": "Hum, boa pergunta." }, { "en": "Sometimes I spend too much time", "pt": "Às vezes eu gasto tempo demais" }, { "en": "on small details.", "pt": "com pequenos detalhes." } ] },
            { "tipo": "completar", "termo": "strength", "pergunta": "Lia turns her weakness into something positive. Complete Lia's line:",
              "textoAntes": "But my attention to detail is also my biggest", "textoDepois": ".", "respostas": ["strength"], "dica": "It is the opposite of a weakness.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "But my attention to detail", "pt": "Mas a minha atenção aos detalhes" }, { "en": "is also my biggest", "pt": "também é o meu maior" }, { "en": "strength.", "pt": "ponto forte." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "I like that answer.", "pt": "Gostei dessa resposta." }, { "en": "Oh, here's Chloe with our coffee.", "pt": "Ah, aí vem a Chloe com o nosso café." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Two coffees, coming right up!", "pt": "Dois cafés, saindo!" }, { "en": "How's it going in here?", "pt": "Como está indo aqui?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Pretty well, I think!", "pt": "Muito bem, eu acho!" } ] }
          ],
          "vocabulario": [
            { "en": "deadline", "pt": "prazo", "reforco": false },
            { "en": "was working", "pt": "estava trabalhando", "reforco": false },
            { "en": "proud", "pt": "orgulhosa", "reforco": false },
            { "en": "have to", "pt": "ter que", "reforco": false },
            { "en": "strength", "pt": "ponto forte", "reforco": false },
            { "en": "weakness", "pt": "ponto fraco", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The impossible deadline",
          "tituloPt": "O prazo impossível",
          "situacao": "contar um desafio no trabalho anterior",
          "passos": [
            { "tipo": "narracao", "texto": "Na sala do Mr. Hayes, a entrevista começa. Ele quer saber como o Noah lida com pressão." },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "Tell me about a time", "pt": "Me conte sobre uma vez" }, { "en": "when something went wrong at work.", "pt": "em que algo deu errado no trabalho." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Sure.", "pt": "Claro." }, { "en": "I was working on a big campaign", "pt": "Eu estava trabalhando numa campanha grande" }, { "en": "when the client changed everything.", "pt": "quando o cliente mudou tudo." } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "surpresa", "trechos": [
              { "en": "Really?", "pt": "Sério?" }, { "en": "How much time did you have?", "pt": "Quanto tempo você tinha?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Only two days.", "pt": "Só dois dias." }, { "en": "The deadline was on Friday,", "pt": "O prazo era na sexta," }, { "en": "and it was already Wednesday.", "pt": "e já era quarta-feira." } ] },
            { "tipo": "compreensao", "termo": "deadline", "pergunta": "How much time did Noah have to finish the new campaign?",
              "opcoes": ["Two days.", "Two weeks.", "One month."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "So I talked to my team,", "pt": "Então eu conversei com a minha equipe," }, { "en": "and we worked late every night.", "pt": "e a gente trabalhou até tarde todas as noites." } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "And did you finish on time?", "pt": "E vocês terminaram a tempo?" } ] },
            { "tipo": "suaVez", "termo": "proud", "pergunta": "The client loved the result. What should Noah say?",
              "opcoes": ["Yes, we did. The client loved it, and I was really proud.", "No, we didn't. The client never called us again.", "Yes, but the client was very angry."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Yes, we did.", "pt": "Sim, terminamos." }, { "en": "The client loved it,", "pt": "O cliente adorou," }, { "en": "and I was really proud.", "pt": "e eu fiquei muito orgulhoso." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "Good.", "pt": "Muito bem." }, { "en": "In this job, you'd have to travel", "pt": "Neste trabalho, você teria que viajar" }, { "en": "twice a month.", "pt": "duas vezes por mês." }, { "en": "Designers must also meet tight deadlines.", "pt": "Os designers também precisam cumprir prazos apertados." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "That's fine with me.", "pt": "Por mim, tudo bem." }, { "en": "I enjoy traveling,", "pt": "Eu gosto de viajar," }, { "en": "and I work well under pressure.", "pt": "e trabalho bem sob pressão." } ] },
            { "tipo": "escuta", "termo": "have to", "falante": "entrevistador", "audio": "In this job, you'd have to travel twice a month.",
              "pergunta": "Listen. What did Mr. Hayes say about the job?", "opcoes": ["In this job, you'd have to travel twice a month.", "In this job, you'd have to travel twice a year.", "In this job, you'd have to work twice a week."], "correta": 0 },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "What would you say", "pt": "O que você diria que" }, { "en": "is your biggest weakness?", "pt": "é o seu maior ponto fraco?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Hmm, good question.", "pt": "Hum, boa pergunta." }, { "en": "Sometimes I spend too much time", "pt": "Às vezes eu gasto tempo demais" }, { "en": "on small details.", "pt": "com pequenos detalhes." } ] },
            { "tipo": "completar", "termo": "strength", "pergunta": "Noah turns his weakness into something positive. Complete Noah's line:",
              "textoAntes": "But my attention to detail is also my biggest", "textoDepois": ".", "respostas": ["strength"], "dica": "It is the opposite of a weakness.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "But my attention to detail", "pt": "Mas a minha atenção aos detalhes" }, { "en": "is also my biggest", "pt": "também é o meu maior" }, { "en": "strength.", "pt": "ponto forte." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "I like that answer.", "pt": "Gostei dessa resposta." }, { "en": "Oh, here's Chloe with our coffee.", "pt": "Ah, aí vem a Chloe com o nosso café." } ] },
            { "tipo": "fala", "falante": "assistente", "emocao": "feliz", "trechos": [
              { "en": "Two coffees, coming right up!", "pt": "Dois cafés, saindo!" }, { "en": "How's it going in here?", "pt": "Como está indo aqui?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Pretty well, I think!", "pt": "Muito bem, eu acho!" } ] }
          ],
          "vocabulario": [
            { "en": "deadline", "pt": "prazo", "reforco": false },
            { "en": "was working", "pt": "estava trabalhando", "reforco": false },
            { "en": "proud", "pt": "orgulhoso", "reforco": false },
            { "en": "have to", "pt": "ter que", "reforco": false },
            { "en": "strength", "pt": "ponto forte", "reforco": false },
            { "en": "weakness", "pt": "ponto fraco", "reforco": false }
          ]
        }
        """;
}
