namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 do Escritório ("Apresentar": present perfect continuous, números e tendências; até 18 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoEscritorio
{
    public const string Titulo = "Três meses testando o app";

    public const string Json = """
        {
          "titulo": "Three months of testing",
          "tituloPt": "Três meses testando o app",
          "situacao": "apresentar os resultados do app",
          "passos": [
            { "tipo": "narracao", "texto": "In a glass office on the top floor of Heights Tower, Lia and her business partner Ava present three months of work on their recipe app to Kenji, the project manager." },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "Okay, team.", "pt": "Muito bem, equipe." }, { "en": "Show me what you've been working on.", "pt": "Me mostrem no que vocês estão trabalhando." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "We've been testing the app", "pt": "Estamos testando o app" }, { "en": "with forty home cooks", "pt": "com quarenta cozinheiros amadores" }, { "en": "since September.", "pt": "desde setembro." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "And downloads have been growing", "pt": "E os downloads vêm crescendo" }, { "en": "every week.", "pt": "toda semana." }, { "en": "We have almost two thousand users now.", "pt": "Agora temos quase dois mil usuários." } ] },
            { "tipo": "compreensao", "termo": "have been growing", "pergunta": "What has been happening to the downloads?",
              "opcoes": ["They have been growing every week.", "They have been falling since September.", "They stopped last week."], "correta": 0 },
            { "tipo": "fala", "falante": "gerente", "emocao": "surpresa", "trechos": [
              { "en": "Two thousand?", "pt": "Dois mil?" }, { "en": "That's impressive.", "pt": "Impressionante." }, { "en": "What have users been saying?", "pt": "O que os usuários têm dito?" } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "neutra", "trechos": [
              { "en": "Mostly good things.", "pt": "Na maioria, coisas boas." }, { "en": "But some of them have been asking", "pt": "Mas alguns têm pedido" }, { "en": "for a shopping list feature.", "pt": "uma função de lista de compras." } ] },
            { "tipo": "suaVez", "termo": "we've been designing", "pergunta": "Lia wants to show that the team already has a plan. What should she say?",
              "opcoes": ["We've been designing it for two weeks.", "We've been sleeping in the office.", "We haven't opened the app since May."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "We've been designing it", "pt": "Estamos desenhando essa função" }, { "en": "for two weeks.", "pt": "há duas semanas." } ] } },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "I like that you've been listening", "pt": "Gosto de ver que vocês têm escutado" }, { "en": "to the users.", "pt": "os usuários." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "confusa", "trechos": [
              { "en": "The problem is", "pt": "O problema é que" }, { "en": "the app has been crashing", "pt": "o app vem travando" }, { "en": "on older phones.", "pt": "nos celulares mais antigos." } ] },
            { "tipo": "escuta", "termo": "feature", "falante": "socia", "audio": "Mostly good things. But some of them have been asking for a shopping list feature.",
              "pergunta": "Listen. What did Ava say about the users?", "opcoes": ["Mostly good things. But some of them have been asking for a shopping list feature.", "Mostly bad things. But some of them have been asking for a shopping cart feature.", "Mostly good things. But most of them have been asking for a recipe list feature."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Our developer has been fixing it", "pt": "Nosso desenvolvedor está corrigindo isso" }, { "en": "since Monday.", "pt": "desde segunda." }, { "en": "It should be ready by Friday.", "pt": "Deve ficar pronto até sexta." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "All right.", "pt": "Tudo bem." }, { "en": "Before we finish,", "pt": "Antes de terminarmos," }, { "en": "give me one last summary.", "pt": "me deem um último resumo." } ] },
            { "tipo": "completar", "termo": "have been cooking", "pergunta": "Kenji asks for one last summary. Complete Lia's line:",
              "textoAntes": "So far, users have been", "textoDepois": " at home more often.", "respostas": ["cooking"], "dica": "Think of what people do in the kitchen.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "So far,", "pt": "Até agora," }, { "en": "users have been cooking", "pt": "os usuários têm cozinhado" }, { "en": "at home more often.", "pt": "em casa com mais frequência." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "And that's exactly", "pt": "E é exatamente por isso" }, { "en": "why we started this app.", "pt": "que começamos este app." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Great presentation, both of you.", "pt": "Ótima apresentação, vocês dois." }, { "en": "Let's meet again next month.", "pt": "Vamos nos reunir de novo no mês que vem." } ] }
          ],
          "vocabulario": [
            { "en": "have been growing", "pt": "vêm crescendo", "reforco": false },
            { "en": "we've been designing", "pt": "estamos desenhando", "reforco": false },
            { "en": "feature", "pt": "função", "reforco": false },
            { "en": "have been cooking", "pt": "têm cozinhado", "reforco": false },
            { "en": "crashing", "pt": "travando", "reforco": false },
            { "en": "so far", "pt": "até agora", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Three months of testing",
          "tituloPt": "Três meses testando o app",
          "situacao": "apresentar os resultados do app",
          "passos": [
            { "tipo": "narracao", "texto": "In a glass office on the top floor of Heights Tower, Noah and his business partner Ava present three months of work on their recipe app to Kenji, the project manager." },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "Okay, team.", "pt": "Muito bem, equipe." }, { "en": "Show me what you've been working on.", "pt": "Me mostrem no que vocês estão trabalhando." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "We've been testing the app", "pt": "Estamos testando o app" }, { "en": "with forty home cooks", "pt": "com quarenta cozinheiros amadores" }, { "en": "since September.", "pt": "desde setembro." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "And downloads have been growing", "pt": "E os downloads vêm crescendo" }, { "en": "every week.", "pt": "toda semana." }, { "en": "We have almost two thousand users now.", "pt": "Agora temos quase dois mil usuários." } ] },
            { "tipo": "compreensao", "termo": "have been growing", "pergunta": "What has been happening to the downloads?",
              "opcoes": ["They have been growing every week.", "They have been falling since September.", "They stopped last week."], "correta": 0 },
            { "tipo": "fala", "falante": "gerente", "emocao": "surpresa", "trechos": [
              { "en": "Two thousand?", "pt": "Dois mil?" }, { "en": "That's impressive.", "pt": "Impressionante." }, { "en": "What have users been saying?", "pt": "O que os usuários têm dito?" } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "neutra", "trechos": [
              { "en": "Mostly good things.", "pt": "Na maioria, coisas boas." }, { "en": "But some of them have been asking", "pt": "Mas alguns têm pedido" }, { "en": "for a shopping list feature.", "pt": "uma função de lista de compras." } ] },
            { "tipo": "suaVez", "termo": "we've been designing", "pergunta": "Noah wants to show that the team already has a plan. What should he say?",
              "opcoes": ["We've been designing it for two weeks.", "We've been sleeping in the office.", "We haven't opened the app since May."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "We've been designing it", "pt": "Estamos desenhando essa função" }, { "en": "for two weeks.", "pt": "há duas semanas." } ] } },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "I like that you've been listening", "pt": "Gosto de ver que vocês têm escutado" }, { "en": "to the users.", "pt": "os usuários." } ] },
            { "tipo": "fala", "falante": "socia", "emocao": "confusa", "trechos": [
              { "en": "The problem is", "pt": "O problema é que" }, { "en": "the app has been crashing", "pt": "o app vem travando" }, { "en": "on older phones.", "pt": "nos celulares mais antigos." } ] },
            { "tipo": "escuta", "termo": "feature", "falante": "socia", "audio": "Mostly good things. But some of them have been asking for a shopping list feature.",
              "pergunta": "Listen. What did Ava say about the users?", "opcoes": ["Mostly good things. But some of them have been asking for a shopping list feature.", "Mostly bad things. But some of them have been asking for a shopping cart feature.", "Mostly good things. But most of them have been asking for a recipe list feature."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Our developer has been fixing it", "pt": "Nosso desenvolvedor está corrigindo isso" }, { "en": "since Monday.", "pt": "desde segunda." }, { "en": "It should be ready by Friday.", "pt": "Deve ficar pronto até sexta." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "neutra", "trechos": [
              { "en": "All right.", "pt": "Tudo bem." }, { "en": "Before we finish,", "pt": "Antes de terminarmos," }, { "en": "give me one last summary.", "pt": "me deem um último resumo." } ] },
            { "tipo": "completar", "termo": "have been cooking", "pergunta": "Kenji asks for one last summary. Complete Noah's line:",
              "textoAntes": "So far, users have been", "textoDepois": " at home more often.", "respostas": ["cooking"], "dica": "Think of what people do in the kitchen.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "So far,", "pt": "Até agora," }, { "en": "users have been cooking", "pt": "os usuários têm cozinhado" }, { "en": "at home more often.", "pt": "em casa com mais frequência." } ] } },
            { "tipo": "fala", "falante": "socia", "emocao": "feliz", "trechos": [
              { "en": "And that's exactly", "pt": "E é exatamente por isso" }, { "en": "why we started this app.", "pt": "que começamos este app." } ] },
            { "tipo": "fala", "falante": "gerente", "emocao": "feliz", "trechos": [
              { "en": "Great presentation, both of you.", "pt": "Ótima apresentação, vocês dois." }, { "en": "Let's meet again next month.", "pt": "Vamos nos reunir de novo no mês que vem." } ] }
          ],
          "vocabulario": [
            { "en": "have been growing", "pt": "vêm crescendo", "reforco": false },
            { "en": "we've been designing", "pt": "estamos desenhando", "reforco": false },
            { "en": "feature", "pt": "função", "reforco": false },
            { "en": "have been cooking", "pt": "têm cozinhado", "reforco": false },
            { "en": "crashing", "pt": "travando", "reforco": false },
            { "en": "so far", "pt": "até agora", "reforco": false }
          ]
        }
        """;
}
