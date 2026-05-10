using Domain.Enums;

namespace Domain.Models
{
    public class Receipt
    {
        public Guid Id { get; }
        public Guid TicketId { get; }
        public DateTime ExitTime { get; }
        public double TotalFee { get; }
        public PaymentStatus PaymentStatus { get; }

        public Receipt(Guid ticketId, DateTime exitTime, double totalFee, PaymentStatus paymentStatus)
        {
            Id = Guid.NewGuid();
            TicketId = ticketId;
            ExitTime = exitTime;
            TotalFee = totalFee;
            PaymentStatus = paymentStatus;
        }
    }
}
