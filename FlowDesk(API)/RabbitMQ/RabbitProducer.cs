using FlowDesk_API_.Interfaces;
using FlowDesk_API_.Modelos;
using FlowDesk_API_.RabbitMQ.Messages;
using RabbitMQ.Client;
using System.Text.Json;

namespace FlowDesk_API_.RabbitMQ;

public class RabbitProducer : IProducerChamados
{

    const string ExchangeName = "flowdesk.exchange";
    const string QueueName = "flowdesk.publicados";
    const string RoutingKey = "flowdesk.publicado";

    public async Task PublicarChamadoAsync(ChamadoPublicadoMensagem chamado)
    {
        var factory = new ConnectionFactory()
        {

            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
            VirtualHost = "/",
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            ExchangeName,
            ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            arguments: null
        );

        await channel.QueueDeclareAsync(
            QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        await channel.QueueBindAsync(
            QueueName,
            ExchangeName,
            RoutingKey
        );

        var chamadoSerialized = JsonSerializer.Serialize(chamado);
        var body = System.Text.Encoding.UTF8.GetBytes(chamadoSerialized);
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            ContentEncoding = "utf-8"
        };

        await channel.BasicPublishAsync(
            ExchangeName,
            RoutingKey,
            mandatory: false,
            basicProperties: properties,
            body: body
        );

    }

}

