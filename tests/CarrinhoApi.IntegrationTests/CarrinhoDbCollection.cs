namespace CarrinhoApi.IntegrationTests;

/// <summary>
/// Coleção compartilhando uma única <see cref="CarrinhoApiFactory"/> entre todas
/// as classes de teste. Garante uma única database efêmera e execução serial
/// (evita interferência entre testes que mexem na mesma tabela).
/// </summary>
[CollectionDefinition(Name)]
public sealed class CarrinhoDbCollection : ICollectionFixture<CarrinhoApiFactory>
{
    public const string Name = "CarrinhoDb";
}
