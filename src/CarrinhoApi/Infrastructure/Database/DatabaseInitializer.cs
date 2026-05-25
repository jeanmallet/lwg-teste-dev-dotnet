using Dapper;
using Microsoft.Data.SqlClient;

namespace CarrinhoApi.Infrastructure.Database;

/// <summary>
/// Bootstrap do banco no startup:
///   1. Aguarda o SQL Server responder (containers podem demorar a subir).
///   2. Cria a database alvo se não existir.
///   3. Executa todos os scripts em /SQL em ordem alfabética (idempotentes).
/// </summary>
public sealed class DatabaseInitializer(
    IConfiguration configuration,
    ILogger<DatabaseInitializer> logger)
{
    private const int MaxConnectAttempts = 30;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var raw = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is not configured.");

        var target = new SqlConnectionStringBuilder(raw);
        var dbName = target.InitialCatalog;
        if (string.IsNullOrWhiteSpace(dbName))
        {
            throw new InvalidOperationException(
                "Connection string deve conter Initial Catalog (Database).");
        }

        var master = new SqlConnectionStringBuilder(raw) { InitialCatalog = "master" };

        await WaitForServerAsync(master.ConnectionString, cancellationToken);
        await EnsureDatabaseExistsAsync(master.ConnectionString, dbName, cancellationToken);
        await RunScriptsAsync(target.ConnectionString, cancellationToken);
    }

    private async Task WaitForServerAsync(string masterConnString, CancellationToken ct)
    {
        for (var attempt = 1; attempt <= MaxConnectAttempts; attempt++)
        {
            try
            {
                await using var conn = new SqlConnection(masterConnString);
                await conn.OpenAsync(ct);
                logger.LogInformation("SQL Server alcançado (tentativa {Attempt}).", attempt);
                return;
            }
            catch (Exception ex) when (!ct.IsCancellationRequested && attempt < MaxConnectAttempts)
            {
                logger.LogWarning(
                    "SQL Server indisponível (tentativa {Attempt}/{Max}): {Message}",
                    attempt, MaxConnectAttempts, ex.Message);
                await Task.Delay(RetryDelay, ct);
            }
        }
        throw new InvalidOperationException(
            $"SQL Server não respondeu após {MaxConnectAttempts} tentativas.");
    }

    private async Task EnsureDatabaseExistsAsync(string masterConnString, string dbName, CancellationToken ct)
    {
        await using var conn = new SqlConnection(masterConnString);
        await conn.OpenAsync(ct);

        const string sql = """
            IF DB_ID(@dbName) IS NULL
            BEGIN
                DECLARE @cmd NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@dbName);
                EXEC (@cmd);
            END
            """;

        await conn.ExecuteAsync(sql, new { dbName });
        logger.LogInformation("Database '{DbName}' garantida.", dbName);
    }

    private async Task RunScriptsAsync(string targetConnString, CancellationToken ct)
    {
        var sqlDir = Path.Combine(AppContext.BaseDirectory, "SQL");
        if (!Directory.Exists(sqlDir))
        {
            logger.LogWarning("Diretório SQL não encontrado em {Path}.", sqlDir);
            return;
        }

        var scripts = Directory
            .GetFiles(sqlDir, "*.sql")
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (scripts.Length == 0)
        {
            logger.LogWarning("Nenhum script .sql encontrado em {Path}.", sqlDir);
            return;
        }

        await using var conn = new SqlConnection(targetConnString);
        await conn.OpenAsync(ct);

        foreach (var path in scripts)
        {
            var sql = await File.ReadAllTextAsync(path, ct);
            logger.LogInformation("Executando script {Script}.", Path.GetFileName(path));
            await conn.ExecuteAsync(sql);
        }
    }
}
