namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o tema Restaurante: reserva de segurança quando a IA não entrega.
public static class HistoriaBaseDoRestaurante
{
    public const string Titulo = "Uma mesa para dois";

    public const string Json = """
        {
          "titulo": "A table for two",
          "tituloPt": "Uma mesa para dois",
          "situacao": "falar de uma alergia",
          "passos": [
            { "tipo": "narracao", "texto": "Sexta à noite. Lia e Oliver vão jantar num restaurante no centro. O garçom, Ben, chega à mesa." },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Good evening!", "pt": "Boa noite!" }, { "en": "I'm Ben.", "pt": "Eu sou o Ben." }, { "en": "Are you ready", "pt": "Vocês já estão prontos" }, { "en": "to order?", "pt": "para pedir?" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Almost!", "pt": "Quase!" }, { "en": "I'm starving,", "pt": "Estou morrendo de fome," }, { "en": "but Lia is still", "pt": "mas a Lia ainda está" }, { "en": "reading the menu.", "pt": "lendo o cardápio." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Sorry!", "pt": "Desculpa!" }, { "en": "Everything looks", "pt": "Tudo parece" }, { "en": "so good.", "pt": "tão bom." } ] },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "Take your time.", "pt": "Fiquem à vontade." }, { "en": "Tonight's special", "pt": "O prato especial de hoje" }, { "en": "is chicken", "pt": "é frango" }, { "en": "with peanut sauce.", "pt": "com molho de amendoim." } ] },
            { "tipo": "suaVez", "termo": "allergic", "pergunta": "A Lia não pode comer amendoim. O que ela deveria dizer?",
              "opcoes": ["Oh no, I'm allergic to peanuts.", "Great, I love peanuts!", "Can we have the check, please?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "confusa", "trechos": [
                { "en": "Oh no,", "pt": "Ah, não," }, { "en": "I'm allergic", "pt": "eu sou alérgica" }, { "en": "to peanuts.", "pt": "a amendoim." } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "No problem.", "pt": "Sem problema." }, { "en": "The grilled fish", "pt": "O peixe grelhado" }, { "en": "is a safe choice.", "pt": "é uma opção segura." } ] },
            { "tipo": "escuta", "termo": "grilled fish", "falante": "garcom", "audio": "grilled fish",
              "pergunta": "Ouça e escolha o prato que o Ben sugeriu para a Lia", "opcoes": ["grilled fish", "fried chicken", "green salad"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Then I'd like", "pt": "Então eu queria" }, { "en": "the grilled fish,", "pt": "o peixe grelhado," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "And the steak", "pt": "E o bife" }, { "en": "for me,", "pt": "para mim," }, { "en": "with extra fries.", "pt": "com batata frita extra." } ] },
            { "tipo": "narracao", "texto": "Pouco depois, os pratos chegam. Oliver prova a batata frita com cara de chef." },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Hmm.", "pt": "Hum." }, { "en": "Not bad.", "pt": "Nada mal." }, { "en": "But the fries", "pt": "Mas a batata frita" }, { "en": "need more salt.", "pt": "precisa de mais sal." }, { "en": "Don't tell the chef.", "pt": "Não conta pro chef." } ] },
            { "tipo": "compreensao", "termo": "not bad", "pergunta": "O que o Oliver acha da comida?",
              "opcoes": ["Está boa, mas a batata precisa de mais sal", "Está horrível e ele quer ir embora", "Está perfeita, sem nenhum defeito"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "You're so picky,", "pt": "Você é tão exigente," }, { "en": "Oliver!", "pt": "Oliver!" }, { "en": "My fish is perfect.", "pt": "O meu peixe está perfeito." } ] },
            { "tipo": "completar", "termo": "check", "pergunta": "Hora de ir embora. Complete o pedido da Lia ao Ben:",
              "textoAntes": "Can we have the", "textoDepois": ", please?", "respostas": ["check", "bill"], "dica": "Em português: \"conta\". Nos Estados Unidos, o mais comum é \"check\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Can we have", "pt": "Pode trazer" }, { "en": "the check,", "pt": "a conta," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'll be right back", "pt": "Já volto" }, { "en": "with the check.", "pt": "com a conta." } ] }
          ],
          "vocabulario": [
            { "en": "allergic", "pt": "alérgico", "reforco": false },
            { "en": "grilled fish", "pt": "peixe grelhado", "reforco": false },
            { "en": "not bad", "pt": "nada mal", "reforco": false },
            { "en": "check", "pt": "conta (do restaurante)", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "A table for two",
          "tituloPt": "Uma mesa para dois",
          "situacao": "falar de uma alergia",
          "passos": [
            { "tipo": "narracao", "texto": "Sexta à noite. Noah e Oliver vão jantar num restaurante no centro. O garçom, Ben, chega à mesa." },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Good evening!", "pt": "Boa noite!" }, { "en": "I'm Ben.", "pt": "Eu sou o Ben." }, { "en": "Are you ready", "pt": "Vocês já estão prontos" }, { "en": "to order?", "pt": "para pedir?" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Almost!", "pt": "Quase!" }, { "en": "I'm starving,", "pt": "Estou morrendo de fome," }, { "en": "but Noah is still", "pt": "mas o Noah ainda está" }, { "en": "reading the menu.", "pt": "lendo o cardápio." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Sorry!", "pt": "Desculpa!" }, { "en": "Everything looks", "pt": "Tudo parece" }, { "en": "so good.", "pt": "tão bom." } ] },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "Take your time.", "pt": "Fiquem à vontade." }, { "en": "Tonight's special", "pt": "O prato especial de hoje" }, { "en": "is chicken", "pt": "é frango" }, { "en": "with peanut sauce.", "pt": "com molho de amendoim." } ] },
            { "tipo": "suaVez", "termo": "allergic", "pergunta": "O Noah não pode comer amendoim. O que ele deveria dizer?",
              "opcoes": ["Oh no, I'm allergic to peanuts.", "Great, I love peanuts!", "Can we have the check, please?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "confusa", "trechos": [
                { "en": "Oh no,", "pt": "Ah, não," }, { "en": "I'm allergic", "pt": "eu sou alérgico" }, { "en": "to peanuts.", "pt": "a amendoim." } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "No problem.", "pt": "Sem problema." }, { "en": "The grilled fish", "pt": "O peixe grelhado" }, { "en": "is a safe choice.", "pt": "é uma opção segura." } ] },
            { "tipo": "escuta", "termo": "grilled fish", "falante": "garcom", "audio": "grilled fish",
              "pergunta": "Ouça e escolha o prato que o Ben sugeriu para o Noah", "opcoes": ["grilled fish", "fried chicken", "green salad"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Then I'd like", "pt": "Então eu queria" }, { "en": "the grilled fish,", "pt": "o peixe grelhado," }, { "en": "please.", "pt": "por favor." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "And the steak", "pt": "E o bife" }, { "en": "for me,", "pt": "para mim," }, { "en": "with extra fries.", "pt": "com batata frita extra." } ] },
            { "tipo": "narracao", "texto": "Pouco depois, os pratos chegam. Oliver prova a batata frita com cara de chef." },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Hmm.", "pt": "Hum." }, { "en": "Not bad.", "pt": "Nada mal." }, { "en": "But the fries", "pt": "Mas a batata frita" }, { "en": "need more salt.", "pt": "precisa de mais sal." }, { "en": "Don't tell the chef.", "pt": "Não conta pro chef." } ] },
            { "tipo": "compreensao", "termo": "not bad", "pergunta": "O que o Oliver acha da comida?",
              "opcoes": ["Está boa, mas a batata precisa de mais sal", "Está horrível e ele quer ir embora", "Está perfeita, sem nenhum defeito"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "You're so picky,", "pt": "Você é tão exigente," }, { "en": "Oliver!", "pt": "Oliver!" }, { "en": "My fish is perfect.", "pt": "O meu peixe está perfeito." } ] },
            { "tipo": "completar", "termo": "check", "pergunta": "Hora de ir embora. Complete o pedido do Noah ao Ben:",
              "textoAntes": "Can we have the", "textoDepois": ", please?", "respostas": ["check", "bill"], "dica": "Em português: \"conta\". Nos Estados Unidos, o mais comum é \"check\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Can we have", "pt": "Pode trazer" }, { "en": "the check,", "pt": "a conta," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'll be right back", "pt": "Já volto" }, { "en": "with the check.", "pt": "com a conta." } ] }
          ],
          "vocabulario": [
            { "en": "allergic", "pt": "alérgico", "reforco": false },
            { "en": "grilled fish", "pt": "peixe grelhado", "reforco": false },
            { "en": "not bad", "pt": "nada mal", "reforco": false },
            { "en": "check", "pt": "conta (do restaurante)", "reforco": false }
          ]
        }
        """;
}
