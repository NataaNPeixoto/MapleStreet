namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 2 do Hotel ("Reclamar": past continuous, should/must; até 16 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDoHotelReclamar
{
    public const string Titulo = "A festa do quarto ao lado";

    public const string Json = """
        {
          "titulo": "The party next door",
          "tituloPt": "A festa do quarto ao lado",
          "situacao": "barulho no quarto ao lado à noite",
          "passos": [
            { "tipo": "narracao", "texto": "Na manhã seguinte, a Lia desce para a recepção com cara de sono. O Walter, o hóspede viajado do quarto 510, já está no saguão." },
            { "tipo": "fala", "falante": "hospede", "emocao": "surpresa", "trechos": [
              { "en": "Good morning, Lia!", "pt": "Bom dia, Lia!" }, { "en": "You look tired.", "pt": "Você parece cansada." }, { "en": "Didn't you sleep well?", "pt": "Não dormiu bem?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "Not really.", "pt": "Não muito." }, { "en": "I was trying to sleep", "pt": "Eu estava tentando dormir" }, { "en": "when the music started next door.", "pt": "quando a música começou no quarto ao lado." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "surpresa", "trechos": [
              { "en": "Oh no!", "pt": "Ah, não!" }, { "en": "You should tell the front desk", "pt": "Você deveria avisar a recepção" }, { "en": "right away.", "pt": "agora mesmo." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "Excuse me, Sofia.", "pt": "Com licença, Sofia." }, { "en": "I'm afraid I have a complaint", "pt": "Infelizmente eu tenho uma reclamação" }, { "en": "about my room.", "pt": "sobre o meu quarto." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "surpresa", "trechos": [
              { "en": "Oh, I'm sorry to hear that.", "pt": "Ah, sinto muito." }, { "en": "What happened last night?", "pt": "O que aconteceu ontem à noite?" } ] },
            { "tipo": "compreensao", "termo": "was trying", "pergunta": "What was Lia doing when the music started?",
              "opcoes": ["She was trying to sleep.", "She was taking a shower.", "She was eating dinner."], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "triste", "trechos": [
              { "en": "The people next door", "pt": "As pessoas do quarto ao lado" }, { "en": "were having a party", "pt": "estavam dando uma festa" }, { "en": "until two in the morning.", "pt": "até as duas da manhã." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "triste", "trechos": [
              { "en": "I do apologize.", "pt": "Peço mil desculpas." }, { "en": "Guests must keep quiet", "pt": "Os hóspedes precisam fazer silêncio" }, { "en": "after ten o'clock.", "pt": "depois das dez." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "neutra", "trechos": [
              { "en": "When I traveled for work,", "pt": "Quando eu viajava a trabalho," }, { "en": "hotels always moved me", "pt": "os hotéis sempre me mudavam" }, { "en": "to a quiet floor.", "pt": "para um andar tranquilo." } ] },
            { "tipo": "suaVez", "termo": "change rooms", "pergunta": "Lia agrees with Walter. What should she ask Sofia?",
              "opcoes": ["Would it be possible to change rooms?", "Could you turn the music up, please?", "Can I have another key card?"], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "Would it be possible", "pt": "Seria possível" }, { "en": "to change rooms?", "pt": "trocar de quarto?" } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Certainly!", "pt": "Claro!" }, { "en": "I'll move you to the seventh floor.", "pt": "Vou te passar para o sétimo andar." }, { "en": "It's much quieter up there.", "pt": "É bem mais tranquilo lá em cima." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "Thank you.", "pt": "Obrigada." }, { "en": "I really need", "pt": "Eu realmente preciso de" }, { "en": "a good night's sleep tonight.", "pt": "uma boa noite de sono hoje." } ] },
            { "tipo": "escuta", "termo": "much quieter", "falante": "recepcionista", "audio": "It's much quieter up there.",
              "pergunta": "Listen. What did Sofia say about the seventh floor?", "opcoes": ["It's much quieter up there.", "It's much warmer up there.", "It's much louder up there."], "correta": 0 },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "A polite complaint always works.", "pt": "Uma reclamação educada sempre funciona." }, { "en": "Now, let's have some breakfast.", "pt": "Agora, vamos tomar café." } ] },
            { "tipo": "completar", "termo": "should", "pergunta": "Lia repeats Walter's advice, laughing. Complete Lia's line:",
              "textoAntes": "If a hotel is noisy, you", "textoDepois": " call the front desk.", "respostas": ["should"], "dica": "It is a word for advice.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "If a hotel is noisy,", "pt": "Se um hotel estiver barulhento," }, { "en": "you should call", "pt": "você deveria ligar para" }, { "en": "the front desk.", "pt": "a recepção." } ] } },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "Exactly!", "pt": "Exatamente!" }, { "en": "You're learning fast, my dear.", "pt": "Você está aprendendo rápido, querida." } ] }
          ],
          "vocabulario": [
            { "en": "was trying", "pt": "estava tentando", "reforco": false },
            { "en": "I'm afraid", "pt": "infelizmente / receio que", "reforco": false },
            { "en": "complaint", "pt": "reclamação", "reforco": false },
            { "en": "change rooms", "pt": "trocar de quarto", "reforco": false },
            { "en": "much quieter", "pt": "bem mais tranquilo", "reforco": false },
            { "en": "should", "pt": "deveria", "reforco": false },
            { "en": "front desk", "pt": "recepção", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The party next door",
          "tituloPt": "A festa do quarto ao lado",
          "situacao": "barulho no quarto ao lado à noite",
          "passos": [
            { "tipo": "narracao", "texto": "Na manhã seguinte, o Noah desce para a recepção com cara de sono. O Walter, o hóspede viajado do quarto 510, já está no saguão." },
            { "tipo": "fala", "falante": "hospede", "emocao": "surpresa", "trechos": [
              { "en": "Good morning, Noah!", "pt": "Bom dia, Noah!" }, { "en": "You look tired.", "pt": "Você parece cansado." }, { "en": "Didn't you sleep well?", "pt": "Não dormiu bem?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "Not really.", "pt": "Não muito." }, { "en": "I was trying to sleep", "pt": "Eu estava tentando dormir" }, { "en": "when the music started next door.", "pt": "quando a música começou no quarto ao lado." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "surpresa", "trechos": [
              { "en": "Oh no!", "pt": "Ah, não!" }, { "en": "You should tell the front desk", "pt": "Você deveria avisar a recepção" }, { "en": "right away.", "pt": "agora mesmo." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "neutra", "trechos": [
              { "en": "Excuse me, Sofia.", "pt": "Com licença, Sofia." }, { "en": "I'm afraid I have a complaint", "pt": "Infelizmente eu tenho uma reclamação" }, { "en": "about my room.", "pt": "sobre o meu quarto." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "surpresa", "trechos": [
              { "en": "Oh, I'm sorry to hear that.", "pt": "Ah, sinto muito." }, { "en": "What happened last night?", "pt": "O que aconteceu ontem à noite?" } ] },
            { "tipo": "compreensao", "termo": "was trying", "pergunta": "What was Noah doing when the music started?",
              "opcoes": ["He was trying to sleep.", "He was taking a shower.", "He was eating dinner."], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "triste", "trechos": [
              { "en": "The people next door", "pt": "As pessoas do quarto ao lado" }, { "en": "were having a party", "pt": "estavam dando uma festa" }, { "en": "until two in the morning.", "pt": "até as duas da manhã." } ] },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "triste", "trechos": [
              { "en": "I do apologize.", "pt": "Peço mil desculpas." }, { "en": "Guests must keep quiet", "pt": "Os hóspedes precisam fazer silêncio" }, { "en": "after ten o'clock.", "pt": "depois das dez." } ] },
            { "tipo": "fala", "falante": "hospede", "emocao": "neutra", "trechos": [
              { "en": "When I traveled for work,", "pt": "Quando eu viajava a trabalho," }, { "en": "hotels always moved me", "pt": "os hotéis sempre me mudavam" }, { "en": "to a quiet floor.", "pt": "para um andar tranquilo." } ] },
            { "tipo": "suaVez", "termo": "change rooms", "pergunta": "Noah agrees with Walter. What should he ask Sofia?",
              "opcoes": ["Would it be possible to change rooms?", "Could you turn the music up, please?", "Can I have another key card?"], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "Would it be possible", "pt": "Seria possível" }, { "en": "to change rooms?", "pt": "trocar de quarto?" } ] } },
            { "tipo": "fala", "falante": "recepcionista", "emocao": "feliz", "trechos": [
              { "en": "Certainly!", "pt": "Claro!" }, { "en": "I'll move you to the seventh floor.", "pt": "Vou te passar para o sétimo andar." }, { "en": "It's much quieter up there.", "pt": "É bem mais tranquilo lá em cima." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "feliz", "trechos": [
              { "en": "Thank you.", "pt": "Obrigado." }, { "en": "I really need", "pt": "Eu realmente preciso de" }, { "en": "a good night's sleep tonight.", "pt": "uma boa noite de sono hoje." } ] },
            { "tipo": "escuta", "termo": "much quieter", "falante": "recepcionista", "audio": "It's much quieter up there.",
              "pergunta": "Listen. What did Sofia say about the seventh floor?", "opcoes": ["It's much quieter up there.", "It's much warmer up there.", "It's much louder up there."], "correta": 0 },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "See?", "pt": "Viu?" }, { "en": "A polite complaint always works.", "pt": "Uma reclamação educada sempre funciona." }, { "en": "Now, let's have some breakfast.", "pt": "Agora, vamos tomar café." } ] },
            { "tipo": "completar", "termo": "should", "pergunta": "Noah repeats Walter's advice, laughing. Complete Noah's line:",
              "textoAntes": "If a hotel is noisy, you", "textoDepois": " call the front desk.", "respostas": ["should"], "dica": "It is a word for advice.",
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "If a hotel is noisy,", "pt": "Se um hotel estiver barulhento," }, { "en": "you should call", "pt": "você deveria ligar para" }, { "en": "the front desk.", "pt": "a recepção." } ] } },
            { "tipo": "fala", "falante": "hospede", "emocao": "feliz", "trechos": [
              { "en": "Exactly!", "pt": "Exatamente!" }, { "en": "You're learning fast, my dear.", "pt": "Você está aprendendo rápido, querido." } ] }
          ],
          "vocabulario": [
            { "en": "was trying", "pt": "estava tentando", "reforco": false },
            { "en": "I'm afraid", "pt": "infelizmente / receio que", "reforco": false },
            { "en": "complaint", "pt": "reclamação", "reforco": false },
            { "en": "change rooms", "pt": "trocar de quarto", "reforco": false },
            { "en": "much quieter", "pt": "bem mais tranquilo", "reforco": false },
            { "en": "should", "pt": "deveria", "reforco": false },
            { "en": "front desk", "pt": "recepção", "reforco": false }
          ]
        }
        """;
}
