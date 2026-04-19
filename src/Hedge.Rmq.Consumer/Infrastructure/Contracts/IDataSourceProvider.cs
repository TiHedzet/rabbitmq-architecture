using Npgsql;

namespace Hedge.Rmq.Consumer.Infrastructure.Contracts;

public interface IDataSourceProvider : IDisposable
{
    public ValueTask<NpgsqlDataSource> ResolveDataSourceAsync(
        string databaseIdentifier,
        CancellationToken cancellationToken = default);
}
