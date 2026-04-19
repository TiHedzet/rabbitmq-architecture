using System.Text;
using System.Text.Json;
using Hedge.Rmq.Service.Common;
using Npgsql;
using RabbitMQ.Client;

namespace Hedge.Rmq.Producer;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var connectionString = "Host=db;Username=root;Password=root;Database=postgres; Maximum Pool Size=1; Minimum Pool Size=1";

        await Task.Delay(Random.Shared.Next(0, 500));
        var dataSource = NpgsqlDataSource.Create(connectionString);

        var conn = await dataSource.OpenConnectionAsync();

        var cmd = new NpgsqlCommand( "SELECT nextval('my_sequence')", conn);

        int id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        await cmd.DisposeAsync();
        await conn.DisposeAsync();
        await dataSource.DisposeAsync();
        string routingKey = $"producer.{id % 25}";


        Console.WriteLine($"Producer id {id}, partition number: {id % 25}");

        ConnectionFactory factory = new()
        {
            UserName = "root",
            Password = "root",
            HostName = "rabbitmq",
            Port = 5672
        };

        using IConnection connection = await factory.CreateConnectionAsync();
        using IChannel channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: MessagingConstants.ExchangeConstants.MessageExchange,
            ExchangeType.Topic
        );

        do
        {
            await Task.Delay(5);
            var greetingEvent = new GreetingEvent
            {
                SenderId = $"{id}",
                Message = $"Hello from {id}"
            };

            var message = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(greetingEvent));
            await channel.BasicPublishAsync(
                exchange: MessagingConstants.ExchangeConstants.MessageExchange,
                routingKey: routingKey,
                body: message);
        }
        while (true);
    }
}