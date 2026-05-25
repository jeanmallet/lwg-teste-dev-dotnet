using CarrinhoApi.Infrastructure.Database;
using Dapper;

namespace CarrinhoApi.Features.RemoverItem;

public sealed class RemoverItemHandler(ISqlConnectionFactory connectionFactory)
{
    private const string Sql = "DELETE FROM dbo.Carrinho_Itens WHERE Id = @Id";

    /// <returns><c>true</c> se removeu, <c>false</c> se não existia.</returns>
    public async Task<bool> HandleAsync(int id, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        var affected = await connection.ExecuteAsync(new CommandDefinition(
            Sql, new { Id = id }, cancellationToken: cancellationToken));
        return affected > 0;
    }
}
