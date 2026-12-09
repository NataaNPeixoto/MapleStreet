using Idioma.Aplicacao.Geracao;
using Idioma.Dominio.Entidades;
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
            new("lia", "Lia", "Curiosa e animada.", "Frases curtas e entusiasmadas.", true, Genero.Feminino),
            new("marcus", "Marcus", "Caloroso e fofoqueiro.", "Chama os clientes pelo nome.", false, Genero.Masculino),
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

    /// O mesmo pedido para o Noah (ADR 021): o protagonista é um homem.
    public static readonly PedidoDeGeracao PedidoDoNoah = Pedido with
    {
        Participantes =
        [
            new("noah", "Noah", "Curioso e animado.", "Frases curtas e entusiasmadas.", true, Genero.Masculino),
            new("marcus", "Marcus", "Caloroso e fofoqueiro.", "Chama os clientes pelo nome.", false, Genero.Masculino),
        ],
    };

    [Fact]
    public void Com_o_Noah_pede_pronomes_e_concordancia_no_masculino_e_usa_a_versao_dele_do_exemplo()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(PedidoDoNoah);

        Assert.Contains("The learner plays as Noah (code \"noah\")", instrucao);
        Assert.Contains("Noah is a young man", instrucao);
        Assert.Contains("\"he\", \"him\" and \"his\"", instrucao);
        Assert.Contains("\"o Noah\", \"ele\", \"dele\"", instrucao);
        Assert.Contains("\"obrigado\", \"bem-vindo\", \"cansado\", \"pronto\"", instrucao);
        Assert.Contains("O que o Noah deveria responder?", instrucao);
        Assert.Contains("O Marcus pergunta se o Noah quer algo para comer. O que ele deveria responder?", instrucao);
        Assert.Contains("\"falante\":\"noah\"", instrucao.Replace(" ", ""));
        Assert.Contains("Eu sou o Noah.", instrucao);
        Assert.DoesNotContain("Lia", instrucao);
        Assert.DoesNotContain("\"lia\"", instrucao);
    }

    [Fact]
    public void Com_a_Lia_pede_pronomes_e_concordancia_no_feminino()
    {
        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(Pedido);

        Assert.Contains("Lia is a young woman", instrucao);
        Assert.Contains("\"she\" and \"her\"", instrucao);
        Assert.Contains("\"a Lia\", \"ela\", \"dela\"", instrucao);
        Assert.Contains("\"obrigada\", \"bem-vinda\", \"cansada\", \"pronta\"", instrucao);
        Assert.Contains("O que a Lia deveria responder?", instrucao);
        Assert.DoesNotContain("Noah", instrucao);
    }

    [Fact]
    public void O_pedido_diz_o_genero_de_cada_participante()
    {
        var texto = MontadorDoPrompt.PedidoDoGerador(PedidoDoNoah);

        Assert.Contains("\"noah\": Noah (male) — PROTAGONIST, played by the learner.", texto);
        Assert.Contains("\"marcus\": Marcus (male).", texto);
        Assert.Contains("\"lia\": Lia (female) — PROTAGONIST", MontadorDoPrompt.PedidoDoGerador(Pedido));
    }

    [Fact]
    public void O_revisor_confere_o_genero_do_protagonista()
    {
        Assert.Contains("Noah is male", MontadorDoPrompt.InstrucaoDoRevisor(PedidoDoNoah));
        Assert.Contains("Lia is female", MontadorDoPrompt.InstrucaoDoRevisor(Pedido));
    }

    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    public void Com_o_Noah_o_exemplo_do_B1_e_do_B2_tambem_e_a_versao_dele(bool narracaoEmIngles, bool perguntasEmIngles, bool falaInteira)
    {
        var pedido = PedidoDoNoah with
        {
            Regras = new RegrasDaHistoria(perguntasEmIngles, true, 12, 18, EscutaFalaInteira: falaInteira, NarracaoEmIngles: narracaoEmIngles),
        };

        var instrucao = MontadorDoPrompt.InstrucaoDoGerador(pedido);

        Assert.Contains("Noah", instrucao);
        Assert.DoesNotContain("Lia", instrucao);
    }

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
        Assert.Contains("\"lia\": Lia (female) — PROTAGONIST", texto);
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
