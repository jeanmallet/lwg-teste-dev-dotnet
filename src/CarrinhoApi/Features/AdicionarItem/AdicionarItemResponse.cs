using CarrinhoApi.Features.Shared;

namespace CarrinhoApi.Features.AdicionarItem;

public sealed record AdicionarItemResponse(string Mensagem, ItemCarrinho Item);
