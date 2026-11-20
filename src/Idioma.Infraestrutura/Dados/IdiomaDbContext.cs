using Idioma.Aplicacao.Comum;
using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class IdiomaDbContext(DbContextOptions<IdiomaDbContext> opcoes) : DbContext(opcoes), IUnidadeDeTrabalho
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Nivel> Niveis => Set<Nivel>();
    public DbSet<Tema> Temas => Set<Tema>();
    public DbSet<Personagem> Personagens => Set<Personagem>();
    public DbSet<TemaPersonagem> TemasPersonagens => Set<TemaPersonagem>();
    public DbSet<Historia> Historias => Set<Historia>();
    public DbSet<Tentativa> Tentativas => Set<Tentativa>();
    public DbSet<PalavraDoUsuario> PalavrasDosUsuarios => Set<PalavraDoUsuario>();
    public DbSet<RegistroDeGeracao> RegistrosDeGeracao => Set<RegistroDeGeracao>();

    protected override void OnModelCreating(ModelBuilder modelo)
        => modelo.ApplyConfigurationsFromAssembly(typeof(IdiomaDbContext).Assembly);

    public Task Salvar(CancellationToken cancelamento) => SaveChangesAsync(cancelamento);
}
