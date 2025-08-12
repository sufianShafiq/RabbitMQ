# RabbitMQ .NET Example (Producer & Consumer)

This project demonstrates a simple RabbitMQ producer and consumer setup using **.NET**.  
It runs without requiring Docker, using a local RabbitMQ installation.

## 📦 Project Structure
```
RabbitMQ/
│
├── Producer/       # Sends messages to RabbitMQ
│   └── Program.cs
│
├── Consumer/       # Receives messages from RabbitMQ
│   └── Program.cs
│
├── RabbitMQ.sln    # Visual Studio solution file
└── RabbitMQ_Windows11_NoDocker_Setup.docx  # Setup guide
```

## ⚙ Prerequisites

1. **Install RabbitMQ** (with Management Plugin):
   - Download Erlang: [https://www.erlang.org/downloads](https://www.erlang.org/downloads)  
   - Download RabbitMQ: [https://www.rabbitmq.com/download.html](https://www.rabbitmq.com/download.html)
   - Enable management UI:
     ```sh
     rabbitmq-plugins enable rabbitmq_management
     ```
   - Access UI at: [http://localhost:15672](http://localhost:15672) (default user: `guest`, pass: `guest`)

2. **Install .NET 8 SDK**  
   [https://dotnet.microsoft.com/en-us/download](https://dotnet.microsoft.com/en-us/download)

3. **Visual Studio** (2022 or later) with `.NET Desktop Development` workload.

---

## ▶ How to Run

### 1️⃣ Start RabbitMQ Server
On Windows:
```powershell
net start RabbitMQ
```

### 2️⃣ Run the Consumer
```powershell
cd Consumer
dotnet run
```
Output:
```
[*] Waiting for messages. Press Enter to exit.
```

### 3️⃣ Run the Producer
In another terminal:
```powershell
cd Producer
dotnet run
```
Enter messages in the console; they’ll appear in the consumer terminal.

---

## 📜 Producer Example Code
```csharp
using System;
using System.Text;
using RabbitMQ.Client;

class Program
{
    static void Main()
    {
        var factory = new ConnectionFactory() { HostName = "localhost" };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare("hello", false, false, false, null);

        while (true)
        {
            Console.Write("Enter message: ");
            var message = Console.ReadLine();
            var body = Encoding.UTF8.GetBytes(message);

            channel.BasicPublish("", "hello", null, body);
            Console.WriteLine($"[x] Sent '{message}'");
        }
    }
}
```

---

## 📜 Consumer Example Code
```csharp
using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

class Program
{
    static void Main()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare("hello", false, false, false, null);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            Console.WriteLine($"[x] Received '{message}'");
        };

        channel.BasicConsume("hello", true, consumer);

        Console.WriteLine(" [*] Waiting for messages. Press Enter to exit.");
        Console.ReadLine();
    }
}
```

---

## 🔹 Notes
- `net start RabbitMQ` starts the Windows service.
- `rabbitmq-plugins enable rabbitmq_management` enables the management web UI.
- Default ports:
  - AMQP: **5672**
  - Management UI: **15672**

---

## 📄 License
This project is open-source and free to use.
