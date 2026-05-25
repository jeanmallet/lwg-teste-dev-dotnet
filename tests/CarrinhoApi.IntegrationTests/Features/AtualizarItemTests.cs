using System.Net;
using System.Net.Http.Json;

namespace CarrinhoApi.IntegrationTests.Features;

[Collection(CarrinhoDbCollection.Name)]
public sealed class AtualizarItemTests(CarrinhoApiFactory factory) : IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.ResetItensAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC-4.1
    [Fact]
    public async Task Put_em_item_existente_retorna_200_com_precoTotal_recalculado()
    {
        var id = await factory.InserirItemAsync("Produto A", quantidade: 2, precoUnitario: 50.00m);

        using var response = await _client.PutAsJsonAsync(
            $"/api/carrinho/{id}",
            new { quantidade = 3 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var envelope = await response.Content.ReadFromJsonAsync<ItemEnvelopeDto>();
        Assert.NotNull(envelope);
        Assert.Equal("Quantidade atualizada com sucesso", envelope.Mensagem);
        Assert.Equal(id, envelope.Item.Id);
        Assert.Equal("Produto A", envelope.Item.NomeProduto);
        Assert.Equal(3, envelope.Item.Quantidade);
        Assert.Equal(50.00m, envelope.Item.PrecoUnitario);
        Assert.Equal(150.00m, envelope.Item.PrecoTotal);
    }

    // AC-4.2
    [Fact]
    public async Task Put_em_item_inexistente_retorna_404()
    {
        using var response = await _client.PutAsJsonAsync(
            "/api/carrinho/9999", new { quantidade = 5 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.Mensagem));
    }

    // AC-4.3
    [Fact]
    public async Task Put_com_quantidade_zero_retorna_400()
    {
        var id = await factory.InserirItemAsync("Produto A", quantidade: 1, precoUnitario: 10m);

        using var response = await _client.PutAsJsonAsync(
            $"/api/carrinho/{id}",
            new { quantidade = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.Contains("quantidade", body.Mensagem, StringComparison.OrdinalIgnoreCase);
    }
}
