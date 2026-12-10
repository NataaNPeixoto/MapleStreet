namespace Idioma.Infraestrutura.Dados.HistoriasBase;

/// História escrita à mão para o degrau 3 da Estação ("Atraso": passado simples, will, delayed; até 14 palavras por frase).
public static class HistoriaBaseDaEstacaoAtraso
{
    public const string Titulo = "O trem atrasado";

    public const string Json = """
        {
          "titulo": "The late train",
          "tituloPt": "O trem atrasado",
          "situacao": "o trem está atrasado",
          "passos": [
            { "tipo": "narracao", "texto": "Domingo de manhã. A Lia e o Theo vão de trem ao zoológico. Na plataforma, o painel de horários muda de repente." },
            { "tipo": "fala", "falante": "theo", "emocao": "surpresa", "trechos": [
              { "en": "Lia, look at the sign!", "pt": "Lia, olha o painel!" }, { "en": "Why does it say", "pt": "Por que está escrito" }, { "en": "delayed?", "pt": "atrasado?" } ] },
            { "tipo": "fala", "falante": "lia", "emocao": "confusa", "trechos": [
              { "en": "It means", "pt": "Quer dizer que" }, { "en": "the train is late.", "pt": "o trem está atrasado." }, { "en": "Let's ask Frank.", "pt": "Vamos perguntar ao Frank." } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "triste", "trechos": [
              { "en": "I'm sorry.", "pt": "Sinto muito." }, { "en": "The ten o'clock train is delayed.", "pt": "O trem das dez está atrasado." }, { "en": "There was a problem", "pt": "Houve um problema" }, { "en": "with the tracks.", "pt": "nos trilhos." } ] },
            { "tipo": "compreensao", "termo": "delayed", "pergunta": "Por que o trem das dez está atrasado?",
              "opcoes": ["Houve um problema nos trilhos", "O maquinista acordou tarde", "Está chovendo muito"], "correta": 0 },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "It will arrive", "pt": "Ele vai chegar" }, { "en": "at eleven thirty.", "pt": "às onze e meia." }, { "en": "That's ninety minutes late.", "pt": "São noventa minutos de atraso." } ] },
            { "tipo": "fala", "falante": "theo", "emocao": "triste", "trechos": [
              { "en": "Ninety minutes?", "pt": "Noventa minutos?" }, { "en": "Can we take a bus", "pt": "A gente pode pegar um ônibus" }, { "en": "instead?", "pt": "em vez disso?" } ] },
            { "tipo": "escuta", "termo": "at eleven thirty", "falante": "bilheteiro", "audio": "at eleven thirty",
              "pergunta": "Ouça e escolha a que horas o trem vai chegar", "opcoes": ["at eleven thirteen", "at eleven thirty", "at seven thirty"], "correta": 1 },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "The bus to the zoo", "pt": "O ônibus para o zoológico" }, { "en": "left five minutes ago.", "pt": "saiu há cinco minutos." }, { "en": "The next one leaves at ten.", "pt": "O próximo sai às dez." } ] },
            { "tipo": "suaVez", "termo": "I'll", "pergunta": "O próximo ônibus chega ao zoológico antes do trem. O que a Lia decide?",
              "opcoes": ["Okay, we'll take the bus. I'll call Grace.", "Okay, we took the bus last week.", "Okay, the zoo is closed today."], "correta": 0,
              "falaSeguinte": { "falante": "lia", "emocao": "feliz", "trechos": [
                { "en": "Okay,", "pt": "Tá bom," }, { "en": "we'll take the bus.", "pt": "a gente vai de ônibus." }, { "en": "I'll call Grace.", "pt": "Vou ligar para a Grace." } ] } },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "Yay!", "pt": "Oba!" }, { "en": "Can I sit", "pt": "Posso sentar" }, { "en": "by the window?", "pt": "na janela?" } ] },
            { "tipo": "narracao", "texto": "No ponto de ônibus, a Lia liga para a Grace e conta a mudança de plano." },
            { "tipo": "completar", "termo": "instead", "pergunta": "Ao telefone, a Lia explica a mudança de plano à Grace. Complete a fala dela:",
              "textoAntes": "The train is delayed, so we're taking the bus", "textoDepois": ".", "respostas": ["instead"], "dica": "Em português: \"em vez disso\".",
              "falaSeguinte": { "falante": "lia", "emocao": "neutra", "trechos": [
                { "en": "The train is delayed,", "pt": "O trem está atrasado," }, { "en": "so we're taking the bus", "pt": "então a gente vai pegar o ônibus" }, { "en": "instead.", "pt": "em vez dele." } ] } },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "The bus is here!", "pt": "O ônibus chegou!" }, { "en": "Bye, Frank!", "pt": "Tchau, Frank!" } ] }
          ],
          "vocabulario": [
            { "en": "delayed", "pt": "atrasado", "reforco": false },
            { "en": "at eleven thirty", "pt": "às onze e meia", "reforco": false },
            { "en": "left", "pt": "saiu (passado de leave)", "reforco": false },
            { "en": "the next one", "pt": "o próximo", "reforco": false },
            { "en": "I'll", "pt": "eu vou (decisão na hora: I will)", "reforco": false },
            { "en": "instead", "pt": "em vez disso", "reforco": false }
          ]
        }
        """;

