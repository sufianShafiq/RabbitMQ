using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Consumer
{
    /// <summary>
    /// A simple RabbitMQ message consumer.
    ///
    /// This program connects to a RabbitMQ broker on localhost and listens for
    /// messages on the queue named "hello".  When a message arrives it prints
    /// the contents to the console.  It continues to run until you press
    /// Enter to exit.
    /// </summary>
    internal class Program
    {
        private static void Main(string[] args)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = AmqpTcpEndpoint.UseDefaultPort,
                UserName = "guest",
                Password = "guest"
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            // Ensure the queue exists before we start consuming from it.
            channel.QueueDeclare(queue: "hello",
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var consumer = new EventingBasicConsumer(channel);

            // Set up the Received event handler to process messages as they arrive.
            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"[x] Received '{message}'");
            };

            // Start consuming messages. AutoAck is set to true for simplicity.
            channel.BasicConsume(queue: "hello",
                                 autoAck: true,
                                 consumer: consumer);

            Console.WriteLine(" [*] Waiting for messages. Press Enter to exit.");
            Console.ReadLine();
        }
    }
}