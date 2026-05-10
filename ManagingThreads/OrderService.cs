namespace Threads;

public class OrderService
{
    public async Task RunAsync()
    {
        var startTime = DateTime.Now;
        Console.WriteLine("Starting order processing...");

        PlaceOrder();
        Console.WriteLine("Order processing completed.");

        var sms = new SmsNotifier();
        var email = new EmailNotifier();
        var eta = new EtaCalculator();

        await Task.WhenAll(sms.SendAsync(), email.SendAsync(), eta.CalculateAsync());

        var endTime = DateTime.Now;
        Console.WriteLine("All tasks completed.");
        Console.WriteLine($"Total time taken: {endTime - startTime}");
    }

    private void PlaceOrder()
    {
        Console.WriteLine("Placing order...");
        Thread.Sleep(2000);
        Console.WriteLine("Order placed successfully!");
    }
}

public class SmsNotifier
{
    public Task SendAsync()
    {
        return Task.Run(() =>
        {
            Console.WriteLine("Sending SMS...");
            Thread.Sleep(1000);
            Console.WriteLine("SMS sent successfully!");
        });
    }
}

public class EmailNotifier
{
    public Task SendAsync()
    {
        return Task.Run(() =>
        {
            Console.WriteLine("Sending Email...");
            Thread.Sleep(1500);
            Console.WriteLine("Email sent successfully!");
        });
    }
}

public class EtaCalculator
{
    public Task CalculateAsync()
    {
        return Task.Run(() =>
        {
            Console.WriteLine("Calculating ETA...");
            Thread.Sleep(3000);
            Console.WriteLine("ETA calculated successfully!");
        });
    }
}
