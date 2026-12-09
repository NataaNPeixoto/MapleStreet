using System.Text.RegularExpressions;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Infraestrutura;

/// As histórias-base escritas à mão: fallback permanente de cada degrau e exemplo de qualidade para a IA.
/// Cada uma tem a versão da Lia (`Json`) e a do Noah (`JsonDoNoah`, ADR 021): 84 no total.
public partial class HistoriasBaseTestes
{
    // O elenco de cada tema, sem o protagonista (que é a Lia ou o Noah, conforme a versão).
    private static readonly string[] Cafe = ["marcus"];
    private static readonly string[] Restaurante = ["oliver", "garcom"];
    private static readonly string[] Saude = ["priya", "farmaceutico"];
    private static readonly string[] Trabalho = ["colega", "chefe"];
    private static readonly string[] Mercado = ["grace", "caixa"];
    private static readonly string[] Estacao = ["theo", "bilheteiro"];
    private static readonly string[] Hotel = ["hospede", "recepcionista"];
    private static readonly string[] Entrevista = ["assistente", "entrevistador"];
    private static readonly string[] Consulta = ["medico", "enfermeira"];
    private static readonly string[] Apartamento = ["inquilino", "proprietario"];
    private static readonly string[] Jornal = ["estagiario", "editora"];
    private static readonly string[] Assembleia = ["moradora", "presidente"];
    private static readonly string[] Escritorio = ["socia", "gerente"];
    private static readonly string[] Cineclube = ["cinefila", "programadora"];

    /// As regras do nível como no seed de `Niveis` (ADR 018): A2 = perguntas em português, escuta de um trecho, 8–14 falas;
    /// B1 = perguntas em inglês, escuta da frase inteira, 10–16 falas; B2 (ADR 019) = o B1 com narração em inglês,
    /// escuta da fala inteira e 12–18 falas.
    private static readonly RegrasDaHistoria A2 = RegrasDaHistoria.A2;
    private static readonly RegrasDaHistoria B1 = new(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 10, MaximoDeFalas: 16);
    private static readonly RegrasDaHistoria B2 = new(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 12, MaximoDeFalas: 18,
        EscutaFalaInteira: true, NarracaoEmIngles: true);

    /// Uma história-base: tema e degrau (só para a mensagem), as duas versões, o elenco do tema sem o protagonista
    /// (seed de `TemasPersonagens`), o limite de palavras por frase do degrau (seed de `Degraus`: 10, 12 e 14 no A2;
    /// 14, 16 e 18 no B1; 18, 20 e 22 no B2) e as regras do nível.
    private sealed record Base(string Degrau, string Json, string JsonDoNoah, string[] Elenco, int Limite, RegrasDaHistoria Regras);

