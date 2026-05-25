using System.Net;
using System.Net.Http.Json;

namespace CarrinhoApi.IntegrationTests.Features;

[Collection(CarrinhoDbCollection.Name)]
public sealed class ObterCarrinhoTests(CarrinhoApiFactory factory) : IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.ResetItensAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC-1.1
    [Fact]
    public async Task Get_com_dois_itens_retorna_200_com_totais_corretos()
    {
        await factory.InserirItemAsync("Produto A", quantidade: 2, precoUnitario: 50.00m);
        await factory.InserirItemAsync("Produto B", quantidade: 3, precoUnitario: 10.00m);

        using var response = await _client.GetAsync("/api/carrinho");
        var carrinho = await response.Content.ReadFromJsonAsync<CarrinhoDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(carrinho);
        Assert.Equal(2, carrinho.Itens.Count);
        Assert.Equal(5, carrinho.TotalItens);          // 2 + 3
        Assert.Equal(130.00m, carrinho.ValorTotal);     // (2*50) + (3*10)

        var produtoA = carrinho.Itens.Single(i => i.NomeProduto == "Produto A");
        Assert.Equal(100.00m, produtoA.PrecoTotal);
    }

    // AC-1.2
    [Fact]
    public async Task Get_sem_itens_retorna_200_com_carrinho_vazio()
    {
        using var response = await _client.GetAsync("/api/carrinho");
        var carrinho = await response.Content.ReadFromJsonAsync<CarrinhoDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(carrinho);
        Assert.Empty(carrinho.Itens);
        Assert.Equal(0, carrinho.TotalItens);
        Assert.Equal(0m, carrinho.ValorTotal);
    }
}
