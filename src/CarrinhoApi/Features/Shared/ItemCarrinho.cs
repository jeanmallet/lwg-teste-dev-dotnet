namespace CarrinhoApi.Features.Shared;

/// <summary>
/// Forma única do item de carrinho usada em todos os slices.
/// <see cref="PrecoTotal"/> é calculado em tempo de leitura — nunca persistido (ver
/// invariante "PrecoTotal calculado" em spec.md §6).
/// </summary>
public sealed record ItemCarrinho(
    int Id,
    string NomeProduto,
    int Quantidade,
    decimal PrecoUnitario)
{
    public decimal PrecoTotal => Quantidade * PrecoUnitario;
}
