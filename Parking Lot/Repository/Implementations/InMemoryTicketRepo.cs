using Domain.Models;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class InMemoryTicketRepo : ITicketRepo
    {
        private readonly Dictionary<Guid, Ticket> _tickets = new();

        public void Save(Ticket ticket)
        {
            _tickets[ticket.Id] = ticket;
        }

        public Ticket? FindById(Guid id)
        {
            return _tickets.TryGetValue(id, out var ticket) ? ticket : null;
        }

        public List<Ticket> FindActiveTickets()
        {
            return _tickets.Values.Where(t => t.IsActive).ToList();
        }

        public void DeactivateTicket(Guid id)
        {
            if (_tickets.TryGetValue(id, out var ticket))
            {
                ticket.Deactivate();
            }
        }
    }
}
