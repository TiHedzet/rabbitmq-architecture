using System.Collections.Concurrent;
using System.Reflection.Metadata.Ecma335;
using Hedge.Rmq.Consumer.Infrastructure.Contracts;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Hedge.Rmq.Consumer.Infrastructure;

public class DataSourceProvider : IDataSourceProvider
{
    private const string DatabaseExistsCommandText = "SELECT 1 FROM pg_database WHERE datname = $1";
    private const string CreateDatabaseCommandText = "CREATE DATABASE \"{0}\"";
    private const string CreateTableCommandText = @"
    CREATE EXTENSION IF NOT EXISTS ""pgcrypto"";
    CREATE TABLE IF NOT EXISTS public.messages (
        id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
        message TEXT NOT NULL,
        timestamp timestamp with time zone NOT NULL
    );";

    private readonly ConcurrentDictionary<string, Lazy<NpgsqlDataSource>> dataSourceCache;
    private readonly string connectionString;
    public DataSourceProvider(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("Default")
            ?? throw new ArgumentNullException(connectionString);
        dataSourceCache = new();
    }
    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public async ValueTask<NpgsqlDataSource> ResolveDataSourceAsync(
        string databaseIdentifier,
        CancellationToken cancellationToken = default)
    {
        var dataSourceInitializer = dataSourceCache.GetOrAdd(
            databaseIdentifier,
            key =>
            {
                return new Lazy<NpgsqlDataSource>(
                   () =>
                   {
                       var dataSource = NpgsqlDataSource.Create(BuildConnectionString(databaseIdentifier));
                       var connection = dataSource.OpenConnection();
                       var command = new NpgsqlCommand(CreateTableCommandText, connection);
                       command.ExecuteNonQuery();
                       command.Dispose();
                       return dataSource;
                   },
                   LazyThreadSafetyMode.ExecutionAndPublication);
            });

        var dataSource = dataSourceInitializer.Value;
        return await ValueTask.FromResult(dataSource);
    }

    private string BuildConnectionString(string databaseIdentifier)
    {
        return string.Format(connectionString, databaseIdentifier);
    }
}
