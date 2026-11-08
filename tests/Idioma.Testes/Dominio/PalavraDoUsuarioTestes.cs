using Idioma.Dominio.Entidades;

namespace Idioma.Testes.Dominio;

public class PalavraDoUsuarioTestes
{
    [Theory]
    [InlineData(1, 0, false)]
    [InlineData(1, 1, true)]
    [InlineData(4, 1, true)]
    [InlineData(5, 1, false)]
    [InlineData(0, 0, false)]
    public void Precisa_de_reforco_com_erro_e_taxa_de_ao_menos_25_por_cento(int vistas, int erros, bool esperado)
    {
        var palavra = new PalavraDoUsuario { VezesVista = vistas, VezesErrada = erros };

        Assert.Equal(esperado, palavra.PrecisaDeReforco);
    }

    [Fact]
    public void Registrar_vista_soma_e_guarda_a_data()
    {
        var palavra = new PalavraDoUsuario();
        var quando = new DateTime(2026, 11, 7, 12, 0, 0, DateTimeKind.Utc);

        palavra.RegistrarVista(quando);
        palavra.RegistrarErro();

        Assert.Equal(1, palavra.VezesVista);
        Assert.Equal(1, palavra.VezesErrada);
        Assert.Equal(quando, palavra.UltimaVez);
    }

    [Fact]
    public void Termo_e_normalizado_em_minusculas()
    {
        Assert.Equal("cinnamon latte", PalavraDoUsuario.NormalizarTermo("  Cinnamon Latte "));
    }
}
