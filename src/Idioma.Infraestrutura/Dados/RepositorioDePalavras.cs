using Idioma.Aplicacao.Tentativas;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class RepositorioDePalavras(IdiomaDbContext banco) : IRepositorioDePalavras
{
    public Task<List<PalavraDoUsuario>> ListarDoUsuario(int usuarioId, CancellationToken cancelamento)
        => banco.PalavrasDosUsuarios.Where(p => p.UsuarioId == usuarioId).ToListAsync(cancelamento);

    public void Adicionar(PalavraDoUsuario palavra) => banco.PalavrasDosUsuarios.Add(palavra);
}
