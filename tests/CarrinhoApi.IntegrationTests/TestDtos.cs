namespace CarrinhoApi.IntegrationTests;

/// <summary>DTOs locais espelhando as respostas da API — desacoplados dos records de produção
/// (em particular, expõem <c>PrecoTotal</c> como propriedade simples para assertar o JSON real).</summary>
internal sealed record CarrinhoDto(List<ItemDto> Itens, int TotalItens, decimal ValorTotal);

internal sealed record ItemDto(int Id, string NomeProduto, int Quantidade, decimal PrecoUnitario, decimal PrecoTotal);

internal sealed record ItemEnvelopeDto(string Mensagem, ItemDto Item);

internal sealed record MensagemDto(string Mensagem);
