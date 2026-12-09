namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 da Entrevista de emprego ("A proposta": condicionais do 1º e do 2º tipo, will; até 18 palavras por frase). Perguntas em inglês, escuta da frase inteira (B1).
public static class HistoriaBaseDaEntrevistaProposta
{
    public const string Titulo = "Se a vaga fosse sua";

    public const string Json = """
        {
          "titulo": "If the job were yours",
          "tituloPt": "Se a vaga fosse sua",
          "situacao": "receber e avaliar a proposta",
          "passos": [
            { "tipo": "narracao", "texto": "Uma semana depois, o Mr. Hayes chama a Lia para uma segunda conversa. Ele tem uma proposta." },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "Lia, the team loved your portfolio.", "pt": "Lia, a equipe adorou o seu portfólio." }, { "en": "I'd like to ask you", "pt": "Eu queria te fazer" }, { "en": "one last question.", "pt": "uma última pergunta." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "Of course.", "pt": "Claro." }, { "en": "I'm listening.", "pt": "Estou ouvindo." } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "If you got the job,", "pt": "Se você ficasse com a vaga," }, { "en": "what would you change", "pt": "o que você mudaria" }, { "en": "in our website?", "pt": "no nosso site?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "neutra", "trechos": [
              { "en": "If I got the job,", "pt": "Se eu ficasse com a vaga," }, { "en": "I'd make the website simpler.", "pt": "eu deixaria o site mais simples." }, { "en": "Right now, it's hard", "pt": "Agora, é difícil" }, { "en": "to find the portfolio.", "pt": "achar o portfólio." } ] },
            { "tipo": "compreensao", "termo": "simpler", "pergunta": "What would Lia change in the agency's website?",
              "opcoes": ["She would make it simpler.", "She would add more colors.", "She would remove the portfolio."], "correta": 0 },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "I agree with you.", "pt": "Concordo com você." }, { "en": "So, we'd like to offer you", "pt": "Então, gostaríamos de te oferecer" }, { "en": "the position.", "pt": "a vaga." } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "surpresa", "trechos": [
              { "en": "Really?", "pt": "Sério?" }, { "en": "That's wonderful news!", "pt": "Que notícia maravilhosa!" } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "The salary is sixty thousand a year.", "pt": "O salário é de sessenta mil por ano." }, { "en": "When can you start?", "pt": "Quando você pode começar?" } ] },
            { "tipo": "suaVez", "termo": "start date", "pergunta": "Lia has to give two weeks' notice at her studio. What should she answer?",
              "opcoes": ["If I start on May fifth, I'll have time to leave my studio properly.", "If I start tomorrow, I'll quit my studio today.", "I'd rather not start at all."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "If I start on May fifth,", "pt": "Se eu começar no dia cinco de maio," }, { "en": "I'll have time", "pt": "vou ter tempo" }, { "en": "to leave my studio properly.", "pt": "de sair do meu estúdio direitinho." } ] } },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "neutra", "trechos": [
              { "en": "That works for us.", "pt": "Para nós, tudo bem." }, { "en": "Would you consider working from home", "pt": "Você consideraria trabalhar de casa" }, { "en": "on Fridays?", "pt": "às sextas?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "feliz", "trechos": [
              { "en": "I'd love that.", "pt": "Eu adoraria." }, { "en": "I'll need a day", "pt": "Vou precisar de um dia" }, { "en": "to think about the offer, though.", "pt": "para pensar na proposta, mas." } ] },
            { "tipo": "fala", "falante": "entrevistador", "emocao": "feliz", "trechos": [
              { "en": "Take your time.", "pt": "Fique à vontade." }, { "en": "I'll send you the offer", "pt": "Vou te mandar a proposta" }, { "en": "by email tonight.", "pt": "por e-mail hoje à noite." } ] },
            { "tipo": "escuta", "termo": "offer", "falante": "entrevistador", "audio": "I'll send you the offer by email tonight.",
              "pergunta": "Listen. What did Mr. Hayes promise?", "opcoes": ["I'll send you the offer by email tonight.", "I'll call you about the offer tomorrow night.", "I'll send you the contract by mail next week."], "correta": 0 },
            { "tipo": "narracao", "texto": "Na saída, a Lia encontra o Marcus no saguão, com a bandeja de cafés." },
            { "tipo": "fala", "falante": "marcus", "emocao": "surpresa", "trechos": [
              { "en": "Lia!", "pt": "Lia!" }, { "en": "You're smiling.", "pt": "Você está sorrindo." }, { "en": "Did you get the job?", "pt": "Conseguiu a vaga?" } ] },
            { "tipo": "completar", "termo": "accept", "pergunta": "Lia tells Marcus her plan. Complete Lia's line:",
              "textoAntes": "They offered me the job, and I'm going to", "textoDepois": " it tomorrow!", "respostas": ["accept"], "dica": "It means to say yes to an offer.",
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "They offered me the job,", "pt": "Eles me ofereceram a vaga," }, { "en": "and I'm going to", "pt": "e eu vou" }, { "en": "accept it tomorrow!", "pt": "aceitar amanhã!" } ] } },
            { "tipo": "fala", "falante": "marcus", "emocao": "feliz", "trechos": [
              { "en": "I knew it!", "pt": "Eu sabia!" }, { "en": "Free coffee for you all week.", "pt": "Café de graça para você a semana toda." } ] }
          ],
          "vocabulario": [
            { "en": "simpler", "pt": "mais simples", "reforco": false },
            { "en": "start date", "pt": "data de início", "reforco": false },
            { "en": "offer", "pt": "proposta", "reforco": false },
            { "en": "accept", "pt": "aceitar", "reforco": false },
            { "en": "if I got", "pt": "se eu conseguisse", "reforco": false },
            { "en": "salary", "pt": "salário", "reforco": false }
          ]
        }
        """;
}
