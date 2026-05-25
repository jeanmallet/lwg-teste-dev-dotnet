using System.Data;
using Microsoft.Data.SqlClient;

namespace CarrinhoApi.Infrastructure.Database;

public sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    private readonly string _connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "ConnectionStrings:DefaultConnection is not configured.");

    public IDbConnection Create() => new SqlConnection(_connectionString);
}
