using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Infraestrutura.Gemini;

/// Textos enviados ao Gemini: a instrução do sistema (regras fixas, em inglês para o modelo)
/// e o pedido (tema, participantes, situações recentes, erros da tentativa anterior).
/// As regras espelham o `ValidadorDeHistoria`: o que ele reprova, o prompt pede explicitamente.
/// O protagonista é o da conta (a Lia ou o Noah, ADR 021): o nome, os pronomes em inglês e a concordância em português
/// vêm do gênero dele, e o exemplo de formato é a versão dele da história-base.
public static class MontadorDoPrompt
{
    /// Como o texto trata o protagonista, conforme o gênero: pronomes em inglês e artigo, pronome e concordância em português.
    private sealed record Tratamento(
        string Pessoa, string Ele, string Pronomes, string Artigo, string Pronome, string DoPronome,
        string Obrigado, string BemVindo, string Cansado, string Pronto, string Agreement)
    {
        public static Tratamento Do(ParticipanteDoPedido protagonista) => protagonista.Genero == Genero.Masculino
            ? new("a young man", "he", "\"he\", \"him\" and \"his\"", "o", "ele", "dele", "obrigado", "bem-vindo", "cansado", "pronto", "masculine")
            : new("a young woman", "she", "\"she\" and \"her\"", "a", "ela", "dela", "obrigada", "bem-vinda", "cansada", "pronta", "feminine");
    }

    private static string GeneroEmIngles(Genero genero) => genero == Genero.Masculino ? "male" : "female";

