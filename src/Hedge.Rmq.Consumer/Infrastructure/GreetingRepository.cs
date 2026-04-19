using Hedge.Rmq.Consumer.Application.Events;
using Hedge.Rmq.Consumer.Infrastructure.Contracts;
using Npgsql;
using NpgsqlTypes;

namespace Hedge.Rmq.Consumer.Infrastructure;

public class GreetingRepository : IGreetingRepository
{
    private readonly IDataSourceProvider dataSourceProvider;

    public GreetingRepository(IDataSourceProvider dataSourceProvider)
    {
        this.dataSourceProvider = dataSourceProvider;
    }
    public async ValueTask InsertAsync(GreetingEvent @event, CancellationToken cancellationToken = default)
    {
        const string commandText = "INSERT INTO messages (message, timestamp) VALUES ($1, $2)";
        var dataSource = await dataSourceProvider.ResolveDataSourceAsync(@event.SenderId, cancellationToken);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(commandText, connection);

        List<NpgsqlParameter> parameters = [
            new NpgsqlParameter()
            {
                Value = @event.Message,
                NpgsqlDbType = NpgsqlDbType.Varchar

            },
            new NpgsqlParameter() {
                Value = TimeProvider.System.GetUtcNow(),
                NpgsqlDbType = NpgsqlDbType.TimestampTz
            }
        ];
        command.Parameters.AddRange(parameters.ToArray());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
