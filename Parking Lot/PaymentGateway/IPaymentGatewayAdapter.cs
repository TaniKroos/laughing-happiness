namespace PaymentGateway
{
    public interface IPaymentGatewayAdapter
    {
        bool Pay(double amount);
    }
}
