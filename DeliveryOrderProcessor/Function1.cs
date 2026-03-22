using System;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DeliveryOrderProcessor;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("DeliveryOrderProcessor")]
    public async Task Run(
        [ServiceBusTrigger("delivery", Connection = "ServiceBusConnection")] string message,
        ILogger log)
    {
        var cosmosClient = new CosmosClient(
            Environment.GetEnvironmentVariable("CosmosConnection"));
        var container = cosmosClient.GetContainer("OrdersDB", "Orders");
        await container.CreateItemAsync(new
        {
            id = Guid.NewGuid().ToString(),
            Order = message
        });
    }

}