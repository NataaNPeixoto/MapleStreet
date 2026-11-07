using System.Text.Json.Serialization;

namespace Idioma.Dominio.Historias;

public sealed record ConteudoDaHistoria(
    string Titulo,
    string TituloPt,
    string Situacao,
    IReadOnlyList<Passo> Passos,
    IReadOnlyList<TermoDoVocabulario> Vocabulario);

public sealed record Trecho(string En, string Pt);

public sealed record Fala(string Falante, Emocao Emocao, IReadOnlyList<Trecho> Trechos);

public sealed record TermoDoVocabulario(string En, string Pt, bool Reforco);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(PassoDeNarracao), "narracao")]
[JsonDerivedType(typeof(PassoDeFala), "fala")]
[JsonDerivedType(typeof(PassoDeCompreensao), "compreensao")]
[JsonDerivedType(typeof(PassoSuaVez), "suaVez")]
[JsonDerivedType(typeof(PassoDeEscuta), "escuta")]
[JsonDerivedType(typeof(PassoDeCompletar), "completar")]
public abstract record Passo;

public sealed record PassoDeNarracao(string Texto) : Passo;

public sealed record PassoDeFala(string Falante, Emocao Emocao, IReadOnlyList<Trecho> Trechos) : Passo;

public sealed record PassoDeCompreensao(string Termo, string Pergunta, IReadOnlyList<string> Opcoes, int Correta) : Passo;

public sealed record PassoSuaVez(string Termo, string Pergunta, IReadOnlyList<string> Opcoes, int Correta, Fala FalaSeguinte) : Passo;

public sealed record PassoDeEscuta(string Termo, string Falante, string Audio, string Pergunta, IReadOnlyList<string> Opcoes, int Correta) : Passo;

public sealed record PassoDeCompletar(
    string Termo,
    string Pergunta,
    string TextoAntes,
    string TextoDepois,
    IReadOnlyList<string> Respostas,
    string Dica,
    Fala FalaSeguinte) : Passo;
