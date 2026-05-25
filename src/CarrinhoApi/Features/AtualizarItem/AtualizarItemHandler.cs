using CarrinhoApi.Features.Shared;
using CarrinhoApi.Infrastructure.Database;
using Dapper;

namespace CarrinhoApi.Features.AtualizarItem;

public sealed class AtualizarItemHandler(ISqlConnectionFactory connectionFactory)
{
    // OUTPUT INSERTED.* devolve a linha atualizada em uma única ida ao banco.
    // Se o WHERE não casa, OUTPUT é vazio → QuerySingleOrDefault devolve null → 404.
    private const string Sql = """
        UPDATE dbo.Carrinho_Itens
        SET Quantidade = @Quantidade
        OUTPUT INSERTED.Id, INSERTED.NomeProduto, INSERTED.Quantidade, INSERTED.PrecoUnitario
        WHERE Id = @Id;
        """;

    /// <returns>O item atualizado ou <c>null</c> se o <paramref name="id"/> não existe.</returns>
    public async Task<ItemCarrinho?> HandleAsync(
        int id, AtualizarItemRequest request, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        return await connection.QuerySingleOrDefaultAsync<ItemCarrinho>(new CommandDefinition(
            Sql,
            new { Id = id, Quantidade = request.Quantidade!.Value },
            cancellationToken: cancellationToken));
    }
}
