using Idioma.Aplicacao.Niveis;
using Idioma.Dominio.Historias;

namespace Idioma.Testes.Aplicacao;

/// A ajuda que vai ao front e as regras que vão ao prompt e ao validador saem das mesmas colunas do nível (ADR 018 e 019).
public class AjudaDoNivelTestes
{
    [Fact]
    public void No_A2_a_ajuda_e_toda_falsa()
    {
        Assert.Equal(new AjudaDto(false, false, false, false, false, false, false), AjudaDto.De(NiveisDeTeste.A2()));
    }

    [Fact]
    public void No_B2_a_ajuda_traz_traducao_so_no_resumo_escuta_da_fala_inteira_e_narracao_em_ingles()
    {
        Assert.Equal(
            new AjudaDto(PerguntasEmIngles: true, TraducaoEscondida: true, DevagarSoDepoisDeOuvir: true, EscutaFraseInteira: true,
                TraducaoSoNoResumo: true, EscutaFalaInteira: true, NarracaoEmIngles: true),
            AjudaDto.De(NiveisDeTeste.B2()));
    }

    [Fact]
    public void No_B2_as_regras_da_historia_pedem_a_fala_inteira_a_narracao_em_ingles_e_12_a_18_falas()
    {
        Assert.Equal(
            new RegrasDaHistoria(PerguntasEmIngles: true, EscutaFraseInteira: true, MinimoDeFalas: 12, MaximoDeFalas: 18, EscutaFalaInteira: true, NarracaoEmIngles: true),
            NiveisDeTeste.B2().RegrasParaHistorias());
    }
}