    private static readonly Base[] Bases =
    [
        new("cafe 1", HistoriaBaseDoCafe.Json, HistoriaBaseDoCafe.JsonDoNoah, Cafe, 10, A2),
        new("cafe 2", HistoriaBaseDoCafeEscolher.Json, HistoriaBaseDoCafeEscolher.JsonDoNoah, Cafe, 12, A2),
        new("cafe 3", HistoriaBaseDoCafeResolver.Json, HistoriaBaseDoCafeResolver.JsonDoNoah, Cafe, 14, A2),
        new("restaurante 1", HistoriaBaseDoRestaurante.Json, HistoriaBaseDoRestaurante.JsonDoNoah, Restaurante, 10, A2),
        new("restaurante 2", HistoriaBaseDoRestauranteOpinar.Json, HistoriaBaseDoRestauranteOpinar.JsonDoNoah, Restaurante, 12, A2),
        new("restaurante 3", HistoriaBaseDoRestauranteReclamar.Json, HistoriaBaseDoRestauranteReclamar.JsonDoNoah, Restaurante, 14, A2),
        new("saude 1", HistoriaBaseDaSaude.Json, HistoriaBaseDaSaude.JsonDoNoah, Saude, 10, A2),
        new("saude 2", HistoriaBaseDaSaudePosologia.Json, HistoriaBaseDaSaudePosologia.JsonDoNoah, Saude, 12, A2),
        new("saude 3", HistoriaBaseDaSaudeRemarcar.Json, HistoriaBaseDaSaudeRemarcar.JsonDoNoah, Saude, 14, A2),
        new("trabalho 1", HistoriaBaseDoTrabalho.Json, HistoriaBaseDoTrabalho.JsonDoNoah, Trabalho, 10, A2),
        new("trabalho 2", HistoriaBaseDoTrabalhoPedirAjuda.Json, HistoriaBaseDoTrabalhoPedirAjuda.JsonDoNoah, Trabalho, 12, A2),
        new("trabalho 3", HistoriaBaseDoTrabalhoReunioes.Json, HistoriaBaseDoTrabalhoReunioes.JsonDoNoah, Trabalho, 14, A2),
        new("mercado 1", HistoriaBaseDoMercado.Json, HistoriaBaseDoMercado.JsonDoNoah, Mercado, 10, A2),
        new("mercado 2", HistoriaBaseDoMercadoQuantidades.Json, HistoriaBaseDoMercadoQuantidades.JsonDoNoah, Mercado, 12, A2),
        new("mercado 3", HistoriaBaseDoMercadoCaixa.Json, HistoriaBaseDoMercadoCaixa.JsonDoNoah, Mercado, 14, A2),
        new("estacao 1", HistoriaBaseDaEstacao.Json, HistoriaBaseDaEstacao.JsonDoNoah, Estacao, 10, A2),
        new("estacao 2", HistoriaBaseDaEstacaoDirecoes.Json, HistoriaBaseDaEstacaoDirecoes.JsonDoNoah, Estacao, 12, A2),
        new("estacao 3", HistoriaBaseDaEstacaoAtraso.Json, HistoriaBaseDaEstacaoAtraso.JsonDoNoah, Estacao, 14, A2),
        new("hotel 1", HistoriaBaseDoHotel.Json, HistoriaBaseDoHotel.JsonDoNoah, Hotel, 14, B1),
        new("hotel 2", HistoriaBaseDoHotelReclamar.Json, HistoriaBaseDoHotelReclamar.JsonDoNoah, Hotel, 16, B1),
        new("hotel 3", HistoriaBaseDoHotelPasseios.Json, HistoriaBaseDoHotelPasseios.JsonDoNoah, Hotel, 18, B1),
        new("entrevista 1", HistoriaBaseDaEntrevista.Json, HistoriaBaseDaEntrevista.JsonDoNoah, Entrevista, 14, B1),
        new("entrevista 2", HistoriaBaseDaEntrevistaPerguntas.Json, HistoriaBaseDaEntrevistaPerguntas.JsonDoNoah, Entrevista, 16, B1),
        new("entrevista 3", HistoriaBaseDaEntrevistaProposta.Json, HistoriaBaseDaEntrevistaProposta.JsonDoNoah, Entrevista, 18, B1),
        new("consulta 1", HistoriaBaseDaConsulta.Json, HistoriaBaseDaConsulta.JsonDoNoah, Consulta, 14, B1),
        new("consulta 2", HistoriaBaseDaConsultaAcidente.Json, HistoriaBaseDaConsultaAcidente.JsonDoNoah, Consulta, 16, B1),
        new("consulta 3", HistoriaBaseDaConsultaTratamento.Json, HistoriaBaseDaConsultaTratamento.JsonDoNoah, Consulta, 18, B1),
        new("apartamento 1", HistoriaBaseDoApartamento.Json, HistoriaBaseDoApartamento.JsonDoNoah, Apartamento, 14, B1),
        new("apartamento 2", HistoriaBaseDoApartamentoDecidir.Json, HistoriaBaseDoApartamentoDecidir.JsonDoNoah, Apartamento, 16, B1),
        new("apartamento 3", HistoriaBaseDoApartamentoContrato.Json, HistoriaBaseDoApartamentoContrato.JsonDoNoah, Apartamento, 18, B1),
        new("jornal 1", HistoriaBaseDoJornal.Json, HistoriaBaseDoJornal.JsonDoNoah, Jornal, 18, B2),
        new("jornal 2", HistoriaBaseDoJornalEntrevistar.Json, HistoriaBaseDoJornalEntrevistar.JsonDoNoah, Jornal, 20, B2),
        new("jornal 3", HistoriaBaseDoJornalPublicar.Json, HistoriaBaseDoJornalPublicar.JsonDoNoah, Jornal, 22, B2),
        new("assembleia 1", HistoriaBaseDaAssembleia.Json, HistoriaBaseDaAssembleia.JsonDoNoah, Assembleia, 18, B2),
        new("assembleia 2", HistoriaBaseDaAssembleiaArgumentar.Json, HistoriaBaseDaAssembleiaArgumentar.JsonDoNoah, Assembleia, 20, B2),
        new("assembleia 3", HistoriaBaseDaAssembleiaAcordo.Json, HistoriaBaseDaAssembleiaAcordo.JsonDoNoah, Assembleia, 22, B2),
        new("escritorio 1", HistoriaBaseDoEscritorio.Json, HistoriaBaseDoEscritorio.JsonDoNoah, Escritorio, 18, B2),
        new("escritorio 2", HistoriaBaseDoEscritorioNegociar.Json, HistoriaBaseDoEscritorioNegociar.JsonDoNoah, Escritorio, 20, B2),
        new("escritorio 3", HistoriaBaseDoEscritorioFeedback.Json, HistoriaBaseDoEscritorioFeedback.JsonDoNoah, Escritorio, 22, B2),
        new("cineclube 1", HistoriaBaseDoCineclube.Json, HistoriaBaseDoCineclube.JsonDoNoah, Cineclube, 18, B2),
        new("cineclube 2", HistoriaBaseDoCineclubeCriticar.Json, HistoriaBaseDoCineclubeCriticar.JsonDoNoah, Cineclube, 20, B2),
        new("cineclube 3", HistoriaBaseDoCineclubeFinal.Json, HistoriaBaseDoCineclubeFinal.JsonDoNoah, Cineclube, 22, B2),
    ];

