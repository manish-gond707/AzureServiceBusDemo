using Azure.Messaging.ServiceBus;
using AzureBus.Producer.Models;
using System.Text.Json;

string connectionString = "YOUR_SERVICE_BUS_CONNECTION_STRING";
string queueName = "orders";

await using var client = new ServiceBusClient(connectionString);
ServiceBusSender sender = client.CreateSender(queueName);

var order = new Order
{
    OrderId = Guid.NewGuid(),
    ProductName = "Laptop",
    Quantity = 1,
    Price = 1500
};

string json = JsonSerializer.Serialize(order);

ServiceBusMessage message = new ServiceBusMessage(json);

await sender.SendMessageAsync(message);

Console.WriteLine("Order Sent:");
Console.WriteLine(json);