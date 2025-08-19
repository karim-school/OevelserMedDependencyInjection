namespace Betalingsgateway;

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void Process(decimal amount)
    {
        Console.WriteLine($"Processing payment of {amount} from {GetType().Name}");
    }
}
