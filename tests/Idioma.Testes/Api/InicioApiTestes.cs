using System.Net.Http.Json;
using Idioma.Aplicacao.Inicio;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class InicioApiTestes(FabricaDaApi fabrica)
{
    [Fact]
    public async Task Inicio_retorna_o_usuario_o_nivel_A2_e_os_quatro_temas_em_ordem()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var inicio = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");

        Assert.NotNull(inicio);
        Assert.Equal("Natan", inicio.Usuario.Nome);
        Assert.Equal("A2", inicio.Nivel.Codigo);
        Assert.Equal(new[] { "cafe", "restaurante", "saude", "trabalho" }, inicio.Temas.Select(t => t.Codigo));
        Assert.Equal(new[] { "lia", "marcus" }, inicio.Temas[0].Personagens.Select(p => p.Codigo));
        Assert.All(inicio.Temas, tema => Assert.True(tema.TemHistoria, $"{tema.Codigo} sem história-base."));
        Assert.Equal(("B1", "Intermediário"), (inicio.ProximoNivel!.Codigo, inicio.ProximoNivel.Nome));
    }
}
