using CatalogService.Application.Features.Products;
using EventMessages.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Infrastructure.Messaging
{
    public class ReserveStockConsumer(ISender sender, ILogger<ReserveStockConsumer> logger)
     : IConsumer<ReserveStock>
    {
        public async Task Consume(ConsumeContext<ReserveStock> context)
        {
            var msg = context.Message;

            await sender.Send(new DecreaseStock.Command(msg.ProductId, msg.Quantity),
                context.CancellationToken);

            await context.Publish(new StockReserved { OrderId = msg.OrderId });

            logger.LogWarning("RESERVED stock for order {OrderId}", msg.OrderId);
        }
    }

    public class ReleaseStockConsumer(ISender sender, ILogger<ReleaseStockConsumer> logger)
        : IConsumer<ReleaseStock>
    {
        public async Task Consume(ConsumeContext<ReleaseStock> context)
        {
            var msg = context.Message;

            await sender.Send(new IncreaseStock.Command(msg.ProductId, msg.Quantity),
                context.CancellationToken);

            logger.LogWarning("RELEASED stock for order {OrderId}", msg.OrderId);
        }
    }
}
