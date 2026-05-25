using System.Net;
using System.Net.Http.Json;

namespace CarrinhoApi.IntegrationTests.Features;

[Collection(CarrinhoDbCollection.Name)]
public sealed class RemoverItemTests(CarrinhoApiFactory factory) : IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.ResetItensAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC-3.1
    [Fact]
    public async Task Delete_de_item_existente_retorna_200_e_remove_do_banco()
    {
        var id = await factory.InserirItemAsync("Produto A", quantidade: 1, precoUnitario: 10m);

        using var response = await _client.DeleteAsync($"/api/carrinho/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.Equal("Item removido com sucesso", body.Mensagem);

        // Confirma que o GET subsequente não retorna o item
        using var followUp = await _client.GetAsync("/api/carrinho");
        var carrinho = await followUp.Content.ReadFromJsonAsync<CarrinhoDto>();
        Assert.NotNull(carrinho);
        Assert.DoesNotContain(carrinho.Itens, i => i.Id == id);
    }

    // AC-3.2
    [Fact]
    public async Task Delete_de_item_inexistente_retorna_404()
    {
        using var response = await _client.DeleteAsync("/api/carrinho/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.Mensagem));
    }
}
