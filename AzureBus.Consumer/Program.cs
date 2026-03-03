using Azure.Messaging.ServiceBus;
using AzureBus.Producer.Models;
using System.Text.Json;

string connectionString = "YOUR_SERVICE_BUS_CONNECTION_STRING";
string queueName = "orders";

await using var client = new ServiceBusClient(connectionString);

ServiceBusProcessor processor = client.CreateProcessor(queueName, new ServiceBusProcessorOptions());

processor.ProcessMessageAsync += async args =>
{
    string body = args.Message.Body.ToString();
    var order = JsonSerializer.Deserialize<Order>(body);

    Console.WriteLine("Order Received:");
    Console.WriteLine(body);

    // Simulate processing
    await Task.Delay(2000);

    // Complete message (ACK equivalent)
    await args.CompleteMessageAsync(args.Message);
};

processor.ProcessErrorAsync += args =>
{
    Console.WriteLine($"Error: {args.Exception.Message}");
    return Task.CompletedTask;
};

await processor.StartProcessingAsync();

Console.WriteLine("Waiting for messages...");
Console.ReadLine();