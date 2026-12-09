using Idioma.Aplicacao.Usuarios;
using Idioma.Dominio.Entidades;
using Idioma.Dominio.Progresso;

namespace Idioma.Aplicacao.Niveis;

/// Barra os lugares de um nível acima do atual do usuário (próxima história, história pelo id, tentativa,
/// geração e reserva). Os lugares do nível atual e dos anteriores continuam abertos.
public sealed class AcessoAoNivel(IRepositorioDeUsuarios usuarios)
{
    /// Exige o tema com o nível carregado.
    public async Task<bool> Alcancou(int usuarioId, Tema tema, CancellationToken cancelamento)
    {
        var doLugar = tema.Nivel ?? throw new InvalidOperationException($"O tema '{tema.Codigo}' precisa vir com o nível carregado.");
        var usuario = await usuarios.ObterComNivelAtual(usuarioId, cancelamento);
        return usuario?.NivelAtual is not null && RegrasDeProgresso.NivelAlcancado(doLugar, usuario.NivelAtual);
    }

    /// Lança `NivelNaoAlcancado` se o lugar for de um nível acima do atual do usuário.
    public async Task Garantir(int usuarioId, Tema tema, CancellationToken cancelamento)
    {
        if (!await Alcancou(usuarioId, tema, cancelamento))
        {
            throw new NivelNaoAlcancado(tema.Nivel!.Codigo);
        }
    }
}