    /// Os protagonistas: código e nome (o nome do outro não pode aparecer na história, regra 19).
    private static readonly (string Codigo, string Nome)[] Protagonistas = [("lia", "Lia"), ("noah", "Noah")];

    /// As 84 histórias: cada base nas duas versões, com o protagonista da versão.
    public static TheoryData<string, string, string> Historias()
    {
        var dados = new TheoryData<string, string, string>();
        foreach (var historia in Bases)
        {
            dados.Add(historia.Degrau, "lia", historia.Json);
            dados.Add(historia.Degrau, "noah", historia.JsonDoNoah);
        }

        return dados;
    }

    public static TheoryData<string> Degraus() => [.. Bases.Select(historia => historia.Degrau)];

    private static Base Da(string degrau) => Bases.Single(historia => historia.Degrau == degrau);

    [Theory]
    [MemberData(nameof(Historias))]
    public void Passa_no_validador_com_o_elenco_do_tema_o_protagonista_da_versao_o_limite_do_degrau_e_as_regras_do_nivel(
        string degrau, string protagonista, string json)
    {
        var historia = Da(degrau);
        var conteudo = SerializacaoDaHistoria.Ler(json);
        var contexto = new ContextoDaValidacao(
            [protagonista, .. historia.Elenco], protagonista, [], historia.Limite, historia.Regras,
            OutrosProtagonistas: Protagonistas.Where(p => p.Codigo != protagonista).Select(p => p.Nome).ToList());

        var erros = ValidadorDeHistoria.Validar(conteudo, contexto);

        Assert.True(erros.Count == 0, $"{degrau} ({protagonista}): {string.Join(" | ", erros)}");
    }

