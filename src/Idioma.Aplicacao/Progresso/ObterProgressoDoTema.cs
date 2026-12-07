using Idioma.Aplicacao.Temas;
using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Progresso;

/// O tema (com degraus e participantes) e o progresso do usuário nele.
public sealed record ProgressoNoTema(Tema Tema, ProgressoDoTema Progresso);

/// Em que degrau o usuário está num lugar: usado pela próxima história e pela reserva para saber
/// de que degrau oferecer ou gerar histórias (o "degrau em jogo", ver `ProgressoDoTema.EmJogo`).
public sealed class ObterProgressoDoTema(IRepositorioDeTemas temas, IRepositorioDeTentativas tentativas)
{
    /// Nulo se o tema não existir.
    public async Task<ProgressoNoTema?> Executar(int usuarioId, string codigoDoTema, CancellationToken cancelamento = default)
    {
        var tema = await temas.ObterComDegraus(codigoDoTema, cancelamento);
        if (tema is null)
        {
            return null;
        }

        var doTema = (await tentativas.ListarDoUsuario(usuarioId, cancelamento)).Where(t => t.Historia?.TemaId == tema.Id);
        return new ProgressoNoTema(tema, RegrasDeProgresso.CalcularProgressoDoTema(tema.Degraus, doTema));
    }
}
