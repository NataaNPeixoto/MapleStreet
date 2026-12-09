using System.Text.RegularExpressions;

namespace Idioma.Dominio.Historias;

/// O que a história precisa respeitar além da própria forma: quem participa, o que reforçar, o limite de palavras
/// do degrau e as regras do nível (`Regras`; nulo = as do A2).
/// `Participantes` e `Protagonista` são códigos de personagem (ex. `lia`): os participantes são o elenco **desta** história
/// (o protagonista dela e os demais do tema, sem o outro protagonista). `OutrosProtagonistas` são os **nomes** (ex. "Lia")
/// dos protagonistas que não estão nesta história: nenhum texto pode citá-los (regra 19, entrega 20).
public sealed record ContextoDaValidacao(
    IReadOnlyCollection<string> Participantes,
    string Protagonista,
    IReadOnlyCollection<string> PalavrasDeReforco,
    int MaximoDePalavrasPorFrase = ValidadorDeHistoria.MaximoDePalavrasPorFrasePadrao,
    RegrasDaHistoria? Regras = null,
    IReadOnlyCollection<string>? OutrosProtagonistas = null)
{
    public RegrasDaHistoria RegrasDoNivel => Regras ?? RegrasDaHistoria.A2;
}

/// Regras da spec §7.3 (itens 1 a 4) que uma história gerada precisa cumprir para ser jogável.
/// Devolve uma mensagem em português por problema, citando o passo (índice em `passos`):
/// as mensagens vão para o registro da geração e de volta à IA na tentativa seguinte.
public static partial class ValidadorDeHistoria
{
    public const int TamanhoMaximoDoTitulo = 120;
    public const int TamanhoMaximoDoTermo = 100;
    public const int TamanhoMaximoDaTraducao = 200;
    public const int TamanhoMaximoDaNarracao = 300;
    /// Quantidade de falas do A2; cada nível tem a sua (`RegrasDaHistoria`).
    public const int MinimoDeFalas = 8;
    public const int MaximoDeFalas = 14;
    public const int MinimoDeOpcoes = 2;
    public const int MaximoDeOpcoes = 4;

    /// Usado quando o contexto não diz o limite: o maior do A2 (degrau 3). Cada degrau tem o seu (`Degrau.MaximoDePalavrasPorFrase`).
    public const int MaximoDePalavrasPorFrasePadrao = 14;

    private static readonly (Type Tipo, string Nome)[] TiposDeInteracao =
    [
        (typeof(PassoDeCompreensao), "compreensao"),
        (typeof(PassoSuaVez), "suaVez"),
        (typeof(PassoDeEscuta), "escuta"),
        (typeof(PassoDeCompletar), "completar"),
    ];

    public static IReadOnlyList<string> Validar(ConteudoDaHistoria conteudo, ContextoDaValidacao contexto)
    {
        var erros = new List<string>();
        var passos = conteudo.Passos ?? [];
        // A leitura não barra `null` dentro da lista: sem esta checagem, as regras abaixo quebrariam com NullReferenceException.
        var nulos = passos.Select((passo, indice) => (passo, indice)).Where(item => item.passo is null).Select(item => item.indice).ToList();
        if (nulos.Count > 0)
        {
            erros.AddRange(nulos.Select(indice => $"Passo {indice}: passo nulo; todo passo precisa ser um objeto com 'tipo'."));
            return erros;
        }

        ValidarCabecalho(conteudo, erros);
        ValidarEstrutura(passos, erros);
        ValidarInteracoes(passos, erros);
        ValidarQuantidadeDeFalas(passos, contexto.RegrasDoNivel, erros);

        for (var indice = 0; indice < passos.Count; indice++)
        {
            ValidarPasso(passos, indice, contexto, erros);
        }

        ValidarVocabulario(conteudo.Vocabulario ?? [], erros);
        ValidarReforco(passos, contexto, erros);
        ValidarOutrosProtagonistas(conteudo, contexto, erros);
        return erros;
    }

