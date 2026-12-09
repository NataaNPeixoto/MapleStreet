using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Idioma.Infraestrutura.Gemini;

namespace Idioma.Testes.Infraestrutura;

public class MontadorDoPromptTestes
{
    public static readonly PedidoDeGeracao Pedido = new(
        "A2",
        "Tempos verbais: presente simples.",
        "Café",
        "Maple Café, o café da esquina.",
        new DegrauDoPedido(2, 3, "Escolher", "Pedir recomendação; comparativos.", 12),
        ["pedir no balcão", "pagar e receber o troco"],
        ["coffee", "muffin"],
        [
            new("lia", "Lia", "Curiosa e animada.", "Frases curtas e entusiasmadas.", true),
            new("marcus", "Marcus", "Caloroso e fofoqueiro.", "Chama os clientes pelo nome.", false),
        ],
        ["perguntar uma recomendação"],
        [],
        [],
        RegrasDaHistoria.A2);

    /// O mesmo pedido com as regras do B1 (perguntas em inglês, escuta da frase inteira, 10 a 16 falas).
    public static readonly PedidoDeGeracao PedidoDoB1 = Pedido with
    {
        Nivel = "B1",
        Regras = new RegrasDaHistoria(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 10, MaximoDeFalas: 16),
    };

    /// O mesmo pedido com as regras do B2 (narração em inglês, escuta da fala inteira, 12 a 18 falas).
    public static readonly PedidoDeGeracao PedidoDoB2 = Pedido with
    {
        Nivel = "B2",
        Regras = new RegrasDaHistoria(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 12, MaximoDeFalas: 18,
            EscutaFalaInteira: true, NarracaoEmIngles: true),
    };

    [Fact]
    public void No_B2_pede_narracao_em_ingles_escuta_da_fala_inteira_e_12_a_18_falas_com_o_exemplo_do_jornal()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(PedidoDoB2);

