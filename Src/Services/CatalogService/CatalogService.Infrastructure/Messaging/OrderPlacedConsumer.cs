using CatalogService.Application.Features.Products;
using EventMessages.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CatalogService.Infrastructure.Messaging;

public class OrderPlacedConsumer(ISender sender, ILogger<OrderPlacedConsumer> logger)
    : IConsumer<OrderPlacedEvent>
{
    public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        logger.LogWarning("START {MessageId} at {Time:HH:mm:ss.fff}", context.MessageId, DateTime.Now);

        await sender.Send(new DecreaseStock.Command(
            context.Message.ProductId, context.Message.Quantity), context.CancellationToken);

        logger.LogWarning("END {MessageId} at {Time:HH:mm:ss.fff}", context.MessageId, DateTime.Now);
    }
}