    /// Todo texto de um passo (narração, falas e traduções, perguntas, opções, dicas, áudio, completar), sem os códigos.
    public static IEnumerable<string> TextosDo(Passo passo)
    {
        IEnumerable<string?> textos = passo switch
        {
            PassoDeNarracao narracao => [narracao.Texto],
            PassoDeFala fala => TextosDa(fala.Trechos),
            PassoDeCompreensao compreensao => [compreensao.Termo, compreensao.Pergunta, .. compreensao.Opcoes ?? []],
            PassoSuaVez suaVez => [suaVez.Termo, suaVez.Pergunta, .. suaVez.Opcoes ?? [], .. TextosDa(suaVez.FalaSeguinte?.Trechos)],
            PassoDeEscuta escuta => [escuta.Termo, escuta.Audio, escuta.Pergunta, .. escuta.Opcoes ?? []],
            PassoDeCompletar completar =>
            [
                completar.Termo, completar.Pergunta, completar.TextoAntes, completar.TextoDepois, completar.Dica,
                .. completar.Respostas ?? [], .. TextosDa(completar.FalaSeguinte?.Trechos),
            ],
            _ => [],
        };
        return textos.OfType<string>();
    }

    private static IEnumerable<string?> TextosDa(IReadOnlyList<Trecho>? trechos)
        => (trechos ?? []).Where(trecho => trecho is not null).SelectMany(trecho => new[] { trecho.En, trecho.Pt });

