using Idioma.Aplicacao.Audios;
using Idioma.Infraestrutura.Voz;
using KokoroSharp;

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

    /// As vozes do KokoroSharp (pasta `voices`, copiada para a saída do build), carregadas uma vez.
    private static void CarregarVozes()
    {
        lock (typeof(GeradorDeVozKokoroTestes))
        {
            if (KokoroVoiceManager.Voices.Count == 0)
            {
                KokoroVoiceManager.LoadVoicesFromPath(Path.Combine(AppContext.BaseDirectory, "voices"));
            }
        }
    }

    [Fact]
    public void Voz_misturada_e_a_media_dos_estilos_das_duas_vozes()
    {
        CarregarVozes();
        var fenrir = GeradorDeVozKokoro.ObterVoz("am_fenrir").Features;
        var puck = GeradorDeVozKokoro.ObterVoz("am_puck").Features;

        var mistura = GeradorDeVozKokoro.ObterVoz("am_fenrir+am_puck").Features;

        Assert.Equal(fenrir.GetLength(0), mistura.GetLength(0));
        Assert.Equal(fenrir.GetLength(2), mistura.GetLength(2));
        Assert.Equal((fenrir[10, 0, 5] + puck[10, 0, 5]) / 2, mistura[10, 0, 5], 4);
        Assert.Equal((fenrir[200, 0, 100] + puck[200, 0, 100]) / 2, mistura[200, 0, 100], 4);
        Assert.NotEqual(fenrir[10, 0, 5], mistura[10, 0, 5]);
    }

    [Fact]
    public void Voz_misturada_aceita_pesos()
    {
        CarregarVozes();
        var fenrir = GeradorDeVozKokoro.ObterVoz("am_fenrir").Features;
        var puck = GeradorDeVozKokoro.ObterVoz("am_puck").Features;

        var mistura = GeradorDeVozKokoro.ObterVoz("am_fenrir*0.75+am_puck*0.25").Features;

        Assert.Equal(fenrir[10, 0, 5] * 0.75f + puck[10, 0, 5] * 0.25f, mistura[10, 0, 5], 4);
    }

    [Fact]
    public void A_mesma_mistura_e_montada_uma_vez_so()
    {
        CarregarVozes();

        Assert.Same(GeradorDeVozKokoro.ObterVoz("am_fenrir+am_puck"), GeradorDeVozKokoro.ObterVoz("am_fenrir+am_puck"));
    }

    [Theory]
    [InlineData("am_fenrir+voz-que-nao-existe")]
    [InlineData("am_fenrir+")]
    [InlineData("am_fenrir*abc+am_puck")]
    [InlineData("am_fenrir*0+am_puck*0")]
    public void Mistura_invalida_lanca_texto_ou_voz_invalidos(string voz)
    {
        CarregarVozes();

        Assert.Throws<TextoOuVozInvalidos>(() => GeradorDeVozKokoro.ObterVoz(voz));
    }

    /// Toda voz do seed existe no Kokoro (simples ou misturada): um erro de digitação só apareceria ao tocar a fala.
    [Fact]
    public void Toda_voz_do_seed_existe_no_kokoro()
    {
        CarregarVozes();

        var vozes = ElencoDosTemasTestes.VozesDosPersonagens();

        Assert.Equal("am_fenrir+am_puck", vozes["noah"]);
        Assert.All(vozes.Values, voz => Assert.NotNull(GeradorDeVozKokoro.ObterVoz(voz)));
    }

    /// Cada personagem tem uma voz só dele (a do Noah é uma mistura que ninguém mais usa).
    [Fact]
    public void Nenhuma_voz_se_repete_no_seed()
    {
        var vozes = ElencoDosTemasTestes.VozesDosPersonagens().Values.ToList();

        Assert.Equal(vozes.Count, vozes.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }
}
