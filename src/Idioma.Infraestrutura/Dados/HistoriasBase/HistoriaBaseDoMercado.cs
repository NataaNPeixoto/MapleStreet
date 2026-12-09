namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 1 do Mercado ("Encontrar": where is/are, there is/are, lugares; até 10 palavras por frase).
public static class HistoriaBaseDoMercado
{
    public const string Titulo = "A lista da Grace";

    public const string Json = """
        {
          "titulo": "Grace's shopping list",
          "tituloPt": "A lista da Grace",
          "situacao": "procurar os itens da lista de compras",
          "passos": [
            { "tipo": "narracao", "texto": "Sábado de manhã. A Grace convida a Lia para fazer as compras da semana no Fresh Market, o mercadinho da Maple Street." },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Here's my list, dear.", "pt": "Aqui está a minha lista, querida." }, { "en": "Eggs, bread, and apples.", "pt": "Ovos, pão e maçãs." }, { "en": "Can you help me?", "pt": "Você pode me ajudar?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Sure!", "pt": "Claro!" }, { "en": "But I don't know", "pt": "Mas eu não conheço" }, { "en": "this store yet.", "pt": "esta loja ainda." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "neutra", "trechos": [
              { "en": "The apples are easy.", "pt": "As maçãs são fáceis." }, { "en": "There's a big fruit stand", "pt": "Tem uma banca de frutas grande" }, { "en": "at the front.", "pt": "na frente." } ] },
            { "tipo": "compreensao", "termo": "at the front", "pergunta": "Segundo a Grace, onde fica a banca de frutas?",
              "opcoes": ["Na frente do mercado", "No fundo do mercado", "Ao lado do caixa"], "correta": 0 },
            { "tipo": "fala", "falante": "grace", "emocao": "confusa", "trechos": [
              { "en": "Hmm,", "pt": "Hum," }, { "en": "I don't see the eggs.", "pt": "não estou vendo os ovos." }, { "en": "Let's ask Rosa.", "pt": "Vamos perguntar à Rosa." } ] },
            { "tipo": "narracao", "texto": "No caixa, a Rosa arruma as sacolas e acena para a Grace." },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Morning, Grace!", "pt": "Bom dia, Grace!" }, { "en": "Who's your friend?", "pt": "Quem é a sua amiga?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "This is Lia.", "pt": "Esta é a Lia." }, { "en": "She's new", "pt": "Ela é nova" }, { "en": "on Maple Street.", "pt": "na Maple Street." } ] },
            { "tipo": "suaVez", "termo": "where are", "pergunta": "A Lia quer saber onde ficam os ovos. O que ela deveria perguntar à Rosa?",
              "opcoes": ["Excuse me, where are the eggs?", "How much are the eggs?", "I don't like eggs."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Excuse me,", "pt": "Com licença," }, { "en": "where are the eggs?", "pt": "onde ficam os ovos?" } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "They're at the back,", "pt": "Ficam no fundo," }, { "en": "next to the milk.", "pt": "ao lado do leite." }, { "en": "Aisle five.", "pt": "Corredor cinco." } ] },
            { "tipo": "escuta", "termo": "next to", "falante": "caixa", "audio": "next to the milk",
              "pergunta": "Ouça e escolha onde ficam os ovos", "opcoes": ["next to the bread", "next to the milk", "next to the door"], "correta": 1 },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "The bread is", "pt": "O pão fica" }, { "en": "in aisle two,", "pt": "no corredor dois," }, { "en": "on the top shelf.", "pt": "na prateleira de cima." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "confusa", "trechos": [
              { "en": "My memory is terrible.", "pt": "Minha memória é péssima." }, { "en": "Lia, where are", "pt": "Lia, onde ficam" }, { "en": "the eggs again?", "pt": "os ovos mesmo?" } ] },
            { "tipo": "completar", "termo": "at the back", "pergunta": "A Grace esqueceu onde ficam os ovos. Complete a resposta da Lia:",
              "textoAntes": "They're at the", "textoDepois": ", next to the milk.", "respostas": ["back"], "dica": "Em português: \"no fundo\" é \"at the ...\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "They're at the back,", "pt": "Ficam no fundo," }, { "en": "next to the milk.", "pt": "ao lado do leite." } ] } },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Perfect!", "pt": "Perfeito!" }, { "en": "When I was young,", "pt": "Quando eu era jovem," }, { "en": "I knew every aisle.", "pt": "eu sabia todos os corredores." } ] }
          ],
          "vocabulario": [
            { "en": "at the front", "pt": "na frente", "reforco": false },
            { "en": "where are", "pt": "onde ficam / onde estão", "reforco": false },
            { "en": "next to", "pt": "ao lado de", "reforco": false },
            { "en": "at the back", "pt": "no fundo", "reforco": false },
            { "en": "aisle", "pt": "corredor (do mercado)", "reforco": false },
            { "en": "shelf", "pt": "prateleira", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Grace's shopping list",
          "tituloPt": "A lista da Grace",
          "situacao": "procurar os itens da lista de compras",
          "passos": [
            { "tipo": "narracao", "texto": "Sábado de manhã. A Grace convida o Noah para fazer as compras da semana no Fresh Market, o mercadinho da Maple Street." },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Here's my list, dear.", "pt": "Aqui está a minha lista, querido." }, { "en": "Eggs, bread, and apples.", "pt": "Ovos, pão e maçãs." }, { "en": "Can you help me?", "pt": "Você pode me ajudar?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Sure!", "pt": "Claro!" }, { "en": "But I don't know", "pt": "Mas eu não conheço" }, { "en": "this store yet.", "pt": "esta loja ainda." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "neutra", "trechos": [
              { "en": "The apples are easy.", "pt": "As maçãs são fáceis." }, { "en": "There's a big fruit stand", "pt": "Tem uma banca de frutas grande" }, { "en": "at the front.", "pt": "na frente." } ] },
            { "tipo": "compreensao", "termo": "at the front", "pergunta": "Segundo a Grace, onde fica a banca de frutas?",
              "opcoes": ["Na frente do mercado", "No fundo do mercado", "Ao lado do caixa"], "correta": 0 },
            { "tipo": "fala", "falante": "grace", "emocao": "confusa", "trechos": [
              { "en": "Hmm,", "pt": "Hum," }, { "en": "I don't see the eggs.", "pt": "não estou vendo os ovos." }, { "en": "Let's ask Rosa.", "pt": "Vamos perguntar à Rosa." } ] },
            { "tipo": "narracao", "texto": "No caixa, a Rosa arruma as sacolas e acena para a Grace." },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Morning, Grace!", "pt": "Bom dia, Grace!" }, { "en": "Who's your friend?", "pt": "Quem é o seu amigo?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "This is Noah.", "pt": "Este é o Noah." }, { "en": "He's new", "pt": "Ele é novo" }, { "en": "on Maple Street.", "pt": "na Maple Street." } ] },
            { "tipo": "suaVez", "termo": "where are", "pergunta": "O Noah quer saber onde ficam os ovos. O que ele deveria perguntar à Rosa?",
              "opcoes": ["Excuse me, where are the eggs?", "How much are the eggs?", "I don't like eggs."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Excuse me,", "pt": "Com licença," }, { "en": "where are the eggs?", "pt": "onde ficam os ovos?" } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "They're at the back,", "pt": "Ficam no fundo," }, { "en": "next to the milk.", "pt": "ao lado do leite." }, { "en": "Aisle five.", "pt": "Corredor cinco." } ] },
            { "tipo": "escuta", "termo": "next to", "falante": "caixa", "audio": "next to the milk",
              "pergunta": "Ouça e escolha onde ficam os ovos", "opcoes": ["next to the bread", "next to the milk", "next to the door"], "correta": 1 },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "The bread is", "pt": "O pão fica" }, { "en": "in aisle two,", "pt": "no corredor dois," }, { "en": "on the top shelf.", "pt": "na prateleira de cima." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "confusa", "trechos": [
              { "en": "My memory is terrible.", "pt": "Minha memória é péssima." }, { "en": "Noah, where are", "pt": "Noah, onde ficam" }, { "en": "the eggs again?", "pt": "os ovos mesmo?" } ] },
            { "tipo": "completar", "termo": "at the back", "pergunta": "A Grace esqueceu onde ficam os ovos. Complete a resposta do Noah:",
              "textoAntes": "They're at the", "textoDepois": ", next to the milk.", "respostas": ["back"], "dica": "Em português: \"no fundo\" é \"at the ...\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "They're at the back,", "pt": "Ficam no fundo," }, { "en": "next to the milk.", "pt": "ao lado do leite." } ] } },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Perfect!", "pt": "Perfeito!" }, { "en": "When I was young,", "pt": "Quando eu era jovem," }, { "en": "I knew every aisle.", "pt": "eu sabia todos os corredores." } ] }
          ],
          "vocabulario": [
            { "en": "at the front", "pt": "na frente", "reforco": false },
            { "en": "where are", "pt": "onde ficam / onde estão", "reforco": false },
            { "en": "next to", "pt": "ao lado de", "reforco": false },
            { "en": "at the back", "pt": "no fundo", "reforco": false },
            { "en": "aisle", "pt": "corredor (do mercado)", "reforco": false },
            { "en": "shelf", "pt": "prateleira", "reforco": false }
          ]
        }
        """;
}
