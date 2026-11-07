using System.Text;
using System.Text.RegularExpressions;

namespace Idioma.Dominio.Historias;

/// Resposta enviada pelo aluno: o índice de uma opção ou o texto digitado no "completar".
public sealed record RespostaDada(int? Opcao, string? Texto);

/// Confere respostas com as mesmas regras do front (`web/src/historia/motor.ts`).
public static partial class VerificadorDeRespostas
{
    public static bool EhInteracao(Passo passo) => passo is PassoDeCompreensao or PassoSuaVez or PassoDeEscuta or PassoDeCompletar;

    public static string TermoDa(Passo interacao) => interacao switch
    {
        PassoDeCompreensao p => p.Termo,
        PassoSuaVez p => p.Termo,
        PassoDeEscuta p => p.Termo,
        PassoDeCompletar p => p.Termo,
        _ => throw new ArgumentException("O passo não é uma interação.", nameof(interacao)),
    };

    /// Minúsculas, sem acentos, apóstrofos unificados, só letras, dígitos, apóstrofo e espaços simples.
    public static string Normalizar(string texto)
    {
        var decomposto = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        // Mesma faixa do front (U+0300 a U+036F): outras marcas caem na limpeza abaixo e viram espaço.
        var semAcentos = MarcasDeAcento().Replace(decomposto, "");
        var apostrofos = Apostrofos().Replace(semAcentos, "'");
        var limpo = ForaDoPermitido().Replace(apostrofos, " ");
        return Espacos().Replace(limpo, " ").Trim();
    }

    public static bool EstaCorreta(Passo interacao, RespostaDada resposta) => interacao switch
    {
        PassoDeCompreensao p => resposta.Opcao == p.Correta,
        PassoSuaVez p => resposta.Opcao == p.Correta,
        PassoDeEscuta p => resposta.Opcao == p.Correta,
        PassoDeCompletar p => CompletarEstaCorreto(p, resposta.Texto),
        _ => throw new ArgumentException("O passo não é uma interação.", nameof(interacao)),
    };

    private static bool CompletarEstaCorreto(PassoDeCompletar completar, string? texto)
    {
        if (texto is null) return false;
        var digitado = Normalizar(texto);
        return digitado.Length > 0 && completar.Respostas.Any(certa => Normalizar(certa) == digitado);
    }

    [GeneratedRegex(@"[\u0300-\u036f]")]
    private static partial Regex MarcasDeAcento();

    [GeneratedRegex("[‘’ʼ`´]")]
    private static partial Regex Apostrofos();

    [GeneratedRegex("[^a-z0-9' ]")]
    private static partial Regex ForaDoPermitido();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacos();
}
