namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Restaurante ("Reclamar e pagar": passado simples e "Could we...?";
/// até 14 palavras por frase).
public static class HistoriaBaseDoRestauranteReclamar
{
    public const string Titulo = "Não foi isso que pedimos";

    public const string Json = """
        {
          "titulo": "Not what we ordered",
          "tituloPt": "Não foi isso que pedimos",
          "situacao": "prato errado e conta com erro",
          "passos": [
            { "tipo": "narracao", "texto": "Aniversário do Oliver. Ele e a Lia jantam no restaurante do centro, mas a noite começa com uma surpresa." },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Here you go.", "pt": "Aqui está." }, { "en": "Two shrimp pastas.", "pt": "Duas massas com camarão." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "surpresa", "trechos": [
              { "en": "Wait.", "pt": "Espera." }, { "en": "We didn't order", "pt": "Nós não pedimos" }, { "en": "shrimp.", "pt": "camarão." }, { "en": "We asked for", "pt": "Nós pedimos" }, { "en": "mushroom pasta.", "pt": "massa com cogumelos." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "And I can't eat", "pt": "E eu não posso comer" }, { "en": "shrimp.", "pt": "camarão." }, { "en": "I'm allergic.", "pt": "Sou alérgica." } ] },
            { "tipo": "compreensao", "termo": "asked for", "pergunta": "Por que o Oliver reclama dos pratos?",
              "opcoes": ["Eles pediram massa com cogumelos, não com camarão", "A massa chegou fria", "O Ben demorou muito para trazer a comida"], "correta": 0 },
            { "tipo": "fala", "falante": "garcom", "emocao": "surpresa", "trechos": [
              { "en": "I'm so sorry!", "pt": "Peço mil desculpas!" }, { "en": "I'll bring", "pt": "Vou trazer" }, { "en": "the right dishes", "pt": "os pratos certos" }, { "en": "right away.", "pt": "agora mesmo." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Ben.", "pt": "Obrigado, Ben." }, { "en": "Mistakes happen,", "pt": "Erros acontecem," }, { "en": "even on", "pt": "até no" }, { "en": "my birthday.", "pt": "meu aniversário." } ] },
            { "tipo": "narracao", "texto": "Depois do jantar, os dois pedem a conta." },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "Here's your check.", "pt": "Aqui está a conta." }, { "en": "The total is", "pt": "O total é" }, { "en": "sixty-two dollars.", "pt": "sessenta e dois dólares." } ] },
            { "tipo": "escuta", "termo": "sixty-two dollars", "falante": "garcom", "audio": "sixty-two dollars",
              "pergunta": "Ouça e escolha o total da conta", "opcoes": ["seventy-two dollars", "sixty-five dollars", "sixty-two dollars"], "correta": 2 },
            { "tipo": "fala", "falante": "oliver", "emocao": "confusa", "trechos": [
              { "en": "Hmm.", "pt": "Hum." }, { "en": "We didn't have", "pt": "Nós não comemos" }, { "en": "dessert,", "pt": "sobremesa," }, { "en": "but it's", "pt": "mas ela está" }, { "en": "on the check.", "pt": "na conta." } ] },
            { "tipo": "suaVez", "termo": "didn't order", "pergunta": "A Lia quer avisar o Ben do erro na conta. O que ela deveria dizer?",
              "opcoes": ["Sorry, we didn't order any dessert.", "Great, the dessert was delicious!", "Can we have two more desserts?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Sorry,", "pt": "Desculpa," }, { "en": "we didn't order", "pt": "nós não pedimos" }, { "en": "any dessert.", "pt": "nenhuma sobremesa." } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "You're right.", "pt": "Você tem razão." }, { "en": "I'll take it off.", "pt": "Vou tirar da conta." }, { "en": "Sorry again!", "pt": "Desculpe de novo!" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "And dinner", "pt": "E o jantar" }, { "en": "is on me tonight.", "pt": "é por minha conta hoje." }, { "en": "Happy birthday,", "pt": "Feliz aniversário," }, { "en": "Oliver!", "pt": "Oliver!" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Lia!", "pt": "Obrigado, Lia!" }, { "en": "Then I'll leave", "pt": "Então eu deixo" }, { "en": "the tip.", "pt": "a gorjeta." } ] },
            { "tipo": "completar", "termo": "card", "pergunta": "A Lia está sem dinheiro na carteira. Complete o pedido dela ao Ben:",
              "textoAntes": "Could we pay by", "textoDepois": ", please?", "respostas": ["card"], "dica": "Em português: \"cartão\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Could we pay", "pt": "A gente pode pagar" }, { "en": "by card,", "pt": "no cartão," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'll be right back", "pt": "Já volto" }, { "en": "with the card machine.", "pt": "com a maquininha." } ] }
          ],
          "vocabulario": [
            { "en": "asked for", "pt": "pedimos (passado de ask for)", "reforco": false },
            { "en": "allergic", "pt": "alérgico", "reforco": false },
            { "en": "sixty-two dollars", "pt": "sessenta e dois dólares", "reforco": false },
            { "en": "didn't order", "pt": "não pedimos", "reforco": false },
            { "en": "tip", "pt": "gorjeta", "reforco": false },
            { "en": "card", "pt": "cartão", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Not what we ordered",
          "tituloPt": "Não foi isso que pedimos",
          "situacao": "prato errado e conta com erro",
          "passos": [
            { "tipo": "narracao", "texto": "Aniversário do Oliver. Ele e o Noah jantam no restaurante do centro, mas a noite começa com uma surpresa." },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Here you go.", "pt": "Aqui está." }, { "en": "Two shrimp pastas.", "pt": "Duas massas com camarão." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "surpresa", "trechos": [
              { "en": "Wait.", "pt": "Espera." }, { "en": "We didn't order", "pt": "Nós não pedimos" }, { "en": "shrimp.", "pt": "camarão." }, { "en": "We asked for", "pt": "Nós pedimos" }, { "en": "mushroom pasta.", "pt": "massa com cogumelos." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "And I can't eat", "pt": "E eu não posso comer" }, { "en": "shrimp.", "pt": "camarão." }, { "en": "I'm allergic.", "pt": "Sou alérgico." } ] },
            { "tipo": "compreensao", "termo": "asked for", "pergunta": "Por que o Oliver reclama dos pratos?",
              "opcoes": ["Eles pediram massa com cogumelos, não com camarão", "A massa chegou fria", "O Ben demorou muito para trazer a comida"], "correta": 0 },
            { "tipo": "fala", "falante": "garcom", "emocao": "surpresa", "trechos": [
              { "en": "I'm so sorry!", "pt": "Peço mil desculpas!" }, { "en": "I'll bring", "pt": "Vou trazer" }, { "en": "the right dishes", "pt": "os pratos certos" }, { "en": "right away.", "pt": "agora mesmo." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Ben.", "pt": "Obrigado, Ben." }, { "en": "Mistakes happen,", "pt": "Erros acontecem," }, { "en": "even on", "pt": "até no" }, { "en": "my birthday.", "pt": "meu aniversário." } ] },
            { "tipo": "narracao", "texto": "Depois do jantar, os dois pedem a conta." },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "Here's your check.", "pt": "Aqui está a conta." }, { "en": "The total is", "pt": "O total é" }, { "en": "sixty-two dollars.", "pt": "sessenta e dois dólares." } ] },
            { "tipo": "escuta", "termo": "sixty-two dollars", "falante": "garcom", "audio": "sixty-two dollars",
              "pergunta": "Ouça e escolha o total da conta", "opcoes": ["seventy-two dollars", "sixty-five dollars", "sixty-two dollars"], "correta": 2 },
            { "tipo": "fala", "falante": "oliver", "emocao": "confusa", "trechos": [
              { "en": "Hmm.", "pt": "Hum." }, { "en": "We didn't have", "pt": "Nós não comemos" }, { "en": "dessert,", "pt": "sobremesa," }, { "en": "but it's", "pt": "mas ela está" }, { "en": "on the check.", "pt": "na conta." } ] },
            { "tipo": "suaVez", "termo": "didn't order", "pergunta": "O Noah quer avisar o Ben do erro na conta. O que ele deveria dizer?",
              "opcoes": ["Sorry, we didn't order any dessert.", "Great, the dessert was delicious!", "Can we have two more desserts?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Sorry,", "pt": "Desculpa," }, { "en": "we didn't order", "pt": "nós não pedimos" }, { "en": "any dessert.", "pt": "nenhuma sobremesa." } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "You're right.", "pt": "Você tem razão." }, { "en": "I'll take it off.", "pt": "Vou tirar da conta." }, { "en": "Sorry again!", "pt": "Desculpe de novo!" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "And dinner", "pt": "E o jantar" }, { "en": "is on me tonight.", "pt": "é por minha conta hoje." }, { "en": "Happy birthday,", "pt": "Feliz aniversário," }, { "en": "Oliver!", "pt": "Oliver!" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Thanks, Noah!", "pt": "Obrigado, Noah!" }, { "en": "Then I'll leave", "pt": "Então eu deixo" }, { "en": "the tip.", "pt": "a gorjeta." } ] },
            { "tipo": "completar", "termo": "card", "pergunta": "O Noah está sem dinheiro na carteira. Complete o pedido dele ao Ben:",
              "textoAntes": "Could we pay by", "textoDepois": ", please?", "respostas": ["card"], "dica": "Em português: \"cartão\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Could we pay", "pt": "A gente pode pagar" }, { "en": "by card,", "pt": "no cartão," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'll be right back", "pt": "Já volto" }, { "en": "with the card machine.", "pt": "com a maquininha." } ] }
          ],
          "vocabulario": [
            { "en": "asked for", "pt": "pedimos (passado de ask for)", "reforco": false },
            { "en": "allergic", "pt": "alérgico", "reforco": false },
            { "en": "sixty-two dollars", "pt": "sessenta e dois dólares", "reforco": false },
            { "en": "didn't order", "pt": "não pedimos", "reforco": false },
            { "en": "tip", "pt": "gorjeta", "reforco": false },
            { "en": "card", "pt": "cartão", "reforco": false }
          ]
        }
        """;
}
