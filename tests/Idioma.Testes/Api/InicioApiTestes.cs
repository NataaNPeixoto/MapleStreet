using System.Net.Http.Json;
using System.Text.Json;
using Idioma.Aplicacao.Inicio;

namespace Idioma.Testes.Api;

[Collection("Api")]
public class InicioApiTestes(FabricaDaApi fabrica)
{
    [Fact]
    public async Task Inicio_retorna_o_usuario_o_nivel_A2_e_os_seis_lugares_em_ordem()
    {
        var cliente = await fabrica.CriarClienteDoNatan();

        var inicio = await cliente.GetFromJsonAsync<InicioDto>("/api/inicio");

        Assert.NotNull(inicio);
        Assert.Equal("Natan", inicio.Usuario.Nome);
        Assert.Equal("A2", inicio.Nivel.Codigo);
        Assert.Equal(new[] { "cafe", "restaurante", "saude", "trabalho", "mercado", "estacao" }, inicio.Temas.Select(t => t.Codigo));
        Assert.Equal(new[] { "lia", "marcus" }, inicio.Temas[0].Personagens.Select(p => p.Codigo));
        Assert.Equal(new[] { "lia", "grace", "caixa" }, inicio.Temas[4].Personagens.Select(p => p.Codigo));
        Assert.Equal(new[] { "lia", "theo", "bilheteiro" }, inicio.Temas[5].Personagens.Select(p => p.Codigo));
        Assert.Equal(("Mercado", "Estação"), (inicio.Temas[4].Nome, inicio.Temas[5].Nome));
        Assert.All(inicio.Temas, tema => Assert.True(tema.TemHistoria, $"{tema.Codigo} sem história-base."));
        Assert.Equal(("B1", "Intermediário"), (inicio.ProximoNivel!.Codigo, inicio.ProximoNivel.Nome));
    }

    [Fact]
    public async Task Inicio_informa_o_tema_cuja_historia_nova_esta_sendo_preparada()
    {
        var (cliente, nome) = await fabrica.CriarClienteComNovaConta();
        var usuarioId = await fabrica.UsuarioIdDe(nome);

        fabrica.FilaDeReserva.Preparar(usuarioId, "cafe");
        try
        {
            var json = await cliente.GetFromJsonAsync<JsonElement>("/api/inicio");

            var temas = json.GetProperty("temas").EnumerateArray()
                .ToDictionary(t => t.GetProperty("codigo").GetString()!, t => t.GetProperty("preparandoHistoria").GetBoolean());
            Assert.Equal(new Dictionary<string, bool> { ["cafe"] = true, ["restaurante"] = false, ["saude"] = false, ["trabalho"] = false, ["mercado"] = false, ["estacao"] = false }, temas);
            Assert.Equal("cafe", json.GetProperty("continuar").GetProperty("codigoDoTema").GetString());
            Assert.True(json.GetProperty("continuar").GetProperty("preparandoHistoria").GetBoolean());
        }
        finally
        {
            fabrica.FilaDeReserva.Concluir(usuarioId, "cafe");
        }
    }
}
