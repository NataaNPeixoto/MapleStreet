namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Escritório ("Negociar": would rather, pedidos indiretos como I was wondering if e Would you mind; até 20 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoEscritorioNegociar
{
    public const string Titulo = "Mais uma semana, por favor";

    public const string Json = """
        {
          "titulo": "One more week, please",
          "tituloPt": "Mais uma semana, por favor",
          "situacao": "negociar o prazo do lançamento",
          "passos": [
            { "tipo": "narracao", "texto": "The shopping list feature is late. Lia and Ava need more time, but Kenji already has a launch date on the calendar." },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "So,", "pt": "Então," }, { "en": "is the shopping list ready", "pt": "a lista de compras está pronta" }, { "en": "for Friday's launch?", "pt": "para o lançamento de sexta?" } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "triste", "trechos": [
              { "en": "Not quite.", "pt": "Ainda não." }, { "en": "The design is done,", "pt": "O design está pronto," }, { "en": "but the testing has taken longer", "pt": "mas os testes demoraram mais" }, { "en": "than we expected.", "pt": "do que esperávamos." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "I was wondering if", "pt": "Eu queria saber se" }, { "en": "we could have one more week.", "pt": "a gente poderia ter mais uma semana." } ] },
            { "tipo": "compreensao", "termo": "I was wondering if", "pergunta": "What does Lia ask Kenji for?",
              "opcoes": ["One more week to finish.", "A bigger office.", "A new developer for the team."], "correta": 0 },
            { "tipo": "fala", "falante": "gerente", "emocao": "confusa", "trechos": [
              { "en": "One week is a lot.", "pt": "Uma semana é muito." }, { "en": "I'd rather launch something small on time", "pt": "Prefiro lançar algo pequeno no prazo" }, { "en": "than nothing at all.", "pt": "do que nada." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "neutra", "trechos": [
              { "en": "Would you mind if we launched", "pt": "Você se importaria se a gente lançasse" }, { "en": "without the list, then?", "pt": "sem a lista, então?" }, { "en": "We'd add it the week after.", "pt": "A gente acrescentaria na semana seguinte." } ] },
            { "tipo": "suaVez", "termo": "would rather", "pergunta": "Lia doesn't like Ava's idea. What should she say?",
              "opcoes": ["I'd rather wait than launch something broken.", "I'd rather go home early today.", "I don't mind, the list is perfect."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I'd rather wait", "pt": "Eu prefiro esperar" }, { "en": "than launch something broken.", "pt": "a lançar algo com defeito." } ] } },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "I understand.", "pt": "Entendo." }, { "en": "Could you possibly finish it", "pt": "Vocês conseguiriam terminar" }, { "en": "in three days instead of seven?", "pt": "em três dias em vez de sete?" } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "surpresa", "trechos": [
              { "en": "Three days?", "pt": "Três dias?" }, { "en": "That would mean", "pt": "Isso significaria" }, { "en": "working all weekend.", "pt": "trabalhar o fim de semana inteiro." } ] },
            { "tipo": "escuta", "termo": "on time", "falante": "gerente", "audio": "One week is a lot. I'd rather launch something small on time than nothing at all.",
              "pergunta": "Listen. What did Kenji say about the launch?", "opcoes": ["One week is a lot. I'd rather launch something small on time than nothing at all.", "One week is too much. I'd rather launch something big on time than nothing at all.", "One week is a lot. I'd rather launch nothing on time than something small."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Would it be possible", "pt": "Seria possível" }, { "en": "to split the difference?", "pt": "dividir a diferença?" }, { "en": "Five days, and no weekend work.", "pt": "Cinco dias, e sem trabalho no fim de semana." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Five days, then.", "pt": "Cinco dias, então." }, { "en": "But I'd appreciate a short update", "pt": "Mas eu gostaria de uma atualização rápida" }, { "en": "every evening.", "pt": "toda noite." } ] },
            { "tipo": "completar", "termo": "deal", "pergunta": "Lia accepts Kenji's conditions. Complete her answer:",
              "textoAntes": "That's a", "textoDepois": ". You'll get an update every evening.", "respostas": ["deal"], "dica": "It means that both sides accept the plan.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "That's a deal.", "pt": "Fechado." }, { "en": "You'll get an update", "pt": "Você vai receber uma atualização" }, { "en": "every evening.", "pt": "toda noite." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Kenji.", "pt": "Valeu, Kenji." }, { "en": "I'd rather work late on weekdays", "pt": "Prefiro trabalhar até tarde durante a semana" }, { "en": "than lose my Sundays.", "pt": "a perder meus domingos." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Fair enough.", "pt": "Justo." }, { "en": "Now go and make that list perfect.", "pt": "Agora vão lá deixar essa lista perfeita." } ] }
          ],
          "vocabulario": [
            { "en": "I was wondering if", "pt": "eu queria saber se", "reforco": false },
            { "en": "would rather", "pt": "preferiria", "reforco": false },
            { "en": "on time", "pt": "no prazo", "reforco": false },
            { "en": "deal", "pt": "acordo fechado", "reforco": false },
            { "en": "would you mind", "pt": "você se importaria", "reforco": false },
            { "en": "split the difference", "pt": "dividir a diferença", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "One more week, please",
          "tituloPt": "Mais uma semana, por favor",
          "situacao": "negociar o prazo do lançamento",
          "passos": [
            { "tipo": "narracao", "texto": "The shopping list feature is late. Noah and Ava need more time, but Kenji already has a launch date on the calendar." },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "So,", "pt": "Então," }, { "en": "is the shopping list ready", "pt": "a lista de compras está pronta" }, { "en": "for Friday's launch?", "pt": "para o lançamento de sexta?" } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "triste", "trechos": [
              { "en": "Not quite.", "pt": "Ainda não." }, { "en": "The design is done,", "pt": "O design está pronto," }, { "en": "but the testing has taken longer", "pt": "mas os testes demoraram mais" }, { "en": "than we expected.", "pt": "do que esperávamos." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "I was wondering if", "pt": "Eu queria saber se" }, { "en": "we could have one more week.", "pt": "a gente poderia ter mais uma semana." } ] },
            { "tipo": "compreensao", "termo": "I was wondering if", "pergunta": "What does Noah ask Kenji for?",
              "opcoes": ["One more week to finish.", "A bigger office.", "A new developer for the team."], "correta": 0 },
            { "tipo": "fala", "falante": "gerente", "emocao": "confusa", "trechos": [
              { "en": "One week is a lot.", "pt": "Uma semana é muito." }, { "en": "I'd rather launch something small on time", "pt": "Prefiro lançar algo pequeno no prazo" }, { "en": "than nothing at all.", "pt": "do que nada." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "neutra", "trechos": [
              { "en": "Would you mind if we launched", "pt": "Você se importaria se a gente lançasse" }, { "en": "without the list, then?", "pt": "sem a lista, então?" }, { "en": "We'd add it the week after.", "pt": "A gente acrescentaria na semana seguinte." } ] },
            { "tipo": "suaVez", "termo": "would rather", "pergunta": "Noah doesn't like Ava's idea. What should he say?",
              "opcoes": ["I'd rather wait than launch something broken.", "I'd rather go home early today.", "I don't mind, the list is perfect."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I'd rather wait", "pt": "Eu prefiro esperar" }, { "en": "than launch something broken.", "pt": "a lançar algo com defeito." } ] } },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "I understand.", "pt": "Entendo." }, { "en": "Could you possibly finish it", "pt": "Vocês conseguiriam terminar" }, { "en": "in three days instead of seven?", "pt": "em três dias em vez de sete?" } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "surpresa", "trechos": [
              { "en": "Three days?", "pt": "Três dias?" }, { "en": "That would mean", "pt": "Isso significaria" }, { "en": "working all weekend.", "pt": "trabalhar o fim de semana inteiro." } ] },
            { "tipo": "escuta", "termo": "on time", "falante": "gerente", "audio": "One week is a lot. I'd rather launch something small on time than nothing at all.",
              "pergunta": "Listen. What did Kenji say about the launch?", "opcoes": ["One week is a lot. I'd rather launch something small on time than nothing at all.", "One week is too much. I'd rather launch something big on time than nothing at all.", "One week is a lot. I'd rather launch nothing on time than something small."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Would it be possible", "pt": "Seria possível" }, { "en": "to split the difference?", "pt": "dividir a diferença?" }, { "en": "Five days, and no weekend work.", "pt": "Cinco dias, e sem trabalho no fim de semana." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Five days, then.", "pt": "Cinco dias, então." }, { "en": "But I'd appreciate a short update", "pt": "Mas eu gostaria de uma atualização rápida" }, { "en": "every evening.", "pt": "toda noite." } ] },
            { "tipo": "completar", "termo": "deal", "pergunta": "Noah accepts Kenji's conditions. Complete his answer:",
              "textoAntes": "That's a", "textoDepois": ". You'll get an update every evening.", "respostas": ["deal"], "dica": "It means that both sides accept the plan.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "That's a deal.", "pt": "Fechado." }, { "en": "You'll get an update", "pt": "Você vai receber uma atualização" }, { "en": "every evening.", "pt": "toda noite." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Kenji.", "pt": "Valeu, Kenji." }, { "en": "I'd rather work late on weekdays", "pt": "Prefiro trabalhar até tarde durante a semana" }, { "en": "than lose my Sundays.", "pt": "a perder meus domingos." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Fair enough.", "pt": "Justo." }, { "en": "Now go and make that list perfect.", "pt": "Agora vão lá deixar essa lista perfeita." } ] }
          ],
          "vocabulario": [
            { "en": "I was wondering if", "pt": "eu queria saber se", "reforco": false },
            { "en": "would rather", "pt": "preferiria", "reforco": false },
            { "en": "on time", "pt": "no prazo", "reforco": false },
            { "en": "deal", "pt": "acordo fechado", "reforco": false },
            { "en": "would you mind", "pt": "você se importaria", "reforco": false },
            { "en": "split the difference", "pt": "dividir a diferença", "reforco": false }
          ]
        }
        """;
}
