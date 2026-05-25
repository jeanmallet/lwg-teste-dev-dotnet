using System.Data;

namespace CarrinhoApi.Infrastructure.Database;

public interface ISqlConnectionFactory
{
    IDbConnection Create();
}
