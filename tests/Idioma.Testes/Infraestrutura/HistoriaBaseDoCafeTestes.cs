using Idioma.Dominio.Historias;
using Idioma.Infraestrutura.Dados.HistoriasBase;

namespace Idioma.Testes.Infraestrutura;

public class HistoriaBaseDoCafeTestes
{
    private static readonly ConteudoDaHistoria Conteudo = SerializacaoDaHistoria.Ler(HistoriaBaseDoCafe.Json);

    [Fact]
    public void Comeca_com_narracao_e_termina_com_fala()
    {
        Assert.IsType<PassoDeNarracao>(Conteudo.Passos[0]);
        Assert.IsType<PassoDeFala>(Conteudo.Passos[^1]);
    }

    [Fact]
    public void Tem_uma_interacao_de_cada_tipo_e_nunca_duas_seguidas()
    {
        static bool EhInteracao(Passo passo) => passo is PassoDeCompreensao or PassoSuaVez or PassoDeEscuta or PassoDeCompletar;

        Assert.Single(Conteudo.Passos.OfType<PassoDeCompreensao>());
        Assert.Single(Conteudo.Passos.OfType<PassoSuaVez>());
        Assert.Single(Conteudo.Passos.OfType<PassoDeEscuta>());
        Assert.Single(Conteudo.Passos.OfType<PassoDeCompletar>());
        for (var indice = 1; indice < Conteudo.Passos.Count; indice++)
        {
            Assert.False(EhInteracao(Conteudo.Passos[indice]) && EhInteracao(Conteudo.Passos[indice - 1]), $"Interações seguidas no passo {indice}.");
        }
    }

    [Fact]
    public void So_falam_os_participantes_do_tema_e_o_audio_da_escuta_ja_foi_dito()
    {
        var falas = Conteudo.Passos.OfType<PassoDeFala>().Select(f => f.Falante)
            .Concat(Conteudo.Passos.OfType<PassoSuaVez>().Select(p => p.FalaSeguinte.Falante))
            .Concat(Conteudo.Passos.OfType<PassoDeCompletar>().Select(p => p.FalaSeguinte.Falante))
            .Concat(Conteudo.Passos.OfType<PassoDeEscuta>().Select(p => p.Falante));
        Assert.All(falas, falante => Assert.Contains(falante, new[] { "lia", "marcus" }));

        var indiceDaEscuta = Conteudo.Passos.ToList().FindIndex(p => p is PassoDeEscuta);
        var escuta = (PassoDeEscuta)Conteudo.Passos[indiceDaEscuta];
        var falasAnteriores = Conteudo.Passos.Take(indiceDaEscuta).OfType<PassoDeFala>()
            .Select(f => string.Join(' ', f.Trechos.Select(t => t.En)));
        Assert.Contains(falasAnteriores, texto => texto.Contains(escuta.Audio));
    }
}
