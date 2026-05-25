using CarrinhoApi.Features.Shared;
using CarrinhoApi.Infrastructure.Database;
using Dapper;

namespace CarrinhoApi.Features.AdicionarItem;

public sealed class AdicionarItemHandler(ISqlConnectionFactory connectionFactory)
{
    // INSERT amarrado ao Carrinho singleton com OUTPUT INSERTED.* para devolver o Id gerado
    // sem segundo roundtrip (race-safe — INSERT é atômico).
    private const string Sql = """
        INSERT INTO dbo.Carrinho_Itens (CarrinhoId, NomeProduto, Quantidade, PrecoUnitario)
        OUTPUT INSERTED.Id, INSERTED.NomeProduto, INSERTED.Quantidade, INSERTED.PrecoUnitario
        VALUES (
            (SELECT TOP 1 Id FROM dbo.Carrinhos ORDER BY Id),
            @NomeProduto,
            @Quantidade,
            @PrecoUnitario
        );
        """;

    public async Task<ItemCarrinho> HandleAsync(
        AdicionarItemRequest request, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        return await connection.QuerySingleAsync<ItemCarrinho>(new CommandDefinition(
            Sql,
            new
            {
                NomeProduto = request.NomeProduto!,
                Quantidade = request.Quantidade!.Value,
                PrecoUnitario = request.PrecoUnitario!.Value,
            },
            cancellationToken: cancellationToken));
    }
}
