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
        []);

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
