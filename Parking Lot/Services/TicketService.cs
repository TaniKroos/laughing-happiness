using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Services
{
    public class TicketService
    {
        private readonly ITicketRepo _ticketRepo;

        public TicketService(ITicketRepo ticketRepo)
        {
            _ticketRepo = ticketRepo;
        }

        public Ticket GenerateTicket(Guid vehicleId, VehicleType vehicleType, Guid slotId)
        {
            var ticket = new Ticket(vehicleId, vehicleType, slotId);
            _ticketRepo.Save(ticket);
            return ticket;
        }

        public Ticket? GetTicket(Guid ticketId)
        {
            return _ticketRepo.FindById(ticketId);
        }
    }
}
