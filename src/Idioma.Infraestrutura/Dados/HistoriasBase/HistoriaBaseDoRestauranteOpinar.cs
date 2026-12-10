namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Restaurante ("Opinar": adjetivos, too/enough, some/any; até 12 palavras por frase).
public static class HistoriaBaseDoRestauranteOpinar
{
    public const string Titulo = "Apimentado demais?";

    public const string Json = """
        {
          "titulo": "Too spicy?",
          "tituloPt": "Apimentado demais?",
          "situacao": "comentar a comida e pedir mais",
          "passos": [
            { "tipo": "narracao", "texto": "Lia e Oliver voltam ao restaurante do centro. Hoje eles experimentam os pratos tailandeses da casa." },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "Here's your", "pt": "Aqui está o seu" }, { "en": "green curry", "pt": "curry verde" }, { "en": "and the chicken noodles.", "pt": "e o macarrão com frango." }, { "en": "Enjoy!", "pt": "Bom apetite!" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Let's see.", "pt": "Vamos ver." }, { "en": "Hmm,", "pt": "Hum," }, { "en": "the noodles", "pt": "o macarrão" }, { "en": "are delicious.", "pt": "está delicioso." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "Wow!", "pt": "Nossa!" }, { "en": "My curry", "pt": "O meu curry" }, { "en": "is too spicy", "pt": "está apimentado demais" }, { "en": "for me!", "pt": "para mim!" } ] },
            { "tipo": "compreensao", "termo": "too spicy", "pergunta": "O que a Lia acha do curry dela?",
              "opcoes": ["Está apimentado demais para ela", "Está frio demais", "Está sem sal"], "correta": 0 },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Too spicy?", "pt": "Apimentado demais?" }, { "en": "It's not", "pt": "Não está" }, { "en": "spicy enough", "pt": "apimentado o suficiente" }, { "en": "for me!", "pt": "para mim!" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Eat some rice", "pt": "Come um pouco de arroz" }, { "en": "with it.", "pt": "junto." }, { "en": "It helps.", "pt": "Ajuda." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Good idea.", "pt": "Boa ideia." }, { "en": "But we don't have", "pt": "Mas a gente não tem" }, { "en": "any rice.", "pt": "arroz nenhum." } ] },
            { "tipo": "suaVez", "termo": "some", "pergunta": "O Ben passa pela mesa. O que a Lia deveria pedir a ele?",
              "opcoes": ["Can we have some rice, please?", "Can we have the check, please?", "Can I see the kitchen, please?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Can we have", "pt": "Pode nos trazer" }, { "en": "some rice,", "pt": "um pouco de arroz," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "Would you like", "pt": "Vocês querem" }, { "en": "some more water", "pt": "mais um pouco de água" }, { "en": "too?", "pt": "também?" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Yes, please.", "pt": "Sim, por favor." }, { "en": "And some more bread", "pt": "E mais um pouco de pão" }, { "en": "for me.", "pt": "para mim." } ] },
            { "tipo": "escuta", "termo": "some more water", "falante": "garcom", "audio": "some more water",
              "pergunta": "Ouça e escolha o que o Ben ofereceu", "opcoes": ["some more bread", "some more water", "some hot water"], "correta": 1 },
            { "tipo": "narracao", "texto": "O Ben traz o arroz, e a Lia prova o curry de novo." },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Much better!", "pt": "Bem melhor!" }, { "en": "Now it's spicy,", "pt": "Agora está apimentado," }, { "en": "but not", "pt": "mas não" }, { "en": "too spicy.", "pt": "demais." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "I'm always right", "pt": "Eu sempre tenho razão" }, { "en": "about food.", "pt": "quando o assunto é comida." } ] },
            { "tipo": "completar", "termo": "salty", "pergunta": "A Lia prova o macarrão do Oliver e provoca o amigo. Complete a fala dela:",
              "textoAntes": "Okay, but your noodles are too", "textoDepois": "!", "respostas": ["salty"], "dica": "Em português: \"salgado\".",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Okay, but", "pt": "Tá bom, mas" }, { "en": "your noodles", "pt": "o seu macarrão" }, { "en": "are too salty!", "pt": "está salgado demais!" } ] } },
            { "tipo": "fala", "falante": "oliver", "emocao": "surpresa", "trechos": [
              { "en": "Too salty?", "pt": "Salgado demais?" }, { "en": "Impossible!", "pt": "Impossível!" }, { "en": "Well,", "pt": "Bom," }, { "en": "maybe a little.", "pt": "talvez um pouquinho." } ] }
          ],
          "vocabulario": [
            { "en": "too spicy", "pt": "apimentado demais", "reforco": false },
            { "en": "enough", "pt": "o suficiente", "reforco": false },
            { "en": "some", "pt": "um pouco de, alguns", "reforco": false },
            { "en": "some more water", "pt": "mais um pouco de água", "reforco": false },
            { "en": "salty", "pt": "salgado", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Too spicy?",
          "tituloPt": "Apimentado demais?",
          "situacao": "comentar a comida e pedir mais",
          "passos": [
            { "tipo": "narracao", "texto": "Noah e Oliver voltam ao restaurante do centro. Hoje eles experimentam os pratos tailandeses da casa." },
            { "tipo": "fala", "falante": "garcom", "emocao": "neutra", "trechos": [
              { "en": "Here's your", "pt": "Aqui está o seu" }, { "en": "green curry", "pt": "curry verde" }, { "en": "and the chicken noodles.", "pt": "e o macarrão com frango." }, { "en": "Enjoy!", "pt": "Bom apetite!" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Let's see.", "pt": "Vamos ver." }, { "en": "Hmm,", "pt": "Hum," }, { "en": "the noodles", "pt": "o macarrão" }, { "en": "are delicious.", "pt": "está delicioso." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "surpresa", "trechos": [
              { "en": "Wow!", "pt": "Nossa!" }, { "en": "My curry", "pt": "O meu curry" }, { "en": "is too spicy", "pt": "está apimentado demais" }, { "en": "for me!", "pt": "para mim!" } ] },
            { "tipo": "compreensao", "termo": "too spicy", "pergunta": "O que o Noah acha do curry dele?",
              "opcoes": ["Está apimentado demais para ele", "Está frio demais", "Está sem sal"], "correta": 0 },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Too spicy?", "pt": "Apimentado demais?" }, { "en": "It's not", "pt": "Não está" }, { "en": "spicy enough", "pt": "apimentado o suficiente" }, { "en": "for me!", "pt": "para mim!" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "neutra", "trechos": [
              { "en": "Eat some rice", "pt": "Come um pouco de arroz" }, { "en": "with it.", "pt": "junto." }, { "en": "It helps.", "pt": "Ajuda." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Good idea.", "pt": "Boa ideia." }, { "en": "But we don't have", "pt": "Mas a gente não tem" }, { "en": "any rice.", "pt": "arroz nenhum." } ] },
            { "tipo": "suaVez", "termo": "some", "pergunta": "O Ben passa pela mesa. O que o Noah deveria pedir a ele?",
              "opcoes": ["Can we have some rice, please?", "Can we have the check, please?", "Can I see the kitchen, please?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Can we have", "pt": "Pode nos trazer" }, { "en": "some rice,", "pt": "um pouco de arroz," }, { "en": "please?", "pt": "por favor?" } ] } },
            { "tipo": "fala", "falante": "garcom", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "Would you like", "pt": "Vocês querem" }, { "en": "some more water", "pt": "mais um pouco de água" }, { "en": "too?", "pt": "também?" } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "Yes, please.", "pt": "Sim, por favor." }, { "en": "And some more bread", "pt": "E mais um pouco de pão" }, { "en": "for me.", "pt": "para mim." } ] },
            { "tipo": "escuta", "termo": "some more water", "falante": "garcom", "audio": "some more water",
              "pergunta": "Ouça e escolha o que o Ben ofereceu", "opcoes": ["some more bread", "some more water", "some hot water"], "correta": 1 },
            { "tipo": "narracao", "texto": "O Ben traz o arroz, e o Noah prova o curry de novo." },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Much better!", "pt": "Bem melhor!" }, { "en": "Now it's spicy,", "pt": "Agora está apimentado," }, { "en": "but not", "pt": "mas não" }, { "en": "too spicy.", "pt": "demais." } ] },
            { "tipo": "fala", "falante": "oliver", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "I'm always right", "pt": "Eu sempre tenho razão" }, { "en": "about food.", "pt": "quando o assunto é comida." } ] },
            { "tipo": "completar", "termo": "salty", "pergunta": "O Noah prova o macarrão do Oliver e provoca o amigo. Complete a fala dele:",
              "textoAntes": "Okay, but your noodles are too", "textoDepois": "!", "respostas": ["salty"], "dica": "Em português: \"salgado\".",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Okay, but", "pt": "Tá bom, mas" }, { "en": "your noodles", "pt": "o seu macarrão" }, { "en": "are too salty!", "pt": "está salgado demais!" } ] } },
            { "tipo": "fala", "falante": "oliver", "emocao": "surpresa", "trechos": [
              { "en": "Too salty?", "pt": "Salgado demais?" }, { "en": "Impossible!", "pt": "Impossível!" }, { "en": "Well,", "pt": "Bom," }, { "en": "maybe a little.", "pt": "talvez um pouquinho." } ] }
          ],
          "vocabulario": [
            { "en": "too spicy", "pt": "apimentado demais", "reforco": false },
            { "en": "enough", "pt": "o suficiente", "reforco": false },
            { "en": "some", "pt": "um pouco de, alguns", "reforco": false },
            { "en": "some more water", "pt": "mais um pouco de água", "reforco": false },
            { "en": "salty", "pt": "salgado", "reforco": false }
          ]
        }
        """;
}
