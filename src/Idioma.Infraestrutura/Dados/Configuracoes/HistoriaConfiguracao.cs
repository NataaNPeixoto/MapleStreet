using Idioma.Dominio.Entidades;
using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class HistoriaConfiguracao : IEntityTypeConfiguration<Historia>
{
    public void Configure(EntityTypeBuilder<Historia> historia)
    {
        historia.ToTable("Historias");
        historia.HasKey(h => h.Id);
        historia.Property(h => h.Titulo).HasMaxLength(200).IsRequired();
        historia.Property(h => h.Conteudo).IsRequired();
        historia.Property(h => h.Origem).HasConversion<string>().HasMaxLength(20);
        historia.Property(h => h.Situacao).HasConversion<string>().HasMaxLength(20);
        historia.HasOne(h => h.Tema).WithMany().HasForeignKey(h => h.TemaId);
        historia.HasOne<Usuario>().WithMany().HasForeignKey(h => h.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        historia.HasIndex(h => new { h.TemaId, h.Origem, h.Situacao });

        historia.HasData(new
        {
            Id = 1,
            TemaId = 1,
            UsuarioId = (int?)null,
            Origem = OrigemDaHistoria.Base,
            Situacao = SituacaoDaHistoria.Pronta,
            Titulo = HistoriaBaseDoCafe.Titulo,
            // Normaliza o final de linha: a raw string herda o CRLF/LF do checkout e a seed precisa ser estável.
            Conteudo = HistoriaBaseDoCafe.Json.ReplaceLineEndings("\n"),
            CriadaEm = new DateTime(2026, 11, 7, 0, 0, 0, DateTimeKind.Utc),
        });
    }
}
