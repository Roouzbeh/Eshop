using Carter;
using EventMessages.Events;
using MassTransit;

namespace OrderService.Features.Test
{
    public static class PaymentSimulator
    {
        public static volatile string Mode = "success";   // success | fail | late
    }
 

    public class ProcessPaymentSimulator : IConsumer<ProcessPayment>
    {
        public async Task Consume(ConsumeContext<ProcessPayment> context)
        {
            var orderId = context.Message.OrderId;
            switch (PaymentSimulator.Mode)
            {
                case "fail":
                    await context.Publish(new PaymentFailed { OrderId = orderId, Reason = "Card declined" });
                    break;
                case "late":
                    await Task.Delay(TimeSpan.FromSeconds(45));   // بیشتر از Timeout سی‌ثانیه‌ای
                    await context.Publish(new PaymentSucceeded { OrderId = orderId });
                    break;
                default:
                    await context.Publish(new PaymentSucceeded { OrderId = orderId });
                    break;
            }
        }
    }

      
    public class RefundPaymentLogger : IConsumer<RefundPayment>
    {
        public Task Consume(ConsumeContext<RefundPayment> context)
        {
            Console.WriteLine($"[COMPENSATION] RefundPayment for order {context.Message.OrderId}");
            return Task.CompletedTask;
        }
    }

    public class SagaTestEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/test/payment-mode/{mode}", (string mode) =>
            {
                PaymentSimulator.Mode = mode;
                return Results.Ok(new { mode });
            }).WithTags("test");

            app.MapPost("/api/v1/test/start-order/{productId:guid}", async (Guid productId, IPublishEndpoint bus) =>
            {
                var orderId = Guid.NewGuid();
                await bus.Publish(new OrderSubmitted
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Quantity = 2,
                    Amount = 100
                });
                return Results.Ok(new { orderId });
            }).WithTags("test");
        }
    }
}
 