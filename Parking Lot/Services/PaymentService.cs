using Domain.Enums;
using Domain.Models;
using PaymentGateway;
using Repository.Interfaces;

namespace Services
{
    public class PaymentService
    {
        private readonly IPaymentRepo _paymentRepo;
        private readonly IPaymentGatewayAdapter _paymentGateway;

        public PaymentService(IPaymentRepo paymentRepo, IPaymentGatewayAdapter paymentGateway)
        {
            _paymentRepo = paymentRepo;
            _paymentGateway = paymentGateway;
        }

        public Payment ProcessPayment(Guid ticketId, double amount, PaymentGatewayType gatewayType)
        {
            var success = _paymentGateway.Pay(amount);
            var status = success ? PaymentStatus.Success : PaymentStatus.Failed;

            var payment = new Payment(ticketId, amount, gatewayType, status);
            _paymentRepo.Save(payment);

            return payment;
        }
    }
}
