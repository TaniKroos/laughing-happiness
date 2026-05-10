using Domain.Models;

namespace Domain.DTOs
{
    public class ExitResult
    {
        public bool Success { get; }
        public Receipt? Receipt { get; }
        public string Message { get; }

        public ExitResult(bool success, Receipt? receipt, string message)
        {
            Success = success;
            Receipt = receipt;
            Message = message;
        }

        public static ExitResult Failure(string message)
        {
            return new ExitResult(false, null, message);
        }

        public static ExitResult Ok(Receipt receipt, string message)
        {
            return new ExitResult(true, receipt, message);
        }
    }
}
