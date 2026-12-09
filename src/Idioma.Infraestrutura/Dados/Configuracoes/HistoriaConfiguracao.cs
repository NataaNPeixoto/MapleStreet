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
        var entrega16 = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc);
        var entrega17 = new DateTime(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc);
        var entrega18 = new DateTime(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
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
            Base(1008, temaId: 4, degrauId: 12, HistoriaBaseDoTrabalhoReunioes.Titulo, HistoriaBaseDoTrabalhoReunioes.Json, entrega15),
            // Mercado e Estação (entrega 16). Ids a partir de 1101, não 1009: depois da entrega 15 a identidade do banco
            // real continua de 1009, e as histórias geradas antes desta migration ocupariam esses ids.
            Base(1101, temaId: 5, degrauId: 13, HistoriaBaseDoMercado.Titulo, HistoriaBaseDoMercado.Json, entrega16),
            Base(1102, temaId: 5, degrauId: 14, HistoriaBaseDoMercadoQuantidades.Titulo, HistoriaBaseDoMercadoQuantidades.Json, entrega16),
            Base(1103, temaId: 5, degrauId: 15, HistoriaBaseDoMercadoCaixa.Titulo, HistoriaBaseDoMercadoCaixa.Json, entrega16),
            Base(1104, temaId: 6, degrauId: 16, HistoriaBaseDaEstacao.Titulo, HistoriaBaseDaEstacao.Json, entrega16),
            Base(1105, temaId: 6, degrauId: 17, HistoriaBaseDaEstacaoDirecoes.Titulo, HistoriaBaseDaEstacaoDirecoes.Json, entrega16),
            Base(1106, temaId: 6, degrauId: 18, HistoriaBaseDaEstacaoAtraso.Titulo, HistoriaBaseDaEstacaoAtraso.Json, entrega16),
            // B1 — Maple Avenue (entrega 17). Ids a partir de 1201 (uma centena livre, como no ADR 017): perguntas em inglês,
            // escuta da frase inteira e de 10 a 16 falas.
            Base(1201, temaId: 7, degrauId: 19, HistoriaBaseDoHotel.Titulo, HistoriaBaseDoHotel.Json, entrega17),
            Base(1202, temaId: 7, degrauId: 20, HistoriaBaseDoHotelReclamar.Titulo, HistoriaBaseDoHotelReclamar.Json, entrega17),
            Base(1203, temaId: 7, degrauId: 21, HistoriaBaseDoHotelPasseios.Titulo, HistoriaBaseDoHotelPasseios.Json, entrega17),
            Base(1204, temaId: 8, degrauId: 22, HistoriaBaseDaEntrevista.Titulo, HistoriaBaseDaEntrevista.Json, entrega17),
            Base(1205, temaId: 8, degrauId: 23, HistoriaBaseDaEntrevistaPerguntas.Titulo, HistoriaBaseDaEntrevistaPerguntas.Json, entrega17),
            Base(1206, temaId: 8, degrauId: 24, HistoriaBaseDaEntrevistaProposta.Titulo, HistoriaBaseDaEntrevistaProposta.Json, entrega17),
            Base(1207, temaId: 9, degrauId: 25, HistoriaBaseDaConsulta.Titulo, HistoriaBaseDaConsulta.Json, entrega17),
            Base(1208, temaId: 9, degrauId: 26, HistoriaBaseDaConsultaAcidente.Titulo, HistoriaBaseDaConsultaAcidente.Json, entrega17),
            Base(1209, temaId: 9, degrauId: 27, HistoriaBaseDaConsultaTratamento.Titulo, HistoriaBaseDaConsultaTratamento.Json, entrega17),
            Base(1210, temaId: 10, degrauId: 28, HistoriaBaseDoApartamento.Titulo, HistoriaBaseDoApartamento.Json, entrega17),
            Base(1211, temaId: 10, degrauId: 29, HistoriaBaseDoApartamentoDecidir.Titulo, HistoriaBaseDoApartamentoDecidir.Json, entrega17),
            Base(1212, temaId: 10, degrauId: 30, HistoriaBaseDoApartamentoContrato.Titulo, HistoriaBaseDoApartamentoContrato.Json, entrega17),
            // B2 — Maple Heights (entrega 18). Ids a partir de 1301: narração e perguntas em inglês, escuta da fala inteira
            // e de 12 a 18 falas.
            Base(1301, temaId: 11, degrauId: 31, HistoriaBaseDoJornal.Titulo, HistoriaBaseDoJornal.Json, entrega18),
            Base(1302, temaId: 11, degrauId: 32, HistoriaBaseDoJornalEntrevistar.Titulo, HistoriaBaseDoJornalEntrevistar.Json, entrega18),
            Base(1303, temaId: 11, degrauId: 33, HistoriaBaseDoJornalPublicar.Titulo, HistoriaBaseDoJornalPublicar.Json, entrega18),
            Base(1304, temaId: 12, degrauId: 34, HistoriaBaseDaAssembleia.Titulo, HistoriaBaseDaAssembleia.Json, entrega18),
            Base(1305, temaId: 12, degrauId: 35, HistoriaBaseDaAssembleiaArgumentar.Titulo, HistoriaBaseDaAssembleiaArgumentar.Json, entrega18),
            Base(1306, temaId: 12, degrauId: 36, HistoriaBaseDaAssembleiaAcordo.Titulo, HistoriaBaseDaAssembleiaAcordo.Json, entrega18),
            Base(1307, temaId: 13, degrauId: 37, HistoriaBaseDoEscritorio.Titulo, HistoriaBaseDoEscritorio.Json, entrega18),
            Base(1308, temaId: 13, degrauId: 38, HistoriaBaseDoEscritorioNegociar.Titulo, HistoriaBaseDoEscritorioNegociar.Json, entrega18),
            Base(1309, temaId: 13, degrauId: 39, HistoriaBaseDoEscritorioFeedback.Titulo, HistoriaBaseDoEscritorioFeedback.Json, entrega18),
            Base(1310, temaId: 14, degrauId: 40, HistoriaBaseDoCineclube.Titulo, HistoriaBaseDoCineclube.Json, entrega18),
            Base(1311, temaId: 14, degrauId: 41, HistoriaBaseDoCineclubeCriticar.Titulo, HistoriaBaseDoCineclubeCriticar.Json, entrega18),
            Base(1312, temaId: 14, degrauId: 42, HistoriaBaseDoCineclubeFinal.Titulo, HistoriaBaseDoCineclubeFinal.Json, entrega18));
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
