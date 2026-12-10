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
        // Padrão no banco = a Lia: toda história anterior à entrega 20 é da Lia (ADR 021).
        historia.Property(h => h.ProtagonistaId).HasDefaultValue(Usuario.ProtagonistaPadraoId);
        historia.HasOne(h => h.Protagonista).WithMany().HasForeignKey(h => h.ProtagonistaId).OnDelete(DeleteBehavior.Restrict);
        historia.HasOne<Historia>().WithMany().HasForeignKey(h => h.HistoriaOriginalId).OnDelete(DeleteBehavior.Restrict);
        historia.HasIndex(h => new { h.TemaId, h.Origem, h.Situacao });
        historia.HasIndex(h => new { h.DegrauId, h.Origem, h.Situacao });

        var entrega08 = new DateTime(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc);
        var entrega15 = new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc);
        var entrega16 = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc);
        var entrega17 = new DateTime(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc);
        var entrega18 = new DateTime(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
        var entrega20 = new DateTime(2026, 12, 9, 18, 0, 0, DateTimeKind.Utc);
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
            Base(1312, temaId: 14, degrauId: 42, HistoriaBaseDoCineclubeFinal.Titulo, HistoriaBaseDoCineclubeFinal.Json, entrega18),
            // Entrega 20 (ADR 021): a versão do Noah de cada história-base, na mesma ordem (2001–2004 ↔ 1–4, 2005–2012 ↔ 1001–1008,
            // 2013–2018 ↔ 1101–1106, 2019–2030 ↔ 1201–1212, 2031–2042 ↔ 1301–1312). Mesmos passos, respostas e título; nome,
            // falante, pronomes e concordância do protagonista trocados. Conta como a mesma história que a original no progresso.
            VersaoDoNoah(2001, original: 1, temaId: 1, degrauId: 1, HistoriaBaseDoCafe.Titulo, HistoriaBaseDoCafe.JsonDoNoah, entrega20),
            VersaoDoNoah(2002, original: 2, temaId: 2, degrauId: 4, HistoriaBaseDoRestaurante.Titulo, HistoriaBaseDoRestaurante.JsonDoNoah, entrega20),
            VersaoDoNoah(2003, original: 3, temaId: 3, degrauId: 7, HistoriaBaseDaSaude.Titulo, HistoriaBaseDaSaude.JsonDoNoah, entrega20),
            VersaoDoNoah(2004, original: 4, temaId: 4, degrauId: 10, HistoriaBaseDoTrabalho.Titulo, HistoriaBaseDoTrabalho.JsonDoNoah, entrega20),
            VersaoDoNoah(2005, original: 1001, temaId: 1, degrauId: 2, HistoriaBaseDoCafeEscolher.Titulo, HistoriaBaseDoCafeEscolher.JsonDoNoah, entrega20),
            VersaoDoNoah(2006, original: 1002, temaId: 1, degrauId: 3, HistoriaBaseDoCafeResolver.Titulo, HistoriaBaseDoCafeResolver.JsonDoNoah, entrega20),
            VersaoDoNoah(2007, original: 1003, temaId: 2, degrauId: 5, HistoriaBaseDoRestauranteOpinar.Titulo, HistoriaBaseDoRestauranteOpinar.JsonDoNoah, entrega20),
            VersaoDoNoah(2008, original: 1004, temaId: 2, degrauId: 6, HistoriaBaseDoRestauranteReclamar.Titulo, HistoriaBaseDoRestauranteReclamar.JsonDoNoah, entrega20),
            VersaoDoNoah(2009, original: 1005, temaId: 3, degrauId: 8, HistoriaBaseDaSaudePosologia.Titulo, HistoriaBaseDaSaudePosologia.JsonDoNoah, entrega20),
            VersaoDoNoah(2010, original: 1006, temaId: 3, degrauId: 9, HistoriaBaseDaSaudeRemarcar.Titulo, HistoriaBaseDaSaudeRemarcar.JsonDoNoah, entrega20),
            VersaoDoNoah(2011, original: 1007, temaId: 4, degrauId: 11, HistoriaBaseDoTrabalhoPedirAjuda.Titulo, HistoriaBaseDoTrabalhoPedirAjuda.JsonDoNoah, entrega20),
            VersaoDoNoah(2012, original: 1008, temaId: 4, degrauId: 12, HistoriaBaseDoTrabalhoReunioes.Titulo, HistoriaBaseDoTrabalhoReunioes.JsonDoNoah, entrega20),
            VersaoDoNoah(2013, original: 1101, temaId: 5, degrauId: 13, HistoriaBaseDoMercado.Titulo, HistoriaBaseDoMercado.JsonDoNoah, entrega20),
            VersaoDoNoah(2014, original: 1102, temaId: 5, degrauId: 14, HistoriaBaseDoMercadoQuantidades.Titulo, HistoriaBaseDoMercadoQuantidades.JsonDoNoah, entrega20),
            VersaoDoNoah(2015, original: 1103, temaId: 5, degrauId: 15, HistoriaBaseDoMercadoCaixa.Titulo, HistoriaBaseDoMercadoCaixa.JsonDoNoah, entrega20),
            VersaoDoNoah(2016, original: 1104, temaId: 6, degrauId: 16, HistoriaBaseDaEstacao.Titulo, HistoriaBaseDaEstacao.JsonDoNoah, entrega20),
            VersaoDoNoah(2017, original: 1105, temaId: 6, degrauId: 17, HistoriaBaseDaEstacaoDirecoes.Titulo, HistoriaBaseDaEstacaoDirecoes.JsonDoNoah, entrega20),
            VersaoDoNoah(2018, original: 1106, temaId: 6, degrauId: 18, HistoriaBaseDaEstacaoAtraso.Titulo, HistoriaBaseDaEstacaoAtraso.JsonDoNoah, entrega20),
            VersaoDoNoah(2019, original: 1201, temaId: 7, degrauId: 19, HistoriaBaseDoHotel.Titulo, HistoriaBaseDoHotel.JsonDoNoah, entrega20),
            VersaoDoNoah(2020, original: 1202, temaId: 7, degrauId: 20, HistoriaBaseDoHotelReclamar.Titulo, HistoriaBaseDoHotelReclamar.JsonDoNoah, entrega20),
            VersaoDoNoah(2021, original: 1203, temaId: 7, degrauId: 21, HistoriaBaseDoHotelPasseios.Titulo, HistoriaBaseDoHotelPasseios.JsonDoNoah, entrega20),
            VersaoDoNoah(2022, original: 1204, temaId: 8, degrauId: 22, HistoriaBaseDaEntrevista.Titulo, HistoriaBaseDaEntrevista.JsonDoNoah, entrega20),
            VersaoDoNoah(2023, original: 1205, temaId: 8, degrauId: 23, HistoriaBaseDaEntrevistaPerguntas.Titulo, HistoriaBaseDaEntrevistaPerguntas.JsonDoNoah, entrega20),
            VersaoDoNoah(2024, original: 1206, temaId: 8, degrauId: 24, HistoriaBaseDaEntrevistaProposta.Titulo, HistoriaBaseDaEntrevistaProposta.JsonDoNoah, entrega20),
            VersaoDoNoah(2025, original: 1207, temaId: 9, degrauId: 25, HistoriaBaseDaConsulta.Titulo, HistoriaBaseDaConsulta.JsonDoNoah, entrega20),
            VersaoDoNoah(2026, original: 1208, temaId: 9, degrauId: 26, HistoriaBaseDaConsultaAcidente.Titulo, HistoriaBaseDaConsultaAcidente.JsonDoNoah, entrega20),
            VersaoDoNoah(2027, original: 1209, temaId: 9, degrauId: 27, HistoriaBaseDaConsultaTratamento.Titulo, HistoriaBaseDaConsultaTratamento.JsonDoNoah, entrega20),
            VersaoDoNoah(2028, original: 1210, temaId: 10, degrauId: 28, HistoriaBaseDoApartamento.Titulo, HistoriaBaseDoApartamento.JsonDoNoah, entrega20),
            VersaoDoNoah(2029, original: 1211, temaId: 10, degrauId: 29, HistoriaBaseDoApartamentoDecidir.Titulo, HistoriaBaseDoApartamentoDecidir.JsonDoNoah, entrega20),
            VersaoDoNoah(2030, original: 1212, temaId: 10, degrauId: 30, HistoriaBaseDoApartamentoContrato.Titulo, HistoriaBaseDoApartamentoContrato.JsonDoNoah, entrega20),
            VersaoDoNoah(2031, original: 1301, temaId: 11, degrauId: 31, HistoriaBaseDoJornal.Titulo, HistoriaBaseDoJornal.JsonDoNoah, entrega20),
            VersaoDoNoah(2032, original: 1302, temaId: 11, degrauId: 32, HistoriaBaseDoJornalEntrevistar.Titulo, HistoriaBaseDoJornalEntrevistar.JsonDoNoah, entrega20),
            VersaoDoNoah(2033, original: 1303, temaId: 11, degrauId: 33, HistoriaBaseDoJornalPublicar.Titulo, HistoriaBaseDoJornalPublicar.JsonDoNoah, entrega20),
            VersaoDoNoah(2034, original: 1304, temaId: 12, degrauId: 34, HistoriaBaseDaAssembleia.Titulo, HistoriaBaseDaAssembleia.JsonDoNoah, entrega20),
            VersaoDoNoah(2035, original: 1305, temaId: 12, degrauId: 35, HistoriaBaseDaAssembleiaArgumentar.Titulo, HistoriaBaseDaAssembleiaArgumentar.JsonDoNoah, entrega20),
            VersaoDoNoah(2036, original: 1306, temaId: 12, degrauId: 36, HistoriaBaseDaAssembleiaAcordo.Titulo, HistoriaBaseDaAssembleiaAcordo.JsonDoNoah, entrega20),
            VersaoDoNoah(2037, original: 1307, temaId: 13, degrauId: 37, HistoriaBaseDoEscritorio.Titulo, HistoriaBaseDoEscritorio.JsonDoNoah, entrega20),
            VersaoDoNoah(2038, original: 1308, temaId: 13, degrauId: 38, HistoriaBaseDoEscritorioNegociar.Titulo, HistoriaBaseDoEscritorioNegociar.JsonDoNoah, entrega20),
            VersaoDoNoah(2039, original: 1309, temaId: 13, degrauId: 39, HistoriaBaseDoEscritorioFeedback.Titulo, HistoriaBaseDoEscritorioFeedback.JsonDoNoah, entrega20),
            VersaoDoNoah(2040, original: 1310, temaId: 14, degrauId: 40, HistoriaBaseDoCineclube.Titulo, HistoriaBaseDoCineclube.JsonDoNoah, entrega20),
            VersaoDoNoah(2041, original: 1311, temaId: 14, degrauId: 41, HistoriaBaseDoCineclubeCriticar.Titulo, HistoriaBaseDoCineclubeCriticar.JsonDoNoah, entrega20),
            VersaoDoNoah(2042, original: 1312, temaId: 14, degrauId: 42, HistoriaBaseDoCineclubeFinal.Titulo, HistoriaBaseDoCineclubeFinal.JsonDoNoah, entrega20));
    }

    /// A versão do Noah de uma história-base da Lia (`original`): mesmo tema, degrau e título.
    private static object VersaoDoNoah(int id, int original, int temaId, int degrauId, string titulo, string json, DateTime criadaEm)
        => Base(id, temaId, degrauId, titulo, json, criadaEm, IdDoNoah, original);

    /// O Noah, segundo protagonista (seed de `Personagens`).
    public const int IdDoNoah = 29;

    /// Uma história-base escrita à mão (sem usuário, pronta para jogar). `degrauId` precisa ser um degrau de `temaId`.
    private static object Base(
        int id, int temaId, int degrauId, string titulo, string json, DateTime criadaEm,
        int protagonistaId = Usuario.ProtagonistaPadraoId, int? historiaOriginalId = null) => new
    {
        Id = id,
        TemaId = temaId,
        DegrauId = degrauId,
        UsuarioId = (int?)null,
        ProtagonistaId = protagonistaId,
        HistoriaOriginalId = historiaOriginalId,
        Origem = OrigemDaHistoria.Base,
        Situacao = SituacaoDaHistoria.Pronta,
        Titulo = titulo,
        // Normaliza o final de linha: a raw string herda o CRLF/LF do checkout e a seed precisa ser estável.
        Conteudo = json.ReplaceLineEndings("\n"),
        CriadaEm = criadaEm,
    };
}
