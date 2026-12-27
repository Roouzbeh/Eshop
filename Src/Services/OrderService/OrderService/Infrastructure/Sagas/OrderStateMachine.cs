using EventMessages.Events;
using MassTransit;

namespace OrderService.Infrastructure.Sagas
{
    public class PaymentTimeoutExpired
    {
        public Guid OrderId { get; set; }
    }

    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        public State Pending { get; private set; } = null!;
        public State AwaitingPayment { get; private set; } = null!;
        public State Confirmed { get; private set; } = null!;
        public State Cancelled { get; private set; } = null!;

        public Event<OrderSubmitted> OrderSubmitted { get; private set; } = null!;
        public Event<StockReserved> StockReserved { get; private set; } = null!;
        public Event<PaymentSucceeded> PaymentSucceeded { get; private set; } = null!;
        public Event<PaymentFailed> PaymentFailed { get; private set; } = null!;

        public Schedule<OrderState, PaymentTimeoutExpired> PaymentTimeout { get; private set; } = null!;

        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            Event(() => OrderSubmitted, x => x.CorrelateById(c => c.Message.OrderId));
            Event(() => StockReserved, x => x.CorrelateById(c => c.Message.OrderId));
            Event(() => PaymentSucceeded, x => x.CorrelateById(c => c.Message.OrderId));
            Event(() => PaymentFailed, x => x.CorrelateById(c => c.Message.OrderId));

            Schedule(() => PaymentTimeout, x => x.PaymentTimeoutTokenId, s =>
            {
                s.Delay = TimeSpan.FromSeconds(30);   // برای تست؛ توی واقعیت ۱۰ دقیقه
                s.Received = r => r.CorrelateById(c => c.Message.OrderId);
            });

            Initially(
                When(OrderSubmitted)
                    .Then(ctx =>
                    {
                        ctx.Saga.ProductId = ctx.Message.ProductId;
                        ctx.Saga.Quantity = ctx.Message.Quantity;
                        ctx.Saga.Amount = ctx.Message.Amount;
                        ctx.Saga.CreatedAt = DateTime.UtcNow;
                    })
                    .Publish(ctx => new ReserveStock
                    {
                        OrderId = ctx.Saga.CorrelationId,
                        ProductId = ctx.Saga.ProductId,
                        Quantity = ctx.Saga.Quantity
                    })
                    .TransitionTo(Pending));

            During(Pending,
                When(StockReserved)
                    .Publish(ctx => new ProcessPayment
                    {
                        OrderId = ctx.Saga.CorrelationId,
                        Amount = ctx.Saga.Amount
                    })
                    .Schedule(PaymentTimeout, ctx => new PaymentTimeoutExpired
                    {
                        OrderId = ctx.Saga.CorrelationId
                    })
                    .TransitionTo(AwaitingPayment));

            During(AwaitingPayment,
                When(PaymentSucceeded)
                    .Unschedule(PaymentTimeout)
                    .TransitionTo(Confirmed),

                When(PaymentFailed)
                    .Unschedule(PaymentTimeout)
                    .Publish(ctx => new ReleaseStock
                    {
                        OrderId = ctx.Saga.CorrelationId,
                        ProductId = ctx.Saga.ProductId,
                        Quantity = ctx.Saga.Quantity
                    })
                    .TransitionTo(Cancelled),

                When(PaymentTimeout.Received)
                    .Publish(ctx => new ReleaseStock
                    {
                        OrderId = ctx.Saga.CorrelationId,
                        ProductId = ctx.Saga.ProductId,
                        Quantity = ctx.Saga.Quantity
                    })
                    .TransitionTo(Cancelled));

            During(Cancelled,
                When(PaymentSucceeded)
                    .Publish(ctx => new RefundPayment
                    {
                        OrderId = ctx.Saga.CorrelationId,
                        Amount = ctx.Saga.Amount
                    }),
                Ignore(PaymentFailed));

            During(Confirmed,
                Ignore(PaymentTimeout.Received));
        }
    }
}