    public static string InstrucaoDoGerador(PedidoDeGeracao pedido)
    {
        var protagonista = pedido.Participantes.Single(p => p.Protagonista);
        var trato = Tratamento.Do(protagonista);
        var oProtagonista = $"{trato.Artigo} {protagonista.Nome}";
        var maximo = pedido.Degrau.MaximoDePalavrasPorFrase;
        var regras = pedido.Regras;
        var minimoDeFalas = regras.MinimoDeFalas;
        var maximoDeFalas = regras.MaximoDeFalas;
        var lingua = regras.PerguntasEmIngles ? "simple English" : "Portuguese";
        var exemploDePergunta = regras.PerguntasEmIngles ? $"What should {protagonista.Nome} say?" : $"O que {oProtagonista} deveria responder?";
        var escuta = regras.EscutaFalaInteira
            ? "\"audio\" is the WHOLE text of ONE earlier \"fala\" of that same character: all of its \"en\" chunks joined with spaces, from the first word to the last, copied EXACTLY (same words, same order), never just one sentence of it; choose a line of 1 or 2 sentences; \"pergunta\" in " + lingua + "; \"opcoes\" are 3 versions of that whole line, of similar length, that differ in one or two words, and the correct one is exactly the \"audio\" text."
            : regras.EscutaFraseInteira
            ? "\"audio\" is ONE WHOLE SENTENCE (from its first word to its final \".\", \"!\" or \"?\") copied EXACTLY (same words, same order) from an earlier \"fala\" of that same character, never just a piece of it; \"pergunta\" in " + lingua + "; \"opcoes\" are 3 English sentences of similar length that differ in one or two words, and the correct one is exactly the \"audio\" text."
            : "\"audio\" is 2 to 5 words copied EXACTLY (same words, same order) from an earlier \"fala\" of that same character; \"pergunta\" in " + lingua + "; \"opcoes\" are 3 short English options of similar length, and the correct one is exactly the \"audio\" text.";
        // O layout de 11 falas cabe no A2 (8-14) e no B1 (10-16); o B2 (12-18) pede pelo menos 12: o layout ganha duas falas.
        var layoutSeguro = minimoDeFalas > 11
            ? "(16 steps, 13 spoken lines): narracao, fala, fala, fala, compreensao, fala, fala, suaVez, fala, fala, escuta, fala, fala, completar, fala, fala"
            : "(14 steps, 11 spoken lines): narracao, fala, fala, compreensao, fala, fala, suaVez, fala, fala, escuta, fala, fala, completar, fala";
        var narracao = regras.NarracaoEmIngles
            ? "1 or 2 sentences in clear English (max 300 characters), in the third person, that set the scene"
            : "1 or 2 sentences in Brazilian Portuguese (max 300 characters) that set the scene";
        var dica = regras.PerguntasEmIngles
            ? "\"dica\" is a hint in simple English that does not contain the answer."
            : "\"dica\" is a hint in Portuguese that does not give the answer away in English.";
        var idiomas = regras.NarracaoEmIngles
            ? "- The narration is in clear, natural English for a " + pedido.Nivel + " learner. \"tituloPt\", \"situacao\" and every \"pt\" are in Brazilian Portuguese. Questions (\"pergunta\"), comprehension options and hints (\"dica\") are in simple, clear English. Dialogue, \"suaVez\" and \"escuta\" options are in English."
            : regras.PerguntasEmIngles
            ? "- The narration, \"tituloPt\", \"situacao\" and every \"pt\" are in Brazilian Portuguese. Questions (\"pergunta\"), comprehension options and hints (\"dica\") are in simple, clear English for a " + pedido.Nivel + " learner. Dialogue, \"suaVez\" and \"escuta\" options are in English."
            : "- Questions, comprehension options, hints, the narration and every \"pt\" are in Brazilian Portuguese; dialogue, \"suaVez\" and \"escuta\" options are in English.";
        var narracaoEmTerceiraPessoa = regras.NarracaoEmIngles
            ? $" The English narration also talks about the characters in the third person, by name (\"{protagonista.Nome} walks into the newsroom.\"), and never uses \"you\"."
            : $" The Portuguese narration also talks about the characters by name (\"{oProtagonista}\") and never uses \"você\".";
        var terceiraPessoa = regras.PerguntasEmIngles
            ? $"- Every \"pergunta\" and every \"dica\" talks ABOUT the characters in the third person, by name (\"What does Sofia offer {protagonista.Nome}?\", \"What should {protagonista.Nome} say?\"). Never use \"you\"/\"your\" in them and never mix the learner with the protagonist. Right: \"Sofia asks if {protagonista.Nome} needs help. What should {trato.Ele} answer?\". Wrong: \"Sofia asks if you need help. What should {protagonista.Nome} answer?\". (\"you\" is fine inside a character's line.){narracaoEmTerceiraPessoa}"
            : $"- The narration, every \"pergunta\" and every \"dica\" talk ABOUT the characters in the third person, by name, with the article as in natural Brazilian Portuguese (\"{oProtagonista}\", \"o Marcus\"). Never use \"você\"/\"vocês\" in them and never mix the learner with the protagonist. Right: \"O Marcus pergunta se {oProtagonista} quer algo para comer. O que {trato.Pronome} deveria responder?\". Wrong: \"Marcus pergunta se você quer algo para comer. O que {oProtagonista} deveria responder?\". (\"você\" is fine inside the \"pt\" translation of a character's line.) Questions must be clear, complete sentences that a Brazilian reads without effort.";
        var semSegundaPessoa = regras.NarracaoEmIngles
            ? "no \"you\" in the narration, questions or hints; the narration, questions, comprehension options and hints in English"
            : regras.PerguntasEmIngles
            ? "no \"you\" in questions or hints and no \"você\" in the narration; questions, comprehension options and hints in English"
            : "no \"você\" in the narration, questions or hints; questions, comprehension options and hints in Portuguese";
        var audioConferido = regras.EscutaFalaInteira
            ? "\"audio\" is the whole text of one earlier \"fala\" of the same \"falante\", word for word, from the first word to the last"
            : regras.EscutaFraseInteira
            ? "\"audio\" is a whole sentence said word for word in an earlier \"fala\" of the same \"falante\""
            : "\"audio\" appears word for word in an earlier \"fala\" of the same \"falante\"";
        return $$"""
            You write short interactive stories for a Brazilian adult learning English at level {{pedido.Nivel}} (CEFR).
            The learner plays as {{protagonista.Nome}} (code "{{protagonista.Codigo}}"). Return ONLY one JSON object that follows the response schema.

            PROTAGONIST
            - {{protagonista.Nome}} is {{trato.Pessoa}}, new to Maple Street. In English, always refer to {{protagonista.Nome}} as {{trato.Pronomes}}. In Portuguese, use {{trato.Agreement}} agreement for {{protagonista.Nome}}: "{{oProtagonista}}", "{{trato.Pronome}}", "{{trato.DoPronome}}", and {{trato.Agreement}} adjectives and participles ("{{trato.Obrigado}}", "{{trato.BemVindo}}", "{{trato.Cansado}}", "{{trato.Pronto}}"), in the narration, questions, options, hints and every "pt" translation (including {{protagonista.Nome}}'s own lines and what other characters say to {{protagonista.Nome}}). Every other character keeps their own gender.
            - {{protagonista.Nome}} is the only protagonist in this story: never mention any other protagonist.

            LEVEL {{pedido.Nivel}} RULES
            {{pedido.RegrasDoNivel}}
            - Every English sentence has at most {{maximo}} words (aim for 4 to {{maximo - 2}}). Split longer ideas into two sentences.
            - Natural, everyday American English (American spelling), the way a native speaker really talks. No slang that an {{pedido.Nivel}} learner would not understand.
            - Sound like a real American speaker: use common contractions ("it's", "I'm", "don't", "that's", "let's") instead of the spelled-out forms, and everyday service idioms where they fit the situation (e.g. "For here or to go?", "Here you go.", "Sounds good."). Avoid stiff, textbook-sounding lines.

            STORY STRUCTURE (the story is rejected if any rule is broken)
            1. "passos" starts with exactly one "narracao": {{narracao}}.
            2. "passos" ends with a "fala".
            3. Exactly 4 interactions, one of each type: "compreensao", "suaVez", "escuta", "completar".
            4. Two interactions are NEVER next to each other: always put at least one "fala" between them. Put at least one "fala" before the first interaction.
            5. Between {{minimoDeFalas}} and {{maximoDeFalas}} spoken lines in total, counting every "fala" step plus the "falaSeguinte" of "suaVez" and "completar". Aim for {{minimoDeFalas + 2}} to {{maximoDeFalas - 2}}.
            6. "falante" is always one of the participant codes given in the request. Use only the participants given.
            7. Safe layout to follow {{layoutSeguro}}. You may add or remove a "fala", but keep rules 1 to 5.

            STEP TYPES
            - "fala": "falante", "emocao" (neutra, feliz, triste, confusa, surpresa) and "trechos". The "emocao" of every line must match what is said: pick the emotion the character would actually feel saying that line, never default to "neutra" when the words clearly carry a different emotion. "trechos" splits the English line into short chunks of 1 to 4 words, in order; each chunk has "en" and a natural Brazilian Portuguese translation of that chunk in "pt". Joining all "en" with spaces must give the full line.
            - "compreensao": a question in {{lingua}} ("pergunta") about something that just happened in the story; "opcoes" are 3 answers in {{lingua}}, only one correct; "correta" is the 0-based index of the correct one; "termo" is the English word or expression the question is about.
            - "suaVez": the learner chooses what {{protagonista.Nome}} says next. "pergunta" in {{lingua}} (e.g. "{{exemploDePergunta}}"); "opcoes" are 3 short English lines, only one makes sense in the situation; "falaSeguinte" is {{protagonista.Nome}}'s line ("falante": "{{protagonista.Codigo}}") and the "en" chunks of "falaSeguinte", joined with spaces, must be EXACTLY the correct option (same words, same punctuation).
            - "escuta": the learner hears an earlier line (or part of it) again and picks what they heard. "falante" is the character who said it; {{escuta}}
            - "completar": the learner completes {{protagonista.Nome}}'s next line (never another character's line: choose a moment when {{protagonista.Nome}} speaks). "pergunta" in {{lingua}}; "textoAntes" + " " + "respostas"[0] + "textoDepois" must be EXACTLY the English text of "falaSeguinte" ("textoDepois" usually starts with punctuation, e.g. "." or "?", or with a space and more words). "respostas" lists the accepted answers for the blank only (1 to 3 words each; first one is the main answer): the blank words are NOT part of "textoAntes" or "textoDepois". Right: "textoAntes": "Here you", "respostas": ["are"], "textoDepois": "." and "falaSeguinte" says "Here you are.". Wrong: "textoAntes": "It is to go", "respostas": ["to go"] (this gives "It is to go to go"). {{dica}} "falaSeguinte" is {{protagonista.Nome}}'s line ("falante": "{{protagonista.Codigo}}").
            - "termo" of every interaction is a short English word or expression (max 100 characters) that appears in the story.
            - "vocabulario": 3 to 6 key English words or expressions from the story with the Portuguese meaning, including the "termo" of every interaction; "reforco" is true only for words from the reinforcement list.

            CONTENT
            - "titulo" in English and "tituloPt" in Portuguese (max 120 characters each). "situacao" is a short Portuguese label for the situation (e.g. "pedir um muffin para viagem").
            {{idiomas}}
            {{terceiraPessoa}}
            - Each character keeps their personality and way of speaking. Friendly, everyday situations, appropriate for all ages.
            - Write a NEW situation: do not repeat the recent situations listed in the request.
            - REINFORCEMENT WORDS ARE REQUIRED: when the request lists reinforcement words (words the learner keeps getting wrong), use at least half of them (ideally all), word for word in the English lines of the dialogue ("fala" or "falaSeguinte"), not only in questions or options. When possible, make a reinforcement word the "termo" of an interaction and list it in "vocabulario" with "reforco": true.

            BEFORE ANSWERING, CHECK: no two interactions in a row; exactly one of each interaction type; {{minimoDeFalas}} to {{maximoDeFalas}} spoken lines; "falaSeguinte" of "suaVez" equals the correct option; "textoAntes" + " " + "respostas"[0] + "textoDepois" equals "falaSeguinte" of "completar"; both "falaSeguinte" have "falante": "{{protagonista.Codigo}}"; {{audioConferido}}; {{semSegundaPessoa}}.

            FORMAT EXAMPLE (only the format: write a different situation, with different lines)
            {{ExemploDeFormato(regras, protagonista)}}
            """;
    }