    [Theory]
    [MemberData(nameof(Historias))]
    public void Todos_os_participantes_falam_e_o_vocabulario_cobre_os_termos_das_interacoes(string degrau, string protagonista, string json)
    {
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var falantes = conteudo.Passos.OfType<PassoDeFala>().Select(f => f.Falante).ToHashSet();
        Assert.True(Da(degrau).Elenco.Append(protagonista).All(falantes.Contains), $"{degrau} ({protagonista}): nem todos os participantes falam.");

        var termos = conteudo.Passos.Select(p => p switch
        {
            PassoDeCompreensao c => c.Termo,
            PassoSuaVez s => s.Termo,
            PassoDeEscuta e => e.Termo,
            PassoDeCompletar c => c.Termo,
            _ => null,
        }).OfType<string>();
        var vocabulario = conteudo.Vocabulario.Select(v => v.En).ToList();
        Assert.All(termos, termo => Assert.Contains(termo, vocabulario));
    }

    [Theory]
    [MemberData(nameof(Historias))]
    public void Volta_igual_depois_de_escrita_e_lida_de_novo(string degrau, string protagonista, string json)
    {
        var conteudo = SerializacaoDaHistoria.Ler(json);

        var relida = SerializacaoDaHistoria.Ler(SerializacaoDaHistoria.Escrever(conteudo));

        Assert.True(SerializacaoDaHistoria.Escrever(relida) == SerializacaoDaHistoria.Escrever(conteudo), $"{degrau} ({protagonista}): ida e volta mudou o conteúdo.");
    }

    /// As duas versões são a mesma história: mesmos passos, tipos, termos, respostas certas, falantes (com o protagonista
    /// trocado), títulos e vocabulário em inglês. Só os textos que citam o protagonista mudam.
    [Theory]
    [MemberData(nameof(Degraus))]
    public void A_versao_do_Noah_corresponde_passo_a_passo_a_da_Lia(string degrau)
    {
        var lia = SerializacaoDaHistoria.Ler(Da(degrau).Json);
        var noah = SerializacaoDaHistoria.Ler(Da(degrau).JsonDoNoah);

        Assert.Equal(lia.TituloPt, noah.TituloPt);
        Assert.Equal(lia.Situacao, noah.Situacao);
        Assert.Equal(lia.Vocabulario.Select(v => v.En), noah.Vocabulario.Select(v => v.En));
        Assert.Equal(lia.Passos.Count, noah.Passos.Count);
        for (var i = 0; i < lia.Passos.Count; i++)
        {
            var (passoDaLia, passoDoNoah) = (lia.Passos[i], noah.Passos[i]);
            Assert.True(passoDaLia.GetType() == passoDoNoah.GetType(), $"{degrau}: passo {i} mudou de tipo.");
            Assert.True(Assinatura(passoDaLia) == Assinatura(passoDoNoah), $"{degrau}: passo {i} não corresponde ({Assinatura(passoDaLia)} × {Assinatura(passoDoNoah)}).");
        }
    }

    /// O que não pode mudar entre as versões: falante (lia ↔ noah), emoção, quantidade de trechos, termo, resposta certa
    /// (o nome do protagonista dentro deles, ex. "Trees are lovely, Lia.", vira "Noah").
    private static string Assinatura(Passo passo) => SemProtagonista(passo switch
    {
        PassoDeNarracao => "narracao",
        PassoDeFala fala => $"fala {Falante(fala.Falante)} {fala.Emocao} {fala.Trechos.Count}",
        PassoDeCompreensao c => $"compreensao {c.Termo} {c.Opcoes.Count} {c.Correta}",
        PassoSuaVez s => $"suaVez {s.Termo} {s.Opcoes.Count} {s.Correta} {Falante(s.FalaSeguinte.Falante)} {s.Opcoes[s.Correta]}",
        PassoDeEscuta e => $"escuta {e.Termo} {Falante(e.Falante)} {e.Audio} {e.Opcoes.Count} {e.Correta}",
        PassoDeCompletar c => $"completar {c.Termo} {c.TextoAntes}|{string.Join('/', c.Respostas)}|{c.TextoDepois} {Falante(c.FalaSeguinte.Falante)}",
        _ => passo.GetType().Name,
    });

    private static string SemProtagonista(string texto) => texto.Replace("Lia", "Noah", StringComparison.Ordinal);

