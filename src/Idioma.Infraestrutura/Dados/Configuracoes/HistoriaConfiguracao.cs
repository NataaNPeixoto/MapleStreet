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
        historia.HasOne(h => h.Degrau).WithMany().HasForeignKey(h => h.DegrauId).OnDelete(DeleteBehavior.Restrict);
        historia.HasOne<Usuario>().WithMany().HasForeignKey(h => h.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        historia.HasIndex(h => new { h.TemaId, h.Origem, h.Situacao });
        historia.HasIndex(h => new { h.DegrauId, h.Origem, h.Situacao });

        var entrega08 = new DateTime(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc);
        var entrega15 = new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc);
        historia.HasData(
            // Degrau 1 de cada lugar (até a entrega 14, a única história-base do tema).
            Base(1, temaId: 1, degrauId: 1, HistoriaBaseDoCafe.Titulo, HistoriaBaseDoCafe.Json, new DateTime(2026, 11, 7, 0, 0, 0, DateTimeKind.Utc)),
            Base(2, temaId: 2, degrauId: 4, HistoriaBaseDoRestaurante.Titulo, HistoriaBaseDoRestaurante.Json, entrega08),
            Base(3, temaId: 3, degrauId: 7, HistoriaBaseDaSaude.Titulo, HistoriaBaseDaSaude.Json, entrega08),
            Base(4, temaId: 4, degrauId: 10, HistoriaBaseDoTrabalho.Titulo, HistoriaBaseDoTrabalho.Json, entrega08),
            // Degraus 2 e 3 (entrega 15). Ids a partir de 1001: o banco real já tinha histórias geradas
            // com ids baixos (identidade), e a seed com ids 5 a 12 colidiria com elas.
            Base(1001, temaId: 1, degrauId: 2, HistoriaBaseDoCafeEscolher.Titulo, HistoriaBaseDoCafeEscolher.Json, entrega15),
            Base(1002, temaId: 1, degrauId: 3, HistoriaBaseDoCafeResolver.Titulo, HistoriaBaseDoCafeResolver.Json, entrega15),
            Base(1003, temaId: 2, degrauId: 5, HistoriaBaseDoRestauranteOpinar.Titulo, HistoriaBaseDoRestauranteOpinar.Json, entrega15),
            Base(1004, temaId: 2, degrauId: 6, HistoriaBaseDoRestauranteReclamar.Titulo, HistoriaBaseDoRestauranteReclamar.Json, entrega15),
            Base(1005, temaId: 3, degrauId: 8, HistoriaBaseDaSaudePosologia.Titulo, HistoriaBaseDaSaudePosologia.Json, entrega15),
            Base(1006, temaId: 3, degrauId: 9, HistoriaBaseDaSaudeRemarcar.Titulo, HistoriaBaseDaSaudeRemarcar.Json, entrega15),
            Base(1007, temaId: 4, degrauId: 11, HistoriaBaseDoTrabalhoPedirAjuda.Titulo, HistoriaBaseDoTrabalhoPedirAjuda.Json, entrega15),
            Base(1008, temaId: 4, degrauId: 12, HistoriaBaseDoTrabalhoReunioes.Titulo, HistoriaBaseDoTrabalhoReunioes.Json, entrega15));
    }

    /// Uma história-base escrita à mão (sem usuário, pronta para jogar). `degrauId` precisa ser um degrau de `temaId`.
    private static object Base(int id, int temaId, int degrauId, string titulo, string json, DateTime criadaEm) => new
    {
        Id = id,
        TemaId = temaId,
        DegrauId = degrauId,
        UsuarioId = (int?)null,
        Origem = OrigemDaHistoria.Base,
        Situacao = SituacaoDaHistoria.Pronta,
        Titulo = titulo,
        // Normaliza o final de linha: a raw string herda o CRLF/LF do checkout e a seed precisa ser estável.
        Conteudo = json.ReplaceLineEndings("\n"),
        CriadaEm = criadaEm,
    };
}
