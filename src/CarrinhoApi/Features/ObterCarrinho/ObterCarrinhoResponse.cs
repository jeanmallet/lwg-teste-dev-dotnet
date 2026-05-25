using CarrinhoApi.Features.Shared;

namespace CarrinhoApi.Features.ObterCarrinho;

public sealed record ObterCarrinhoResponse(
    IReadOnlyList<ItemCarrinho> Itens,
    int TotalItens,
    decimal ValorTotal);