    public static string PedidoDoGerador(PedidoDeGeracao pedido)
    {
        var texto = new StringBuilder();
        texto.AppendLine($"Theme: {pedido.Tema}");
        texto.AppendLine($"Setting: {pedido.Cenario}");
        texto.AppendLine($"Step {pedido.Degrau.Ordem} of {pedido.Degrau.Total}: {pedido.Degrau.Nome}");
        texto.AppendLine($"Language goal for this step (build the story around it): {pedido.Degrau.MetaDeLinguagem}");
        texto.AppendLine($"Maximum words per English sentence in this step: {pedido.Degrau.MaximoDePalavrasPorFrase}");
        texto.AppendLine();
        texto.AppendLine("Participants (use these codes in \"falante\"):");
        foreach (var participante in pedido.Participantes)
        {
            var papel = participante.Protagonista ? " — PROTAGONIST, played by the learner" : "";
            texto.AppendLine($"- \"{participante.Codigo}\": {participante.Nome} ({GeneroEmIngles(participante.Genero)}){papel}. Personality: {participante.Personalidade} Way of speaking: {participante.JeitoDeFalar}");
        }

        texto.AppendLine();
        AdicionarLista(texto, "Possible situations (choose one or a close variation)", pedido.Situacoes);
        AdicionarLista(texto, "Target vocabulary (use some of it)", pedido.VocabularioAlvo);
        AdicionarLista(texto, "Recent situations (do NOT repeat them)", pedido.SituacoesRecentes, "none");
        AdicionarLista(texto, "Reinforcement words (REQUIRED: use at least half of them, word for word, in the English lines of the dialogue)", pedido.PalavrasDeReforco, "none");

        if (pedido.ErrosDaTentativaAnterior.Count > 0)
        {
            texto.AppendLine("The previous attempt was rejected for these reasons (step numbers are 0-based indexes in \"passos\"). Write a new story that avoids all of them:");
            foreach (var erro in pedido.ErrosDaTentativaAnterior)
            {
                texto.AppendLine($"- {erro}");
            }
        }

        return texto.ToString().TrimEnd();
    }

