using System;
using System.Collections.Generic;
using System.Text;

namespace EventMessages.Events
{
    public class OrderSubmitted : BaseEvent
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
    }

    public class ReserveStock : BaseEvent
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class StockReserved : BaseEvent
    {
        public Guid OrderId { get; set; }
    }

    public class ProcessPayment : BaseEvent
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
    }

    public class PaymentSucceeded : BaseEvent
    {
        public Guid OrderId { get; set; }
    }

    public class PaymentFailed : BaseEvent
    {
        public Guid OrderId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class ReleaseStock : BaseEvent //Compensation
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class RefundPayment : BaseEvent //Compensation
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
    }
}
