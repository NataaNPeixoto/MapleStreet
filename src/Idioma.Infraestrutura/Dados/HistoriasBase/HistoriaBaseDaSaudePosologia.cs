namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 de Saúde e farmácia ("Posologia": every, twice a day, before/after, imperativo;
/// até 12 palavras por frase).
public static class HistoriaBaseDaSaudePosologia
{
    public const string Titulo = "Duas vezes por dia, depois das refeições";

    public const string Json = """
        {
          "titulo": "Twice a day, after meals",
          "tituloPt": "Duas vezes por dia, depois das refeições",
          "situacao": "entender a receita na farmácia",
          "passos": [
            { "tipo": "narracao", "texto": "A Lia está com dor de garganta há três dias. A Priya passou uma receita, e agora a Lia está na farmácia do Mr. Lee." },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Hello, Lia.", "pt": "Olá, Lia." }, { "en": "Do you have", "pt": "Você está com" }, { "en": "your prescription?", "pt": "a sua receita?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Yes,", "pt": "Sim," }, { "en": "here it is.", "pt": "aqui está." }, { "en": "Priya wrote it", "pt": "A Priya escreveu" }, { "en": "this morning.", "pt": "hoje de manhã." } ] },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Certo." }, { "en": "Take one tablet", "pt": "Tome um comprimido" }, { "en": "twice a day,", "pt": "duas vezes por dia," }, { "en": "after meals.", "pt": "depois das refeições." } ] },
            { "tipo": "escuta", "termo": "twice a day", "falante": "farmaceutico", "audio": "twice a day",
              "pergunta": "Ouça e escolha quantas vezes por dia a Lia deve tomar o remédio", "opcoes": ["twice a day", "three times a day", "once a day"], "correta": 0 },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "And take them", "pt": "E tome" }, { "en": "for seven days.", "pt": "por sete dias." }, { "en": "Don't stop", "pt": "Não pare" }, { "en": "early.", "pt": "antes da hora." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Even if", "pt": "Mesmo se" }, { "en": "I feel better?", "pt": "eu me sentir melhor?" } ] },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "Finish the box,", "pt": "Termine a caixa," }, { "en": "even if", "pt": "mesmo se" }, { "en": "you feel better.", "pt": "você se sentir melhor." } ] },
            { "tipo": "compreensao", "termo": "finish", "pergunta": "O que o Mr. Lee diz sobre parar o remédio?",
              "opcoes": ["A Lia deve tomar até o fim, por sete dias", "A Lia pode parar quando melhorar", "A Lia deve tomar só à noite"], "correta": 0 },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Let's check.", "pt": "Vamos conferir." }, { "en": "When do you", "pt": "Quando você" }, { "en": "take them?", "pt": "toma?" } ] },
            { "tipo": "completar", "termo": "after meals", "pergunta": "Complete a resposta da Lia ao Mr. Lee:",
              "textoAntes": "Twice a day,", "textoDepois": "meals.", "respostas": ["after"], "dica": "Em português: \"depois das refeições\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Twice a day,", "pt": "Duas vezes por dia," }, { "en": "after meals.", "pt": "depois das refeições." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "And drink", "pt": "E beba" }, { "en": "a lot of water.", "pt": "bastante água." } ] },
            { "tipo": "narracao", "texto": "À noite, a Priya passa no apartamento da Lia. A Lia está com o remédio e um copo de leite na mão." },
            { "tipo": "fala", "falante": "priya", "emocao": "surpresa", "trechos": [
              { "en": "Wait, Lia!", "pt": "Espera, Lia!" }, { "en": "Don't take it", "pt": "Não tome" }, { "en": "with milk.", "pt": "com leite." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Milk makes", "pt": "O leite deixa" }, { "en": "the medicine weaker.", "pt": "o remédio mais fraco." }, { "en": "Use water.", "pt": "Use água." } ] },
            { "tipo": "suaVez", "termo": "had dinner", "pergunta": "A Lia já jantou. O que ela deveria responder à Priya?",
              "opcoes": ["Okay. I had dinner. Can I take it now?", "Okay. I'll take three tablets now.", "Okay. I'll stop the medicine tomorrow."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Okay.", "pt": "Tá bom." }, { "en": "I had dinner.", "pt": "Eu já jantei." }, { "en": "Can I take it", "pt": "Posso tomar" }, { "en": "now?", "pt": "agora?" } ] } },
            { "tipo": "fala", "falante": "priya", "emocao": "feliz", "trechos": [
              { "en": "Yes,", "pt": "Pode," }, { "en": "with a big glass", "pt": "com um copo grande" }, { "en": "of water.", "pt": "de água." }, { "en": "Good night, Lia!", "pt": "Boa noite, Lia!" } ] }
          ],
          "vocabulario": [
            { "en": "prescription", "pt": "receita (médica)", "reforco": false },
            { "en": "twice a day", "pt": "duas vezes por dia", "reforco": false },
            { "en": "finish", "pt": "terminar", "reforco": false },
            { "en": "after meals", "pt": "depois das refeições", "reforco": false },
            { "en": "had dinner", "pt": "jantei (passado de have dinner)", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Twice a day, after meals",
          "tituloPt": "Duas vezes por dia, depois das refeições",
          "situacao": "entender a receita na farmácia",
          "passos": [
            { "tipo": "narracao", "texto": "O Noah está com dor de garganta há três dias. A Priya passou uma receita, e agora o Noah está na farmácia do Mr. Lee." },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Hello, Noah.", "pt": "Olá, Noah." }, { "en": "Do you have", "pt": "Você está com" }, { "en": "your prescription?", "pt": "a sua receita?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Yes,", "pt": "Sim," }, { "en": "here it is.", "pt": "aqui está." }, { "en": "Priya wrote it", "pt": "A Priya escreveu" }, { "en": "this morning.", "pt": "hoje de manhã." } ] },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Okay.", "pt": "Certo." }, { "en": "Take one tablet", "pt": "Tome um comprimido" }, { "en": "twice a day,", "pt": "duas vezes por dia," }, { "en": "after meals.", "pt": "depois das refeições." } ] },
            { "tipo": "escuta", "termo": "twice a day", "falante": "farmaceutico", "audio": "twice a day",
              "pergunta": "Ouça e escolha quantas vezes por dia o Noah deve tomar o remédio", "opcoes": ["twice a day", "three times a day", "once a day"], "correta": 0 },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "And take them", "pt": "E tome" }, { "en": "for seven days.", "pt": "por sete dias." }, { "en": "Don't stop", "pt": "Não pare" }, { "en": "early.", "pt": "antes da hora." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Even if", "pt": "Mesmo se" }, { "en": "I feel better?", "pt": "eu me sentir melhor?" } ] },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Yes.", "pt": "Sim." }, { "en": "Finish the box,", "pt": "Termine a caixa," }, { "en": "even if", "pt": "mesmo se" }, { "en": "you feel better.", "pt": "você se sentir melhor." } ] },
            { "tipo": "compreensao", "termo": "finish", "pergunta": "O que o Mr. Lee diz sobre parar o remédio?",
              "opcoes": ["O Noah deve tomar até o fim, por sete dias", "O Noah pode parar quando melhorar", "O Noah deve tomar só à noite"], "correta": 0 },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "neutra", "trechos": [
              { "en": "Let's check.", "pt": "Vamos conferir." }, { "en": "When do you", "pt": "Quando você" }, { "en": "take them?", "pt": "toma?" } ] },
            { "tipo": "completar", "termo": "after meals", "pergunta": "Complete a resposta do Noah ao Mr. Lee:",
              "textoAntes": "Twice a day,", "textoDepois": "meals.", "respostas": ["after"], "dica": "Em português: \"depois das refeições\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Twice a day,", "pt": "Duas vezes por dia," }, { "en": "after meals.", "pt": "depois das refeições." } ] } },
            { "tipo": "fala", "falante": "farmaceutico", "emocao": "feliz", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "And drink", "pt": "E beba" }, { "en": "a lot of water.", "pt": "bastante água." } ] },
            { "tipo": "narracao", "texto": "À noite, a Priya passa no apartamento do Noah. O Noah está com o remédio e um copo de leite na mão." },
            { "tipo": "fala", "falante": "priya", "emocao": "surpresa", "trechos": [
              { "en": "Wait, Noah!", "pt": "Espera, Noah!" }, { "en": "Don't take it", "pt": "Não tome" }, { "en": "with milk.", "pt": "com leite." } ] },
            { "tipo": "fala", "falante": "priya", "emocao": "neutra", "trechos": [
              { "en": "Milk makes", "pt": "O leite deixa" }, { "en": "the medicine weaker.", "pt": "o remédio mais fraco." }, { "en": "Use water.", "pt": "Use água." } ] },
            { "tipo": "suaVez", "termo": "had dinner", "pergunta": "O Noah já jantou. O que ele deveria responder à Priya?",
              "opcoes": ["Okay. I had dinner. Can I take it now?", "Okay. I'll take three tablets now.", "Okay. I'll stop the medicine tomorrow."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Okay.", "pt": "Tá bom." }, { "en": "I had dinner.", "pt": "Eu já jantei." }, { "en": "Can I take it", "pt": "Posso tomar" }, { "en": "now?", "pt": "agora?" } ] } },
            { "tipo": "fala", "falante": "priya", "emocao": "feliz", "trechos": [
              { "en": "Yes,", "pt": "Pode," }, { "en": "with a big glass", "pt": "com um copo grande" }, { "en": "of water.", "pt": "de água." }, { "en": "Good night, Noah!", "pt": "Boa noite, Noah!" } ] }
          ],
          "vocabulario": [
            { "en": "prescription", "pt": "receita (médica)", "reforco": false },
            { "en": "twice a day", "pt": "duas vezes por dia", "reforco": false },
            { "en": "finish", "pt": "terminar", "reforco": false },
            { "en": "after meals", "pt": "depois das refeições", "reforco": false },
            { "en": "had dinner", "pt": "jantei (passado de have dinner)", "reforco": false }
          ]
        }
        """;
}
