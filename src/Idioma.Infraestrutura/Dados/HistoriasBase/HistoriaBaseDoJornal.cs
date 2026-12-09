namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 do Jornal ("Manchetes": voz passiva no presente e no passado; até 18 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoJornal
{
    public const string Titulo = "A ponte fechada da Maple Heights";

    public const string Json = """
        {
          "titulo": "The bridge is closed",
          "tituloPt": "A ponte fechada da Maple Heights",
          "situacao": "escrever a notícia da ponte fechada",
          "passos": [
            { "tipo": "narracao", "texto": "It's Monday morning at the Heights Gazette. Lia is designing the front page, and Sam, the new intern, has come in early." },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Big news this morning.", "pt": "Notícia grande hoje de manhã." }, { "en": "The old bridge on Hill Road", "pt": "A ponte velha da Hill Road" }, { "en": "was closed last night.", "pt": "foi fechada ontem à noite." }, { "en": "Luckily, nobody was hurt.", "pt": "Por sorte, ninguém se feriu." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "Closed?", "pt": "Fechada?" }, { "en": "Why was it closed?", "pt": "Por que ela foi fechada?" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Cracks were found", "pt": "Foram encontradas rachaduras" }, { "en": "in the main beam.", "pt": "na viga principal." }, { "en": "Engineers were called in", "pt": "Os engenheiros foram chamados" }, { "en": "around midnight.", "pt": "por volta da meia-noite." } ] },
            { "tipo": "compreensao", "termo": "was closed", "pergunta": "Why was the old bridge closed?",
              "opcoes": ["Cracks were found in the main beam.", "It was damaged by a truck.", "It is being painted."], "correta": 0 },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "I've got a headline:", "pt": "Eu tenho uma manchete:" }, { "en": "Old Bridge Closed", "pt": "Ponte Velha Fechada" }, { "en": "After Cracks Found!", "pt": "Após Rachaduras Encontradas!" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Not bad, Sam.", "pt": "Nada mal, Sam." }, { "en": "Short headlines", "pt": "Manchetes curtas" }, { "en": "are read by more people.", "pt": "são lidas por mais gente." } ] },
            { "tipo": "suaVez", "termo": "be repaired", "pergunta": "Lia wants to know about the repairs. What should she ask Nora?",
              "opcoes": ["When will the bridge be repaired?", "Who painted the bridge last year?", "Can I walk across the bridge today?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "When will the bridge", "pt": "Quando a ponte vai" }, { "en": "be repaired?", "pt": "ser consertada?" } ] } },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "The work is being planned", "pt": "A obra está sendo planejada" }, { "en": "right now.", "pt": "neste momento." }, { "en": "The city says the bridge", "pt": "A prefeitura diz que a ponte" }, { "en": "will be reopened in two weeks.", "pt": "vai ser reaberta em duas semanas." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "surpresa", "trechos": [
              { "en": "Two weeks?", "pt": "Duas semanas?" }, { "en": "My bus to work", "pt": "Meu ônibus para o trabalho" }, { "en": "goes over that bridge", "pt": "passa por aquela ponte" }, { "en": "every day!", "pt": "todo dia!" } ] },
            { "tipo": "escuta", "termo": "will be reopened", "falante": "editora", "audio": "The work is being planned right now. The city says the bridge will be reopened in two weeks.",
              "pergunta": "Listen. What did Nora say about the repairs?", "opcoes": ["The work is being planned right now. The city says the bridge will be reopened in two weeks.", "The work is being done right now. The city says the bridge will be reopened in three weeks.", "The work was planned last month. The city says the bridge will be closed for two weeks."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "So the school buses", "pt": "Então os ônibus escolares" }, { "en": "are being sent another way.", "pt": "estão sendo mandados por outro caminho." }, { "en": "That's a story too.", "pt": "Isso também é uma notícia." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Good thinking, Lia.", "pt": "Bem pensado, Lia." }, { "en": "So where should", "pt": "Então onde deveria" }, { "en": "the bridge story go?", "pt": "entrar a matéria da ponte?" } ] },
            { "tipo": "completar", "termo": "front page", "pergunta": "Nora asks where the story should go. Complete Lia's answer:",
              "textoAntes": "Let's put it on the", "textoDepois": ".", "respostas": ["front page"], "dica": "It is the first page of the newspaper.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Let's put it", "pt": "Vamos colocar" }, { "en": "on the front page.", "pt": "na primeira página." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "And my headline", "pt": "E a minha manchete" }, { "en": "goes above it,", "pt": "vai em cima dela," }, { "en": "right?", "pt": "né?" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Only if every fact is checked twice,", "pt": "Só se cada fato for conferido duas vezes," }, { "en": "Sam.", "pt": "Sam." }, { "en": "Now let's get this paper printed!", "pt": "Agora vamos mandar imprimir este jornal!" } ] }
          ],
          "vocabulario": [
            { "en": "was closed", "pt": "foi fechada", "reforco": false },
            { "en": "be repaired", "pt": "ser consertada", "reforco": false },
            { "en": "will be reopened", "pt": "vai ser reaberta", "reforco": false },
            { "en": "front page", "pt": "primeira página", "reforco": false },
            { "en": "headline", "pt": "manchete", "reforco": false },
            { "en": "cracks", "pt": "rachaduras", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The bridge is closed",
          "tituloPt": "A ponte fechada da Maple Heights",
          "situacao": "escrever a notícia da ponte fechada",
          "passos": [
            { "tipo": "narracao", "texto": "It's Monday morning at the Heights Gazette. Noah is designing the front page, and Sam, the new intern, has come in early." },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Big news this morning.", "pt": "Notícia grande hoje de manhã." }, { "en": "The old bridge on Hill Road", "pt": "A ponte velha da Hill Road" }, { "en": "was closed last night.", "pt": "foi fechada ontem à noite." }, { "en": "Luckily, nobody was hurt.", "pt": "Por sorte, ninguém se feriu." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "surpresa", "trechos": [
              { "en": "Closed?", "pt": "Fechada?" }, { "en": "Why was it closed?", "pt": "Por que ela foi fechada?" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Cracks were found", "pt": "Foram encontradas rachaduras" }, { "en": "in the main beam.", "pt": "na viga principal." }, { "en": "Engineers were called in", "pt": "Os engenheiros foram chamados" }, { "en": "around midnight.", "pt": "por volta da meia-noite." } ] },
            { "tipo": "compreensao", "termo": "was closed", "pergunta": "Why was the old bridge closed?",
              "opcoes": ["Cracks were found in the main beam.", "It was damaged by a truck.", "It is being painted."], "correta": 0 },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "I've got a headline:", "pt": "Eu tenho uma manchete:" }, { "en": "Old Bridge Closed", "pt": "Ponte Velha Fechada" }, { "en": "After Cracks Found!", "pt": "Após Rachaduras Encontradas!" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Not bad, Sam.", "pt": "Nada mal, Sam." }, { "en": "Short headlines", "pt": "Manchetes curtas" }, { "en": "are read by more people.", "pt": "são lidas por mais gente." } ] },
            { "tipo": "suaVez", "termo": "be repaired", "pergunta": "Noah wants to know about the repairs. What should he ask Nora?",
              "opcoes": ["When will the bridge be repaired?", "Who painted the bridge last year?", "Can I walk across the bridge today?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "When will the bridge", "pt": "Quando a ponte vai" }, { "en": "be repaired?", "pt": "ser consertada?" } ] } },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "The work is being planned", "pt": "A obra está sendo planejada" }, { "en": "right now.", "pt": "neste momento." }, { "en": "The city says the bridge", "pt": "A prefeitura diz que a ponte" }, { "en": "will be reopened in two weeks.", "pt": "vai ser reaberta em duas semanas." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "surpresa", "trechos": [
              { "en": "Two weeks?", "pt": "Duas semanas?" }, { "en": "My bus to work", "pt": "Meu ônibus para o trabalho" }, { "en": "goes over that bridge", "pt": "passa por aquela ponte" }, { "en": "every day!", "pt": "todo dia!" } ] },
            { "tipo": "escuta", "termo": "will be reopened", "falante": "editora", "audio": "The work is being planned right now. The city says the bridge will be reopened in two weeks.",
              "pergunta": "Listen. What did Nora say about the repairs?", "opcoes": ["The work is being planned right now. The city says the bridge will be reopened in two weeks.", "The work is being done right now. The city says the bridge will be reopened in three weeks.", "The work was planned last month. The city says the bridge will be closed for two weeks."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "So the school buses", "pt": "Então os ônibus escolares" }, { "en": "are being sent another way.", "pt": "estão sendo mandados por outro caminho." }, { "en": "That's a story too.", "pt": "Isso também é uma notícia." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Good thinking, Noah.", "pt": "Bem pensado, Noah." }, { "en": "So where should", "pt": "Então onde deveria" }, { "en": "the bridge story go?", "pt": "entrar a matéria da ponte?" } ] },
            { "tipo": "completar", "termo": "front page", "pergunta": "Nora asks where the story should go. Complete Noah's answer:",
              "textoAntes": "Let's put it on the", "textoDepois": ".", "respostas": ["front page"], "dica": "It is the first page of the newspaper.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Let's put it", "pt": "Vamos colocar" }, { "en": "on the front page.", "pt": "na primeira página." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "And my headline", "pt": "E a minha manchete" }, { "en": "goes above it,", "pt": "vai em cima dela," }, { "en": "right?", "pt": "né?" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Only if every fact is checked twice,", "pt": "Só se cada fato for conferido duas vezes," }, { "en": "Sam.", "pt": "Sam." }, { "en": "Now let's get this paper printed!", "pt": "Agora vamos mandar imprimir este jornal!" } ] }
          ],
          "vocabulario": [
            { "en": "was closed", "pt": "foi fechada", "reforco": false },
            { "en": "be repaired", "pt": "ser consertada", "reforco": false },
            { "en": "will be reopened", "pt": "vai ser reaberta", "reforco": false },
            { "en": "front page", "pt": "primeira página", "reforco": false },
            { "en": "headline", "pt": "manchete", "reforco": false },
            { "en": "cracks", "pt": "rachaduras", "reforco": false }
          ]
        }
        """;
}
