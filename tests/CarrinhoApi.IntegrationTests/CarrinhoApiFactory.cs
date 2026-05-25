using CarrinhoApi.Infrastructure.Database;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CarrinhoApi.IntegrationTests;

/// <summary>
/// WebApplicationFactory que aponta cada execução de testes para uma database
/// efêmera no SQL Server local (mesma instância do docker-compose). A base é
/// criada via <see cref="DatabaseInitializer"/> normal e derrubada no dispose.
/// </summary>
public sealed class CarrinhoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string MasterConnString =
        "Server=localhost,1433;Database=master;User Id=sa;Password=P4s5w0rd123;TrustServerCertificate=True;Encrypt=False";

    private readonly string _databaseName = $"LwgCarrinho_Test_{Guid.NewGuid():N}";

    public string ConnectionString =>
        $"Server=localhost,1433;Database={_databaseName};User Id=sa;Password=P4s5w0rd123;TrustServerCertificate=True;Encrypt=False";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
    }

    /// <summary>Constrói o host (dispara o <see cref="DatabaseInitializer"/>) na 1ª chamada.</summary>
    public Task InitializeAsync()
    {
        _ = Server; // força construção do host
        return Task.CompletedTask;
    }

    /// <summary>Apaga todos os itens entre testes. Mantém o carrinho singleton.</summary>
    public async Task ResetItensAsync()
    {
        using var scope = Services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<ISqlConnectionFactory>();
        using var connection = factory.Create();
        await connection.ExecuteAsync("DELETE FROM dbo.Carrinho_Itens;");
    }

    /// <summary>
    /// Insere um item diretamente (bypass da API) para preparar fixture de testes
    /// que precisam de itens pré-existentes (GET, PUT, DELETE).
    /// </summary>
    public async Task<int> InserirItemAsync(string nomeProduto, int quantidade, decimal precoUnitario)
    {
        using var scope = Services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<ISqlConnectionFactory>();
        using var connection = factory.Create();
        return await connection.QuerySingleAsync<int>(
            """
            INSERT INTO dbo.Carrinho_Itens (CarrinhoId, NomeProduto, Quantidade, PrecoUnitario)
            OUTPUT INSERTED.Id
            VALUES (
                (SELECT TOP 1 Id FROM dbo.Carrinhos ORDER BY Id),
                @NomeProduto, @Quantidade, @PrecoUnitario);
            """,
            new { NomeProduto = nomeProduto, Quantidade = quantidade, PrecoUnitario = precoUnitario });
    }

    public new async Task DisposeAsync()
    {
        await DropTestDatabaseAsync();
        await base.DisposeAsync();
    }

    private async Task DropTestDatabaseAsync()
    {
        await using var connection = new SqlConnection(MasterConnString);
        await connection.OpenAsync();
        const string sql = """
            IF DB_ID(@dbName) IS NOT NULL
            BEGIN
                DECLARE @cmd NVARCHAR(MAX) =
                    N'ALTER DATABASE ' + QUOTENAME(@dbName) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; ' +
                    N'DROP DATABASE ' + QUOTENAME(@dbName) + N';';
                EXEC (@cmd);
            END
            """;
        await connection.ExecuteAsync(sql, new { dbName = _databaseName });
    }
}