    private static string Falante(string codigo) => codigo is "lia" or "noah" ? "protagonista" : codigo;

    /// Marcas do feminino que, numa versão do Noah, só caberiam à Lia: o nome dela, she/her e os adjetivos e particípios
    /// femininos que apareciam nas versões dela ("obrigada", "bem-vinda", "cansada"…).
    [GeneratedRegex(@"(?<![\p{L}\p{N}])(Lia|she|her|hers|herself|ela|dela|nela|obrigada|bem-vinda|cansada|nervosa|pronta|sozinha|confusa|orgulhosa|entediada|exausta|alérgica|travada|justa|querida|mesma|sentada|amiga|nova)(?![\p{L}\p{N}])", RegexOptions.IgnoreCase)]
    private static partial Regex MarcaFeminina();

    /// Os textos das versões do Noah que têm uma marca do feminino de propósito: falam de outra personagem (Mrs. Kim, Zoe,
    /// Ruby, Dana, Rosa, Grace, Mrs. Carter, a irmã do filme) ou de uma coisa ("a lista nova", "a ponte foi fechada").
    private static readonly Dictionary<string, string[]> Excecoes = new()
    {
        ["assembleia 1"] = ["She thinks they are a good idea.", "She thinks they are too expensive.", "She hasn't decided yet."],
        ["consulta 1"] = ["Obrigada."],
        ["saude 3"] = ["Uma consulta nova"],
        ["apartamento 1"] = ["Uma cozinha nova?"],
        ["cineclube 2"] = ["eu fiquei um pouco entediada.", "She was a bit bored.", "She was very excited.", "She was frightened.", "Obrigada!"],
        ["cineclube 3"] =
        [
            "She was the only one", "Ela era a única", "She was on a train to Chicago", "Ela estava num trem para Chicago",
            "It must have been the sister. She was the only one with a key to the office.",
            "It might have been the sister. She was the only one with a key to the house.",
        ],
        ["escritorio 3"] = ["os usuários adoram a lista de compras nova."],
        ["escritorio 2"] = ["a lista de compras está pronta"],
        ["jornal 1"] = ["Por que ela foi fechada?", "vai em cima dela,"],
        ["jornal 3"] = ["ela não prova muita coisa."],
        ["mercado 3"] = ["Obrigada.", "Obrigada, querido!"],
        ["mercado 2"] = ["A Grace vai fazer panquecas para o Theo e três amigos dele. Ela e o Noah voltam ao Fresh Market para comprar o que falta."],
        ["restaurante 3"] = ["mas ela está"],
        ["trabalho 1"] = ["she's nice.", "ela é legal."],
    };

    [Theory]
    [MemberData(nameof(Degraus))]
    public void A_versao_do_Noah_nao_tem_marca_feminina_da_protagonista(string degrau)
    {
        var conteudo = SerializacaoDaHistoria.Ler(Da(degrau).JsonDoNoah);
        var permitidos = Excecoes.GetValueOrDefault(degrau, []);

        var marcados = Textos(conteudo).Where(texto => MarcaFeminina().IsMatch(texto) && !permitidos.Contains(texto)).Distinct().ToList();

        Assert.True(marcados.Count == 0, $"{degrau}: {string.Join(" | ", marcados)}");
        Assert.DoesNotContain(conteudo.Passos, passo => passo is PassoDeFala { Falante: "lia" });
    }

    /// As exceções existem mesmo (uma exceção que sobrou esconderia uma marca nova com o mesmo texto noutra história).
    [Fact]
    public void Cada_excecao_de_marca_feminina_aparece_na_versao_do_Noah()
    {
        foreach (var (degrau, textos) in Excecoes)
        {
            var daVersao = Textos(SerializacaoDaHistoria.Ler(Da(degrau).JsonDoNoah)).ToHashSet();
            Assert.All(textos, texto => Assert.True(daVersao.Contains(texto), $"{degrau}: \"{texto}\" não está na versão do Noah."));
        }
    }

