namespace PaymentGateway
{
    public class RazorPayAdapter : IPaymentGatewayAdapter
    {
        public bool Pay(double amount)
        {
            Console.WriteLine($"[RazorPay] Processing payment of ${amount:F2}");
            return true;
        }
    }
}
