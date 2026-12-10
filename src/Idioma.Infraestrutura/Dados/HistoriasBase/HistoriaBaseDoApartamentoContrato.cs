namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 de Alugar apartamento ("O contrato": must/have to/can't, condicionais; até 18 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDoApartamentoContrato
{
    public const string Titulo = "As regras do Mr. Russo";

    public const string Json = """
        {
          "titulo": "Mr. Russo's rules",
          "tituloPt": "As regras do Mr. Russo",
          "situacao": "ler as regras do contrato",
          "passos": [
            { "tipo": "narracao", "texto": "No sábado, a Lia e o Leo vão ao escritório do Mr. Russo para assinar o contrato de aluguel." },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Welcome back!", "pt": "Bem-vindos de volta!" }, { "en": "Here's the lease.", "pt": "Aqui está o contrato." }, { "en": "Please read the rules before you sign.", "pt": "Por favor, leiam as regras antes de assinar." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "surpresa", "trechos": [
              { "en": "Rules?", "pt": "Regras?" }, { "en": "How many rules are there?", "pt": "Quantas regras são?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Just a few.", "pt": "Só algumas." }, { "en": "You must pay the rent", "pt": "Vocês precisam pagar o aluguel" }, { "en": "by the fifth of every month.", "pt": "até o dia cinco de cada mês." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "And what happens", "pt": "E o que acontece" }, { "en": "if we pay late?", "pt": "se a gente pagar atrasado?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "If you pay late,", "pt": "Se vocês pagarem atrasado," }, { "en": "there will be a fee", "pt": "vai ter uma multa" }, { "en": "of fifty dollars.", "pt": "de cinquenta dólares." } ] },
            { "tipo": "compreensao", "termo": "fee", "pergunta": "What happens if Lia and Leo pay the rent late?",
              "opcoes": ["They will pay a fifty-dollar fee.", "They will have to move out.", "They will get a discount."], "correta": 0 },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Also, you can't have pets,", "pt": "Além disso, não pode ter animais," }, { "en": "and you have to keep", "pt": "e vocês têm que manter" }, { "en": "the balcony clean.", "pt": "a varanda limpa." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "triste", "trechos": [
              { "en": "No pets?", "pt": "Sem animais?" }, { "en": "If we had a dog,", "pt": "Se a gente tivesse um cachorro," }, { "en": "we'd need a bigger place anyway.", "pt": "ia precisar de um lugar maior de qualquer jeito." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "That's true.", "pt": "É verdade." }, { "en": "And how much is the deposit?", "pt": "E quanto é o depósito?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "The deposit is one month's rent.", "pt": "O depósito é um mês de aluguel." }, { "en": "You'll get it back", "pt": "Vocês recebem de volta" }, { "en": "when you move out.", "pt": "quando se mudarem." } ] },
            { "tipo": "escuta", "termo": "deposit", "falante": "proprietario", "audio": "The deposit is one month's rent.",
              "pergunta": "Listen. What did Mr. Russo say about the deposit?", "opcoes": ["The deposit is one month's rent.", "The deposit is two months' rent.", "The deposit is one week's rent."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "Can we move in", "pt": "A gente pode se mudar" }, { "en": "on the first of next month?", "pt": "no dia primeiro do mês que vem?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'll have the keys ready for you", "pt": "Vou deixar as chaves prontas para vocês" }, { "en": "on that day.", "pt": "nesse dia." } ] },
            { "tipo": "suaVez", "termo": "sign", "pergunta": "Lia and Leo are happy with the rules. What should Lia say?",
              "opcoes": ["Great. Where do we sign?", "Great. Where do we park the dog?", "Great. When do we leave?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Great.", "pt": "Ótimo." }, { "en": "Where do we sign?", "pt": "Onde a gente assina?" } ] } },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Right here,", "pt": "Bem aqui," }, { "en": "at the bottom of the page.", "pt": "no fim da página." }, { "en": "Welcome to Maple Avenue!", "pt": "Bem-vindos à Maple Avenue!" } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Our new home!", "pt": "Nosso lar novo!" }, { "en": "Lia, I promise I'll always pay the rent on time.", "pt": "Lia, prometo que vou sempre pagar o aluguel em dia." } ] },
            { "tipo": "completar", "termo": "move in", "pergunta": "Lia teases Leo about his promise. Complete Lia's line:",
              "textoAntes": "I'll remind you of that the day we", "textoDepois": "!", "respostas": ["move in"], "dica": "It means to start living in a new home.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "I'll remind you of that", "pt": "Vou te lembrar disso" }, { "en": "the day we move in!", "pt": "no dia da mudança!" } ] } },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Deal!", "pt": "Combinado!" }, { "en": "And you're in charge of the bills.", "pt": "E você cuida das contas." } ] }
          ],
          "vocabulario": [
            { "en": "fee", "pt": "multa / taxa", "reforco": false },
            { "en": "deposit", "pt": "depósito / caução", "reforco": false },
            { "en": "sign", "pt": "assinar", "reforco": false },
            { "en": "move in", "pt": "mudar-se (para um lugar)", "reforco": false },
            { "en": "lease", "pt": "contrato de aluguel", "reforco": false },
            { "en": "must", "pt": "precisa / deve", "reforco": false },
            { "en": "can't", "pt": "não pode", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Mr. Russo's rules",
          "tituloPt": "As regras do Mr. Russo",
          "situacao": "ler as regras do contrato",
          "passos": [
            { "tipo": "narracao", "texto": "No sábado, o Noah e o Leo vão ao escritório do Mr. Russo para assinar o contrato de aluguel." },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Welcome back!", "pt": "Bem-vindos de volta!" }, { "en": "Here's the lease.", "pt": "Aqui está o contrato." }, { "en": "Please read the rules before you sign.", "pt": "Por favor, leiam as regras antes de assinar." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "surpresa", "trechos": [
              { "en": "Rules?", "pt": "Regras?" }, { "en": "How many rules are there?", "pt": "Quantas regras são?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Just a few.", "pt": "Só algumas." }, { "en": "You must pay the rent", "pt": "Vocês precisam pagar o aluguel" }, { "en": "by the fifth of every month.", "pt": "até o dia cinco de cada mês." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "And what happens", "pt": "E o que acontece" }, { "en": "if we pay late?", "pt": "se a gente pagar atrasado?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "If you pay late,", "pt": "Se vocês pagarem atrasado," }, { "en": "there will be a fee", "pt": "vai ter uma multa" }, { "en": "of fifty dollars.", "pt": "de cinquenta dólares." } ] },
            { "tipo": "compreensao", "termo": "fee", "pergunta": "What happens if Noah and Leo pay the rent late?",
              "opcoes": ["They will pay a fifty-dollar fee.", "They will have to move out.", "They will get a discount."], "correta": 0 },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "Also, you can't have pets,", "pt": "Além disso, não pode ter animais," }, { "en": "and you have to keep", "pt": "e vocês têm que manter" }, { "en": "the balcony clean.", "pt": "a varanda limpa." } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "triste", "trechos": [
              { "en": "No pets?", "pt": "Sem animais?" }, { "en": "If we had a dog,", "pt": "Se a gente tivesse um cachorro," }, { "en": "we'd need a bigger place anyway.", "pt": "ia precisar de um lugar maior de qualquer jeito." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "That's true.", "pt": "É verdade." }, { "en": "And how much is the deposit?", "pt": "E quanto é o depósito?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "neutra", "trechos": [
              { "en": "The deposit is one month's rent.", "pt": "O depósito é um mês de aluguel." }, { "en": "You'll get it back", "pt": "Vocês recebem de volta" }, { "en": "when you move out.", "pt": "quando se mudarem." } ] },
            { "tipo": "escuta", "termo": "deposit", "falante": "proprietario", "audio": "The deposit is one month's rent.",
              "pergunta": "Listen. What did Mr. Russo say about the deposit?", "opcoes": ["The deposit is one month's rent.", "The deposit is two months' rent.", "The deposit is one week's rent."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Perfect.", "pt": "Perfeito." }, { "en": "Can we move in", "pt": "A gente pode se mudar" }, { "en": "on the first of next month?", "pt": "no dia primeiro do mês que vem?" } ] },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'll have the keys ready for you", "pt": "Vou deixar as chaves prontas para vocês" }, { "en": "on that day.", "pt": "nesse dia." } ] },
            { "tipo": "suaVez", "termo": "sign", "pergunta": "Noah and Leo are happy with the rules. What should Noah say?",
              "opcoes": ["Great. Where do we sign?", "Great. Where do we park the dog?", "Great. When do we leave?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Great.", "pt": "Ótimo." }, { "en": "Where do we sign?", "pt": "Onde a gente assina?" } ] } },
            { "tipo": "fala", "falante": "proprietario", "emocao": "feliz", "trechos": [
              { "en": "Right here,", "pt": "Bem aqui," }, { "en": "at the bottom of the page.", "pt": "no fim da página." }, { "en": "Welcome to Maple Avenue!", "pt": "Bem-vindos à Maple Avenue!" } ] },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Our new home!", "pt": "Nosso lar novo!" }, { "en": "Noah, I promise I'll always pay the rent on time.", "pt": "Noah, prometo que vou sempre pagar o aluguel em dia." } ] },
            { "tipo": "completar", "termo": "move in", "pergunta": "Noah teases Leo about his promise. Complete Noah's line:",
              "textoAntes": "I'll remind you of that the day we", "textoDepois": "!", "respostas": ["move in"], "dica": "It means to start living in a new home.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "I'll remind you of that", "pt": "Vou te lembrar disso" }, { "en": "the day we move in!", "pt": "no dia da mudança!" } ] } },
            { "tipo": "fala", "falante": "inquilino", "emocao": "feliz", "trechos": [
              { "en": "Deal!", "pt": "Combinado!" }, { "en": "And you're in charge of the bills.", "pt": "E você cuida das contas." } ] }
          ],
          "vocabulario": [
            { "en": "fee", "pt": "multa / taxa", "reforco": false },
            { "en": "deposit", "pt": "depósito / caução", "reforco": false },
            { "en": "sign", "pt": "assinar", "reforco": false },
            { "en": "move in", "pt": "mudar-se (para um lugar)", "reforco": false },
            { "en": "lease", "pt": "contrato de aluguel", "reforco": false },
            { "en": "must", "pt": "precisa / deve", "reforco": false },
            { "en": "can't", "pt": "não pode", "reforco": false }
          ]
        }
        """;
}