    private static IEnumerable<string> Textos(ConteudoDaHistoria conteudo)
        => new[] { conteudo.Titulo, conteudo.TituloPt, conteudo.Situacao }
            .Concat(conteudo.Passos.SelectMany(ValidadorDeHistoria.TextosDo))
            .Concat(conteudo.Vocabulario.SelectMany(termo => new[] { termo.En, termo.Pt }));

    /// O elenco usado acima é o do seed de `TemasPersonagens` (ADR 020 e 021), na ordem dos temas 1 a 14, mais os dois
    /// protagonistas em todos.
    [Fact]
    public void O_elenco_de_cada_tema_e_o_do_seed()
    {
        string[][] esperados = [Cafe, Restaurante, Saude, Trabalho, Mercado, Estacao, Hotel, Entrevista, Consulta, Apartamento, Jornal, Assembleia, Escritorio, Cineclube];
        var codigos = ElencoDosTemasTestes.CodigosDosPersonagens();
        var doSeed = ElencoDosTemasTestes.Participacoes()
            .GroupBy(p => p.TemaId)
            .OrderBy(grupo => grupo.Key)
            .Select(grupo => grupo.Select(p => codigos[p.PersonagemId]).Order().ToArray())
            .ToList();

        Assert.Equal(esperados.Select(elenco => elenco.Concat(["lia", "noah"]).Order().ToArray()), doSeed);
    }

    [Fact]
    public void Os_titulos_das_historias_base_sao_distintos()
    {
        string[] titulos =
        [
            HistoriaBaseDoCafe.Titulo, HistoriaBaseDoCafeEscolher.Titulo, HistoriaBaseDoCafeResolver.Titulo,
            HistoriaBaseDoRestaurante.Titulo, HistoriaBaseDoRestauranteOpinar.Titulo, HistoriaBaseDoRestauranteReclamar.Titulo,
            HistoriaBaseDaSaude.Titulo, HistoriaBaseDaSaudePosologia.Titulo, HistoriaBaseDaSaudeRemarcar.Titulo,
            HistoriaBaseDoTrabalho.Titulo, HistoriaBaseDoTrabalhoPedirAjuda.Titulo, HistoriaBaseDoTrabalhoReunioes.Titulo,
            HistoriaBaseDoMercado.Titulo, HistoriaBaseDoMercadoQuantidades.Titulo, HistoriaBaseDoMercadoCaixa.Titulo,
            HistoriaBaseDaEstacao.Titulo, HistoriaBaseDaEstacaoDirecoes.Titulo, HistoriaBaseDaEstacaoAtraso.Titulo,
            HistoriaBaseDoHotel.Titulo, HistoriaBaseDoHotelReclamar.Titulo, HistoriaBaseDoHotelPasseios.Titulo,
            HistoriaBaseDaEntrevista.Titulo, HistoriaBaseDaEntrevistaPerguntas.Titulo, HistoriaBaseDaEntrevistaProposta.Titulo,
            HistoriaBaseDaConsulta.Titulo, HistoriaBaseDaConsultaAcidente.Titulo, HistoriaBaseDaConsultaTratamento.Titulo,
            HistoriaBaseDoApartamento.Titulo, HistoriaBaseDoApartamentoDecidir.Titulo, HistoriaBaseDoApartamentoContrato.Titulo,
            HistoriaBaseDoJornal.Titulo, HistoriaBaseDoJornalEntrevistar.Titulo, HistoriaBaseDoJornalPublicar.Titulo,
            HistoriaBaseDaAssembleia.Titulo, HistoriaBaseDaAssembleiaArgumentar.Titulo, HistoriaBaseDaAssembleiaAcordo.Titulo,
            HistoriaBaseDoEscritorio.Titulo, HistoriaBaseDoEscritorioNegociar.Titulo, HistoriaBaseDoEscritorioFeedback.Titulo,
            HistoriaBaseDoCineclube.Titulo, HistoriaBaseDoCineclubeCriticar.Titulo, HistoriaBaseDoCineclubeFinal.Titulo,
        ];

        Assert.Equal(titulos.Length, titulos.Distinct().Count());
    }
}