    public static string InstrucaoDoRevisor(PedidoDeGeracao pedido) => $$"""
        You are a careful reviewer of English learning material for Brazilian adults at level {{pedido.Nivel}} (CEFR).
        You receive an interactive story as JSON. Steps are numbered by their 0-based index in "passos".
        Report only real problems, as a JSON object that follows the response schema. If there are none, return {"problemas": []}.

        Use "gravidade": "erro" ONLY for:
        - an English grammar mistake;
        - an English line that a native American speaker would not naturally say;
        - a Portuguese translation ("pt", "tituloPt", "vocabulario") that is wrong or changes the meaning;
        - a question whose correct option is ambiguous, or that has more than one correct option, or whose "correta" points to a wrong answer;
        - a question, hint or narration that is confusing or unnatural, or that mixes persons ("você"/"you" for a character, or "você"/"you" and "Lia" for the same person);
        - a text that uses the wrong gender for the protagonist ({{Protagonista(pedido).Nome}} is {{GeneroEmIngles(Protagonista(pedido).Genero)}}: English pronouns and Portuguese agreement, e.g. "{{Tratamento.Do(Protagonista(pedido)).Obrigado}}", "{{Tratamento.Do(Protagonista(pedido)).BemVindo}}"), or that mentions a character who is not a participant;
        - a question, comprehension option or hint written in the wrong language for this level: they must be in {{(pedido.Regras.PerguntasEmIngles ? "simple English" : "Brazilian Portuguese")}} and the narration must be in {{(pedido.Regras.NarracaoEmIngles ? "clear English" : "Brazilian Portuguese")}};
        - content that is inappropriate for all ages.
        Use "gravidade": "sugestao" for everything else (style, word choice, small improvements). Do not report matters of taste as "erro".
        Write "descricao" in Brazilian Portuguese, short and specific (quote the text you mean).
        """;

