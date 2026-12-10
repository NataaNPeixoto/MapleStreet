namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Jornal ("Publicar": past perfect, conectivos como however, although, despite e therefore; até 22 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoJornalPublicar
{
    public const string Titulo = "Antes do fechamento da edição";

    public const string Json = """
        {
          "titulo": "Before the deadline",
          "tituloPt": "Antes do fechamento da edição",
          "situacao": "decidir se a matéria sai hoje",
          "passos": [
            { "tipo": "narracao", "texto": "It's almost nine at night at the Heights Gazette. The bridge story is ready, but Nora still hasn't decided whether to publish it." },
            { "tipo": "fala", "falante": "editora", "emocao": "confusa", "trechos": [
              { "en": "The city called an hour ago.", "pt": "A prefeitura ligou faz uma hora." }, { "en": "They say the repairs had already started", "pt": "Eles dizem que o conserto já tinha começado" }, { "en": "before we wrote the story.", "pt": "antes de escrevermos a matéria." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "Really?", "pt": "Sério?" }, { "en": "However, when we visited on Monday,", "pt": "Mas, quando fomos lá na segunda," }, { "en": "nobody had touched the bridge.", "pt": "ninguém tinha mexido na ponte." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "neutra", "trechos": [
              { "en": "I took a photo!", "pt": "Eu tirei uma foto!" }, { "en": "By the time we got there,", "pt": "Quando a gente chegou," }, { "en": "the workers had gone home.", "pt": "os operários já tinham ido para casa." } ] },
            { "tipo": "compreensao", "termo": "had already started", "pergunta": "What does the city say about the repairs?",
              "opcoes": ["They had started before the story was written.", "They will start next month.", "They were cancelled after the accident."], "correta": 0 },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Although the photo helps,", "pt": "Embora a foto ajude," }, { "en": "it doesn't prove much.", "pt": "ela não prova muita coisa." }, { "en": "We need a second source.", "pt": "Precisamos de uma segunda fonte." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "The bus driver had kept", "pt": "O motorista do ônibus tinha guardado" }, { "en": "his messages to the city.", "pt": "as mensagens dele para a prefeitura." }, { "en": "He sent me the dates", "pt": "Ele me mandou as datas" }, { "en": "this afternoon.", "pt": "hoje à tarde." } ] },
            { "tipo": "suaVez", "termo": "therefore", "pergunta": "Lia thinks the story is now complete. What should she say?",
              "opcoes": ["Therefore, I think we can publish it tonight.", "Therefore, the bridge was very pretty.", "Although it's late, I'm hungry."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Therefore,", "pt": "Portanto," }, { "en": "I think we can publish it", "pt": "acho que podemos publicar" }, { "en": "tonight.", "pt": "hoje à noite." } ] } },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Maybe.", "pt": "Talvez." }, { "en": "Despite the new dates,", "pt": "Apesar das datas novas," }, { "en": "I want the city's answer", "pt": "eu quero a resposta da prefeitura" }, { "en": "in the article too.", "pt": "na matéria também." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "confusa", "trechos": [
              { "en": "But that will make", "pt": "Mas isso vai deixar" }, { "en": "the story so long!", "pt": "a matéria enorme!" } ] },
            { "tipo": "escuta", "termo": "second source", "falante": "editora", "audio": "Although the photo helps, it doesn't prove much. We need a second source.",
              "pergunta": "Listen. What did Nora say about the photo?", "opcoes": ["Although the photo helps, it doesn't prove much. We need a second source.", "Although the photo helps, it doesn't show much. We need a better source.", "Because the photo helps, it proves a lot. We need a second photo."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Sam has a point.", "pt": "O Sam tem razão." }, { "en": "Let's cut the part about the bus route", "pt": "Vamos cortar a parte da rota do ônibus" }, { "en": "and keep both sides.", "pt": "e manter os dois lados." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Fair enough.", "pt": "Justo." }, { "en": "I'll edit it now.", "pt": "Vou editar agora." }, { "en": "We have twenty minutes", "pt": "Temos vinte minutos" }, { "en": "before the deadline.", "pt": "antes do fechamento." } ] },
            { "tipo": "completar", "termo": "fact-check", "pergunta": "Lia offers to help Nora before the paper is printed. Complete her line:",
              "textoAntes": "I'll", "textoDepois": " the names and dates one more time.", "respostas": ["fact-check", "check", "double-check"], "dica": "It means to make sure that every detail is true.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I'll fact-check", "pt": "Eu vou checar" }, { "en": "the names and dates", "pt": "os nomes e as datas" }, { "en": "one more time.", "pt": "mais uma vez." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "And I'll tell my mom", "pt": "E eu vou falar pra minha mãe" }, { "en": "to buy two copies tomorrow!", "pt": "comprar dois exemplares amanhã!" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "By tomorrow morning,", "pt": "Até amanhã de manhã," }, { "en": "the whole neighborhood will have read it.", "pt": "o bairro inteiro vai ter lido." } ] }
          ],
          "vocabulario": [
            { "en": "had already started", "pt": "já tinha começado", "reforco": false },
            { "en": "therefore", "pt": "portanto", "reforco": false },
            { "en": "second source", "pt": "segunda fonte", "reforco": false },
            { "en": "fact-check", "pt": "checar os fatos", "reforco": false },
            { "en": "although", "pt": "embora", "reforco": false },
            { "en": "despite", "pt": "apesar de", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Before the deadline",
          "tituloPt": "Antes do fechamento da edição",
          "situacao": "decidir se a matéria sai hoje",
          "passos": [
            { "tipo": "narracao", "texto": "It's almost nine at night at the Heights Gazette. The bridge story is ready, but Nora still hasn't decided whether to publish it." },
            { "tipo": "fala", "falante": "editora", "emocao": "confusa", "trechos": [
              { "en": "The city called an hour ago.", "pt": "A prefeitura ligou faz uma hora." }, { "en": "They say the repairs had already started", "pt": "Eles dizem que o conserto já tinha começado" }, { "en": "before we wrote the story.", "pt": "antes de escrevermos a matéria." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "surpresa", "trechos": [
              { "en": "Really?", "pt": "Sério?" }, { "en": "However, when we visited on Monday,", "pt": "Mas, quando fomos lá na segunda," }, { "en": "nobody had touched the bridge.", "pt": "ninguém tinha mexido na ponte." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "neutra", "trechos": [
              { "en": "I took a photo!", "pt": "Eu tirei uma foto!" }, { "en": "By the time we got there,", "pt": "Quando a gente chegou," }, { "en": "the workers had gone home.", "pt": "os operários já tinham ido para casa." } ] },
            { "tipo": "compreensao", "termo": "had already started", "pergunta": "What does the city say about the repairs?",
              "opcoes": ["They had started before the story was written.", "They will start next month.", "They were cancelled after the accident."], "correta": 0 },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Although the photo helps,", "pt": "Embora a foto ajude," }, { "en": "it doesn't prove much.", "pt": "ela não prova muita coisa." }, { "en": "We need a second source.", "pt": "Precisamos de uma segunda fonte." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "The bus driver had kept", "pt": "O motorista do ônibus tinha guardado" }, { "en": "his messages to the city.", "pt": "as mensagens dele para a prefeitura." }, { "en": "He sent me the dates", "pt": "Ele me mandou as datas" }, { "en": "this afternoon.", "pt": "hoje à tarde." } ] },
            { "tipo": "suaVez", "termo": "therefore", "pergunta": "Noah thinks the story is now complete. What should he say?",
              "opcoes": ["Therefore, I think we can publish it tonight.", "Therefore, the bridge was very pretty.", "Although it's late, I'm hungry."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Therefore,", "pt": "Portanto," }, { "en": "I think we can publish it", "pt": "acho que podemos publicar" }, { "en": "tonight.", "pt": "hoje à noite." } ] } },
            { "tipo": "fala", "falante": "editora", "emocao": "neutra", "trechos": [
              { "en": "Maybe.", "pt": "Talvez." }, { "en": "Despite the new dates,", "pt": "Apesar das datas novas," }, { "en": "I want the city's answer", "pt": "eu quero a resposta da prefeitura" }, { "en": "in the article too.", "pt": "na matéria também." } ] },
            { "tipo": "fala", "falante": "estagiario", "emocao": "confusa", "trechos": [
              { "en": "But that will make", "pt": "Mas isso vai deixar" }, { "en": "the story so long!", "pt": "a matéria enorme!" } ] },
            { "tipo": "escuta", "termo": "second source", "falante": "editora", "audio": "Although the photo helps, it doesn't prove much. We need a second source.",
              "pergunta": "Listen. What did Nora say about the photo?", "opcoes": ["Although the photo helps, it doesn't prove much. We need a second source.", "Although the photo helps, it doesn't show much. We need a better source.", "Because the photo helps, it proves a lot. We need a second photo."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Sam has a point.", "pt": "O Sam tem razão." }, { "en": "Let's cut the part about the bus route", "pt": "Vamos cortar a parte da rota do ônibus" }, { "en": "and keep both sides.", "pt": "e manter os dois lados." } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Fair enough.", "pt": "Justo." }, { "en": "I'll edit it now.", "pt": "Vou editar agora." }, { "en": "We have twenty minutes", "pt": "Temos vinte minutos" }, { "en": "before the deadline.", "pt": "antes do fechamento." } ] },
            { "tipo": "completar", "termo": "fact-check", "pergunta": "Noah offers to help Nora before the paper is printed. Complete his line:",
              "textoAntes": "I'll", "textoDepois": " the names and dates one more time.", "respostas": ["fact-check", "check", "double-check"], "dica": "It means to make sure that every detail is true.",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I'll fact-check", "pt": "Eu vou checar" }, { "en": "the names and dates", "pt": "os nomes e as datas" }, { "en": "one more time.", "pt": "mais uma vez." } ] } },
            { "tipo": "fala", "falante": "estagiario", "emocao": "feliz", "trechos": [
              { "en": "And I'll tell my mom", "pt": "E eu vou falar pra minha mãe" }, { "en": "to buy two copies tomorrow!", "pt": "comprar dois exemplares amanhã!" } ] },
            { "tipo": "fala", "falante": "editora", "emocao": "feliz", "trechos": [
              { "en": "Good.", "pt": "Ótimo." }, { "en": "By tomorrow morning,", "pt": "Até amanhã de manhã," }, { "en": "the whole neighborhood will have read it.", "pt": "o bairro inteiro vai ter lido." } ] }
          ],
          "vocabulario": [
            { "en": "had already started", "pt": "já tinha começado", "reforco": false },
            { "en": "therefore", "pt": "portanto", "reforco": false },
            { "en": "second source", "pt": "segunda fonte", "reforco": false },
            { "en": "fact-check", "pt": "checar os fatos", "reforco": false },
            { "en": "although", "pt": "embora", "reforco": false },
            { "en": "despite", "pt": "apesar de", "reforco": false }
          ]
        }
        """;
}
