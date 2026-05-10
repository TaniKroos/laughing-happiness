namespace PaymentGateway
{
    public class StripeAdapter : IPaymentGatewayAdapter
    {
        public bool Pay(double amount)
        {
            Console.WriteLine($"[Stripe] Processing payment of ${amount:F2}");
            return true;
        }
    }
}
