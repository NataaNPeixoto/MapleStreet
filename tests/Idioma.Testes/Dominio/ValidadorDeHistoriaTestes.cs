using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Dominio;

public class ValidadorDeHistoriaTestes
{
    // Na história-base do café: 4 compreensão, 6 sua vez, 8 escuta, 11 completar.
    private const int Compreensao = 4;
    private const int SuaVez = 6;
    private const int Escuta = 8;
    private const int Completar = 11;

    private static readonly ConteudoDaHistoria Base = SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json);

    private static readonly ContextoDaValidacao Contexto = new(["lia", "marcus"], "lia", []);

    private static IReadOnlyList<string> Validar(ConteudoDaHistoria conteudo, ContextoDaValidacao? contexto = null)
        => ValidadorDeHistoria.Validar(conteudo, contexto ?? Contexto);

    private static ConteudoDaHistoria Trocar(int indice, Passo passo)
    {
        var passos = Base.Passos.ToList();
        passos[indice] = passo;
        return Base with { Passos = passos };
    }

    private static ConteudoDaHistoria Remover(params int[] indices)
        => Base with { Passos = Base.Passos.Where((_, indice) => !indices.Contains(indice)).ToList() };

    private static T Passo<T>(int indice) where T : Passo => (T)Base.Passos[indice];

    private static void AssertCitaOPasso(IReadOnlyList<string> erros, int indice)
        => Assert.Contains(erros, erro => erro.StartsWith($"Passo {indice}:"));

    [Fact]
    public void Historia_base_do_cafe_passa_sem_erros()
    {
        Assert.Empty(Validar(Base));
    }

    [Fact]
    public void Regra_1_titulos_e_situacao_preenchidos()
    {
        var erros = Validar(Base with { Titulo = " ", TituloPt = new string('a', 121), Situacao = "" });

        Assert.Equal(3, erros.Count);
        Assert.Contains(erros, e => e.Contains("titulo "));
        Assert.Contains(erros, e => e.Contains("tituloPt"));
        Assert.Contains(erros, e => e.Contains("situacao"));
    }

    [Fact]
    public void Regra_2_comeca_com_narracao()
    {
        var erros = Validar(Remover(0));

        AssertCitaOPasso(erros, 0);
        Assert.Contains(erros, e => e.Contains("narracao"));
    }

    [Fact]
    public void Regra_2_termina_com_fala()
    {
        var erros = Validar(Remover(12));

        AssertCitaOPasso(erros, 11);
        Assert.Contains(erros, e => e.Contains("terminar"));
    }

    [Fact]
    public void Regra_2_nunca_duas_interacoes_seguidas()
    {
        // Sem a fala do passo 5, a compreensão (4) e a sua vez (agora 5) ficam coladas.
        var erros = Validar(Remover(5));

        AssertCitaOPasso(erros, 5);
        Assert.Contains(erros, e => e.Contains("seguidas"));
    }

    [Fact]
    public void Regra_3_uma_interacao_de_cada_tipo()
    {
        var erros = Validar(Trocar(Compreensao, new PassoDeEscuta("neighborhood", "marcus", "the neighborhood", "Ouça", ["the neighborhood", "the street"], 0)));

        Assert.Contains(erros, e => e.Contains("compreensao") && e.Contains("0"));
        Assert.Contains(erros, e => e.Contains("escuta") && e.Contains("2"));
    }

    [Fact]
    public void Regra_3_exatamente_quatro_interacoes()
    {
        var erros = Validar(Remover(Completar));

        Assert.Contains(erros, e => e.Contains("4 interações") && e.Contains("3"));
    }

    [Fact]
    public void Regra_4_falas_entre_8_e_14()
    {
        // Base: 8 falas + 2 falas seguintes = 10.
        var poucas = Validar(Remover(2, 3, 9));
        Assert.Contains(poucas, e => e.Contains("7 falas"));

        var passos = Base.Passos.ToList();
        for (var i = 0; i < 5; i++)
        {
            passos.Insert(passos.Count - 1, new PassoDeFala("marcus", Emocao.Neutra, [new Trecho("Okay.", "Certo.")]));
        }
        var muitas = Validar(Base with { Passos = passos });
        Assert.Contains(muitas, e => e.Contains("15 falas"));
    }

    [Fact]
    public void Regra_5_falantes_sao_participantes_e_a_fala_seguinte_e_do_protagonista()
    {
        var fala = Passo<PassoDeFala>(1) with { Falante = "ben" };
        var suaVez = Passo<PassoSuaVez>(SuaVez);
        var conteudo = Trocar(1, fala);
        var passos = conteudo.Passos.ToList();
        passos[SuaVez] = suaVez with { FalaSeguinte = suaVez.FalaSeguinte with { Falante = "marcus" } };
        passos[Escuta] = Passo<PassoDeEscuta>(Escuta) with { Falante = "oliver" };

        var erros = Validar(conteudo with { Passos = passos });

        AssertCitaOPasso(erros, 1);
        AssertCitaOPasso(erros, SuaVez);
        AssertCitaOPasso(erros, Escuta);
        Assert.Contains(erros, e => e.StartsWith($"Passo {SuaVez}:") && e.Contains("protagonista"));
    }

    [Fact]
    public void Regra_6_falas_com_trechos_completos()
    {
        var conteudo = Trocar(1, Passo<PassoDeFala>(1) with { Trechos = [] });
        var passos = conteudo.Passos.ToList();
        passos[2] = Passo<PassoDeFala>(2) with { Trechos = [new Trecho("Hi!", " ")] };

        var erros = Validar(conteudo with { Passos = passos });

        AssertCitaOPasso(erros, 1);
        AssertCitaOPasso(erros, 2);
    }

    public static TheoryData<string> CasosDeOpcoesInvalidas => ["uma", "cinco", "repetida", "vazia", "fora", "sem-pergunta"];

    [Theory]
    [MemberData(nameof(CasosDeOpcoesInvalidas))]
    public void Regra_7_opcoes_validas(string caso)
    {
        var compreensao = Passo<PassoDeCompreensao>(Compreensao);
        var invalida = caso switch
        {
            "uma" => compreensao with { Opcoes = ["A Lia acabou de se mudar"] },
            "cinco" => compreensao with { Opcoes = ["a", "b", "c", "d", "e"] },
            "repetida" => compreensao with { Opcoes = ["A Lia acabou de se mudar", "a lia acabou de se mudar!"] },
            "vazia" => compreensao with { Opcoes = ["A Lia acabou de se mudar", " "] },
            "fora" => compreensao with { Correta = 3 },
            _ => compreensao with { Pergunta = "" },
        };

        var erros = Validar(Trocar(Compreensao, invalida));

        Assert.Single(erros);
        AssertCitaOPasso(erros, Compreensao);
    }

    [Fact]
    public void Regra_8_termos_e_vocabulario_dentro_dos_limites()
    {
        var conteudo = Trocar(Compreensao, Passo<PassoDeCompreensao>(Compreensao) with { Termo = "" });
        var passos = conteudo.Passos.ToList();
        passos[Escuta] = Passo<PassoDeEscuta>(Escuta) with { Termo = new string('a', 101) };
        conteudo = conteudo with
        {
            Passos = passos,
            Vocabulario = [new TermoDoVocabulario("", "bairro", false), new TermoDoVocabulario("recommend", new string('a', 201), false)],
        };

        var erros = Validar(conteudo);

        AssertCitaOPasso(erros, Compreensao);
        AssertCitaOPasso(erros, Escuta);
        Assert.Equal(2, erros.Count(e => e.StartsWith("Vocabulário")));
    }

    [Theory]
    [InlineData("chocolate milk")] // ninguém disse
    [InlineData("just moved")] // quem disse foi a Lia, não o Marcus
    [InlineData("four dollars")] // o Marcus só diz depois da escuta
    [InlineData("cinnamon lat")] // não é uma sequência de palavras inteiras
    [InlineData(" ")]
    public void Regra_9_audio_da_escuta_foi_dito_antes_pelo_mesmo_falante(string audio)
    {
        // A opção correta acompanha o audio, para só a regra 9 falhar.
        var escuta = Passo<PassoDeEscuta>(Escuta);
        var trocada = string.IsNullOrWhiteSpace(audio)
            ? escuta with { Audio = audio }
            : escuta with { Audio = audio, Opcoes = [audio, "lemon tea"], Correta = 0 };
        var erros = Validar(Trocar(Escuta, trocada));

        Assert.Single(erros);
        AssertCitaOPasso(erros, Escuta);
    }

    [Fact]
    public void Regra_9_a_opcao_correta_da_escuta_e_o_proprio_audio()
    {
        var erros = Validar(Trocar(Escuta, Passo<PassoDeEscuta>(Escuta) with { Correta = 0 }));

        Assert.Single(erros);
        AssertCitaOPasso(erros, Escuta);
        Assert.Contains("chocolate milk", erros[0]);
    }

    [Fact]
    public void Passo_nulo_vira_erro_em_vez_de_excecao()
    {
        var passos = Base.Passos.ToList();
        passos[3] = null!;

        var erros = Validar(Base with { Passos = passos });

        Assert.Single(erros);
        AssertCitaOPasso(erros, 3);
    }

    [Fact]
    public void Opcao_correta_nula_com_quantidade_errada_de_opcoes_vira_erro_em_vez_de_excecao()
    {
        var suaVez = Passo<PassoSuaVez>(SuaVez) with { Opcoes = [null!], Correta = 0 };

        var erros = Validar(Trocar(SuaVez, suaVez));

        AssertCitaOPasso(erros, SuaVez);
    }

    [Fact]
    public void Passo_nulo_lido_do_json_vira_erro_de_validacao()
    {
        var json = System.Text.Json.Nodes.JsonNode.Parse(HistoriaBaseDoCafe.Json)!;
        json["passos"]![3] = null;

        var erros = Validar(SerializacaoDaHistoria.Ler(json.ToJsonString()));

        AssertCitaOPasso(erros, 3);
    }

    [Fact]
    public void Regra_9_audio_aceita_maiusculas_e_pontuacao_diferentes()
    {
        Assert.Empty(Validar(Trocar(Escuta, Passo<PassoDeEscuta>(Escuta) with { Audio = "Cinnamon Latte!" })));
    }

    [Theory]
    [InlineData("vazia")]
    [InlineData("item-vazio")]
    [InlineData("diferente")]
    public void Regra_10_completar_reconstroi_a_fala_seguinte(string caso)
    {
        var completar = Passo<PassoDeCompletar>(Completar);
        var invalido = caso switch
        {
            "vazia" => completar with { Respostas = [] },
            "item-vazio" => completar with { Respostas = ["are", " "] },
            _ => completar with { Respostas = ["is"] },
        };

        var erros = Validar(Trocar(Completar, invalido));

        Assert.Single(erros);
        AssertCitaOPasso(erros, Completar);
    }

    [Fact]
    public void Regra_10_texto_depois_comecando_com_letra_ganha_espaco_como_no_front()
    {
        var completar = Passo<PassoDeCompletar>(Completar) with
        {
            TextoDepois = "now.",
            FalaSeguinte = new Fala("lia", Emocao.Feliz, [new Trecho("Here you are now.", "Aqui está agora.")]),
        };

        Assert.Empty(Validar(Trocar(Completar, completar)));
    }

    [Fact]
    public void Regra_11_sua_vez_a_opcao_correta_e_a_fala_seguinte()
    {
        var erros = Validar(Trocar(SuaVez, Passo<PassoSuaVez>(SuaVez) with { Correta = 1 }));

        Assert.Single(erros);
        AssertCitaOPasso(erros, SuaVez);
    }

    [Fact]
    public void Regra_12_frases_com_no_maximo_14_palavras()
    {
        var longa = new PassoDeFala("marcus", Emocao.Neutra,
            [new Trecho("We have coffee, tea, juice, muffins, cookies, bagels", "x"), new Trecho("and many other things for you today.", "y")]);
        var duasCurtas = new PassoDeFala("marcus", Emocao.Neutra,
            [new Trecho("We have coffee, tea, juice and muffins.", "x"), new Trecho("Do you want one today?", "y")]);

        var erros = Validar(Trocar(10, longa));
        Assert.Single(erros);
        AssertCitaOPasso(erros, 10);
        Assert.Contains("15", erros[0]);

        Assert.Empty(Validar(Trocar(10, duasCurtas)));
        Assert.NotEmpty(Validar(Trocar(10, duasCurtas), Contexto with { MaximoDePalavrasPorFrase = 6 }));
    }

    [Theory]
    [InlineData(10, false)]
    [InlineData(12, true)]
    public void Regra_12_usa_o_limite_do_degrau(int limite, bool valida)
    {
        // 11 palavras: passa no degrau 2 (12) e não no degrau 1 (10).
        var onze = new PassoDeFala("marcus", Emocao.Neutra,
            [new Trecho("We have coffee, tea, juice, muffins", "x"), new Trecho("and cookies for you today.", "y")]);

        var erros = Validar(Trocar(10, onze), Contexto with { MaximoDePalavrasPorFrase = limite });

        Assert.Equal(valida, erros.Count == 0);
        if (!valida)
        {
            Assert.Contains("o degrau permite no máximo 10 por frase", Assert.Single(erros));
        }
    }

    [Theory]
    [InlineData(new string[0], true)]
    [InlineData(new[] { "latte", "bagel" }, true)] // 1 de 2
    [InlineData(new[] { "bagel", "scone" }, false)] // 0 de 2
    [InlineData(new[] { "latte", "bagel", "scone" }, false)] // 1 de 3: precisa de 2
    [InlineData(new[] { "Latte", "four dollars", "scone" }, true)] // 2 de 3
    [InlineData(new[] { "lat", "dollar" }, false)] // pedaços de palavras não contam
    public void Regra_13_ao_menos_metade_das_palavras_de_reforco_aparece(string[] palavras, bool valida)
    {
        var erros = Validar(Base, Contexto with { PalavrasDeReforco = palavras });

        Assert.Equal(valida, erros.Count == 0);
        if (!valida)
        {
            Assert.Contains("Reforço", Assert.Single(erros));
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("comprida")]
    public void Regra_14_narracao_preenchida_e_curta(string caso)
    {
        var texto = caso == "comprida" ? new string('a', 301) : caso;

        var erros = Validar(Trocar(0, new PassoDeNarracao(texto)));

        Assert.Single(erros);
        AssertCitaOPasso(erros, 0);
    }

    [Fact]
    public void Regra_15_pergunta_com_voce_mistura_o_aluno_com_a_personagem()
    {
        var suaVez = Passo<PassoSuaVez>(SuaVez) with { Pergunta = "Marcus pergunta se você quer algo para comer. O que a Lia deveria responder?" };

        var erros = Validar(Trocar(SuaVez, suaVez));

        var erro = Assert.Single(erros);
        Assert.StartsWith($"Passo {SuaVez}:", erro);
        Assert.Contains("terceira pessoa", erro);
    }

    [Fact]
    public void Regra_15_vale_para_a_narracao_e_a_dica_mas_nao_para_as_falas()
    {
        var narracao = new PassoDeNarracao("Você entra no café da esquina.");
        var completar = Passo<PassoDeCompletar>(Completar) with { Dica = "Em português: \"Aqui está, voce.\"" };

        var erros = Validar(Trocar(Completar, completar) with { Passos = [narracao, .. Trocar(Completar, completar).Passos.Skip(1)] });

        Assert.Equal(2, erros.Count);
        AssertCitaOPasso(erros, 0);
        AssertCitaOPasso(erros, Completar);
        // As traduções das falas ("O que você gostaria de beber?") continuam livres: é o personagem falando.
        Assert.Empty(Validar(Base));
    }

    // Regras do nível (entrega 17): o B1 pergunta em inglês, escuta a frase inteira e aceita de 10 a 16 falas.
    private static readonly RegrasDaHistoria RegrasDoB1 = new(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 10, MaximoDeFalas: 16);

    private static readonly ContextoDaValidacao ContextoDoB1 = Contexto with { Regras = RegrasDoB1 };

    /// A história-base do café com as perguntas, as opções da compreensão e a dica em inglês e a escuta da frase inteira.
    private static ConteudoDaHistoria BaseEmIngles()
    {
        var passos = Base.Passos.ToList();
        passos[Compreensao] = Passo<PassoDeCompreensao>(Compreensao) with
        {
            Pergunta = "Why does Marcus welcome Lia to the neighborhood?",
            Opcoes = ["She just moved here.", "She is the new barista.", "It is her birthday."],
        };
        passos[SuaVez] = Passo<PassoSuaVez>(SuaVez) with { Pergunta = "What should Lia say?" };
        passos[Escuta] = Passo<PassoDeEscuta>(Escuta) with
        {
            Audio = "Try our cinnamon latte.",
            Pergunta = "Listen and choose what Marcus said.",
            Opcoes = ["Try our cinnamon latte.", "Try our chocolate milk.", "Try our lemon tea."],
            Correta = 0,
        };
        passos[Completar] = Passo<PassoDeCompletar>(Completar) with
        {
            Pergunta = "Lia hands Marcus the money. Complete her line:",
            Dica = "She is giving him the money.",
        };
        return Base with { Passos = passos };
    }

    [Fact]
    public void Regra_16_no_B1_perguntas_opcoes_e_dica_em_ingles_passam()
    {
        Assert.Empty(Validar(BaseEmIngles(), ContextoDoB1));
    }

    [Fact]
    public void Regra_16_no_B1_pergunta_em_portugues_reprova()
    {
        var erros = Validar(Base, ContextoDoB1 with { Regras = RegrasDoB1 with { EscutaFraseInteira = false } });

        Assert.Contains(erros, erro => erro.StartsWith($"Passo {Compreensao}:") && erro.Contains("em inglês"));
        Assert.Contains(erros, erro => erro.StartsWith($"Passo {SuaVez}:") && erro.Contains("em inglês"));
        Assert.Contains(erros, erro => erro.StartsWith($"Passo {Escuta}:") && erro.Contains("em inglês"));
        Assert.Contains(erros, erro => erro.StartsWith($"Passo {Completar}:") && erro.Contains("em inglês"));
    }

    [Fact]
    public void Regra_16_no_A2_pergunta_em_ingles_reprova()
    {
        var erros = Validar(BaseEmIngles(), Contexto with { Regras = RegrasDaHistoria.A2 });

        Assert.Contains(erros, erro => erro.StartsWith($"Passo {Compreensao}:") && erro.Contains("em português"));
        Assert.Contains(erros, erro => erro.StartsWith($"Passo {Completar}:") && erro.Contains("em português"));
    }

    [Fact]
    public void Regra_16_opcoes_da_compreensao_seguem_o_idioma_do_nivel()
    {
        var compreensao = Passo<PassoDeCompreensao>(Compreensao) with { Opcoes = ["She just moved here.", "She is the new barista.", "It is her birthday."] };

        var erros = Validar(Trocar(Compreensao, compreensao));

        var erro = Assert.Single(erros);
        Assert.StartsWith($"Passo {Compreensao}:", erro);
        Assert.Contains("opções", erro);
    }

    [Fact]
    public void Regra_16_texto_entre_aspas_nao_conta()
    {
        var completar = Passo<PassoDeCompletar>(Completar) with { Dica = "A Lia diz \"here you are\" ao entregar o dinheiro, como quem diz \"what do you need\"." };

        Assert.Empty(Validar(Trocar(Completar, completar)));
    }

    [Fact]
    public void Regra_17_pergunta_em_ingles_com_you_mistura_o_aluno_com_a_personagem()
    {
        var conteudo = BaseEmIngles();
        var passos = conteudo.Passos.ToList();
        passos[SuaVez] = ((PassoSuaVez)passos[SuaVez]) with { Pergunta = "What do you think Lia should say?" };

        var erros = Validar(conteudo with { Passos = passos }, ContextoDoB1);

        var erro = Assert.Single(erros);
        Assert.StartsWith($"Passo {SuaVez}:", erro);
        Assert.Contains("terceira pessoa", erro);
    }

    [Fact]
    public void Regra_9_no_B1_a_escuta_e_uma_frase_inteira()
    {
        var conteudo = BaseEmIngles();
        var passos = conteudo.Passos.ToList();
        passos[Escuta] = ((PassoDeEscuta)passos[Escuta]) with { Audio = "cinnamon latte", Opcoes = ["cinnamon latte", "chocolate milk", "lemon tea"] };

        var erros = Validar(conteudo with { Passos = passos }, ContextoDoB1);

        var erro = Assert.Single(erros);
        Assert.StartsWith($"Passo {Escuta}:", erro);
        Assert.Contains("frase inteira", erro);
    }

    [Theory]
    [InlineData(10, 16, true)]
    [InlineData(11, 16, false)]
    [InlineData(8, 9, false)]
    public void Regra_4_a_quantidade_de_falas_e_a_do_nivel(int minimo, int maximo, bool valida)
    {
        // A história-base do café tem 10 falas.
        var erros = Validar(Base, Contexto with { Regras = RegrasDaHistoria.A2 with { MinimoDeFalas = minimo, MaximoDeFalas = maximo } });

        Assert.Equal(valida, erros.Count == 0);
        if (!valida)
        {
            Assert.Contains($"de {minimo} a {maximo}", Assert.Single(erros));
        }
    }

    // Regras do B2 (entrega 18): narração em inglês e escuta da fala inteira. Os testes partem da base do café em
    // inglês (as falas continuam 10, dentro do intervalo do B1).
    private static readonly ContextoDaValidacao ContextoDoB2 = Contexto with { Regras = RegrasDoB1 with { EscutaFalaInteira = true, NarracaoEmIngles = true } };

    private const string NarracaoEmIngles = "Lia has just moved to Maple Street. Today she walks into the corner café for the first time.";

    /// A base do café em inglês, com a narração em inglês e a escuta da fala inteira do Marcus (passo 7, duas frases).
    private static ConteudoDaHistoria BaseDoB2(string? audio = null, string? narracao = null)
    {
        var conteudo = BaseEmIngles();
        var passos = conteudo.Passos.ToList();
        passos[0] = new PassoDeNarracao(narracao ?? NarracaoEmIngles);
        var fala = audio ?? "Try our cinnamon latte. It's very popular!";
        passos[Escuta] = ((PassoDeEscuta)passos[Escuta]) with
        {
            Audio = fala,
            Opcoes = [fala, "Try our chocolate milk. It's very cheap!", "Try our lemon tea. It's very good!"],
            Correta = 0,
        };
        return conteudo with { Passos = passos };
    }

    [Fact]
    public void Regra_9_no_B2_a_escuta_da_fala_inteira_passa()
    {
        Assert.Empty(Validar(BaseDoB2(), ContextoDoB2));
    }

    [Fact]
    public void Regra_9_no_B2_uma_frase_so_de_uma_fala_de_duas_frases_reprova()
    {
        var erros = Validar(BaseDoB2(audio: "Try our cinnamon latte."), ContextoDoB2);

        var erro = Assert.Single(erros);
        Assert.StartsWith($"Passo {Escuta}:", erro);
        Assert.Contains("fala inteira", erro);
    }

    [Fact]
    public void Regra_9_no_B2_a_fala_inteira_precisa_ser_do_mesmo_falante()
    {
        // "Sounds great! One cinnamon latte, please." é da Lia, não do Marcus (o falante da escuta).
        var conteudo = BaseDoB2();
        var passos = conteudo.Passos.ToList();
        passos.Insert(Escuta, Passo<PassoDeFala>(9));
        var escuta = (PassoDeEscuta)passos[Escuta + 1] with
        {
            Audio = "Sounds great! One cinnamon latte, please.",
            Opcoes = ["Sounds great! One cinnamon latte, please.", "Sounds good! One lemon tea, please.", "Not today, thanks."],
        };
        passos[Escuta + 1] = escuta;

        var erros = Validar(conteudo with { Passos = passos }, ContextoDoB2);

        Assert.Contains(erros, erro => erro.StartsWith($"Passo {Escuta + 1}:") && erro.Contains("'marcus'"));
    }

    [Fact]
    public void Regra_18_no_B2_a_narracao_em_portugues_reprova()
    {
        var erros = Validar(BaseDoB2(narracao: Passo<PassoDeNarracao>(0).Texto), ContextoDoB2);

        var erro = Assert.Single(erros);
        Assert.StartsWith("Passo 0:", erro);
        Assert.Contains("narração", erro);
        Assert.Contains("em inglês", erro);
    }

    [Fact]
    public void Regra_18_no_B2_a_narracao_em_ingles_com_you_mistura_o_aluno_com_a_personagem()
    {
        var erros = Validar(BaseDoB2(narracao: "You have just moved to Maple Street. Today you walk into the corner café with Lia."), ContextoDoB2);

        var erro = Assert.Single(erros);
        Assert.StartsWith("Passo 0:", erro);
        Assert.Contains("terceira pessoa", erro);
    }

    [Fact]
    public void Regra_18_no_A2_a_narracao_em_ingles_reprova()
    {
        var passos = Base.Passos.ToList();
        passos[0] = new PassoDeNarracao(NarracaoEmIngles);

        var erro = Assert.Single(Validar(Base with { Passos = passos }));

        Assert.StartsWith("Passo 0:", erro);
        Assert.Contains("em português", erro);
    }

    // Regra 19 (entrega 20): nenhum texto cita outro protagonista pelo nome.
    private static readonly ContextoDaValidacao ContextoDoNoah = new(["noah", "marcus"], "noah", [], OutrosProtagonistas: ["Lia"]);

    private static readonly ConteudoDaHistoria BaseDoNoah = SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.JsonDoNoah);

    [Fact]
    public void A_versao_do_Noah_do_cafe_passa_com_o_Noah_como_protagonista()
    {
        Assert.Empty(ValidadorDeHistoria.Validar(BaseDoNoah, ContextoDoNoah));
    }

    [Fact]
    public void A_versao_da_Lia_reprova_quando_o_protagonista_pedido_e_o_Noah()
    {
        var erros = ValidadorDeHistoria.Validar(Base, ContextoDoNoah with { OutrosProtagonistas = [] });

        Assert.Contains(erros, erro => erro.Contains("'lia'"));
    }

    [Fact]
    public void Narracao_que_cita_outro_protagonista_reprova()
    {
        var passos = BaseDoNoah.Passos.ToList();
        passos[0] = new PassoDeNarracao("O Noah e a Lia entram no café da esquina.");

        var erros = ValidadorDeHistoria.Validar(BaseDoNoah with { Passos = passos }, ContextoDoNoah);

        var erro = Assert.Single(erros);
        Assert.StartsWith("Passo 0:", erro);
        Assert.Contains("Lia", erro);
    }

    [Fact]
    public void Fala_ou_traducao_que_cita_outro_protagonista_reprova()
    {
        var passos = BaseDoNoah.Passos.ToList();
        var fala = (PassoDeFala)passos[1];
        passos[1] = fala with { Trechos = [new Trecho("Good morning, Lia!", "Bom dia, Lia!")] };

        var erros = ValidadorDeHistoria.Validar(BaseDoNoah with { Passos = passos }, ContextoDoNoah);

        Assert.Contains(erros, erro => erro.StartsWith("Passo 1:") && erro.Contains("Lia"));
    }

    [Fact]
    public void Titulo_que_cita_outro_protagonista_reprova()
    {
        var erros = ValidadorDeHistoria.Validar(BaseDoNoah with { TituloPt = "O café da Lia" }, ContextoDoNoah);

        Assert.Contains(erros, erro => erro.StartsWith("História:") && erro.Contains("Lia"));
    }

    [Fact]
    public void Nome_do_outro_protagonista_dentro_de_outra_palavra_nao_reprova()
    {
        var passos = BaseDoNoah.Passos.ToList();
        passos[0] = new PassoDeNarracao("O Noah entra no café da esquina e pede uma camélia de chocolate.");

        Assert.Empty(ValidadorDeHistoria.Validar(BaseDoNoah with { Passos = passos }, ContextoDoNoah with { OutrosProtagonistas = ["Lia", "Camé"] }));
    }
}

