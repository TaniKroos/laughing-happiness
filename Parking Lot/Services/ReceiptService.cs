using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Services
{
    public class ReceiptService
    {
        private readonly ITicketRepo _ticketRepo;

        public ReceiptService(ITicketRepo ticketRepo)
        {
            _ticketRepo = ticketRepo;
        }

        public Receipt GenerateReceipt(Guid ticketId, double totalFee, PaymentStatus paymentStatus)
        {
            var ticket = _ticketRepo.FindById(ticketId);
            if (ticket == null)
                throw new InvalidOperationException($"Ticket not found: {ticketId}");

            var receipt = new Receipt(ticketId, DateTime.UtcNow, totalFee, paymentStatus);

            ticket.Deactivate();
            _ticketRepo.Save(ticket);

            return receipt;
        }
    }
}
