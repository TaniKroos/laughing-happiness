using Domain.Models;

namespace Repository.Interfaces
{
    public interface IPaymentRepo
    {
        void Save(Payment payment);
        Payment? FindByTicketId(Guid ticketId);
    }
}
