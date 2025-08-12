using System;
using System.Text;
using RabbitMQ.Client;

namespace Producer
{
    /// <summary>
    /// A simple RabbitMQ message producer.
    ///
    /// This program connects to a RabbitMQ broker running on localhost and publishes
    /// a single "Hello World!" message to a queue named "hello".  It will
    /// automatically create the queue if it does not already exist.
    /// </summary>
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Create a connection factory pointing at our RabbitMQ server.
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                // The default port is 5672; you can change it here if needed.
                Port = AmqpTcpEndpoint.UseDefaultPort,
                UserName = "guest",
                Password = "guest"
            };

            // Establish a connection and open a channel, both are disposable resources.
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            // Declare a non-durable, non-exclusive, auto-delete queue named "hello".
            channel.QueueDeclare(queue: "hello",
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            // The message we want to send.
            var message = "Hello World!";
            var body = Encoding.UTF8.GetBytes(message);

            // Publish the message to the default exchange with the routing key set to the queue name.
            channel.BasicPublish(exchange: string.Empty,
                                 routingKey: "hello",
                                 basicProperties: null,
                                 body: body);

            Console.WriteLine($"[x] Sent '{message}'");
        }
    }
}