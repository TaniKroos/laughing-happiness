using Domain.Models;

namespace Repository.Interfaces
{
    public interface ITicketRepo
    {
        void Save(Ticket ticket);
        Ticket? FindById(Guid id);
        List<Ticket> FindActiveTickets();
        void DeactivateTicket(Guid id);
    }
}
