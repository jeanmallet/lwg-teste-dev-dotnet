namespace CarrinhoApi.Features.AdicionarItem;

/// <summary>
/// Os campos são anuláveis para que o validator detecte ausência (AC-2.5)
/// em vez do binder falhar com valores default.
/// </summary>
public sealed record AdicionarItemRequest(
    string? NomeProduto,
    int? Quantidade,
    decimal? PrecoUnitario);
