namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Jornal ("Entrevistar": reported speech, perguntas indiretas; até 20 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoJornalEntrevistar
{
    public const string Titulo = "O que a testemunha disse";

    public const string Json = """
        {
          "titulo": "What the witness said",
          "tituloPt": "O que a testemunha disse",
          "situacao": "relatar o que a testemunha disse",
          "passos": [
            { "tipo": "narracao", "texto": "Lia and Sam come back from Hill Road with their notes. Nora wants to know exactly what the bus driver told them about the bridge." },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Welcome back.", "pt": "Bem-vindos de volta." }, { "en": "So,", "pt": "E aí," }, { "en": "what did the bus driver say?", "pt": "o que o motorista do ônibus disse?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "He said that he had heard", "pt": "Ele disse que tinha ouvido" }, { "en": "a loud noise", "pt": "um barulho alto" }, { "en": "on Sunday night.", "pt": "no domingo à noite." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "surpresa", "trechos": [
              { "en": "And he told us", "pt": "E ele contou pra gente" }, { "en": "he had seen a crack", "pt": "que tinha visto uma rachadura" }, { "en": "the week before!", "pt": "na semana anterior!" } ] },
            { "tipo": "compreensao", "termo": "told us", "pergunta": "What did the driver say he had seen?",
              "opcoes": ["A crack in the bridge, a week earlier.", "A truck on the bridge on Sunday.", "A police car near the school."], "correta": 0 },
            { "tipo": "fala", "falante": "editora", "emocao": "confusa", "trechos": [
              { "en": "Wait.", "pt": "Espera." }, { "en": "Did he report the crack", "pt": "Ele avisou da rachadura" }, { "en": "to the city?", "pt": "à prefeitura?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "He said he had called them twice,", "pt": "Ele disse que tinha ligado para eles duas vezes," }, { "en": "but nobody had answered.", "pt": "mas ninguém tinha atendido." } ] },
            { "tipo": "suaVez", "termo": "asked whether", "pergunta": "Nora wants to know if Lia asked about the city's answer. What should Lia say?",
              "opcoes": ["I asked him whether they had ever called back.", "I asked him to drive more slowly.", "I said that the bridge looked nice."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I asked him whether", "pt": "Eu perguntei a ele se" }, { "en": "they had ever called back.", "pt": "eles chegaram a retornar a ligação." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "And he said no!", "pt": "E ele disse que não!" }, { "en": "He said they never", "pt": "Ele disse que eles nunca" }, { "en": "called him back.", "pt": "retornaram a ligação." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "That's a strong quote.", "pt": "Essa é uma citação forte." }, { "en": "But is he willing to be named", "pt": "Mas ele aceita ter o nome citado" }, { "en": "in the article?", "pt": "na matéria?" } ] },
            { "tipo": "escuta", "termo": "had seen", "falante": "estagiario", "audio": "And he told us he had seen a crack the week before!",
              "pergunta": "Listen. What did Sam say about the driver?", "opcoes": ["And he told us he had seen a crack the week before!", "And he told us he had seen a truck the week before!", "And he told us he had fixed a crack the day before!"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "He told me", "pt": "Ele me disse" }, { "en": "he wanted people to know the truth.", "pt": "que queria que as pessoas soubessem a verdade." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Great.", "pt": "Ótimo." }, { "en": "Then write it up", "pt": "Então escreva a matéria" }, { "en": "and send it to me by four.", "pt": "e me mande até as quatro." } ] },
            { "tipo": "completar", "termo": "said that", "pergunta": "Sam asks how the story should begin. Complete Lia's suggestion:",
              "textoAntes": "Start with: the driver", "textoDepois": " the city had ignored him.", "respostas": ["said that", "said"], "dica": "It is how a reporter repeats someone's words.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Start with:", "pt": "Comece com:" }, { "en": "the driver said that", "pt": "o motorista disse que" }, { "en": "the city had ignored him.", "pt": "a prefeitura o tinha ignorado." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "Can I write", "pt": "Posso escrever" }, { "en": "the headline again?", "pt": "a manchete de novo?" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "You can, Sam.", "pt": "Pode, Sam." }, { "en": "But this time,", "pt": "Mas desta vez," }, { "en": "check every quote with Lia first.", "pt": "confira cada citação com a Lia antes." } ] }
          ],
          "vocabulario": [
            { "en": "told us", "pt": "contou pra gente", "reforco": false },
            { "en": "asked whether", "pt": "perguntou se", "reforco": false },
            { "en": "had seen", "pt": "tinha visto", "reforco": false },
            { "en": "said that", "pt": "disse que", "reforco": false },
            { "en": "quote", "pt": "citação", "reforco": false },
            { "en": "write it up", "pt": "redigir a matéria", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "What the witness said",
          "tituloPt": "O que a testemunha disse",
          "situacao": "relatar o que a testemunha disse",
          "passos": [
            { "tipo": "narracao", "texto": "Noah and Sam come back from Hill Road with their notes. Nora wants to know exactly what the bus driver told them about the bridge." },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Welcome back.", "pt": "Bem-vindos de volta." }, { "en": "So,", "pt": "E aí," }, { "en": "what did the bus driver say?", "pt": "o que o motorista do ônibus disse?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "He said that he had heard", "pt": "Ele disse que tinha ouvido" }, { "en": "a loud noise", "pt": "um barulho alto" }, { "en": "on Sunday night.", "pt": "no domingo à noite." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "surpresa", "trechos": [
              { "en": "And he told us", "pt": "E ele contou pra gente" }, { "en": "he had seen a crack", "pt": "que tinha visto uma rachadura" }, { "en": "the week before!", "pt": "na semana anterior!" } ] },
            { "tipo": "compreensao", "termo": "told us", "pergunta": "What did the driver say he had seen?",
              "opcoes": ["A crack in the bridge, a week earlier.", "A truck on the bridge on Sunday.", "A police car near the school."], "correta": 0 },
            { "tipo": "fala", "falante": "editora", "emocao": "confusa", "trechos": [
              { "en": "Wait.", "pt": "Espera." }, { "en": "Did he report the crack", "pt": "Ele avisou da rachadura" }, { "en": "to the city?", "pt": "à prefeitura?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "He said he had called them twice,", "pt": "Ele disse que tinha ligado para eles duas vezes," }, { "en": "but nobody had answered.", "pt": "mas ninguém tinha atendido." } ] },
            { "tipo": "suaVez", "termo": "asked whether", "pergunta": "Nora wants to know if Noah asked about the city's answer. What should Noah say?",
              "opcoes": ["I asked him whether they had ever called back.", "I asked him to drive more slowly.", "I said that the bridge looked nice."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I asked him whether", "pt": "Eu perguntei a ele se" }, { "en": "they had ever called back.", "pt": "eles chegaram a retornar a ligação." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "And he said no!", "pt": "E ele disse que não!" }, { "en": "He said they never", "pt": "Ele disse que eles nunca" }, { "en": "called him back.", "pt": "retornaram a ligação." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "That's a strong quote.", "pt": "Essa é uma citação forte." }, { "en": "But is he willing to be named", "pt": "Mas ele aceita ter o nome citado" }, { "en": "in the article?", "pt": "na matéria?" } ] },
            { "tipo": "escuta", "termo": "had seen", "falante": "estagiario", "audio": "And he told us he had seen a crack the week before!",
              "pergunta": "Listen. What did Sam say about the driver?", "opcoes": ["And he told us he had seen a crack the week before!", "And he told us he had seen a truck the week before!", "And he told us he had fixed a crack the day before!"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "He told me", "pt": "Ele me disse" }, { "en": "he wanted people to know the truth.", "pt": "que queria que as pessoas soubessem a verdade." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Great.", "pt": "Ótimo." }, { "en": "Then write it up", "pt": "Então escreva a matéria" }, { "en": "and send it to me by four.", "pt": "e me mande até as quatro." } ] },
            { "tipo": "completar", "termo": "said that", "pergunta": "Sam asks how the story should begin. Complete Noah's suggestion:",
              "textoAntes": "Start with: the driver", "textoDepois": " the city had ignored him.", "respostas": ["said that", "said"], "dica": "It is how a reporter repeats someone's words.",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Start with:", "pt": "Comece com:" }, { "en": "the driver said that", "pt": "o motorista disse que" }, { "en": "the city had ignored him.", "pt": "a prefeitura o tinha ignorado." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "Can I write", "pt": "Posso escrever" }, { "en": "the headline again?", "pt": "a manchete de novo?" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "You can, Sam.", "pt": "Pode, Sam." }, { "en": "But this time,", "pt": "Mas desta vez," }, { "en": "check every quote with Noah first.", "pt": "confira cada citação com o Noah antes." } ] }
          ],
          "vocabulario": [
            { "en": "told us", "pt": "contou pra gente", "reforco": false },
            { "en": "asked whether", "pt": "perguntou se", "reforco": false },
            { "en": "had seen", "pt": "tinha visto", "reforco": false },
            { "en": "said that", "pt": "disse que", "reforco": false },
            { "en": "quote", "pt": "citação", "reforco": false },
            { "en": "write it up", "pt": "redigir a matéria", "reforco": false }
          ]
        }
        """;
}
