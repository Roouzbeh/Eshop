using CatalogService.Infrastructure.Persistence;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Infrastructure.Messaging
{
    public class OrderPlacedConsumerDefinition : ConsumerDefinition<OrderPlacedConsumer>
    {
        public OrderPlacedConsumerDefinition()
        {
            ConcurrentMessageLimit = 1;
        }
        protected override void ConfigureConsumer(
           IReceiveEndpointConfigurator endpointConfigurator,
           IConsumerConfigurator<OrderPlacedConsumer> consumerConfigurator,
           IRegistrationContext context)
        {
            endpointConfigurator.UseEntityFrameworkOutbox<CatalogDbContext>(context);
        }
    }
}
