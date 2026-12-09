using Idioma.Aplicacao.Progresso;
using Idioma.Aplicacao.Reserva;
using Idioma.Aplicacao.Tentativas;
using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Niveis;

/// O nível em que o usuário acabou de entrar.
public sealed record NivelAvancadoDto(string Codigo, string Nome, string Bairro);

/// Não dá para subir de nível agora (lugares por concluir ou nenhum nível seguinte com lugares). A API responde `409`.
public sealed class AvancoDeNivelRecusado(string mensagem) : Exception(mensagem);

/// Sobe o usuário para o nível seguinte (spec 2026-12-07 §4.1): só com todos os lugares do nível atual concluídos e
/// se o seguinte já tiver lugares. Sempre o imediatamente seguinte por `Ordem` (não pula níveis). Depois de subir,
/// pede a reserva dos lugares do nível novo. Os lugares dos níveis anteriores continuam jogáveis.
public sealed class AvancarNivel(
    IRepositorioDeUsuarios usuarios,
    IRepositorioDeNiveis niveis,
    IRepositorioDeTentativas tentativas,
    IFilaDeReserva filaDeReserva)
{
    public const string NivelIncompleto = "Conclua todos os lugares do nível atual para avançar.";
    public const string SemProximoNivel = "Não há próximo nível disponível ainda.";

    /// Nulo se o usuário não existir ou não tiver nível atual.
    public async Task<NivelAvancadoDto?> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var usuario = await usuarios.ObterComNivelAtual(usuarioId, cancelamento);
        if (usuario?.NivelAtual is null)
        {
            return null;
        }

        var todos = await niveis.ListarComTemas(cancelamento);
        var atual = todos.First(nivel => nivel.Id == usuario.NivelAtual.Id);
        var seguinte = todos.Where(nivel => nivel.Ordem > atual.Ordem).MinBy(nivel => nivel.Ordem);
        if (seguinte is null || seguinte.Temas.Count == 0)
        {
            throw new AvancoDeNivelRecusado(SemProximoNivel);
        }

        var lugares = ProgressoDosLugares.Do(atual, await tentativas.ListarDoUsuario(usuarioId, cancelamento));
        if (!RegrasDeProgresso.PodeAvancar(lugares.Select(lugar => lugar.Progresso), seguinte))
        {
            throw new AvancoDeNivelRecusado(NivelIncompleto);
        }

        // Outro pedido já subiu o usuário enquanto este calculava: não sobe de novo.
        if (!await usuarios.MudarNivelAtual(usuarioId, atual.Id, seguinte.Id, cancelamento))
        {
            throw new AvancoDeNivelRecusado(NivelIncompleto);
        }

        filaDeReserva.EnfileirarTemas(usuarioId, seguinte.Temas.OrderBy(tema => tema.Ordem).Select(tema => tema.Codigo).ToList());
        return new NivelAvancadoDto(seguinte.Codigo, seguinte.Nome, seguinte.Bairro);
    }
}