    /// Regra 19 (entrega 20): uma história é de um protagonista só; nenhum texto cita pelo nome outro protagonista
    /// (uma história do Noah não fala da Lia). Nome inteiro, com maiúscula (o "lia" do verbo ler não conta).
    private static void ValidarOutrosProtagonistas(ConteudoDaHistoria conteudo, ContextoDaValidacao contexto, List<string> erros)
    {
        var nomes = (contexto.OutrosProtagonistas ?? []).Where(nome => !Vazio(nome)).ToList();
        if (nomes.Count == 0)
        {
            return;
        }

        void Conferir(string prefixo, IEnumerable<string?> textos)
        {
            var lista = textos.OfType<string>().ToList();
            foreach (var nome in nomes.Where(nome => lista.Any(texto => Regex.IsMatch(texto, $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(nome.Trim())}(?![\p{{L}}\p{{N}}])"))))
            {
                erros.Add($"{prefixo} cita '{nome.Trim()}', que é outro protagonista; o protagonista desta história é '{contexto.Protagonista}' e só ele aparece nela.");
            }
        }

        Conferir("História:", [conteudo.Titulo, conteudo.TituloPt, conteudo.Situacao]);
        var passos = conteudo.Passos ?? [];
        for (var indice = 0; indice < passos.Count; indice++)
        {
            Conferir($"Passo {indice}:", TextosDo(passos[indice]));
        }

        Conferir("Vocabulário:", (conteudo.Vocabulario ?? []).Where(termo => termo is not null).SelectMany(termo => new[] { termo.En, termo.Pt }));
    }

    // Regra 1.
    private static void ValidarCabecalho(ConteudoDaHistoria conteudo, List<string> erros)
    {
        ValidarTexto(conteudo.Titulo, TamanhoMaximoDoTitulo, "História: titulo", erros);
        ValidarTexto(conteudo.TituloPt, TamanhoMaximoDoTitulo, "História: tituloPt", erros);
        if (Vazio(conteudo.Situacao))
        {
            erros.Add("História: situacao vazia.");
        }
    }

    // Regra 2.
    private static void ValidarEstrutura(IReadOnlyList<Passo> passos, List<string> erros)
    {
        if (passos.Count == 0)
        {
            erros.Add("História: passos vazio.");
            return;
        }

        if (passos[0] is not PassoDeNarracao)
        {
            erros.Add($"Passo 0: a história deve começar com uma narracao, não com '{NomeDoTipo(passos[0])}'.");
        }

        if (passos[^1] is not PassoDeFala)
        {
            erros.Add($"Passo {passos.Count - 1}: a história deve terminar com uma fala, não com '{NomeDoTipo(passos[^1])}'.");
        }

        for (var indice = 1; indice < passos.Count; indice++)
        {
            if (VerificadorDeRespostas.EhInteracao(passos[indice]) && VerificadorDeRespostas.EhInteracao(passos[indice - 1]))
            {
                erros.Add($"Passo {indice}: '{NomeDoTipo(passos[indice])}' vem logo depois de outra interação (passo {indice - 1}); interações seguidas não são permitidas, ponha uma fala entre elas.");
            }
        }
    }

    // Regra 3.
    private static void ValidarInteracoes(IReadOnlyList<Passo> passos, List<string> erros)
    {
        var total = passos.Count(VerificadorDeRespostas.EhInteracao);
        if (total != TiposDeInteracao.Length)
        {
            erros.Add($"Interações: a história tem {total}; precisa de exatamente {TiposDeInteracao.Length} interações, uma de cada tipo.");
        }

        foreach (var (tipo, nome) in TiposDeInteracao)
        {
            var quantidade = passos.Count(passo => passo.GetType() == tipo);
            if (quantidade != 1)
            {
                erros.Add($"Interações: '{nome}' aparece {quantidade} vez(es); precisa aparecer exatamente 1 vez.");
            }
        }
    }

    // Regra 4.
    private static void ValidarQuantidadeDeFalas(IReadOnlyList<Passo> passos, RegrasDaHistoria regras, List<string> erros)
    {
        var falas = passos.Count(passo => FalaDo(passo) is not null);
        if (falas < regras.MinimoDeFalas || falas > regras.MaximoDeFalas)
        {
            erros.Add($"Falas: a história tem {falas} falas (passos 'fala' mais as falaSeguinte); precisa ter de {regras.MinimoDeFalas} a {regras.MaximoDeFalas}.");
        }
    }

    private static void ValidarPasso(IReadOnlyList<Passo> passos, int indice, ContextoDaValidacao contexto, List<string> erros)
    {
        var passo = passos[indice];
        var prefixo = $"Passo {indice}:";

        ValidarTerceiraPessoa(passo, prefixo, erros);
        ValidarIdiomaDasPerguntas(passo, prefixo, contexto.RegrasDoNivel, erros);
        ValidarIdiomaDaNarracao(passo, prefixo, contexto.RegrasDoNivel, erros);

        switch (passo)
        {
            case PassoDeNarracao narracao:
                ValidarTexto(narracao.Texto, TamanhoMaximoDaNarracao, $"{prefixo} texto da narracao", erros);
                break;

            case PassoDeFala fala:
                ValidarFala(fala.Falante, fala.Trechos, prefixo, "a fala", contexto, erros);
                break;

            case PassoDeCompreensao compreensao:
                ValidarTermo(compreensao.Termo, prefixo, erros);
                ValidarOpcoes(compreensao.Pergunta, compreensao.Opcoes, compreensao.Correta, prefixo, erros);
                break;

            case PassoSuaVez suaVez:
                ValidarTermo(suaVez.Termo, prefixo, erros);
                var opcoesValidas = ValidarOpcoes(suaVez.Pergunta, suaVez.Opcoes, suaVez.Correta, prefixo, erros);
                ValidarFalaSeguinte(suaVez.FalaSeguinte, prefixo, contexto, erros);
                // Regra 11.
                if (opcoesValidas && suaVez.FalaSeguinte?.Trechos is not null
                    && VerificadorDeRespostas.Normalizar(suaVez.Opcoes[suaVez.Correta]) != VerificadorDeRespostas.Normalizar(TextoEmIngles(suaVez.FalaSeguinte.Trechos)))
                {
                    erros.Add($"{prefixo} a falaSeguinte (\"{TextoEmIngles(suaVez.FalaSeguinte.Trechos)}\") precisa repetir exatamente a opção correta (\"{suaVez.Opcoes[suaVez.Correta]}\").");
                }
                break;

            case PassoDeEscuta escuta:
                ValidarTermo(escuta.Termo, prefixo, erros);
                ValidarFalante(escuta.Falante, prefixo, "a escuta", contexto, erros);
                var opcoesDaEscutaValidas = ValidarOpcoes(escuta.Pergunta, escuta.Opcoes, escuta.Correta, prefixo, erros);
                ValidarAudio(passos, indice, escuta, prefixo, contexto.RegrasDoNivel, erros);
                // A opção certa é o que o aluno ouve: precisa ser o próprio `audio`.
                if (opcoesDaEscutaValidas && !Vazio(escuta.Audio)
                    && VerificadorDeRespostas.Normalizar(escuta.Opcoes[escuta.Correta]) != VerificadorDeRespostas.Normalizar(escuta.Audio))
                {
                    erros.Add($"{prefixo} a opção correta (\"{escuta.Opcoes[escuta.Correta]}\") precisa ser o próprio audio (\"{escuta.Audio}\"), que é o que o aluno ouve.");
                }
                break;

            case PassoDeCompletar completar:
                ValidarTermo(completar.Termo, prefixo, erros);
                if (Vazio(completar.Pergunta))
                {
                    erros.Add($"{prefixo} pergunta vazia.");
                }
                ValidarFalaSeguinte(completar.FalaSeguinte, prefixo, contexto, erros);
                ValidarCompletar(completar, prefixo, erros);
                break;
        }
    }

    // Regra 15: narração, perguntas e dicas falam dos personagens pelo nome, em terceira pessoa.
    // "você" aí mistura o aluno com a personagem ("Marcus pergunta se você quer... O que a Lia deveria responder?").
    private static void ValidarTerceiraPessoa(Passo passo, string prefixo, List<string> erros)
    {
        (string Descricao, string? Texto)[] textos = passo switch
        {
            PassoDeNarracao narracao => [("a narração", narracao.Texto)],
            PassoDeCompreensao compreensao => [("a pergunta", compreensao.Pergunta)],
            PassoSuaVez suaVez => [("a pergunta", suaVez.Pergunta)],
            PassoDeEscuta escuta => [("a pergunta", escuta.Pergunta)],
            PassoDeCompletar completar => [("a pergunta", completar.Pergunta), ("a dica", completar.Dica)],
            _ => [],
        };
        foreach (var (descricao, texto) in textos)
        {
            if (texto is not null && SegundaPessoa().IsMatch(texto))
            {
                erros.Add($"{prefixo} {descricao} (\"{texto}\") usa \"você\"; fale dos personagens pelo nome, em terceira pessoa (ex.: \"o Marcus pergunta se a Lia quer...\").");
            }
        }
    }

    [GeneratedRegex(@"\bvoc[êe]s?\b", RegexOptions.IgnoreCase)]
    private static partial Regex SegundaPessoa();

    /// Regras 16 e 17 (entrega 17): perguntas, opções da compreensão e dicas na língua do nível (português no A2,
    /// inglês do B1 em diante), contadas fora de aspas; e, em inglês, sem "you": a terceira pessoa vale nas duas línguas.
    private static void ValidarIdiomaDasPerguntas(Passo passo, string prefixo, RegrasDaHistoria regras, List<string> erros)
    {
        (string Descricao, string? Texto)[] textos = passo switch
        {
            PassoDeCompreensao compreensao => [("a pergunta", compreensao.Pergunta), ("as opções", compreensao.Opcoes is null ? null : string.Join(" / ", compreensao.Opcoes))],
            PassoSuaVez suaVez => [("a pergunta", suaVez.Pergunta)],
            PassoDeEscuta escuta => [("a pergunta", escuta.Pergunta)],
            PassoDeCompletar completar => [("a pergunta", completar.Pergunta), ("a dica", completar.Dica)],
            _ => [],
        };
        foreach (var (descricao, texto) in textos)
        {
            if (texto is null || Vazio(texto))
            {
                continue;
            }

            if (regras.PerguntasEmIngles && IdiomaDoTexto.PareceMaisPortugues(texto))
            {
                erros.Add($"{prefixo} {descricao} (\"{texto}\") parece estar em português; neste nível perguntas, opções da compreensão e dicas são em inglês.");
            }
            else if (!regras.PerguntasEmIngles && IdiomaDoTexto.PareceMaisIngles(texto))
            {
                erros.Add($"{prefixo} {descricao} (\"{texto}\") parece estar em inglês; neste nível perguntas, opções da compreensão e dicas são em português.");
            }

            if (descricao != "as opções" && SegundaPessoaEmIngles().IsMatch(IdiomaDoTexto.SemAspas(texto)))
            {
                erros.Add($"{prefixo} {descricao} (\"{texto}\") usa \"you\"; fale dos personagens pelo nome, em terceira pessoa (ex.: \"What should Lia say?\").");
            }
        }
    }

    /// Regra 18 (entrega 18): a narração na língua do nível (português no A2 e no B1, inglês no B2), contada fora de
    /// aspas pela mesma heurística das perguntas; em inglês, também sem "you" (a terceira pessoa da regra 15).
    private static void ValidarIdiomaDaNarracao(Passo passo, string prefixo, RegrasDaHistoria regras, List<string> erros)
    {
        if (passo is not PassoDeNarracao { Texto: { } texto } || Vazio(texto))
        {
            return;
        }

        if (regras.NarracaoEmIngles && IdiomaDoTexto.PareceMaisPortugues(texto))
        {
            erros.Add($"{prefixo} a narração (\"{texto}\") parece estar em português; neste nível a narração é em inglês.");
        }
        else if (!regras.NarracaoEmIngles && IdiomaDoTexto.PareceMaisIngles(texto))
        {
            erros.Add($"{prefixo} a narração (\"{texto}\") parece estar em inglês; neste nível a narração é em português.");
        }

        if (regras.NarracaoEmIngles && SegundaPessoaEmIngles().IsMatch(IdiomaDoTexto.SemAspas(texto)))
        {
            erros.Add($"{prefixo} a narração (\"{texto}\") usa \"you\"; fale dos personagens pelo nome, em terceira pessoa (ex.: \"Lia walks into the newsroom.\").");
        }
    }

    [GeneratedRegex(@"\b(you|your|yours|yourself|yourselves)\b", RegexOptions.IgnoreCase)]
    private static partial Regex SegundaPessoaEmIngles();

    // Regras 5 e 6.
    private static void ValidarFala(string falante, IReadOnlyList<Trecho>? trechos, string prefixo, string descricao, ContextoDaValidacao contexto, List<string> erros)
    {
        ValidarFalante(falante, prefixo, descricao, contexto, erros);
        if (trechos is null || trechos.Count == 0)
        {
            erros.Add($"{prefixo} {descricao} não tem trechos; precisa de ao menos 1.");
            return;
        }

        for (var i = 0; i < trechos.Count; i++)
        {
            if (Vazio(trechos[i]?.En) || Vazio(trechos[i]?.Pt))
            {
                erros.Add($"{prefixo} o trecho {i} de {descricao} precisa ter 'en' e 'pt' preenchidos.");
            }
        }

        // Regra 12.
        foreach (var frase in Frases(TextoEmIngles(trechos)))
        {
            var palavras = ContarPalavras(frase);
            if (palavras > contexto.MaximoDePalavrasPorFrase)
            {
                erros.Add($"{prefixo} a frase \"{frase.Trim()}\" tem {palavras} palavras; o degrau permite no máximo {contexto.MaximoDePalavrasPorFrase} por frase.");
            }
        }
    }

    private static void ValidarFalaSeguinte(Fala? fala, string prefixo, ContextoDaValidacao contexto, List<string> erros)
    {
        if (fala is null)
        {
            erros.Add($"{prefixo} falaSeguinte ausente.");
            return;
        }

        ValidarFala(fala.Falante, fala.Trechos, prefixo, "a falaSeguinte", contexto, erros);
        if (fala.Falante != contexto.Protagonista)
        {
            erros.Add($"{prefixo} a falaSeguinte precisa ser do protagonista '{contexto.Protagonista}', não de '{fala.Falante}'.");
        }
    }

    private static void ValidarFalante(string falante, string prefixo, string descricao, ContextoDaValidacao contexto, List<string> erros)
    {
        if (falante is null || !contexto.Participantes.Contains(falante))
        {
            erros.Add($"{prefixo} o falante '{falante}' de {descricao} não é participante; use um destes: {string.Join(", ", contexto.Participantes)}.");
        }
    }

    // Regra 7. Devolve verdadeiro se `opcoes[correta]` pode ser lida.
    private static bool ValidarOpcoes(string pergunta, IReadOnlyList<string>? opcoes, int correta, string prefixo, List<string> erros)
    {
        if (Vazio(pergunta))
        {
            erros.Add($"{prefixo} pergunta vazia.");
        }

        if (opcoes is null || opcoes.Count is < MinimoDeOpcoes or > MaximoDeOpcoes)
        {
            erros.Add($"{prefixo} precisa ter de {MinimoDeOpcoes} a {MaximoDeOpcoes} opções; tem {opcoes?.Count ?? 0}.");
            return opcoes is not null && correta >= 0 && correta < opcoes.Count && !Vazio(opcoes[correta]);
        }

        if (opcoes.Any(Vazio))
        {
            erros.Add($"{prefixo} há opção vazia.");
        }
        else if (opcoes.Select(VerificadorDeRespostas.Normalizar).Distinct().Count() != opcoes.Count)
        {
            erros.Add($"{prefixo} há opções repetidas (ignorando maiúsculas, acentos e pontuação).");
        }

        if (correta < 0 || correta >= opcoes.Count)
        {
            erros.Add($"{prefixo} correta = {correta} está fora das opções (de 0 a {opcoes.Count - 1}).");
            return false;
        }

        return !Vazio(opcoes[correta]);
    }

    // Regra 8 (termo das interações).
    private static void ValidarTermo(string termo, string prefixo, List<string> erros)
        => ValidarTexto(termo, TamanhoMaximoDoTermo, $"{prefixo} termo", erros);

    // Regra 9.
    /// No nível com `EscutaFraseInteira`, o `audio` precisa ser uma frase inteira (entre `.`, `!` e `?`) dessa fala;
    /// com `EscutaFalaInteira` (que vale sobre a frase), a fala inteira: todos os trechos juntos, do começo ao fim.
    private static void ValidarAudio(IReadOnlyList<Passo> passos, int indice, PassoDeEscuta escuta, string prefixo, RegrasDaHistoria regras, List<string> erros)
    {
        var audio = VerificadorDeRespostas.Normalizar(escuta.Audio ?? "");
        if (audio.Length == 0)
        {
            erros.Add($"{prefixo} audio vazio.");
            return;
        }

        var falasAnteriores = passos.Take(indice)
            .Select(FalaDo)
            .Where(fala => fala is not null && fala.Value.Falante == escuta.Falante)
            .Select(fala => TextoEmIngles(fala!.Value.Trechos))
            .ToList();
        if (!falasAnteriores.Any(fala => ContemSequencia(fala, audio)))
        {
            erros.Add($"{prefixo} o audio \"{escuta.Audio}\" precisa ser um trecho dito antes, numa fala de '{escuta.Falante}'.");
            return;
        }

        if (regras.EscutaFalaInteira)
        {
            if (!falasAnteriores.Any(fala => VerificadorDeRespostas.Normalizar(fala) == audio))
            {
                erros.Add($"{prefixo} o audio \"{escuta.Audio}\" precisa ser uma fala inteira (todos os trechos, do começo ao fim) de uma fala anterior de '{escuta.Falante}', não só uma parte dela.");
            }
        }
        else if (regras.EscutaFraseInteira)
        {
            var fraseInteira = falasAnteriores
                .SelectMany(Frases)
                .Any(frase => VerificadorDeRespostas.Normalizar(frase) == audio);
            if (!fraseInteira)
            {
                erros.Add($"{prefixo} o audio \"{escuta.Audio}\" precisa ser uma frase inteira (do começo ao ponto final) de uma fala anterior de '{escuta.Falante}', não só um pedaço dela.");
            }
        }
    }

    // Regra 10. O espaço antes de `textoDepois` segue o front (`comEspacoSeNecessario` em `web/src/historia/motor.ts`).
    private static void ValidarCompletar(PassoDeCompletar completar, string prefixo, List<string> erros)
    {
        if (completar.Respostas is null || completar.Respostas.Count == 0)
        {
            erros.Add($"{prefixo} respostas vazia; precisa de ao menos 1 resposta.");
            return;
        }

        if (completar.Respostas.Any(Vazio))
        {
            erros.Add($"{prefixo} há resposta vazia em respostas.");
            return;
        }

        if (completar.FalaSeguinte?.Trechos is null)
        {
            return;
        }

        var textoDepois = completar.TextoDepois ?? "";
        var separador = textoDepois.Length > 0 && char.IsAsciiLetterOrDigit(textoDepois[0]) ? " " : "";
        var montada = $"{completar.TextoAntes} {completar.Respostas[0]}{separador}{textoDepois}";
        var falaSeguinte = TextoEmIngles(completar.FalaSeguinte.Trechos);
        if (VerificadorDeRespostas.Normalizar(montada) != VerificadorDeRespostas.Normalizar(falaSeguinte))
        {
            erros.Add($"{prefixo} textoAntes + respostas[0] + textoDepois (\"{montada.Trim()}\") precisa ser igual à falaSeguinte (\"{falaSeguinte}\").");
        }
    }

    // Regra 8 (vocabulário).
    private static void ValidarVocabulario(IReadOnlyList<TermoDoVocabulario> vocabulario, List<string> erros)
    {
        for (var i = 0; i < vocabulario.Count; i++)
        {
            ValidarTexto(vocabulario[i]?.En, TamanhoMaximoDoTermo, $"Vocabulário {i}: en", erros);
            ValidarTexto(vocabulario[i]?.Pt, TamanhoMaximoDaTraducao, $"Vocabulário {i}: pt", erros);
        }
    }

    // Regra 13.
    private static void ValidarReforco(IReadOnlyList<Passo> passos, ContextoDaValidacao contexto, List<string> erros)
    {
        var pedidas = contexto.PalavrasDeReforco.Where(palavra => !Vazio(palavra)).ToList();
        if (pedidas.Count == 0)
        {
            return;
        }

        var textos = passos.Select(FalaDo).Where(fala => fala is not null).Select(fala => TextoEmIngles(fala!.Value.Trechos)).ToList();
        var ausentes = pedidas
            .Where(palavra => !textos.Any(texto => ContemSequencia(texto, VerificadorDeRespostas.Normalizar(palavra))))
            .ToList();
        var necessarias = (pedidas.Count + 1) / 2;
        var presentes = pedidas.Count - ausentes.Count;
        if (presentes < necessarias)
        {
            erros.Add($"Reforço: só {presentes} de {pedidas.Count} palavras de reforço aparecem nas falas; use ao menos {necessarias}. Faltam: {string.Join(", ", ausentes)}.");
        }
    }

    /// A fala de um passo `fala` ou a `falaSeguinte` de sua vez e completar.
    private static (string Falante, IReadOnlyList<Trecho> Trechos)? FalaDo(Passo passo) => passo switch
    {
        PassoDeFala fala => (fala.Falante, fala.Trechos ?? []),
        PassoSuaVez { FalaSeguinte: { } seguinte } => (seguinte.Falante, seguinte.Trechos ?? []),
        PassoDeCompletar { FalaSeguinte: { } seguinte } => (seguinte.Falante, seguinte.Trechos ?? []),
        _ => null,
    };

    private static string TextoEmIngles(IReadOnlyList<Trecho> trechos)
        => string.Join(' ', trechos.Where(trecho => trecho?.En is not null).Select(trecho => trecho.En.Trim()));

    /// O trecho já normalizado aparece no texto como sequência de palavras inteiras.
    private static bool ContemSequencia(string texto, string trechoNormalizado)
        => $" {VerificadorDeRespostas.Normalizar(texto)} ".Contains($" {trechoNormalizado} ", StringComparison.Ordinal);

    private static IEnumerable<string> Frases(string texto)
        => FimDeFrase().Split(texto).Where(frase => ContarPalavras(frase) > 0);

    private static int ContarPalavras(string frase) => Palavra().Count(frase);

    private static void ValidarTexto(string? texto, int maximo, string descricao, List<string> erros)
    {
        if (Vazio(texto))
        {
            erros.Add($"{descricao} vazio.");
        }
        else if (texto!.Length > maximo)
        {
            erros.Add($"{descricao} com {texto.Length} caracteres; o máximo é {maximo}.");
        }
    }

    private static bool Vazio(string? texto) => string.IsNullOrWhiteSpace(texto);

    private static string NomeDoTipo(Passo passo) => passo switch
    {
        PassoDeNarracao => "narracao",
        PassoDeFala => "fala",
        PassoDeCompreensao => "compreensao",
        PassoSuaVez => "suaVez",
        PassoDeEscuta => "escuta",
        PassoDeCompletar => "completar",
        _ => passo.GetType().Name,
    };

    [GeneratedRegex("[.!?]+")]
    private static partial Regex FimDeFrase();

    /// Sequência de letras ou dígitos, com apóstrofo no meio (ex. `don't` conta como uma palavra).
    [GeneratedRegex(@"[\p{L}\p{N}]+(?:['’][\p{L}\p{N}]+)*")]
    private static partial Regex Palavra();
}
