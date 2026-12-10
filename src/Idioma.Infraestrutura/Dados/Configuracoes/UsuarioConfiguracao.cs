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
        // Padrão no banco = a Lia e sem escolha pendente: as contas anteriores à entrega 20 ficam com a Lia sem perguntar (ADR 021).
        usuario.Property(u => u.ProtagonistaId).HasDefaultValue(Usuario.ProtagonistaPadraoId);
        usuario.HasOne(u => u.Protagonista).WithMany().HasForeignKey(u => u.ProtagonistaId).OnDelete(DeleteBehavior.Restrict);

        usuario.HasData(new
        {
            Id = 1,
            Nome = "Natan",
            NivelAtualId = 1,
            ProtagonistaId = Usuario.ProtagonistaPadraoId,
            EscolhaDeProtagonistaPendente = false,
            CriadoEm = new DateTime(2026, 11, 6, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
