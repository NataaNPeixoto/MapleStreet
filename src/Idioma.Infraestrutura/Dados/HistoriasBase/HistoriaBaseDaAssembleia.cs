namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 da Assembleia ("Opinar": I'd say, agree/disagree, as far as I'm concerned; até 18 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDaAssembleia
{
    public const string Titulo = "Bancos novos na praça?";

    public const string Json = """
        {
          "titulo": "New benches for the square?",
          "tituloPt": "Bancos novos na praça?",
          "situacao": "opinar sobre os bancos novos da praça",
          "passos": [
            { "tipo": "narracao", "texto": "The Maple Heights residents' association meets in the community hall. Tonight, Mr. Okafor wants opinions on new benches for the square, and Mrs. Kim, who has lived there for forty years, sits in the front row." },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Good evening, everyone.", "pt": "Boa noite a todos." }, { "en": "The city has offered us money", "pt": "A prefeitura nos ofereceu dinheiro" }, { "en": "for the square.", "pt": "para a praça." }, { "en": "Should we spend it on new benches?", "pt": "Devemos gastá-lo em bancos novos?" } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "I'd say yes.", "pt": "Eu diria que sim." }, { "en": "The old benches are broken,", "pt": "Os bancos velhos estão quebrados," }, { "en": "and older neighbors need", "pt": "e os vizinhos mais velhos precisam de" }, { "en": "a place to rest.", "pt": "um lugar para descansar." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "I agree with Mrs. Kim,", "pt": "Eu concordo com a Mrs. Kim," }, { "en": "but what about some trees too?", "pt": "mas e umas árvores também?" }, { "en": "The square gets really hot.", "pt": "A praça fica muito quente." } ] },
            { "tipo": "compreensao", "termo": "I'd say", "pergunta": "What does Mrs. Kim think about the new benches?",
              "opcoes": ["She thinks they are a good idea.", "She thinks they are too expensive.", "She hasn't decided yet."], "correta": 0 },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Trees are lovely, Lia.", "pt": "Árvores são lindas, Lia." }, { "en": "However,", "pt": "Mas" }, { "en": "the money only covers one project.", "pt": "o dinheiro só cobre um projeto." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "As far as I'm concerned,", "pt": "Na minha opinião," }, { "en": "benches come first.", "pt": "os bancos vêm primeiro." }, { "en": "Trees take years to give shade.", "pt": "Árvores levam anos para dar sombra." } ] },
            { "tipo": "suaVez", "termo": "I see your point", "pergunta": "Lia doesn't fully agree with Mrs. Kim. What should she say?",
              "opcoes": ["I see your point, but shade matters too.", "I'm sorry, I don't have a bench.", "Yes, the trees are already very tall."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "I see your point,", "pt": "Entendo o seu ponto," }, { "en": "but shade matters too.", "pt": "mas a sombra também importa." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "What if we put the benches", "pt": "E se a gente puser os bancos" }, { "en": "under the old oak tree?", "pt": "embaixo do carvalho velho?" }, { "en": "That way, people get both.", "pt": "Assim, as pessoas ganham as duas coisas." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "surpresa", "trechos": [
              { "en": "Now that's a smart idea.", "pt": "Essa sim é uma ideia esperta." }, { "en": "I completely agree.", "pt": "Concordo totalmente." } ] },
            { "tipo": "escuta", "termo": "covers", "falante": "presidente", "audio": "Trees are lovely, Lia. However, the money only covers one project.",
              "pergunta": "Listen. What did Mr. Okafor say about the money?", "opcoes": ["Trees are lovely, Lia. However, the money only covers one project.", "Trees are lovely, Lia. However, the money only covers two projects.", "Trees are lonely, Lia. However, the city only covers one project."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "I'd go with that.", "pt": "Eu topo." }, { "en": "Can we vote on it tonight?", "pt": "Podemos votar hoje à noite?" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "First,", "pt": "Primeiro," }, { "en": "does anyone disagree with the plan?", "pt": "alguém discorda do plano?" } ] },
            { "tipo": "completar", "termo": "disagree", "pergunta": "Nobody says anything against the plan. Complete Lia's comment:",
              "textoAntes": "It looks like nobody", "textoDepois": "!", "respostas": ["disagrees"], "dica": "It is the opposite of \"agrees\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "It looks like", "pt": "Parece que" }, { "en": "nobody disagrees!", "pt": "ninguém discorda!" } ] } },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "Then it's settled.", "pt": "Então está decidido." }, { "en": "New benches under the oak tree!", "pt": "Bancos novos embaixo do carvalho!" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Thank you all.", "pt": "Obrigado a todos." }, { "en": "I'll write to the city", "pt": "Vou escrever para a prefeitura" }, { "en": "first thing tomorrow.", "pt": "amanhã logo cedo." } ] }
          ],
          "vocabulario": [
            { "en": "I'd say", "pt": "eu diria", "reforco": false },
            { "en": "I see your point", "pt": "entendo o seu ponto", "reforco": false },
            { "en": "covers", "pt": "cobre", "reforco": false },
            { "en": "disagree", "pt": "discordar", "reforco": false },
            { "en": "as far as I'm concerned", "pt": "na minha opinião", "reforco": false },
            { "en": "shade", "pt": "sombra", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "New benches for the square?",
          "tituloPt": "Bancos novos na praça?",
          "situacao": "opinar sobre os bancos novos da praça",
          "passos": [
            { "tipo": "narracao", "texto": "The Maple Heights residents' association meets in the community hall. Tonight, Mr. Okafor wants opinions on new benches for the square, and Mrs. Kim, who has lived there for forty years, sits in the front row." },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Good evening, everyone.", "pt": "Boa noite a todos." }, { "en": "The city has offered us money", "pt": "A prefeitura nos ofereceu dinheiro" }, { "en": "for the square.", "pt": "para a praça." }, { "en": "Should we spend it on new benches?", "pt": "Devemos gastá-lo em bancos novos?" } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "I'd say yes.", "pt": "Eu diria que sim." }, { "en": "The old benches are broken,", "pt": "Os bancos velhos estão quebrados," }, { "en": "and older neighbors need", "pt": "e os vizinhos mais velhos precisam de" }, { "en": "a place to rest.", "pt": "um lugar para descansar." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "I agree with Mrs. Kim,", "pt": "Eu concordo com a Mrs. Kim," }, { "en": "but what about some trees too?", "pt": "mas e umas árvores também?" }, { "en": "The square gets really hot.", "pt": "A praça fica muito quente." } ] },
            { "tipo": "compreensao", "termo": "I'd say", "pergunta": "What does Mrs. Kim think about the new benches?",
              "opcoes": ["She thinks they are a good idea.", "She thinks they are too expensive.", "She hasn't decided yet."], "correta": 0 },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Trees are lovely, Noah.", "pt": "Árvores são lindas, Noah." }, { "en": "However,", "pt": "Mas" }, { "en": "the money only covers one project.", "pt": "o dinheiro só cobre um projeto." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "neutra", "trechos": [
              { "en": "As far as I'm concerned,", "pt": "Na minha opinião," }, { "en": "benches come first.", "pt": "os bancos vêm primeiro." }, { "en": "Trees take years to give shade.", "pt": "Árvores levam anos para dar sombra." } ] },
            { "tipo": "suaVez", "termo": "I see your point", "pergunta": "Noah doesn't fully agree with Mrs. Kim. What should he say?",
              "opcoes": ["I see your point, but shade matters too.", "I'm sorry, I don't have a bench.", "Yes, the trees are already very tall."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "I see your point,", "pt": "Entendo o seu ponto," }, { "en": "but shade matters too.", "pt": "mas a sombra também importa." } ] } },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "What if we put the benches", "pt": "E se a gente puser os bancos" }, { "en": "under the old oak tree?", "pt": "embaixo do carvalho velho?" }, { "en": "That way, people get both.", "pt": "Assim, as pessoas ganham as duas coisas." } ] },
            { "tipo": "fala", "falante": "moradora", "emocao": "surpresa", "trechos": [
              { "en": "Now that's a smart idea.", "pt": "Essa sim é uma ideia esperta." }, { "en": "I completely agree.", "pt": "Concordo totalmente." } ] },
            { "tipo": "escuta", "termo": "covers", "falante": "presidente", "audio": "Trees are lovely, Noah. However, the money only covers one project.",
              "pergunta": "Listen. What did Mr. Okafor say about the money?", "opcoes": ["Trees are lovely, Noah. However, the money only covers one project.", "Trees are lovely, Noah. However, the money only covers two projects.", "Trees are lonely, Noah. However, the city only covers one project."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "I'd go with that.", "pt": "Eu topo." }, { "en": "Can we vote on it tonight?", "pt": "Podemos votar hoje à noite?" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "neutra", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "First,", "pt": "Primeiro," }, { "en": "does anyone disagree with the plan?", "pt": "alguém discorda do plano?" } ] },
            { "tipo": "completar", "termo": "disagree", "pergunta": "Nobody says anything against the plan. Complete Noah's comment:",
              "textoAntes": "It looks like nobody", "textoDepois": "!", "respostas": ["disagrees"], "dica": "It is the opposite of \"agrees\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "It looks like", "pt": "Parece que" }, { "en": "nobody disagrees!", "pt": "ninguém discorda!" } ] } },
            { "tipo": "fala", "falante": "moradora", "emocao": "feliz", "trechos": [
              { "en": "Then it's settled.", "pt": "Então está decidido." }, { "en": "New benches under the oak tree!", "pt": "Bancos novos embaixo do carvalho!" } ] },
            { "tipo": "fala", "falante": "presidente", "emocao": "feliz", "trechos": [
              { "en": "Thank you all.", "pt": "Obrigado a todos." }, { "en": "I'll write to the city", "pt": "Vou escrever para a prefeitura" }, { "en": "first thing tomorrow.", "pt": "amanhã logo cedo." } ] }
          ],
          "vocabulario": [
            { "en": "I'd say", "pt": "eu diria", "reforco": false },
            { "en": "I see your point", "pt": "entendo o seu ponto", "reforco": false },
            { "en": "covers", "pt": "cobre", "reforco": false },
            { "en": "disagree", "pt": "discordar", "reforco": false },
            { "en": "as far as I'm concerned", "pt": "na minha opinião", "reforco": false },
            { "en": "shade", "pt": "sombra", "reforco": false }
          ]
        }
        """;
}
