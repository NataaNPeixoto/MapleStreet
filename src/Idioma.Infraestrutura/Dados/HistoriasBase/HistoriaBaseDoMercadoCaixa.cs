namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Mercado ("No caixa": passado simples, Can I...?, troca e pagamento; até 14 palavras por frase).
public static class HistoriaBaseDoMercadoCaixa
{
    public const string Titulo = "O leite vencido";

    public const string Json = """
        {
          "titulo": "The expired milk",
          "tituloPt": "O leite vencido",
          "situacao": "trocar um produto vencido",
          "passos": [
            { "tipo": "narracao", "texto": "Domingo cedo. A Lia abre a geladeira e vê que o leite que comprou ontem está vencido. Ela volta ao Fresh Market com a Grace e o recibo." },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Hi, Rosa.", "pt": "Oi, Rosa." }, { "en": "I bought this milk", "pt": "Eu comprei este leite" }, { "en": "here yesterday.", "pt": "aqui ontem." }, { "en": "But look,", "pt": "Mas olha," }, { "en": "it expired two days ago.", "pt": "ele venceu há dois dias." } ] },
            { "tipo": "fala", "falante": "caixa", "emocao": "surpresa", "trechos": [
              { "en": "Oh no,", "pt": "Ah, não," }, { "en": "I'm so sorry!", "pt": "sinto muito!" }, { "en": "Do you have the receipt?", "pt": "Você está com o recibo?" } ] },
            { "tipo": "suaVez", "termo": "receipt", "pergunta": "A Rosa pediu o recibo, e a Lia está com ele. O que a Lia deveria responder?",
              "opcoes": ["Yes, here's the receipt.", "No, I paid by card.", "I'd like a bag, please."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "here's the receipt.", "pt": "aqui está o recibo." } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "Thanks.", "pt": "Obrigada." }, { "en": "You paid three fifty for it.", "pt": "Você pagou três e cinquenta nele." }, { "en": "Do you want a refund", "pt": "Quer o dinheiro de volta" }, { "en": "or a new one?", "pt": "ou um novo?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "When I was young,", "pt": "Quando eu era jovem," }, { "en": "milk came in glass bottles.", "pt": "o leite vinha em garrafas de vidro." }, { "en": "It never expired so fast!", "pt": "Nunca vencia tão rápido!" } ] },
            { "tipo": "compreensao", "termo": "refund", "pergunta": "O que a Rosa oferece à Lia?",
              "opcoes": ["O dinheiro de volta ou um leite novo", "Um desconto na próxima compra", "Uma sacola de graça"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "A new one, please.", "pt": "Um novo, por favor." }, { "en": "I need it", "pt": "Eu preciso dele" }, { "en": "for my coffee.", "pt": "para o meu café." } ] },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Sure,", "pt": "Claro," }, { "en": "here you go.", "pt": "aqui está." }, { "en": "This one expires next month.", "pt": "Este vence no mês que vem." } ] },
            { "tipo": "escuta", "termo": "expires next month", "falante": "caixa", "audio": "expires next month",
              "pergunta": "Ouça e escolha quando vence o leite novo", "opcoes": ["expires next week", "expires next month", "expired last month"], "correta": 1 },
            { "tipo": "fala", "falante": "grace", "emocao": "surpresa", "trechos": [
              { "en": "And I need this bread.", "pt": "E eu preciso deste pão." }, { "en": "It was only two dollars", "pt": "Ele custava só dois dólares" }, { "en": "last week!", "pt": "semana passada!" } ] },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "It's two fifty now.", "pt": "Agora é dois e cinquenta." }, { "en": "Cash or card?", "pt": "Dinheiro ou cartão?" } ] },
            { "tipo": "completar", "termo": "pay by card", "pergunta": "A Lia quer pagar o pão da Grace com cartão. Complete a pergunta dela:",
              "textoAntes": "Can I pay by", "textoDepois": "?", "respostas": ["card"], "dica": "Em português: \"cartão\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Can I pay", "pt": "Posso pagar" }, { "en": "by card?", "pt": "com cartão?" } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "Here's your receipt.", "pt": "Aqui está o seu recibo." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Thank you, dear!", "pt": "Obrigada, querida!" }, { "en": "Next time,", "pt": "Da próxima vez," }, { "en": "I'll buy you a coffee.", "pt": "eu te pago um café." } ] }
          ],
          "vocabulario": [
            { "en": "bought", "pt": "comprei (passado de buy)", "reforco": false },
            { "en": "expired", "pt": "venceu (passou da validade)", "reforco": false },
            { "en": "receipt", "pt": "recibo / nota", "reforco": false },
            { "en": "refund", "pt": "reembolso, dinheiro de volta", "reforco": false },
            { "en": "expires next month", "pt": "vence no mês que vem", "reforco": false },
            { "en": "pay by card", "pt": "pagar com cartão", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The expired milk",
          "tituloPt": "O leite vencido",
          "situacao": "trocar um produto vencido",
          "passos": [
            { "tipo": "narracao", "texto": "Domingo cedo. O Noah abre a geladeira e vê que o leite que comprou ontem está vencido. Ele volta ao Fresh Market com a Grace e o recibo." },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Hi, Rosa.", "pt": "Oi, Rosa." }, { "en": "I bought this milk", "pt": "Eu comprei este leite" }, { "en": "here yesterday.", "pt": "aqui ontem." }, { "en": "But look,", "pt": "Mas olha," }, { "en": "it expired two days ago.", "pt": "ele venceu há dois dias." } ] },
            { "tipo": "fala", "falante": "caixa", "emocao": "surpresa", "trechos": [
              { "en": "Oh no,", "pt": "Ah, não," }, { "en": "I'm so sorry!", "pt": "sinto muito!" }, { "en": "Do you have the receipt?", "pt": "Você está com o recibo?" } ] },
            { "tipo": "suaVez", "termo": "receipt", "pergunta": "A Rosa pediu o recibo, e o Noah está com ele. O que o Noah deveria responder?",
              "opcoes": ["Yes, here's the receipt.", "No, I paid by card.", "I'd like a bag, please."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Yes,", "pt": "Sim," }, { "en": "here's the receipt.", "pt": "aqui está o recibo." } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "Thanks.", "pt": "Obrigada." }, { "en": "You paid three fifty for it.", "pt": "Você pagou três e cinquenta nele." }, { "en": "Do you want a refund", "pt": "Quer o dinheiro de volta" }, { "en": "or a new one?", "pt": "ou um novo?" } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "When I was young,", "pt": "Quando eu era jovem," }, { "en": "milk came in glass bottles.", "pt": "o leite vinha em garrafas de vidro." }, { "en": "It never expired so fast!", "pt": "Nunca vencia tão rápido!" } ] },
            { "tipo": "compreensao", "termo": "refund", "pergunta": "O que a Rosa oferece ao Noah?",
              "opcoes": ["O dinheiro de volta ou um leite novo", "Um desconto na próxima compra", "Uma sacola de graça"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "A new one, please.", "pt": "Um novo, por favor." }, { "en": "I need it", "pt": "Eu preciso dele" }, { "en": "for my coffee.", "pt": "para o meu café." } ] },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Sure,", "pt": "Claro," }, { "en": "here you go.", "pt": "aqui está." }, { "en": "This one expires next month.", "pt": "Este vence no mês que vem." } ] },
            { "tipo": "escuta", "termo": "expires next month", "falante": "caixa", "audio": "expires next month",
              "pergunta": "Ouça e escolha quando vence o leite novo", "opcoes": ["expires next week", "expires next month", "expired last month"], "correta": 1 },
            { "tipo": "fala", "falante": "grace", "emocao": "surpresa", "trechos": [
              { "en": "And I need this bread.", "pt": "E eu preciso deste pão." }, { "en": "It was only two dollars", "pt": "Ele custava só dois dólares" }, { "en": "last week!", "pt": "semana passada!" } ] },
            { "tipo": "fala", "falante": "caixa", "emocao": "neutra", "trechos": [
              { "en": "It's two fifty now.", "pt": "Agora é dois e cinquenta." }, { "en": "Cash or card?", "pt": "Dinheiro ou cartão?" } ] },
            { "tipo": "completar", "termo": "pay by card", "pergunta": "O Noah quer pagar o pão da Grace com cartão. Complete a pergunta dele:",
              "textoAntes": "Can I pay by", "textoDepois": "?", "respostas": ["card"], "dica": "Em português: \"cartão\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Can I pay", "pt": "Posso pagar" }, { "en": "by card?", "pt": "com cartão?" } ] } },
            { "tipo": "fala", "falante": "caixa", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "Here's your receipt.", "pt": "Aqui está o seu recibo." } ] },
            { "tipo": "fala", "falante": "grace", "emocao": "feliz", "trechos": [
              { "en": "Thank you, dear!", "pt": "Obrigada, querido!" }, { "en": "Next time,", "pt": "Da próxima vez," }, { "en": "I'll buy you a coffee.", "pt": "eu te pago um café." } ] }
          ],
          "vocabulario": [
            { "en": "bought", "pt": "comprei (passado de buy)", "reforco": false },
            { "en": "expired", "pt": "venceu (passou da validade)", "reforco": false },
            { "en": "receipt", "pt": "recibo / nota", "reforco": false },
            { "en": "refund", "pt": "reembolso, dinheiro de volta", "reforco": false },
            { "en": "expires next month", "pt": "vence no mês que vem", "reforco": false },
            { "en": "pay by card", "pt": "pagar com cartão", "reforco": false }
          ]
        }
        """;
}
