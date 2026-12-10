namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 do Cineclube ("Recomendar": orações relativas com who, which, that, where e whose; até 18 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoCineclube
{
    public const string Titulo = "O filme que a Ruby escolheu";

    public const string Json = """
        {
          "titulo": "The film Ruby chose",
          "tituloPt": "O filme que a Ruby escolheu",
          "situacao": "escolher o filme do mês",
          "passos": [
            { "tipo": "narracao", "texto": "It's Friday night at the Heights Cinema Club. Ruby, who chooses the films, is picking this month's movie, and Lia and her friend Zoe have come to help." },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Welcome, you two!", "pt": "Bem-vindas, vocês duas!" }, { "en": "I need a film", "pt": "Preciso de um filme" }, { "en": "that everyone will enjoy.", "pt": "que todo mundo vá curtir." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "What about the one", "pt": "Que tal aquele" }, { "en": "that won the prize in Toronto?", "pt": "que ganhou o prêmio em Toronto?" }, { "en": "The one about the lighthouse?", "pt": "Aquele do farol?" } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "neutra", "trechos": [
              { "en": "You mean The Last Light.", "pt": "Você quer dizer The Last Light." }, { "en": "It's about a woman", "pt": "É sobre uma mulher" }, { "en": "whose father disappears at sea.", "pt": "cujo pai desaparece no mar." } ] },
            { "tipo": "compreensao", "termo": "whose", "pergunta": "What is The Last Light about?",
              "opcoes": ["A woman whose father disappears at sea.", "A lighthouse that is sold to a hotel.", "A man who wins a prize in Toronto."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Is it sad?", "pt": "É triste?" }, { "en": "I'd rather show something", "pt": "Eu preferiria passar algo" }, { "en": "that makes people laugh.", "pt": "que faça as pessoas rirem." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "It's a little sad,", "pt": "É um pouco triste," }, { "en": "but the ending is the part", "pt": "mas o final é a parte" }, { "en": "which everyone talks about.", "pt": "de que todo mundo fala." } ] },
            { "tipo": "suaVez", "termo": "who", "pergunta": "Lia remembers another film. What should she say?",
              "opcoes": ["I know a comedy about a chef who opens a tiny restaurant.", "I know a restaurant where the food is cold.", "I don't watch films at night."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "I know a comedy", "pt": "Eu conheço uma comédia" }, { "en": "about a chef who opens", "pt": "sobre um chef que abre" }, { "en": "a tiny restaurant.", "pt": "um restaurante minúsculo." } ] } },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "Oh, Little Kitchen!", "pt": "Ah, Little Kitchen!" }, { "en": "That's the film", "pt": "Esse é o filme" }, { "en": "which made me cry with laughter.", "pt": "que me fez chorar de rir." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "My brother would love it.", "pt": "O meu irmão ia adorar." }, { "en": "He's the kind of person", "pt": "Ele é o tipo de pessoa" }, { "en": "who cries at every film.", "pt": "que chora em todo filme." } ] },
            { "tipo": "escuta", "termo": "disappears", "falante": "programadora", "audio": "You mean The Last Light. It's about a woman whose father disappears at sea.",
              "pergunta": "Listen. What did Ruby say about the film?", "opcoes": ["You mean The Last Light. It's about a woman whose father disappears at sea.", "You mean The Lost Light. It's about a woman whose brother disappears at sea.", "You mean The Last Night. It's about a girl whose father works at sea."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Why not show both?", "pt": "Por que não passar os dois?" }, { "en": "The comedy first,", "pt": "A comédia primeiro," }, { "en": "and the sad one next week.", "pt": "e o triste na semana que vem." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "I like that.", "pt": "Gostei." }, { "en": "And the café where we buy popcorn", "pt": "E o café onde a gente compra pipoca" }, { "en": "can make a special menu.", "pt": "pode fazer um cardápio especial." } ] },
            { "tipo": "completar", "termo": "where", "pergunta": "Lia suggests a place for the poster. Complete her line:",
              "textoAntes": "Let's put the poster at the station,", "textoDepois": " everyone can see it.", "respostas": ["where"], "dica": "It introduces a place.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Let's put the poster", "pt": "Vamos colocar o cartaz" }, { "en": "at the station,", "pt": "na estação," }, { "en": "where everyone can see it.", "pt": "onde todo mundo pode ver." } ] } },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "I'll bring the neighbors", "pt": "Vou trazer os vizinhos" }, { "en": "who always ask me for film tips.", "pt": "que sempre me pedem dicas de filme." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Then it's decided.", "pt": "Então está decidido." }, { "en": "Little Kitchen,", "pt": "Little Kitchen," }, { "en": "next Friday at eight!", "pt": "sexta que vem, às oito!" } ] }
          ],
          "vocabulario": [
            { "en": "whose", "pt": "cujo", "reforco": false },
            { "en": "who", "pt": "que (para pessoas)", "reforco": false },
            { "en": "disappears", "pt": "desaparece", "reforco": false },
            { "en": "where", "pt": "onde", "reforco": false },
            { "en": "which", "pt": "que (para coisas)", "reforco": false },
            { "en": "lighthouse", "pt": "farol", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The film Ruby chose",
          "tituloPt": "O filme que a Ruby escolheu",
          "situacao": "escolher o filme do mês",
          "passos": [
            { "tipo": "narracao", "texto": "It's Friday night at the Heights Cinema Club. Ruby, who chooses the films, is picking this month's movie, and Noah and his friend Zoe have come to help." },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Welcome, you two!", "pt": "Bem-vindas, vocês duas!" }, { "en": "I need a film", "pt": "Preciso de um filme" }, { "en": "that everyone will enjoy.", "pt": "que todo mundo vá curtir." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "What about the one", "pt": "Que tal aquele" }, { "en": "that won the prize in Toronto?", "pt": "que ganhou o prêmio em Toronto?" }, { "en": "The one about the lighthouse?", "pt": "Aquele do farol?" } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "neutra", "trechos": [
              { "en": "You mean The Last Light.", "pt": "Você quer dizer The Last Light." }, { "en": "It's about a woman", "pt": "É sobre uma mulher" }, { "en": "whose father disappears at sea.", "pt": "cujo pai desaparece no mar." } ] },
            { "tipo": "compreensao", "termo": "whose", "pergunta": "What is The Last Light about?",
              "opcoes": ["A woman whose father disappears at sea.", "A lighthouse that is sold to a hotel.", "A man who wins a prize in Toronto."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Is it sad?", "pt": "É triste?" }, { "en": "I'd rather show something", "pt": "Eu preferiria passar algo" }, { "en": "that makes people laugh.", "pt": "que faça as pessoas rirem." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "It's a little sad,", "pt": "É um pouco triste," }, { "en": "but the ending is the part", "pt": "mas o final é a parte" }, { "en": "which everyone talks about.", "pt": "de que todo mundo fala." } ] },
            { "tipo": "suaVez", "termo": "who", "pergunta": "Noah remembers another film. What should he say?",
              "opcoes": ["I know a comedy about a chef who opens a tiny restaurant.", "I know a restaurant where the food is cold.", "I don't watch films at night."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "I know a comedy", "pt": "Eu conheço uma comédia" }, { "en": "about a chef who opens", "pt": "sobre um chef que abre" }, { "en": "a tiny restaurant.", "pt": "um restaurante minúsculo." } ] } },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "Oh, Little Kitchen!", "pt": "Ah, Little Kitchen!" }, { "en": "That's the film", "pt": "Esse é o filme" }, { "en": "which made me cry with laughter.", "pt": "que me fez chorar de rir." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "My brother would love it.", "pt": "O meu irmão ia adorar." }, { "en": "He's the kind of person", "pt": "Ele é o tipo de pessoa" }, { "en": "who cries at every film.", "pt": "que chora em todo filme." } ] },
            { "tipo": "escuta", "termo": "disappears", "falante": "programadora", "audio": "You mean The Last Light. It's about a woman whose father disappears at sea.",
              "pergunta": "Listen. What did Ruby say about the film?", "opcoes": ["You mean The Last Light. It's about a woman whose father disappears at sea.", "You mean The Lost Light. It's about a woman whose brother disappears at sea.", "You mean The Last Night. It's about a girl whose father works at sea."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Why not show both?", "pt": "Por que não passar os dois?" }, { "en": "The comedy first,", "pt": "A comédia primeiro," }, { "en": "and the sad one next week.", "pt": "e o triste na semana que vem." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "I like that.", "pt": "Gostei." }, { "en": "And the café where we buy popcorn", "pt": "E o café onde a gente compra pipoca" }, { "en": "can make a special menu.", "pt": "pode fazer um cardápio especial." } ] },
            { "tipo": "completar", "termo": "where", "pergunta": "Noah suggests a place for the poster. Complete his line:",
              "textoAntes": "Let's put the poster at the station,", "textoDepois": " everyone can see it.", "respostas": ["where"], "dica": "It introduces a place.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Let's put the poster", "pt": "Vamos colocar o cartaz" }, { "en": "at the station,", "pt": "na estação," }, { "en": "where everyone can see it.", "pt": "onde todo mundo pode ver." } ] } },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "I'll bring the neighbors", "pt": "Vou trazer os vizinhos" }, { "en": "who always ask me for film tips.", "pt": "que sempre me pedem dicas de filme." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Then it's decided.", "pt": "Então está decidido." }, { "en": "Little Kitchen,", "pt": "Little Kitchen," }, { "en": "next Friday at eight!", "pt": "sexta que vem, às oito!" } ] }
          ],
          "vocabulario": [
            { "en": "whose", "pt": "cujo", "reforco": false },
            { "en": "who", "pt": "que (para pessoas)", "reforco": false },
            { "en": "disappears", "pt": "desaparece", "reforco": false },
            { "en": "where", "pt": "onde", "reforco": false },
            { "en": "which", "pt": "que (para coisas)", "reforco": false },
            { "en": "lighthouse", "pt": "farol", "reforco": false }
          ]
        }
        """;
}
