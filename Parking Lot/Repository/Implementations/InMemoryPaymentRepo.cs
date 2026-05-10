using Domain.Models;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class InMemoryPaymentRepo : IPaymentRepo
    {
        private readonly Dictionary<Guid, Payment> _payments = new();

        public void Save(Payment payment)
        {
            _payments[payment.TicketId] = payment;
        }

        public Payment? FindByTicketId(Guid ticketId)
        {
            return _payments.TryGetValue(ticketId, out var payment) ? payment : null;
        }
    }
}
