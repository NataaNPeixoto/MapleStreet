using Idioma.Dominio.Entidades;

namespace Idioma.Aplicacao.Progresso;

/// Um degrau citado em outra resposta (história, histórico, resultado da tentativa): "Degrau 2 · Escolher".
public sealed record DegrauResumoDto(int Ordem, string Nome)
{
    public static DegrauResumoDto De(Degrau degrau) => new(degrau.Ordem, degrau.Nome);
}
