using Idioma.Aplicacao.Usuarios;

namespace Idioma.Aplicacao.Inicio;

public sealed class ObterInicio(IRepositorioDeUsuarios repositorio)
{
    public async Task<InicioDto?> Executar(int usuarioId, CancellationToken cancelamento = default)
    {
        var usuario = await repositorio.ObterComNivelETemas(usuarioId, cancelamento);
        if (usuario?.NivelAtual is null)
        {
            return null;
        }

        var temas = usuario.NivelAtual.Temas
            .OrderBy(tema => tema.Ordem)
            .Select(tema => new TemaResumoDto(
                tema.Codigo,
                tema.Nome,
                tema.Descricao,
                tema.MinimoDeHistorias,
                tema.Personagens
                    .OrderByDescending(participacao => participacao.Protagonista)
                    .ThenBy(participacao => participacao.Personagem!.Nome)
                    .Select(participacao => participacao.Personagem!.Nome)
                    .ToList()))
            .ToList();

        return new InicioDto(
            new UsuarioDto(usuario.Nome),
            new NivelDto(usuario.NivelAtual.Codigo, usuario.NivelAtual.Nome),
            temas);
    }
}
