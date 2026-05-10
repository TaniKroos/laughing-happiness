using Domain.Models;

namespace Domain.DTOs
{
    public class EntryResult
    {
        public bool Success { get; }
        public Ticket? Ticket { get; }
        public string Message { get; }

        public EntryResult(bool success, Ticket? ticket, string message)
        {
            Success = success;
            Ticket = ticket;
            Message = message;
        }

        public static EntryResult Failure(string message)
        {
            return new EntryResult(false, null, message);
        }

        public static EntryResult Ok(Ticket ticket, string message)
        {
            return new EntryResult(true, ticket, message);
        }
    }
}
