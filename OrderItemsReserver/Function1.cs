using System;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OrderItemsReserver;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("OrderItemsReserver")]
    public async Task Run(
        [ServiceBusTrigger("orders", Connection = "ServiceBusConnection")] string message,
        ILogger log)
    {
        try
        {
            var blobClient = new BlobContainerClient(
                Environment.GetEnvironmentVariable("BlobConnection"),
                "orders");
            await blobClient.UploadBlobAsync(
                        Guid.NewGuid().ToString(),
                        new BinaryData(message));
            var client = new ServiceBusClient(Environment.GetEnvironmentVariable("ServiceBusConnection"));
            var sender = client.CreateSender("delivery");
            await sender.SendMessageAsync(new ServiceBusMessage(message));
        }
        catch (Exception ex)
        {
            using var client = new HttpClient();
            await client.PostAsync(
                Environment.GetEnvironmentVariable("LogicAppUrl"),
                new StringContent(ex.Message));
        }
    }

}