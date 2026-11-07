using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> usuario)
    {
        usuario.ToTable("Usuarios");
        usuario.HasKey(u => u.Id);
        usuario.Property(u => u.Nome).HasMaxLength(80).IsRequired();
        usuario.HasOne(u => u.NivelAtual).WithMany().HasForeignKey(u => u.NivelAtualId).OnDelete(DeleteBehavior.Restrict);

        usuario.HasData(new
        {
            Id = 1,
            Nome = "Natan",
            NivelAtualId = 1,
            CriadoEm = new DateTime(2026, 11, 6, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
