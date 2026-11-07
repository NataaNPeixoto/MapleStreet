using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class IdiomaDbContext(DbContextOptions<IdiomaDbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Nivel> Niveis => Set<Nivel>();
    public DbSet<Tema> Temas => Set<Tema>();
    public DbSet<Personagem> Personagens => Set<Personagem>();
    public DbSet<TemaPersonagem> TemasPersonagens => Set<TemaPersonagem>();
    public DbSet<Historia> Historias => Set<Historia>();

    protected override void OnModelCreating(ModelBuilder modelo)
        => modelo.ApplyConfigurationsFromAssembly(typeof(IdiomaDbContext).Assembly);
}
