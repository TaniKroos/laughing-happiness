using Domain.Enums;

namespace Domain.Models
{
    public class Payment
    {
        public Guid Id { get; }
        public Guid TicketId { get; }
        public double Amount { get; }
        public PaymentGatewayType Gateway { get; }
        public PaymentStatus Status { get; private set; }

        public Payment(Guid ticketId, double amount, PaymentGatewayType gateway, PaymentStatus status)
        {
            Id = Guid.NewGuid();
            TicketId = ticketId;
            Amount = amount;
            Gateway = gateway;
            Status = status;
        }

        public void UpdateStatus(PaymentStatus status)
        {
            Status = status;
        }
    }
}
