namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 do Cineclube ("Discutir o final": dedução no passado com must have, can't have e might have; até 22 palavras por frase). Narração e perguntas em inglês, escuta da fala inteira (B2).
public static class HistoriaBaseDoCineclubeFinal
{
    public const string Titulo = "Quem deixou a carta?";

    public const string Json = """
        {
          "titulo": "Who left the letter?",
          "tituloPt": "Quem deixou a carta?",
          "situacao": "discutir o final de um filme de mistério",
          "passos": [
            { "tipo": "narracao", "texto": "The club has just watched a mystery film. In the last scene, a letter appears on the detective's desk, and nobody sees who left it there." },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "So,", "pt": "Então," }, { "en": "who left the letter?", "pt": "quem deixou a carta?" }, { "en": "That's tonight's question.", "pt": "Essa é a pergunta da noite." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "It must have been the sister.", "pt": "Deve ter sido a irmã." }, { "en": "She was the only one", "pt": "Ela era a única" }, { "en": "with a key to the office.", "pt": "com a chave do escritório." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "It can't have been the sister.", "pt": "Não pode ter sido a irmã." }, { "en": "She was on a train to Chicago", "pt": "Ela estava num trem para Chicago" }, { "en": "during the whole last scene.", "pt": "durante a última cena inteira." } ] },
            { "tipo": "compreensao", "termo": "can't have been", "pergunta": "Why does Lia think the sister didn't leave the letter?",
              "opcoes": ["The sister was on a train to Chicago.", "The sister didn't have a key.", "The sister was talking to the detective."], "correta": 0 },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "Good point, Lia.", "pt": "Bem observado, Lia." }, { "en": "So someone else", "pt": "Então outra pessoa" }, { "en": "must have had a key.", "pt": "deve ter tido uma chave." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "The cleaner might have done it.", "pt": "O faxineiro pode ter feito isso." }, { "en": "He was in the building", "pt": "Ele estava no prédio" }, { "en": "late every night.", "pt": "até tarde toda noite." } ] },
            { "tipo": "suaVez", "termo": "must have", "pergunta": "Lia remembers a detail about the handwriting. What should she say?",
              "opcoes": ["The handwriting looked old, so the father must have written it.", "The handwriting was green, so the letter is a cake.", "I can't read, so I didn't see the letter."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "surpresa", "trechos": [
                { "en": "The handwriting looked old,", "pt": "A letra parecia antiga," }, { "en": "so the father", "pt": "então o pai" }, { "en": "must have written it.", "pt": "deve ter escrito a carta." } ] } },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "The father?", "pt": "O pai?" }, { "en": "But he disappeared", "pt": "Mas ele desapareceu" }, { "en": "in the first scene!", "pt": "na primeira cena!" } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Exactly!", "pt": "Exatamente!" }, { "en": "He might have been hiding", "pt": "Ele pode ter ficado escondido" }, { "en": "in the building the whole time.", "pt": "no prédio o tempo todo." } ] },
            { "tipo": "escuta", "termo": "must have been", "falante": "cinefila", "audio": "It must have been the sister. She was the only one with a key to the office.",
              "pergunta": "Listen. What did Zoe say first about the letter?", "opcoes": ["It must have been the sister. She was the only one with a key to the office.", "It might have been the sister. She was the only one with a key to the house.", "It must have been the cleaner. He was the only one with a key to the office."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "That would explain", "pt": "Isso explicaria" }, { "en": "the open window in the last scene.", "pt": "a janela aberta na última cena." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "I love this.", "pt": "Adoro isso." }, { "en": "The director never answers the question,", "pt": "O diretor nunca responde à pergunta," }, { "en": "so we'll never know for sure.", "pt": "então nunca vamos saber com certeza." } ] },
            { "tipo": "completar", "termo": "might have", "pergunta": "Lia doesn't want to give up her theory. Complete her line:",
              "textoAntes": "Well, the director", "textoDepois": " left a clue in the music.", "respostas": ["might have", "may have", "could have"], "dica": "It shows that something was possible in the past.",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Well,", "pt": "Bom," }, { "en": "the director might have left", "pt": "o diretor pode ter deixado" }, { "en": "a clue in the music.", "pt": "uma pista na música." } ] } },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Then we have to", "pt": "Então a gente tem que" }, { "en": "watch it again!", "pt": "assistir de novo!" } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Same time next week?", "pt": "Mesmo horário semana que vem?" }, { "en": "I'll bring the popcorn.", "pt": "Eu trago a pipoca." } ] }
          ],
          "vocabulario": [
            { "en": "can't have been", "pt": "não pode ter sido", "reforco": false },
            { "en": "must have", "pt": "deve ter", "reforco": false },
            { "en": "must have been", "pt": "deve ter sido", "reforco": false },
            { "en": "might have", "pt": "pode ter", "reforco": false },
            { "en": "handwriting", "pt": "letra (caligrafia)", "reforco": false },
            { "en": "clue", "pt": "pista", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "Who left the letter?",
          "tituloPt": "Quem deixou a carta?",
          "situacao": "discutir o final de um filme de mistério",
          "passos": [
            { "tipo": "narracao", "texto": "The club has just watched a mystery film. In the last scene, a letter appears on the detective's desk, and nobody sees who left it there." },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "So,", "pt": "Então," }, { "en": "who left the letter?", "pt": "quem deixou a carta?" }, { "en": "That's tonight's question.", "pt": "Essa é a pergunta da noite." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "It must have been the sister.", "pt": "Deve ter sido a irmã." }, { "en": "She was the only one", "pt": "Ela era a única" }, { "en": "with a key to the office.", "pt": "com a chave do escritório." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "It can't have been the sister.", "pt": "Não pode ter sido a irmã." }, { "en": "She was on a train to Chicago", "pt": "Ela estava num trem para Chicago" }, { "en": "during the whole last scene.", "pt": "durante a última cena inteira." } ] },
            { "tipo": "compreensao", "termo": "can't have been", "pergunta": "Why does Noah think the sister didn't leave the letter?",
              "opcoes": ["The sister was on a train to Chicago.", "The sister didn't have a key.", "The sister was talking to the detective."], "correta": 0 },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "Good point, Noah.", "pt": "Bem observado, Noah." }, { "en": "So someone else", "pt": "Então outra pessoa" }, { "en": "must have had a key.", "pt": "deve ter tido uma chave." } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "neutra", "trechos": [
              { "en": "The cleaner might have done it.", "pt": "O faxineiro pode ter feito isso." }, { "en": "He was in the building", "pt": "Ele estava no prédio" }, { "en": "late every night.", "pt": "até tarde toda noite." } ] },
            { "tipo": "suaVez", "termo": "must have", "pergunta": "Noah remembers a detail about the handwriting. What should he say?",
              "opcoes": ["The handwriting looked old, so the father must have written it.", "The handwriting was green, so the letter is a cake.", "I can't read, so I didn't see the letter."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "surpresa", "trechos": [
                { "en": "The handwriting looked old,", "pt": "A letra parecia antiga," }, { "en": "so the father", "pt": "então o pai" }, { "en": "must have written it.", "pt": "deve ter escrito a carta." } ] } },
            { "tipo": "fala", "falante": "programadora", "emocao": "surpresa", "trechos": [
              { "en": "The father?", "pt": "O pai?" }, { "en": "But he disappeared", "pt": "Mas ele desapareceu" }, { "en": "in the first scene!", "pt": "na primeira cena!" } ] },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Exactly!", "pt": "Exatamente!" }, { "en": "He might have been hiding", "pt": "Ele pode ter ficado escondido" }, { "en": "in the building the whole time.", "pt": "no prédio o tempo todo." } ] },
            { "tipo": "escuta", "termo": "must have been", "falante": "cinefila", "audio": "It must have been the sister. She was the only one with a key to the office.",
              "pergunta": "Listen. What did Zoe say first about the letter?", "opcoes": ["It must have been the sister. She was the only one with a key to the office.", "It might have been the sister. She was the only one with a key to the house.", "It must have been the cleaner. He was the only one with a key to the office."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "That would explain", "pt": "Isso explicaria" }, { "en": "the open window in the last scene.", "pt": "a janela aberta na última cena." } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "I love this.", "pt": "Adoro isso." }, { "en": "The director never answers the question,", "pt": "O diretor nunca responde à pergunta," }, { "en": "so we'll never know for sure.", "pt": "então nunca vamos saber com certeza." } ] },
            { "tipo": "completar", "termo": "might have", "pergunta": "Noah doesn't want to give up his theory. Complete his line:",
              "textoAntes": "Well, the director", "textoDepois": " left a clue in the music.", "respostas": ["might have", "may have", "could have"], "dica": "It shows that something was possible in the past.",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Well,", "pt": "Bom," }, { "en": "the director might have left", "pt": "o diretor pode ter deixado" }, { "en": "a clue in the music.", "pt": "uma pista na música." } ] } },
            { "tipo": "fala", "falante": "cinefila", "emocao": "feliz", "trechos": [
              { "en": "Then we have to", "pt": "Então a gente tem que" }, { "en": "watch it again!", "pt": "assistir de novo!" } ] },
            { "tipo": "fala", "falante": "programadora", "emocao": "feliz", "trechos": [
              { "en": "Same time next week?", "pt": "Mesmo horário semana que vem?" }, { "en": "I'll bring the popcorn.", "pt": "Eu trago a pipoca." } ] }
          ],
          "vocabulario": [
            { "en": "can't have been", "pt": "não pode ter sido", "reforco": false },
            { "en": "must have", "pt": "deve ter", "reforco": false },
            { "en": "must have been", "pt": "deve ter sido", "reforco": false },
            { "en": "might have", "pt": "pode ter", "reforco": false },
            { "en": "handwriting", "pt": "letra (caligrafia)", "reforco": false },
            { "en": "clue", "pt": "pista", "reforco": false }
          ]
        }
        """;
}
