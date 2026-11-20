using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class RegistroDeGeracaoConfiguracao : IEntityTypeConfiguration<RegistroDeGeracao>
{
    public void Configure(EntityTypeBuilder<RegistroDeGeracao> registro)
    {
        registro.ToTable("RegistrosDeGeracao");
        registro.HasKey(r => r.Id);
        registro.Property(r => r.Erros).HasMaxLength(RegistroDeGeracao.TamanhoMaximoDosErros).IsRequired();
        registro.HasOne<Tema>().WithMany().HasForeignKey(r => r.TemaId).OnDelete(DeleteBehavior.Restrict);
        registro.HasOne<Usuario>().WithMany().HasForeignKey(r => r.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        registro.HasOne(r => r.Historia).WithMany().HasForeignKey(r => r.HistoriaId).OnDelete(DeleteBehavior.Restrict);
        registro.HasIndex(r => new { r.TemaId, r.CriadoEm });
    }
}
