using Idioma.Aplicacao.Comum;
using Idioma.Dominio.Entidades;
using Idioma.Infraestrutura.Contas;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Idioma.Infraestrutura.Dados;

public sealed class IdiomaDbContext(DbContextOptions<IdiomaDbContext> opcoes) : IdentityUserContext<ContaDeUsuario, int>(opcoes), IUnidadeDeTrabalho
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Nivel> Niveis => Set<Nivel>();
    public DbSet<Tema> Temas => Set<Tema>();
    public DbSet<Degrau> Degraus => Set<Degrau>();
    public DbSet<Personagem> Personagens => Set<Personagem>();
    public DbSet<TemaPersonagem> TemasPersonagens => Set<TemaPersonagem>();
    public DbSet<Historia> Historias => Set<Historia>();
    public DbSet<Tentativa> Tentativas => Set<Tentativa>();
    public DbSet<PalavraDoUsuario> PalavrasDosUsuarios => Set<PalavraDoUsuario>();
    public DbSet<RegistroDeGeracao> RegistrosDeGeracao => Set<RegistroDeGeracao>();

    /// As contas ficam em `Users` (do Identity), com o nome `Contas` dado em `ContaDeUsuarioConfiguracao`.
    public DbSet<ContaDeUsuario> Contas => Users;

    /// Primeiro o modelo do Identity (só contas, sem papéis: `IdentityUserContext`), depois as nossas
    /// configurações, que renomeiam as tabelas do Identity para português.
    protected override void OnModelCreating(ModelBuilder modelo)
    {
        base.OnModelCreating(modelo);
        modelo.ApplyConfigurationsFromAssembly(typeof(IdiomaDbContext).Assembly);
        modelo.Entity<IdentityUserClaim<int>>().ToTable("ClaimsDasContas");
        modelo.Entity<IdentityUserLogin<int>>().ToTable("LoginsDasContas");
        modelo.Entity<IdentityUserToken<int>>().ToTable("TokensDasContas");
    }

    public Task Salvar(CancellationToken cancelamento) => SaveChangesAsync(cancelamento);
}
