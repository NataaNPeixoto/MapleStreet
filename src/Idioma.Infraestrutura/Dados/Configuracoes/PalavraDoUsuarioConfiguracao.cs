using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class PalavraDoUsuarioConfiguracao : IEntityTypeConfiguration<PalavraDoUsuario>
{
    public void Configure(EntityTypeBuilder<PalavraDoUsuario> palavra)
    {
        palavra.ToTable("PalavrasDosUsuarios");
        palavra.HasKey(p => new { p.UsuarioId, p.Termo });
        palavra.Property(p => p.Termo).HasMaxLength(100);
        palavra.Property(p => p.Traducao).HasMaxLength(200).IsRequired();
        palavra.Ignore(p => p.PrecisaDeReforco);
        palavra.HasOne<Usuario>().WithMany().HasForeignKey(p => p.UsuarioId).OnDelete(DeleteBehavior.Cascade);
    }
}
