using MassTransit;

namespace OrderService.Infrastructure.Sagas
{
    public class OrderState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }        
        public string CurrentState { get; set; } = null!;

        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }

        public Guid? PaymentTimeoutTokenId { get; set; }
        public DateTime CreatedAt { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
