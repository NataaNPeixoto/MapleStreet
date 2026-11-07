using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class TentativaConfiguracao : IEntityTypeConfiguration<Tentativa>
{
    public void Configure(EntityTypeBuilder<Tentativa> tentativa)
    {
        tentativa.ToTable("Tentativas");
        tentativa.HasKey(t => t.Id);
        tentativa.Ignore(t => t.Acerto);
        tentativa.HasOne(t => t.Historia).WithMany().HasForeignKey(t => t.HistoriaId).OnDelete(DeleteBehavior.Restrict);
        tentativa.HasOne<Usuario>().WithMany().HasForeignKey(t => t.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        tentativa.HasMany(t => t.Respostas).WithOne().HasForeignKey(r => r.TentativaId).OnDelete(DeleteBehavior.Cascade);
        tentativa.HasIndex(t => new { t.UsuarioId, t.ConcluidaEm });
    }
}
