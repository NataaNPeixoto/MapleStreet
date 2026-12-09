namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 da Estação ("Direções": imperativo, preposições de lugar; até 12 palavras por frase).
public static class HistoriaBaseDaEstacaoDirecoes
{
    public const string Titulo = "Onde fica a plataforma?";

    public const string Json = """
        {
          "titulo": "Which way to platform two?",
          "tituloPt": "Onde fica a plataforma?",
          "situacao": "achar a plataforma certa",
          "passos": [
            { "tipo": "narracao", "texto": "Na estação da Maple Street, faltam vinte minutos para o trem. O Theo está com fome, e a Lia não sabe onde fica a plataforma dois." },
            { "tipo": "fala", "falante": "theo", "emocao": "triste", "trechos": [
              { "en": "I'm so hungry.", "pt": "Eu estou com muita fome." }, { "en": "Can we get a snack?", "pt": "A gente pode comprar um lanche?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Okay,", "pt": "Tá bom," }, { "en": "but let's find", "pt": "mas vamos achar" }, { "en": "our platform first.", "pt": "a nossa plataforma primeiro." } ] },
            { "tipo": "suaVez", "termo": "how do I get to", "pergunta": "A Lia volta ao guichê do Frank. O que ela deveria perguntar?",
              "opcoes": ["How do I get to platform two?", "How much is a ticket downtown?", "When does the museum open?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "How do I get", "pt": "Como eu chego" }, { "en": "to platform two?", "pt": "à plataforma dois?" } ] } },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "Go straight", "pt": "Siga reto" }, { "en": "and take the stairs.", "pt": "e pegue a escada." }, { "en": "Then turn left.", "pt": "Depois vire à esquerda." } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "Platform two is", "pt": "A plataforma dois fica" }, { "en": "next to the newsstand.", "pt": "ao lado da banca de jornal." } ] },
            { "tipo": "compreensao", "termo": "next to", "pergunta": "Segundo o Frank, onde fica a plataforma dois?",
              "opcoes": ["Ao lado da banca de jornal", "Em frente à saída", "Atrás da escada"], "correta": 0 },
            { "tipo": "fala", "falante": "theo", "emocao": "confusa", "trechos": [
              { "en": "Where's the snack bar?", "pt": "Onde fica a lanchonete?" }, { "en": "I'm really hungry!", "pt": "Eu estou com muita fome!" } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "feliz", "trechos": [
              { "en": "It's across from the exit,", "pt": "Fica em frente à saída," }, { "en": "young man.", "pt": "rapazinho." }, { "en": "You can't miss it.", "pt": "Não tem como errar." } ] },
            { "tipo": "escuta", "termo": "across from", "falante": "bilheteiro", "audio": "across from the exit",
              "pergunta": "Ouça e escolha onde fica a lanchonete", "opcoes": ["across from the exit", "next to the exit", "behind the stairs"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Thank you so much,", "pt": "Muito obrigada," }, { "en": "Frank!", "pt": "Frank!" } ] },
            { "tipo": "narracao", "texto": "Com um pacote de pretzels na mão, o Theo sobe a escada na frente da Lia." },
            { "tipo": "fala", "falante": "theo", "emocao": "surpresa", "trechos": [
              { "en": "Lia, wait!", "pt": "Lia, espera!" }, { "en": "Is it left", "pt": "É para a esquerda" }, { "en": "or right?", "pt": "ou para a direita?" } ] },
            { "tipo": "completar", "termo": "turn left", "pergunta": "O Theo não lembra o caminho. Complete a resposta da Lia:",
              "textoAntes": "Turn", "textoDepois": ". It's next to the newsstand.", "respostas": ["left"], "dica": "Em português: \"esquerda\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Turn left.", "pt": "Vire à esquerda." }, { "en": "It's next to", "pt": "Fica ao lado" }, { "en": "the newsstand.", "pt": "da banca de jornal." } ] } },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "There it is!", "pt": "Ali está!" }, { "en": "Platform two!", "pt": "Plataforma dois!" } ] }
          ],
          "vocabulario": [
            { "en": "how do I get to", "pt": "como eu chego a", "reforco": false },
            { "en": "go straight", "pt": "siga reto", "reforco": false },
            { "en": "take the stairs", "pt": "pegue a escada", "reforco": false },
            { "en": "next to", "pt": "ao lado de", "reforco": false },
            { "en": "across from", "pt": "em frente a (do outro lado)", "reforco": false },
            { "en": "turn left", "pt": "vire à esquerda", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Which way to platform two?",
          "tituloPt": "Onde fica a plataforma?",
          "situacao": "achar a plataforma certa",
          "passos": [
            { "tipo": "narracao", "texto": "Na estação da Maple Street, faltam vinte minutos para o trem. O Theo está com fome, e o Noah não sabe onde fica a plataforma dois." },
            { "tipo": "fala", "falante": "theo", "emocao": "triste", "trechos": [
              { "en": "I'm so hungry.", "pt": "Eu estou com muita fome." }, { "en": "Can we get a snack?", "pt": "A gente pode comprar um lanche?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Okay,", "pt": "Tá bom," }, { "en": "but let's find", "pt": "mas vamos achar" }, { "en": "our platform first.", "pt": "a nossa plataforma primeiro." } ] },
            { "tipo": "suaVez", "termo": "how do I get to", "pergunta": "O Noah volta ao guichê do Frank. O que ele deveria perguntar?",
              "opcoes": ["How do I get to platform two?", "How much is a ticket downtown?", "When does the museum open?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "How do I get", "pt": "Como eu chego" }, { "en": "to platform two?", "pt": "à plataforma dois?" } ] } },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "Go straight", "pt": "Siga reto" }, { "en": "and take the stairs.", "pt": "e pegue a escada." }, { "en": "Then turn left.", "pt": "Depois vire à esquerda." } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "Platform two is", "pt": "A plataforma dois fica" }, { "en": "next to the newsstand.", "pt": "ao lado da banca de jornal." } ] },
            { "tipo": "compreensao", "termo": "next to", "pergunta": "Segundo o Frank, onde fica a plataforma dois?",
              "opcoes": ["Ao lado da banca de jornal", "Em frente à saída", "Atrás da escada"], "correta": 0 },
            { "tipo": "fala", "falante": "theo", "emocao": "confusa", "trechos": [
              { "en": "Where's the snack bar?", "pt": "Onde fica a lanchonete?" }, { "en": "I'm really hungry!", "pt": "Eu estou com muita fome!" } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "feliz", "trechos": [
              { "en": "It's across from the exit,", "pt": "Fica em frente à saída," }, { "en": "young man.", "pt": "rapazinho." }, { "en": "You can't miss it.", "pt": "Não tem como errar." } ] },
            { "tipo": "escuta", "termo": "across from", "falante": "bilheteiro", "audio": "across from the exit",
              "pergunta": "Ouça e escolha onde fica a lanchonete", "opcoes": ["across from the exit", "next to the exit", "behind the stairs"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Thank you so much,", "pt": "Muito obrigado," }, { "en": "Frank!", "pt": "Frank!" } ] },
            { "tipo": "narracao", "texto": "Com um pacote de pretzels na mão, o Theo sobe a escada na frente do Noah." },
            { "tipo": "fala", "falante": "theo", "emocao": "surpresa", "trechos": [
              { "en": "Noah, wait!", "pt": "Noah, espera!" }, { "en": "Is it left", "pt": "É para a esquerda" }, { "en": "or right?", "pt": "ou para a direita?" } ] },
            { "tipo": "completar", "termo": "turn left", "pergunta": "O Theo não lembra o caminho. Complete a resposta do Noah:",
              "textoAntes": "Turn", "textoDepois": ". It's next to the newsstand.", "respostas": ["left"], "dica": "Em português: \"esquerda\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Turn left.", "pt": "Vire à esquerda." }, { "en": "It's next to", "pt": "Fica ao lado" }, { "en": "the newsstand.", "pt": "da banca de jornal." } ] } },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "There it is!", "pt": "Ali está!" }, { "en": "Platform two!", "pt": "Plataforma dois!" } ] }
          ],
          "vocabulario": [
            { "en": "how do I get to", "pt": "como eu chego a", "reforco": false },
            { "en": "go straight", "pt": "siga reto", "reforco": false },
            { "en": "take the stairs", "pt": "pegue a escada", "reforco": false },
            { "en": "next to", "pt": "ao lado de", "reforco": false },
            { "en": "across from", "pt": "em frente a (do outro lado)", "reforco": false },
            { "en": "turn left", "pt": "vire à esquerda", "reforco": false }
          ]
        }
        """;
}
