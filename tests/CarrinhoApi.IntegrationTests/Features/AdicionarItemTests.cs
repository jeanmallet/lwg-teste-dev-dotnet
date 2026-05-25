using System.Net;
using System.Net.Http.Json;

namespace CarrinhoApi.IntegrationTests.Features;

[Collection(CarrinhoDbCollection.Name)]
public sealed class AdicionarItemTests(CarrinhoApiFactory factory) : IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.ResetItensAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC-2.1
    [Fact]
    public async Task Post_com_payload_valido_retorna_201_com_item_e_precoTotal()
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/carrinho",
            new { nomeProduto = "Produto B", quantidade = 1, precoUnitario = 30.00m });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var envelope = await response.Content.ReadFromJsonAsync<ItemEnvelopeDto>();
        Assert.NotNull(envelope);
        Assert.Equal("Item adicionado com sucesso", envelope.Mensagem);
        Assert.True(envelope.Item.Id > 0, "Id gerado deve ser > 0");
        Assert.Equal("Produto B", envelope.Item.NomeProduto);
        Assert.Equal(1, envelope.Item.Quantidade);
        Assert.Equal(30.00m, envelope.Item.PrecoUnitario);
        Assert.Equal(30.00m, envelope.Item.PrecoTotal);
        Assert.Equal($"/api/carrinho/{envelope.Item.Id}", response.Headers.Location?.ToString());
    }

    // AC-2.2
    [Fact]
    public async Task Post_com_nomeProduto_vazio_retorna_400()
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/carrinho",
            new { nomeProduto = "", quantidade = 1, precoUnitario = 10m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.Contains("nomeProduto", body.Mensagem, StringComparison.OrdinalIgnoreCase);
    }

    // AC-2.3
    [Fact]
    public async Task Post_com_quantidade_zero_retorna_400()
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/carrinho",
            new { nomeProduto = "X", quantidade = 0, precoUnitario = 10m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.Contains("quantidade", body.Mensagem, StringComparison.OrdinalIgnoreCase);
    }

    // AC-2.4
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Post_com_precoUnitario_nao_positivo_retorna_400(decimal preco)
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/carrinho",
            new { nomeProduto = "X", quantidade = 1, precoUnitario = preco });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.Contains("precoUnitario", body.Mensagem, StringComparison.OrdinalIgnoreCase);
    }

    // AC-2.5
    [Fact]
    public async Task Post_sem_campos_retorna_400_com_todos_erros()
    {
        using var response = await _client.PostAsJsonAsync("/api/carrinho", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MensagemDto>();
        Assert.NotNull(body);
        Assert.Contains("nomeProduto", body.Mensagem, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("quantidade", body.Mensagem, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("precoUnitario", body.Mensagem, StringComparison.OrdinalIgnoreCase);
    }
}
