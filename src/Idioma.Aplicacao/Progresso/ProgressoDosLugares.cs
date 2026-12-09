using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Progresso;

internal static class ProgressoDosLugares
{
    /// O progresso de cada lugar do nível, na ordem. Exige os temas com os degraus; cada tentativa conta para o
    /// lugar da sua história.
    public static List<ProgressoNoTema> Do(Nivel nivel, IReadOnlyList<Tentativa> tentativas)
        => nivel.Temas
            .OrderBy(tema => tema.Ordem)
            .Select(tema => new ProgressoNoTema(
                tema, RegrasDeProgresso.CalcularProgressoDoTema(tema.Degraus, tentativas.Where(t => t.Historia?.TemaId == tema.Id))))
            .ToList();
}