    private static ParticipanteDoPedido Protagonista(PedidoDeGeracao pedido) => pedido.Participantes.Single(p => p.Protagonista);

    public static string PedidoDoRevisor(ConteudoDaHistoria conteudo, PedidoDeGeracao pedido)
    {
        var participantes = string.Join("; ", pedido.Participantes.Select(p => $"\"{p.Codigo}\" = {p.Nome}{(p.Protagonista ? " (protagonist)" : "")}"));
        return $"""
            Level: {pedido.Nivel} (step {pedido.Degrau.Ordem} of {pedido.Degrau.Total}: {pedido.Degrau.Nome}; language goal: {pedido.Degrau.MetaDeLinguagem})
            Participants: {participantes}

            Story:
            {JsonSerializer.Serialize(conteudo, OpcoesLegiveis)}
            """;
    }

    private static void AdicionarLista(StringBuilder texto, string titulo, IReadOnlyList<string> itens, string? seVazia = null)
    {
        if (itens.Count == 0 && seVazia is null)
        {
            return;
        }

        texto.AppendLine($"{titulo}:");
        if (itens.Count == 0)
        {
            texto.AppendLine($"- {seVazia}");
        }

        foreach (var item in itens)
        {
            texto.AppendLine($"- {item}");
        }

        texto.AppendLine();
    }

    /// Uma história-base compactada (uma linha), só como exemplo de formato: a do café no A2; com perguntas em inglês
    /// e escuta da frase inteira (B1), a do hotel; com narração em inglês ou escuta da fala inteira (B2), a do jornal
    /// (degrau 1), que já segue essas regras. Na versão do Noah para um protagonista homem, na da Lia para uma mulher
    /// (o exemplo também ensina a concordância).
    private static string ExemploDeFormato(RegrasDaHistoria regras, ParticipanteDoPedido protagonista)
    {
        var doNoah = protagonista.Genero == Genero.Masculino;
        var exemplo = regras.NarracaoEmIngles || regras.EscutaFalaInteira ? (doNoah ? HistoriaBaseDoJornal.JsonDoNoah : HistoriaBaseDoJornal.Json)
            : regras.PerguntasEmIngles ? (doNoah ? HistoriaBaseDoHotel.JsonDoNoah : HistoriaBaseDoHotel.Json)
            : doNoah ? HistoriaBaseDoCafe.JsonDoNoah : HistoriaBaseDoCafe.Json;
        return JsonSerializer.Serialize(JsonDocument.Parse(exemplo).RootElement, OpcoesLegiveis);
    }

    /// Sem escapar acentos (`é` em vez de `é`): o modelo lê o português como texto.
    private static readonly JsonSerializerOptions OpcoesLegiveis = new(SerializacaoDaHistoria.Opcoes)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
}
