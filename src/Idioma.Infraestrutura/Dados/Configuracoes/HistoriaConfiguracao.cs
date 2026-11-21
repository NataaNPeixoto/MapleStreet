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

        historia.HasData(
            Base(1, temaId: 1, HistoriaBaseDoCafe.Titulo, HistoriaBaseDoCafe.Json, new DateTime(2026, 11, 7, 0, 0, 0, DateTimeKind.Utc)),
            Base(2, temaId: 2, HistoriaBaseDoRestaurante.Titulo, HistoriaBaseDoRestaurante.Json, new DateTime(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc)),
            Base(3, temaId: 3, HistoriaBaseDaSaude.Titulo, HistoriaBaseDaSaude.Json, new DateTime(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc)),
            Base(4, temaId: 4, HistoriaBaseDoTrabalho.Titulo, HistoriaBaseDoTrabalho.Json, new DateTime(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc)));
    }

    /// Uma história-base escrita à mão (sem usuário, pronta para jogar).
    private static object Base(int id, int temaId, string titulo, string json, DateTime criadaEm) => new
    {
        Id = id,
        TemaId = temaId,
        UsuarioId = (int?)null,
        Origem = OrigemDaHistoria.Base,
        Situacao = SituacaoDaHistoria.Pronta,
        Titulo = titulo,
        // Normaliza o final de linha: a raw string herda o CRLF/LF do checkout e a seed precisa ser estável.
        Conteudo = json.ReplaceLineEndings("\n"),
        CriadaEm = criadaEm,
    };
}