    /// A versão do Noah (ADR 021): os mesmos passos, respostas e título; o falante, o nome, os pronomes em inglês e a
    /// concordância em português do protagonista trocados (as outras personagens continuam como estão).
    public const string JsonDoNoah = """
        {
          "titulo": "The late train",
          "tituloPt": "O trem atrasado",
          "situacao": "o trem está atrasado",
          "passos": [
            { "tipo": "narracao", "texto": "Domingo de manhã. O Noah e o Theo vão de trem ao zoológico. Na plataforma, o painel de horários muda de repente." },
            { "tipo": "fala", "falante": "theo", "emocao": "surpresa", "trechos": [
              { "en": "Noah, look at the sign!", "pt": "Noah, olha o painel!" }, { "en": "Why does it say", "pt": "Por que está escrito" }, { "en": "delayed?", "pt": "atrasado?" } ] },
            { "tipo": "fala", "falante": "noah", "emocao": "confusa", "trechos": [
              { "en": "It means", "pt": "Quer dizer que" }, { "en": "the train is late.", "pt": "o trem está atrasado." }, { "en": "Let's ask Frank.", "pt": "Vamos perguntar ao Frank." } ] },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "triste", "trechos": [
              { "en": "I'm sorry.", "pt": "Sinto muito." }, { "en": "The ten o'clock train is delayed.", "pt": "O trem das dez está atrasado." }, { "en": "There was a problem", "pt": "Houve um problema" }, { "en": "with the tracks.", "pt": "nos trilhos." } ] },
            { "tipo": "compreensao", "termo": "delayed", "pergunta": "Por que o trem das dez está atrasado?",
              "opcoes": ["Houve um problema nos trilhos", "O maquinista acordou tarde", "Está chovendo muito"], "correta": 0 },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "It will arrive", "pt": "Ele vai chegar" }, { "en": "at eleven thirty.", "pt": "às onze e meia." }, { "en": "That's ninety minutes late.", "pt": "São noventa minutos de atraso." } ] },
            { "tipo": "fala", "falante": "theo", "emocao": "triste", "trechos": [
              { "en": "Ninety minutes?", "pt": "Noventa minutos?" }, { "en": "Can we take a bus", "pt": "A gente pode pegar um ônibus" }, { "en": "instead?", "pt": "em vez disso?" } ] },
            { "tipo": "escuta", "termo": "at eleven thirty", "falante": "bilheteiro", "audio": "at eleven thirty",
              "pergunta": "Ouça e escolha a que horas o trem vai chegar", "opcoes": ["at eleven thirteen", "at eleven thirty", "at seven thirty"], "correta": 1 },
            { "tipo": "fala", "falante": "bilheteiro", "emocao": "neutra", "trechos": [
              { "en": "The bus to the zoo", "pt": "O ônibus para o zoológico" }, { "en": "left five minutes ago.", "pt": "saiu há cinco minutos." }, { "en": "The next one leaves at ten.", "pt": "O próximo sai às dez." } ] },
            { "tipo": "suaVez", "termo": "I'll", "pergunta": "O próximo ônibus chega ao zoológico antes do trem. O que o Noah decide?",
              "opcoes": ["Okay, we'll take the bus. I'll call Grace.", "Okay, we took the bus last week.", "Okay, the zoo is closed today."], "correta": 0,
              "falaSeguinte": { "falante": "noah", "emocao": "feliz", "trechos": [
                { "en": "Okay,", "pt": "Tá bom," }, { "en": "we'll take the bus.", "pt": "a gente vai de ônibus." }, { "en": "I'll call Grace.", "pt": "Vou ligar para a Grace." } ] } },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "Yay!", "pt": "Oba!" }, { "en": "Can I sit", "pt": "Posso sentar" }, { "en": "by the window?", "pt": "na janela?" } ] },
            { "tipo": "narracao", "texto": "No ponto de ônibus, o Noah liga para a Grace e conta a mudança de plano." },
            { "tipo": "completar", "termo": "instead", "pergunta": "Ao telefone, o Noah explica a mudança de plano à Grace. Complete a fala dele:",
              "textoAntes": "The train is delayed, so we're taking the bus", "textoDepois": ".", "respostas": ["instead"], "dica": "Em português: \"em vez disso\".",
              "falaSeguinte": { "falante": "noah", "emocao": "neutra", "trechos": [
                { "en": "The train is delayed,", "pt": "O trem está atrasado," }, { "en": "so we're taking the bus", "pt": "então a gente vai pegar o ônibus" }, { "en": "instead.", "pt": "em vez dele." } ] } },
            { "tipo": "fala", "falante": "theo", "emocao": "feliz", "trechos": [
              { "en": "The bus is here!", "pt": "O ônibus chegou!" }, { "en": "Bye, Frank!", "pt": "Tchau, Frank!" } ] }
          ],
          "vocabulario": [
            { "en": "delayed", "pt": "atrasado", "reforco": false },
            { "en": "at eleven thirty", "pt": "às onze e meia", "reforco": false },
            { "en": "left", "pt": "saiu (passado de leave)", "reforco": false },
            { "en": "the next one", "pt": "o próximo", "reforco": false },
            { "en": "I'll", "pt": "eu vou (decisão na hora: I will)", "reforco": false },
            { "en": "instead", "pt": "em vez disso", "reforco": false }
          ]
        }
        """;
}
