using Idioma.Dominio.Historias;

namespace Idioma.Testes.Dominio;

public class VerificadorDeRespostasTestes
{
    private static readonly Fala FalaQualquer = new("lia", Emocao.Feliz, [new Trecho("Hi", "Oi")]);
    private static readonly PassoDeCompreensao Compreensao = new("hi", "P?", ["A", "B", "C"], 1);
    private static readonly PassoDeCompletar Completar = new("you're", "Complete", "Thanks,", ".", ["you're welcome", "no problem"], "", FalaQualquer);

    [Theory]
    [InlineData("  ARE! ", "are")]
    [InlineData("You’re", "you're")]
    [InlineData("café", "cafe")]
    [InlineData("Room 7", "room 7")]
    [InlineData("Here  you're", "here you're")]
    [InlineData("You`re", "you're")]
    [InlineData("You´re", "you're")]
    [InlineData("Youʼre", "you're")]
    [InlineData("", "")]
    // Como no front, só as marcas de U+0300 a U+036F somem; as demais viram espaço.
    [InlineData("a\u0483b", "a b")]
    public void Normaliza_como_o_front(string texto, string esperado)
    {
        Assert.Equal(esperado, VerificadorDeRespostas.Normalizar(texto));
    }

    [Fact]
    public void Reconhece_interacoes_e_o_termo_de_cada_uma()
    {
        Assert.True(VerificadorDeRespostas.EhInteracao(Compreensao));
        Assert.True(VerificadorDeRespostas.EhInteracao(Completar));
        Assert.False(VerificadorDeRespostas.EhInteracao(new PassoDeNarracao("N")));
        Assert.False(VerificadorDeRespostas.EhInteracao(new PassoDeFala("lia", Emocao.Feliz, [])));
        Assert.Equal("hi", VerificadorDeRespostas.TermoDa(Compreensao));
    }

    [Fact]
    public void Opcao_so_vale_com_o_indice_certo()
    {
        Assert.True(VerificadorDeRespostas.EstaCorreta(Compreensao, new RespostaDada(1, null)));
        Assert.False(VerificadorDeRespostas.EstaCorreta(Compreensao, new RespostaDada(0, null)));
        Assert.False(VerificadorDeRespostas.EstaCorreta(Compreensao, new RespostaDada(null, "B")));
    }

    [Theory]
    [InlineData("You’re welcome!", true)]
    [InlineData("no problem", true)]
    [InlineData("welcome", false)]
    [InlineData("!!", false)]
    [InlineData("", false)]
    public void Completar_aceita_qualquer_resposta_da_lista_normalizada(string texto, bool esperado)
    {
        Assert.Equal(esperado, VerificadorDeRespostas.EstaCorreta(Completar, new RespostaDada(null, texto)));
    }

    [Fact]
    public void Completar_nao_aceita_opcao()
    {
        Assert.False(VerificadorDeRespostas.EstaCorreta(Completar, new RespostaDada(0, null)));
    }

    [Fact]
    public void Passo_que_nao_e_interacao_e_rejeitado()
    {
        Assert.Throws<ArgumentException>(() => VerificadorDeRespostas.EstaCorreta(new PassoDeNarracao("N"), new RespostaDada(0, null)));
    }
}
