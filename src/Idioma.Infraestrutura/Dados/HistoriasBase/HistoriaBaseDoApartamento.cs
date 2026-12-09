namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 de Alugar apartamento ("Visitar": present perfect, there is/are, comparativos; até 14 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDoApartamento
{
    public const string Titulo = "O apartamento com varanda";

    public const string Json = """
        {
          "titulo": "The apartment with a balcony",
          "tituloPt": "O apartamento com varanda",
          "situacao": "visitar um apartamento com varanda",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia e o Leo, um amigo músico, querem dividir um apartamento. Hoje eles visitam um na Maple Avenue com o dono, o Mr. Russo." },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Welcome!", "pt": "Bem-vindos!" }, { "en": "Come in, come in.", "pt": "Entrem, entrem." }, { "en": "This is the living room.", "pt": "Esta é a sala." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "surpresa", "trechos": [
              { "en": "Wow, it's much bigger", "pt": "Nossa, é bem maior" }, { "en": "than my place.", "pt": "que o meu." }, { "en": "And there's a balcony!", "pt": "E tem uma varanda!" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "It's lovely.", "pt": "É uma graça." }, { "en": "How long has the apartment", "pt": "Há quanto tempo o apartamento" }, { "en": "been empty?", "pt": "está vazio?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Only two weeks.", "pt": "Só duas semanas." }, { "en": "The last tenants lived here", "pt": "Os últimos inquilinos moraram aqui" }, { "en": "for six years.", "pt": "por seis anos." } ] },
            { "tipo": "compreensao", "termo": "how long has", "pergunta": "How long has the apartment been empty?",
              "opcoes": ["For two weeks.", "For six years.", "For two months."], "correta": 0 },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "I've renovated the kitchen", "pt": "Eu reformei a cozinha" }, { "en": "and the bathroom this year.", "pt": "e o banheiro este ano." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "A new kitchen?", "pt": "Uma cozinha nova?" }, { "en": "Lia, we could have friends", "pt": "Lia, a gente poderia receber os amigos" }, { "en": "over for dinner!", "pt": "para jantar!" } ] },
            { "tipo": "suaVez", "termo": "how many", "pergunta": "Lia and Leo need two bedrooms. What should Lia ask?",
              "opcoes": ["How many bedrooms are there?", "How many balconies are there?", "How many kitchens are there?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "How many bedrooms", "pt": "Quantos quartos" }, { "en": "are there?", "pt": "tem?" } ] } },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "There are two bedrooms,", "pt": "Tem dois quartos," }, { "en": "and both have big closets.", "pt": "e os dois têm armários grandes." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Great.", "pt": "Ótimo." }, { "en": "Is the neighborhood quiet at night?", "pt": "O bairro é tranquilo à noite?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Very quiet.", "pt": "Muito tranquilo." }, { "en": "Trust me, you won't find", "pt": "Confiem em mim, vocês não vão achar" }, { "en": "a better place.", "pt": "um lugar melhor." } ] },
            { "tipo": "escuta", "termo": "trust me", "falante": "proprietario", "audio": "Trust me, you won't find a better place.",
              "pergunta": "Listen. What did Mr. Russo say?", "opcoes": ["Trust me, you won't find a better place.", "Trust me, you won't find a cheaper place.", "Trust me, you won't find a bigger place."], "correta": 0 },
            { "tipo": "fala", "falante": "inquilino", "emocao": "confusa", "trechos": [
              { "en": "And how much is the rent?", "pt": "E quanto é o aluguel?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "It's two thousand a month,", "pt": "São dois mil por mês," }, { "en": "plus utilities.", "pt": "mais as contas." } ] },
            { "tipo": "completar", "termo": "think about", "pergunta": "Lia wants some time before deciding. Complete Lia's line:",
              "textoAntes": "Thank you, Mr. Russo. We need to", "textoDepois": " it.", "respostas": ["think about"], "dica": "It means to consider something carefully.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Thank you, Mr. Russo.", "pt": "Obrigada, Mr. Russo." }, { "en": "We need to think about it.", "pt": "A gente precisa pensar." } ] } },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "But don't wait too long!", "pt": "Mas não demorem muito!" }, { "en": "Two other couples have called today.", "pt": "Outros dois casais já ligaram hoje." } ] }
          ],
          "vocabulario": [
            { "en": "how long has", "pt": "há quanto tempo", "reforco": false },
            { "en": "how many", "pt": "quantos", "reforco": false },
            { "en": "trust me", "pt": "confie em mim", "reforco": false },
            { "en": "think about", "pt": "pensar em", "reforco": false },
            { "en": "balcony", "pt": "varanda", "reforco": false },
            { "en": "rent", "pt": "aluguel", "reforco": false },
            { "en": "renovated", "pt": "reformou", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The apartment with a balcony",
          "tituloPt": "O apartamento com varanda",
          "situacao": "visitar um apartamento com varanda",
          "passos": [
            { "tipo": "narracao", "texto": "O Noah e o Leo, um amigo músico, querem dividir um apartamento. Hoje eles visitam um na Maple Avenue com o dono, o Mr. Russo." },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Welcome!", "pt": "Bem-vindos!" }, { "en": "Come in, come in.", "pt": "Entrem, entrem." }, { "en": "This is the living room.", "pt": "Esta é a sala." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "surpresa", "trechos": [
              { "en": "Wow, it's much bigger", "pt": "Nossa, é bem maior" }, { "en": "than my place.", "pt": "que o meu." }, { "en": "And there's a balcony!", "pt": "E tem uma varanda!" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "It's lovely.", "pt": "É uma graça." }, { "en": "How long has the apartment", "pt": "Há quanto tempo o apartamento" }, { "en": "been empty?", "pt": "está vazio?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Only two weeks.", "pt": "Só duas semanas." }, { "en": "The last tenants lived here", "pt": "Os últimos inquilinos moraram aqui" }, { "en": "for six years.", "pt": "por seis anos." } ] },
            { "tipo": "compreensao", "termo": "how long has", "pergunta": "How long has the apartment been empty?",
              "opcoes": ["For two weeks.", "For six years.", "For two months."], "correta": 0 },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "I've renovated the kitchen", "pt": "Eu reformei a cozinha" }, { "en": "and the bathroom this year.", "pt": "e o banheiro este ano." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "A new kitchen?", "pt": "Uma cozinha nova?" }, { "en": "Noah, we could have friends", "pt": "Noah, a gente poderia receber os amigos" }, { "en": "over for dinner!", "pt": "para jantar!" } ] },
            { "tipo": "suaVez", "termo": "how many", "pergunta": "Noah and Leo need two bedrooms. What should Noah ask?",
              "opcoes": ["How many bedrooms are there?", "How many balconies are there?", "How many kitchens are there?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "How many bedrooms", "pt": "Quantos quartos" }, { "en": "are there?", "pt": "tem?" } ] } },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "There are two bedrooms,", "pt": "Tem dois quartos," }, { "en": "and both have big closets.", "pt": "e os dois têm armários grandes." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Great.", "pt": "Ótimo." }, { "en": "Is the neighborhood quiet at night?", "pt": "O bairro é tranquilo à noite?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Very quiet.", "pt": "Muito tranquilo." }, { "en": "Trust me, you won't find", "pt": "Confiem em mim, vocês não vão achar" }, { "en": "a better place.", "pt": "um lugar melhor." } ] },
            { "tipo": "escuta", "termo": "trust me", "falante": "proprietario", "audio": "Trust me, you won't find a better place.",
              "pergunta": "Listen. What did Mr. Russo say?", "opcoes": ["Trust me, you won't find a better place.", "Trust me, you won't find a cheaper place.", "Trust me, you won't find a bigger place."], "correta": 0 },
            { "tipo": "fala", "falante": "inquilino", "emocao": "confusa", "trechos": [
              { "en": "And how much is the rent?", "pt": "E quanto é o aluguel?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "It's two thousand a month,", "pt": "São dois mil por mês," }, { "en": "plus utilities.", "pt": "mais as contas." } ] },
            { "tipo": "completar", "termo": "think about", "pergunta": "Noah wants some time before deciding. Complete Noah's line:",
              "textoAntes": "Thank you, Mr. Russo. We need to", "textoDepois": " it.", "respostas": ["think about"], "dica": "It means to consider something carefully.",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Thank you, Mr. Russo.", "pt": "Obrigado, Mr. Russo." }, { "en": "We need to think about it.", "pt": "A gente precisa pensar." } ] } },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "But don't wait too long!", "pt": "Mas não demorem muito!" }, { "en": "Two other couples have called today.", "pt": "Outros dois casais já ligaram hoje." } ] }
          ],
          "vocabulario": [
            { "en": "how long has", "pt": "há quanto tempo", "reforco": false },
            { "en": "how many", "pt": "quantos", "reforco": false },
            { "en": "trust me", "pt": "confie em mim", "reforco": false },
            { "en": "think about", "pt": "pensar em", "reforco": false },
            { "en": "balcony", "pt": "varanda", "reforco": false },
            { "en": "rent", "pt": "aluguel", "reforco": false },
            { "en": "renovated", "pt": "reformou", "reforco": false }
          ]
        }
        """;
}
