# RabbitMQ Demo (.NET 8)

This repository contains a simple example demonstrating how to use RabbitMQ as a message broker in a .NET 8 application.  The solution includes two console projects:

- **Producer** – publishes a single message to a queue.
- **Consumer** – listens for messages on the same queue and displays them when received.

Both projects use the [`RabbitMQ.Client`](https://www.nuget.org/packages/RabbitMQ.Client) NuGet package.

## Prerequisites

Before running the examples you will need:

1. **.NET SDK 8.0** – download and install from the [official site](https://dotnet.microsoft.com/download).
2. **RabbitMQ server** – you can either install RabbitMQ locally on Windows or use Docker.  The sample code assumes the broker is running on `localhost` with the default ports and credentials (guest/guest).

   **Running RabbitMQ with Docker:**

   ```bash
   docker run -d \
     --hostname my-rabbit \
     --name some-rabbit \
     -p 5672:5672 \
     -p 15672:15672 \
     rabbitmq:3-management
   ```

   The management UI will be available at <http://localhost:15672> (user: `guest`, password: `guest`).

## Building the solution

Run the following commands from the root of the repository to restore NuGet packages and build the projects:

```bash
cd RabbitMQDemo
dotnet restore    # Restore dependencies
dotnet build      # Compile both projects
```

## Running the producer

The producer publishes a single `"Hello World!"` message to the queue named `hello`.

```bash
cd RabbitMQDemo/Producer
dotnet run
```

You should see output similar to:

```
[x] Sent 'Hello World!'
```

## Running the consumer

The consumer listens for messages on the `hello` queue and prints them when received.  It will continue running until you press **Enter**.

```bash
cd RabbitMQDemo/Consumer
dotnet run
```

Expected output:

```
 [*] Waiting for messages. Press Enter to exit.
[x] Received 'Hello World!'
```

## Customising connection settings

If your RabbitMQ broker is not running on `localhost`, or uses non‑default credentials/port, adjust the `ConnectionFactory` properties in `Program.cs` in both the **Producer** and **Consumer** projects accordingly:

```csharp
var factory = new ConnectionFactory
{
    HostName = "your‑host",
    Port = 5672,        // change if necessary
    UserName = "user",
    Password = "password"
};
```

## Further reading

- The official RabbitMQ tutorial for C#/.NET is available at the RabbitMQ website: <https://www.rabbitmq.com/tutorials/tutorial-one-dotnet.html>
- For more advanced patterns (topics, work queues, RPC etc.), see the other tutorials: <https://www.rabbitmq.com/getstarted.html>.