        Assert.Contains("level B2", instrucao);
        Assert.Contains("1 or 2 sentences in clear English", instrucao);
        Assert.Contains("The narration is in clear, natural English", instrucao);
        Assert.Contains("the WHOLE text of ONE earlier \"fala\"", instrucao);
        Assert.Contains("Between 12 and 18 spoken lines", instrucao);
        Assert.Contains("(16 steps, 13 spoken lines)", instrucao);
        Assert.Contains("a question in simple English (\"pergunta\")", instrucao);
        Assert.Contains("no \"you\" in the narration", instrucao);
        Assert.Contains(HistoriaBaseDoJornal.Titulo, instrucao);
        Assert.DoesNotContain("ONE WHOLE SENTENCE", instrucao);
        Assert.DoesNotContain("in Brazilian Portuguese (max 300 characters)", instrucao);
        Assert.DoesNotContain(HistoriaBaseDoHotel.Titulo, instrucao);
    }

    [Fact]
    public void No_B2_o_revisor_confere_a_narracao_em_ingles()
    {
        Assert.Contains("the narration must be in clear English", MontadorDoPrompt.InstrucaoDoRevisor(PedidoDoB2));
        Assert.Contains("the narration must be in Brazilian Portuguese", MontadorDoPrompt.InstrucaoDoRevisor(PedidoDoB1));
    }

    [Fact]
    public void No_A2_e_no_B1_a_narracao_continua_em_portugues()
    {
        Assert.Contains("1 or 2 sentences in Brazilian Portuguese (max 300 characters)", MontadorDoPrompt.InstrucaoDoGerador(Pedido));
        Assert.Contains("1 or 2 sentences in Brazilian Portuguese (max 300 characters)", MontadorDoPrompt.InstrucaoDoGerador(PedidoDoB1));
        Assert.Contains("(14 steps, 11 spoken lines)", MontadorDoPrompt.InstrucaoDoGerador(PedidoDoB1));
    }

    [Fact]
    public void No_A2_pede_perguntas_em_portugues_escuta_de_um_trecho_e_8_a_14_falas()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(Pedido);

        Assert.Contains("a question in Portuguese (\"pergunta\")", instrucao);
        Assert.Contains("2 to 5 words copied EXACTLY", instrucao);
        Assert.Contains("never use \"você\"/\"vocês\"", instrucao.Replace("Never", "never"));
        Assert.Contains("8 to 14 spoken lines", instrucao);
    }

    [Fact]
    public void No_B1_pede_perguntas_em_ingles_sem_you_escuta_da_frase_inteira_e_10_a_16_falas_com_o_exemplo_do_hotel()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(PedidoDoB1);

        Assert.Contains("level B1", instrucao);
        Assert.Contains("a question in simple English (\"pergunta\")", instrucao);
        Assert.Contains("\"opcoes\" are 3 answers in simple English", instrucao);
        Assert.Contains("ONE WHOLE SENTENCE", instrucao);
        Assert.Contains("Never use \"you\"/\"your\"", instrucao);
        Assert.Contains("Between 10 and 16 spoken lines", instrucao);
        Assert.Contains("10 to 16 spoken lines", instrucao);
        Assert.Contains("hint in simple English", instrucao);
        Assert.Contains(HistoriaBaseDoHotel.Titulo, instrucao);
        Assert.DoesNotContain("2 to 5 words copied EXACTLY", instrucao);
    }

    [Fact]
    public void No_B1_o_revisor_confere_que_as_perguntas_estao_em_ingles()
    {
        Assert.Contains("must be in simple English", MontadorDoPrompt.InstrucaoDoRevisor(PedidoDoB1));
        Assert.Contains("must be in Brazilian Portuguese", MontadorDoPrompt.InstrucaoDoRevisor(Pedido));
    }

    [Fact]
    public void Instrucao_do_gerador_traz_o_nivel_as_regras_e_o_exemplo_de_formato()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(Pedido);

        Assert.Contains("level A2", instrucao);
        Assert.Contains("Tempos verbais: presente simples.", instrucao);
        Assert.Contains("at most 12 words (aim for 4 to 10)", instrucao);
        Assert.Contains("Exactly 4 interactions", instrucao);
        Assert.Contains("NEVER next to each other", instrucao);
        Assert.Contains("Between 8 and 14 spoken lines", instrucao);
        Assert.Contains("starts with exactly one \"narracao\"", instrucao);
        Assert.Contains("EXACTLY the correct option", instrucao);
        Assert.Contains("copied EXACTLY", instrucao);
        Assert.Contains("The learner plays as Lia (code \"lia\")", instrucao);
        Assert.Contains("American", instrucao);
        Assert.Contains("contractions", instrucao);
        Assert.Contains("\"it's\"", instrucao);
        Assert.Contains("For here or to go?", instrucao);
        Assert.Contains("\"emocao\" of every line must match what is said", instrucao);
        // Exemplo de formato com os acentos legíveis (sem escapes é).
        Assert.Contains(HistoriaBaseDoCafe.Titulo, instrucao);
    }

    [Fact]
    public void Pedido_do_gerador_traz_tema_participantes_situacoes_e_recentes()
    {
        var texto = MontadorDoPrompt.PedidoDoGerador(Pedido).ReplaceLineEndings("\n");

        Assert.Contains("Theme: Café", texto);
        Assert.Contains("Setting: Maple Café, o café da esquina.", texto);
        Assert.Contains("Step 2 of 3: Escolher\n", texto);
        Assert.Contains("Language goal for this step (build the story around it): Pedir recomendação; comparativos.", texto);
        Assert.Contains("Maximum words per English sentence in this step: 12", texto);
        Assert.Contains("\"lia\": Lia — PROTAGONIST", texto);
        Assert.Contains("Personality: Caloroso e fofoqueiro.", texto);
        Assert.Contains("Way of speaking: Chama os clientes pelo nome.", texto);
        Assert.Contains("- pedir no balcão", texto);
        Assert.Contains("- muffin", texto);
        Assert.Contains("Recent situations (do NOT repeat them):\n- perguntar uma recomendação", texto);
        Assert.DoesNotContain("previous attempt", texto);
    }

    [Fact]
    public void Pedido_do_gerador_traz_os_erros_da_tentativa_anterior_e_o_reforco()
    {
        var texto = MontadorDoPrompt.PedidoDoGerador(Pedido with
        {
            PalavrasDeReforco = ["receipt"],
            ErrosDaTentativaAnterior = ["Passo 3: interações seguidas.", "Falas: a história tem 6 falas."],
        });

        Assert.Contains("The previous attempt was rejected", texto);
        Assert.Contains("- Passo 3: interações seguidas.", texto);
        Assert.Contains("- Falas: a história tem 6 falas.", texto);
        Assert.Contains("Reinforcement words (REQUIRED", texto);
        Assert.Contains("- receipt", texto);
    }

    [Fact]
    public void Instrucao_do_gerador_diz_que_o_reforco_e_obrigatorio_nas_falas_em_ingles()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(Pedido);

        Assert.Contains("REINFORCEMENT WORDS ARE REQUIRED", instrucao);
        Assert.Contains("word for word in the English lines", instrucao);
        Assert.Contains("\"termo\" of an interaction", instrucao);
    }

    [Fact]
    public void Revisor_recebe_a_gravidade_e_a_historia_legivel()
    {
        var conteudo = SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json);

        var instrucao = MontadorDoPrompt.InstrucaoDoRevisor(Pedido);
        var pedido = MontadorDoPrompt.PedidoDoRevisor(conteudo, Pedido);

        Assert.Contains("\"gravidade\": \"erro\" ONLY", instrucao);
        Assert.Contains("\"sugestao\"", instrucao);
        Assert.Contains("Level: A2 (step 2 of 3: Escolher; language goal: Pedir recomendação; comparativos.)", pedido);
        Assert.Contains("\"lia\" = Lia (protagonist)", pedido);
        Assert.Contains(HistoriaBaseDoCafe.Titulo, pedido);
    }
}
