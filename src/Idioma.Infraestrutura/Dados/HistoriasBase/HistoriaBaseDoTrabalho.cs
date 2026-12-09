namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o tema Trabalho: reserva de segurança quando a IA não entrega.
public static class HistoriaBaseDoTrabalho
{
    public const string Titulo = "Primeiro dia no estúdio";

    public const string Json = """
        {
          "titulo": "First day at the studio",
          "tituloPt": "Primeiro dia no estúdio",
          "situacao": "primeiro dia de trabalho",
          "passos": [
            { "tipo": "narracao", "texto": "Primeiro dia da Lia no estúdio de design. Ela chega cedo, um pouco nervosa." },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Hey!", "pt": "Oi!" }, { "en": "You're Lia, right?", "pt": "Você é a Lia, né?" }, { "en": "I'm Maya.", "pt": "Eu sou a Maya." }, { "en": "Welcome to the team!", "pt": "Bem-vinda à equipe!" } ] },
            { "tipo": "suaVez", "termo": "nice to meet you", "pergunta": "O que a Lia deveria responder?",
              "opcoes": ["Nice to meet you, Maya!", "See you tomorrow, Maya!", "Sorry, I'm busy."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Nice to meet you,", "pt": "Prazer em te conhecer," }, { "en": "Maya!", "pt": "Maya!" } ] } },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "Come with me.", "pt": "Vem comigo." }, { "en": "This is your desk,", "pt": "Esta é a sua mesa," }, { "en": "right next to mine.", "pt": "bem do lado da minha." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "Great!", "pt": "Que ótimo!" }, { "en": "But my computer", "pt": "Mas o meu computador" }, { "en": "isn't working.", "pt": "não está funcionando." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "No worries!", "pt": "Relaxa!" }, { "en": "Press this button", "pt": "Aperta este botão" }, { "en": "and type your password.", "pt": "e digita a sua senha." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "surpresa", "trechos": [
              { "en": "There you go!", "pt": "Pronto!" }, { "en": "Oh,", "pt": "Ah," }, { "en": "here comes Mrs. Carter,", "pt": "lá vem a Mrs. Carter," }, { "en": "our boss.", "pt": "a nossa chefe." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Good morning, Lia.", "pt": "Bom dia, Lia." }, { "en": "Welcome to the studio.", "pt": "Bem-vinda ao estúdio." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "We have a meeting", "pt": "Nós temos uma reunião" }, { "en": "at ten o'clock", "pt": "às dez horas" }, { "en": "in my office.", "pt": "na minha sala." } ] },
            { "tipo": "escuta", "termo": "at ten o'clock", "falante": "chefe", "audio": "at ten o'clock",
              "pergunta": "Ouça e escolha o horário da reunião", "opcoes": ["at two o'clock", "at ten o'clock", "at eleven o'clock"], "correta": 1 },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Your first project", "pt": "O seu primeiro projeto" }, { "en": "has a deadline", "pt": "tem prazo" }, { "en": "on Friday.", "pt": "na sexta-feira." } ] },
            { "tipo": "compreensao", "termo": "deadline", "pergunta": "Quando é o prazo do primeiro projeto da Lia?",
              "opcoes": ["Na sexta-feira", "Hoje, às dez horas", "No fim do mês"], "correta": 0 },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "This Friday?", "pt": "Nesta sexta?" } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Yes,", "pt": "Sim," }, { "en": "this Friday.", "pt": "nesta sexta." }, { "en": "And please", "pt": "E, por favor," }, { "en": "don't be late", "pt": "não se atrase" }, { "en": "for the meeting.", "pt": "para a reunião." } ] },
            { "tipo": "completar", "termo": "meeting", "pergunta": "Complete a resposta da Lia à chefe:",
              "textoAntes": "See you at the", "textoDepois": ", Mrs. Carter.", "respostas": ["meeting"], "dica": "Em português: \"reunião\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "See you", "pt": "Até" }, { "en": "at the meeting,", "pt": "a reunião," }, { "en": "Mrs. Carter.", "pt": "Mrs. Carter." } ] } },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Don't worry,", "pt": "Relaxa," }, { "en": "she's nice.", "pt": "ela é legal." }, { "en": "Just don't be late!", "pt": "Só não se atrasa!" } ] }
          ],
          "vocabulario": [
            { "en": "nice to meet you", "pt": "prazer em te conhecer", "reforco": false },
            { "en": "at ten o'clock", "pt": "às dez horas", "reforco": false },
            { "en": "deadline", "pt": "prazo", "reforco": false },
            { "en": "meeting", "pt": "reunião", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "First day at the studio",
          "tituloPt": "Primeiro dia no estúdio",
          "situacao": "primeiro dia de trabalho",
          "passos": [
            { "tipo": "narracao", "texto": "Primeiro dia do Noah no estúdio de design. Ele chega cedo, um pouco nervoso." },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Hey!", "pt": "Oi!" }, { "en": "You're Noah, right?", "pt": "Você é o Noah, né?" }, { "en": "I'm Maya.", "pt": "Eu sou a Maya." }, { "en": "Welcome to the team!", "pt": "Bem-vindo à equipe!" } ] },
            { "tipo": "suaVez", "termo": "nice to meet you", "pergunta": "O que o Noah deveria responder?",
              "opcoes": ["Nice to meet you, Maya!", "See you tomorrow, Maya!", "Sorry, I'm busy."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Nice to meet you,", "pt": "Prazer em te conhecer," }, { "en": "Maya!", "pt": "Maya!" } ] } },
            { "tipo": "fala", "falante": "colega", "emocao": "neutra", "trechos": [
              { "en": "Come with me.", "pt": "Vem comigo." }, { "en": "This is your desk,", "pt": "Esta é a sua mesa," }, { "en": "right next to mine.", "pt": "bem do lado da minha." } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "Great!", "pt": "Que ótimo!" }, { "en": "But my computer", "pt": "Mas o meu computador" }, { "en": "isn't working.", "pt": "não está funcionando." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "No worries!", "pt": "Relaxa!" }, { "en": "Press this button", "pt": "Aperta este botão" }, { "en": "and type your password.", "pt": "e digita a sua senha." } ] },
            { "tipo": "fala", "falante": "colega", "emocao": "surpresa", "trechos": [
              { "en": "There you go!", "pt": "Pronto!" }, { "en": "Oh,", "pt": "Ah," }, { "en": "here comes Mrs. Carter,", "pt": "lá vem a Mrs. Carter," }, { "en": "our boss.", "pt": "a nossa chefe." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "feliz", "trechos": [
              { "en": "Good morning, Noah.", "pt": "Bom dia, Noah." }, { "en": "Welcome to the studio.", "pt": "Bem-vindo ao estúdio." } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "We have a meeting", "pt": "Nós temos uma reunião" }, { "en": "at ten o'clock", "pt": "às dez horas" }, { "en": "in my office.", "pt": "na minha sala." } ] },
            { "tipo": "escuta", "termo": "at ten o'clock", "falante": "chefe", "audio": "at ten o'clock",
              "pergunta": "Ouça e escolha o horário da reunião", "opcoes": ["at two o'clock", "at ten o'clock", "at eleven o'clock"], "correta": 1 },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Your first project", "pt": "O seu primeiro projeto" }, { "en": "has a deadline", "pt": "tem prazo" }, { "en": "on Friday.", "pt": "na sexta-feira." } ] },
            { "tipo": "compreensao", "termo": "deadline", "pergunta": "Quando é o prazo do primeiro projeto do Noah?",
              "opcoes": ["Na sexta-feira", "Hoje, às dez horas", "No fim do mês"], "correta": 0 },
            { "tipo": "fala", "falante": "noah", "emocao": "surpresa", "trechos": [
              { "en": "This Friday?", "pt": "Nesta sexta?" } ] },
            { "tipo": "fala", "falante": "chefe", "emocao": "neutra", "trechos": [
              { "en": "Yes,", "pt": "Sim," }, { "en": "this Friday.", "pt": "nesta sexta." }, { "en": "And please", "pt": "E, por favor," }, { "en": "don't be late", "pt": "não se atrase" }, { "en": "for the meeting.", "pt": "para a reunião." } ] },
            { "tipo": "completar", "termo": "meeting", "pergunta": "Complete a resposta do Noah à chefe:",
              "textoAntes": "See you at the", "textoDepois": ", Mrs. Carter.", "respostas": ["meeting"], "dica": "Em português: \"reunião\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "See you", "pt": "Até" }, { "en": "at the meeting,", "pt": "a reunião," }, { "en": "Mrs. Carter.", "pt": "Mrs. Carter." } ] } },
            { "tipo": "fala", "falante": "colega", "emocao": "feliz", "trechos": [
              { "en": "Don't worry,", "pt": "Relaxa," }, { "en": "she's nice.", "pt": "ela é legal." }, { "en": "Just don't be late!", "pt": "Só não se atrasa!" } ] }
          ],
          "vocabulario": [
            { "en": "nice to meet you", "pt": "prazer em te conhecer", "reforco": false },
            { "en": "at ten o'clock", "pt": "às dez horas", "reforco": false },
            { "en": "deadline", "pt": "prazo", "reforco": false },
            { "en": "meeting", "pt": "reunião", "reforco": false }
          ]
        }
        """;
}
