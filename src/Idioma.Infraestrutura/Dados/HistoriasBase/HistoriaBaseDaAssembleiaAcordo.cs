namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 da Assembleia ("Chegar a um acordo": should have, condicional do 3º tipo, compromise; até 22 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDaAssembleiaAcordo
{
    public const string Titulo = "Devíamos ter votado antes";

    public const string Json = """
        {
          "titulo": "We should have voted first",
          "tituloPt": "Devíamos ter votado antes",
          "situacao": "chegar a um acordo depois do mês de teste",
          "passos": [
            { "tipo": "narracao", "texto": "The trial month on Hill Street is over. Some neighbors loved it, others complained about the noise, and Mr. Okafor has called an emergency meeting." },
            { "tipo": "fala", "falante": "presidente", "emocao": "triste", "trechos": [
              { "en": "I'll be honest.", "pt": "Vou ser sincero." }, { "en": "We should have asked everyone", "pt": "Devíamos ter perguntado a todo mundo" }, { "en": "before we started the trial.", "pt": "antes de começar o teste." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "If we had voted first,", "pt": "Se tivéssemos votado antes," }, { "en": "half of these complaints", "pt": "metade dessas reclamações" }, { "en": "would never have happened.", "pt": "nunca teria acontecido." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Maybe.", "pt": "Talvez." }, { "en": "But the shops did really well,", "pt": "Mas as lojas foram muito bem," }, { "en": "and kids played in the street", "pt": "e as crianças brincaram na rua" }, { "en": "every weekend.", "pt": "todo fim de semana." } ] },
            { "tipo": "compreensao", "termo": "should have asked", "pergunta": "What does Mr. Okafor think the association did wrong?",
              "opcoes": ["It didn't ask everyone before the trial.", "It closed the street for too long.", "It didn't invite the shop owners."], "correta": 0 },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Both sides are right.", "pt": "Os dois lados têm razão." }, { "en": "So let's find something", "pt": "Então vamos achar algo" }, { "en": "everyone can live with.", "pt": "com que todo mundo consiga conviver." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "confusa", "trechos": [
              { "en": "What if we closed the street", "pt": "E se a gente fechasse a rua" }, { "en": "only on Sundays?", "pt": "só aos domingos?" }, { "en": "Saturday nights were the noisy ones.", "pt": "As noites de sábado é que foram barulhentas." } ] },
            { "tipo": "suaVez", "termo": "meet halfway", "pergunta": "Lia likes Mrs. Kim's idea. What should she say?",
              "opcoes": ["That sounds fair. Let's meet halfway.", "That's not fair. I'm leaving.", "Let's close the street every night."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "That sounds fair.", "pt": "Parece justo." }, { "en": "Let's meet halfway.", "pt": "Vamos ceder cada um um pouco." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "If we had thought of this earlier,", "pt": "Se tivéssemos pensado nisso antes," }, { "en": "we would have saved", "pt": "teríamos evitado" }, { "en": "a lot of arguments.", "pt": "muita discussão." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "Well,", "pt": "Bom," }, { "en": "we've learned our lesson.", "pt": "aprendemos a lição." }, { "en": "Next time, we vote first.", "pt": "Da próxima vez, votamos primeiro." } ] },
            { "tipo": "escuta", "termo": "live with", "falante": "presidente", "audio": "Both sides are right. So let's find something everyone can live with.",
              "pergunta": "Listen. What did Mr. Okafor say about the two groups?", "opcoes": ["Both sides are right. So let's find something everyone can live with.", "Both sides are wrong. So let's find something everyone can agree with.", "Both sides are right. So let's find somewhere everyone can live."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Should we write the decision down", "pt": "Devemos registrar a decisão por escrito" }, { "en": "and send it to every building?", "pt": "e mandar para todos os prédios?" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "And this time,", "pt": "E desta vez," }, { "en": "we'll put it to a vote first.", "pt": "vamos colocar em votação primeiro." } ] },
            { "tipo": "completar", "termo": "compromise", "pergunta": "Lia describes the Sunday plan. Complete her line:",
              "textoAntes": "It's not perfect, but it's a good", "textoDepois": ".", "respostas": ["compromise", "deal"], "dica": "It is a deal where each side gives up a little.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "It's not perfect,", "pt": "Não é perfeito," }, { "en": "but it's a good compromise.", "pt": "mas é um bom meio-termo." } ] } },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "Agreed.", "pt": "De acordo." }, { "en": "All in favor,", "pt": "Quem for a favor," }, { "en": "raise your hands!", "pt": "levante a mão!" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "That's everyone.", "pt": "Todo mundo." }, { "en": "The Sunday street is official!", "pt": "A rua de domingo é oficial!" } ] }
          ],
          "vocabulario": [
            { "en": "should have asked", "pt": "devíamos ter perguntado", "reforco": false },
            { "en": "meet halfway", "pt": "ceder cada um um pouco", "reforco": false },
            { "en": "live with", "pt": "conviver com", "reforco": false },
            { "en": "compromise", "pt": "meio-termo", "reforco": false },
            { "en": "would have saved", "pt": "teria evitado", "reforco": false },
            { "en": "complaints", "pt": "reclamações", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "We should have voted first",
          "tituloPt": "Devíamos ter votado antes",
          "situacao": "chegar a um acordo depois do mês de teste",
          "passos": [
            { "tipo": "narracao", "texto": "The trial month on Hill Street is over. Some neighbors loved it, others complained about the noise, and Mr. Okafor has called an emergency meeting." },
            { "tipo": "fala", "falante": "presidente", "emocao": "triste", "trechos": [
              { "en": "I'll be honest.", "pt": "Vou ser sincero." }, { "en": "We should have asked everyone", "pt": "Devíamos ter perguntado a todo mundo" }, { "en": "before we started the trial.", "pt": "antes de começar o teste." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "If we had voted first,", "pt": "Se tivéssemos votado antes," }, { "en": "half of these complaints", "pt": "metade dessas reclamações" }, { "en": "would never have happened.", "pt": "nunca teria acontecido." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Maybe.", "pt": "Talvez." }, { "en": "But the shops did really well,", "pt": "Mas as lojas foram muito bem," }, { "en": "and kids played in the street", "pt": "e as crianças brincaram na rua" }, { "en": "every weekend.", "pt": "todo fim de semana." } ] },
            { "tipo": "compreensao", "termo": "should have asked", "pergunta": "What does Mr. Okafor think the association did wrong?",
              "opcoes": ["It didn't ask everyone before the trial.", "It closed the street for too long.", "It didn't invite the shop owners."], "correta": 0 },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Both sides are right.", "pt": "Os dois lados têm razão." }, { "en": "So let's find something", "pt": "Então vamos achar algo" }, { "en": "everyone can live with.", "pt": "com que todo mundo consiga conviver." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "confusa", "trechos": [
              { "en": "What if we closed the street", "pt": "E se a gente fechasse a rua" }, { "en": "only on Sundays?", "pt": "só aos domingos?" }, { "en": "Saturday nights were the noisy ones.", "pt": "As noites de sábado é que foram barulhentas." } ] },
            { "tipo": "suaVez", "termo": "meet halfway", "pergunta": "Noah likes Mrs. Kim's idea. What should he say?",
              "opcoes": ["That sounds fair. Let's meet halfway.", "That's not fair. I'm leaving.", "Let's close the street every night."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "That sounds fair.", "pt": "Parece justo." }, { "en": "Let's meet halfway.", "pt": "Vamos ceder cada um um pouco." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "If we had thought of this earlier,", "pt": "Se tivéssemos pensado nisso antes," }, { "en": "we would have saved", "pt": "teríamos evitado" }, { "en": "a lot of arguments.", "pt": "muita discussão." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "Well,", "pt": "Bom," }, { "en": "we've learned our lesson.", "pt": "aprendemos a lição." }, { "en": "Next time, we vote first.", "pt": "Da próxima vez, votamos primeiro." } ] },
            { "tipo": "escuta", "termo": "live with", "falante": "presidente", "audio": "Both sides are right. So let's find something everyone can live with.",
              "pergunta": "Listen. What did Mr. Okafor say about the two groups?", "opcoes": ["Both sides are right. So let's find something everyone can live with.", "Both sides are wrong. So let's find something everyone can agree with.", "Both sides are right. So let's find somewhere everyone can live."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Should we write the decision down", "pt": "Devemos registrar a decisão por escrito" }, { "en": "and send it to every building?", "pt": "e mandar para todos os prédios?" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "And this time,", "pt": "E desta vez," }, { "en": "we'll put it to a vote first.", "pt": "vamos colocar em votação primeiro." } ] },
            { "tipo": "completar", "termo": "compromise", "pergunta": "Noah describes the Sunday plan. Complete his line:",
              "textoAntes": "It's not perfect, but it's a good", "textoDepois": ".", "respostas": ["compromise", "deal"], "dica": "It is a deal where each side gives up a little.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "It's not perfect,", "pt": "Não é perfeito," }, { "en": "but it's a good compromise.", "pt": "mas é um bom meio-termo." } ] } },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "Agreed.", "pt": "De acordo." }, { "en": "All in favor,", "pt": "Quem for a favor," }, { "en": "raise your hands!", "pt": "levante a mão!" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "That's everyone.", "pt": "Todo mundo." }, { "en": "The Sunday street is official!", "pt": "A rua de domingo é oficial!" } ] }
          ],
          "vocabulario": [
            { "en": "should have asked", "pt": "devíamos ter perguntado", "reforco": false },
            { "en": "meet halfway", "pt": "ceder cada um um pouco", "reforco": false },
            { "en": "live with", "pt": "conviver com", "reforco": false },
            { "en": "compromise", "pt": "meio-termo", "reforco": false },
            { "en": "would have saved", "pt": "teria evitado", "reforco": false },
            { "en": "complaints", "pt": "reclamações", "reforco": false }
          ]
        }
        """;
}
