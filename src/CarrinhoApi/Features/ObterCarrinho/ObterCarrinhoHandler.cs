using CarrinhoApi.Features.Shared;
using CarrinhoApi.Infrastructure.Database;
using Dapper;

namespace CarrinhoApi.Features.ObterCarrinho;

public sealed class ObterCarrinhoHandler(ISqlConnectionFactory connectionFactory)
{
    private const string Sql =
        "SELECT Id, NomeProduto, Quantidade, PrecoUnitario FROM dbo.Carrinho_Itens ORDER BY Id";

    public async Task<ObterCarrinhoResponse> HandleAsync(CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        var itens = (await connection.QueryAsync<ItemCarrinho>(
            new CommandDefinition(Sql, cancellationToken: cancellationToken))).AsList();

        var totalItens = itens.Sum(i => i.Quantidade);
        var valorTotal = itens.Sum(i => i.PrecoTotal);

        return new ObterCarrinhoResponse(itens, totalItens, valorTotal);
    }
}
