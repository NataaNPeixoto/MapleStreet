namespace Idioma.Testes.Api;

/// Todas as classes de teste de API usam a mesma API e o mesmo banco IdiomaTestes, uma de cada vez.
[CollectionDefinition("Api")]
public sealed class ColecaoDaApi : ICollectionFixture<FabricaDaApi>
{
}
