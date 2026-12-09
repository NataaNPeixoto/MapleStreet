namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão: usada enquanto não há geração por IA e como reserva de segurança depois.
public static class HistoriaBaseDoCafe
{
    public const string Titulo = "O primeiro café na Maple Street";

    public const string Json = """
        {
          "titulo": "A first coffee on Maple Street",
          "tituloPt": "O primeiro café na Maple Street",
          "situacao": "perguntar uma recomendação",
          "passos": [
            { "tipo": "narracao", "texto": "Lia acabou de se mudar para a Maple Street. Hoje ela entra pela primeira vez no café da esquina." },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Good morning!", "pt": "Bom dia!" }, { "en": "Welcome to", "pt": "Bem-vinda ao" }, { "en": "Maple Café.", "pt": "Maple Café." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Hi!", "pt": "Oi!" }, { "en": "I'm Lia.", "pt": "Eu sou a Lia." }, { "en": "I just moved", "pt": "Eu acabei de me mudar" }, { "en": "here.", "pt": "para cá." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh,", "pt": "Ah," }, { "en": "welcome to", "pt": "bem-vinda ao" }, { "en": "the neighborhood!", "pt": "bairro!" } ] },
            { "tipo": "compreensao", "termo": "neighborhood", "pergunta": "Por que o Marcus dá as boas-vindas ao bairro?",
              "opcoes": ["A Lia acabou de se mudar", "A Lia é a nova funcionária do café", "Hoje é o aniversário da Lia"], "correta": 0 },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "What would you like", "pt": "O que você gostaria" }, { "en": "to drink?", "pt": "de beber?" } ] },
            { "tipo": "suaVez", "termo": "recommend", "pergunta": "O que a Lia deveria responder?",
              "opcoes": ["Hmm... what do you recommend?", "I live on Maple Street.", "Good night!"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "Hmm...", "pt": "Hum..." }, { "en": "what do you", "pt": "o que você" }, { "en": "recommend?", "pt": "recomenda?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Try our", "pt": "Experimente o nosso" }, { "en": "cinnamon latte.", "pt": "latte de canela." }, { "en": "It's very popular!", "pt": "Ele é muito popular!" } ] },
            { "tipo": "escuta", "termo": "cinnamon latte", "falante": "marcus", "audio": "cinnamon latte",
              "pergunta": "Ouça e escolha o que o Marcus recomendou", "opcoes": ["chocolate milk", "cinnamon latte", "lemon tea"], "correta": 1 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Sounds great!", "pt": "Parece ótimo!" }, { "en": "One cinnamon latte,", "pt": "Um latte de canela," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "That's", "pt": "São" }, { "en": "four dollars.", "pt": "quatro dólares." } ] },
            { "tipo": "completar", "termo": "here you are", "pergunta": "A Lia entrega o dinheiro. Complete a fala dela:",
              "textoAntes": "Here you", "textoDepois": ".", "respostas": ["are"], "dica": "Em português: \"Aqui está.\"",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [ { "en": "Here you are.", "pt": "Aqui está." } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thank you!", "pt": "Obrigado!" }, { "en": "Have a nice day,", "pt": "Tenha um ótimo dia," }, { "en": "Lia!", "pt": "Lia!" } ] }
          ],
          "vocabulario": [
            { "en": "neighborhood", "pt": "bairro", "reforco": false },
            { "en": "recommend", "pt": "recomendar", "reforco": false },
            { "en": "cinnamon latte", "pt": "latte de canela", "reforco": false },
            { "en": "here you are", "pt": "aqui está", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A first coffee on Maple Street",
          "tituloPt": "O primeiro café na Maple Street",
          "situacao": "perguntar uma recomendação",
          "passos": [
            { "tipo": "narracao", "texto": "Noah acabou de se mudar para a Maple Street. Hoje ele entra pela primeira vez no café da esquina." },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Good morning!", "pt": "Bom dia!" }, { "en": "Welcome to", "pt": "Bem-vindo ao" }, { "en": "Maple Café.", "pt": "Maple Café." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Hi!", "pt": "Oi!" }, { "en": "I'm Noah.", "pt": "Eu sou o Noah." }, { "en": "I just moved", "pt": "Eu acabei de me mudar" }, { "en": "here.", "pt": "para cá." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Oh,", "pt": "Ah," }, { "en": "welcome to", "pt": "bem-vindo ao" }, { "en": "the neighborhood!", "pt": "bairro!" } ] },
            { "tipo": "compreensao", "termo": "neighborhood", "pergunta": "Por que o Marcus dá as boas-vindas ao bairro?",
              "opcoes": ["O Noah acabou de se mudar", "O Noah é o novo funcionário do café", "Hoje é o aniversário do Noah"], "correta": 0 },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "What would you like", "pt": "O que você gostaria" }, { "en": "to drink?", "pt": "de beber?" } ] },
            { "tipo": "suaVez", "termo": "recommend", "pergunta": "O que o Noah deveria responder?",
              "opcoes": ["Hmm... what do you recommend?", "I live on Maple Street.", "Good night!"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "Hmm...", "pt": "Hum..." }, { "en": "what do you", "pt": "o que você" }, { "en": "recommend?", "pt": "recomenda?" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Try our", "pt": "Experimente o nosso" }, { "en": "cinnamon latte.", "pt": "latte de canela." }, { "en": "It's very popular!", "pt": "Ele é muito popular!" } ] },
            { "tipo": "escuta", "termo": "cinnamon latte", "falante": "marcus", "audio": "cinnamon latte",
              "pergunta": "Ouça e escolha o que o Marcus recomendou", "opcoes": ["chocolate milk", "cinnamon latte", "lemon tea"], "correta": 1 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Sounds great!", "pt": "Parece ótimo!" }, { "en": "One cinnamon latte,", "pt": "Um latte de canela," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "marcus", "emocao": "neutra", "trechos": [
              { "en": "That's", "pt": "São" }, { "en": "four dollars.", "pt": "quatro dólares." } ] },
            { "tipo": "completar", "termo": "here you are", "pergunta": "O Noah entrega o dinheiro. Complete a fala dele:",
              "textoAntes": "Here you", "textoDepois": ".", "respostas": ["are"], "dica": "Em português: \"Aqui está.\"",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [ { "en": "Here you are.", "pt": "Aqui está." } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "Thank you!", "pt": "Obrigado!" }, { "en": "Have a nice day,", "pt": "Tenha um ótimo dia," }, { "en": "Noah!", "pt": "Noah!" } ] }
          ],
          "vocabulario": [
            { "en": "neighborhood", "pt": "bairro", "reforco": false },
            { "en": "recommend", "pt": "recomendar", "reforco": false },
            { "en": "cinnamon latte", "pt": "latte de canela", "reforco": false },
            { "en": "here you are", "pt": "aqui está", "reforco": false }
          ]
        }
        """;
}
