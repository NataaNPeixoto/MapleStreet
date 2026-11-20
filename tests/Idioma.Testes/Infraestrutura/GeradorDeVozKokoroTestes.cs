using Idioma.Aplicacao.Audios;
using Idioma.Infraestrutura.Voz;

namespace Idioma.Testes.Infraestrutura;

/// Testa só a tokenização (MisakiSharp) e a busca de voz do GeradorDeVozKokoro: partes puras que
/// não dependem do modelo ONNX, então os testes não carregam o modelo real (nenhum é chamado).
public class GeradorDeVozKokoroTestes
{
    [Theory]
    [InlineData("😀😀😀")]
    [InlineData("Hi 😀")]
    public void Texto_que_o_fonemizador_nao_processa_lanca_texto_ou_voz_invalidos(string texto)
    {
        var erro = Assert.Throws<TextoOuVozInvalidos>(() => GeradorDeVozKokoro.Tokenizar(texto));
        Assert.Contains("fala", erro.Message);
    }

    [Theory]
    [InlineData("你好")]
    [InlineData("   ")]
    public void Texto_sem_nenhum_fonema_reconhecido_lanca_texto_ou_voz_invalidos(string texto)
    {
        Assert.Throws<TextoOuVozInvalidos>(() => GeradorDeVozKokoro.Tokenizar(texto));
    }

    [Fact]
    public void Texto_valido_tokeniza_sem_lancar()
    {
        var tokens = GeradorDeVozKokoro.Tokenizar("Hello there.");

        Assert.NotEmpty(tokens);
    }

    [Fact]
    public void Voz_inexistente_lanca_texto_ou_voz_invalidos_em_vez_de_argument_exception()
    {
        var erro = Assert.Throws<TextoOuVozInvalidos>(() => GeradorDeVozKokoro.ObterVoz("voz-que-nao-existe"));
        Assert.Contains("voz-que-nao-existe", erro.Message);
    }
}
