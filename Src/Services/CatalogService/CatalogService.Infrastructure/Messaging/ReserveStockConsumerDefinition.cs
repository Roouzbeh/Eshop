using CatalogService.Infrastructure.Persistence;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Infrastructure.Messaging
{
    public class ReserveStockConsumerDefinition : ConsumerDefinition<ReserveStockConsumer>
    {
        public ReserveStockConsumerDefinition() { ConcurrentMessageLimit = 1; }

        protected override void ConfigureConsumer(
            IReceiveEndpointConfigurator endpointConfigurator,
            IConsumerConfigurator<ReserveStockConsumer> consumerConfigurator,
            IRegistrationContext context)
        {
            endpointConfigurator.UseEntityFrameworkOutbox<CatalogDbContext>(context);
        }
    }

    public class ReleaseStockConsumerDefinition : ConsumerDefinition<ReleaseStockConsumer>
    {
        public ReleaseStockConsumerDefinition() { ConcurrentMessageLimit = 1; }

        protected override void ConfigureConsumer(
            IReceiveEndpointConfigurator endpointConfigurator,
            IConsumerConfigurator<ReleaseStockConsumer> consumerConfigurator,
            IRegistrationContext context)
        {
            endpointConfigurator.UseEntityFrameworkOutbox<CatalogDbContext>(context);
        }
    }
}
