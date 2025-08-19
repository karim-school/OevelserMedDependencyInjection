namespace Betalingsgateway;

public class StripePaymentProcessor : IPaymentProcessor
{
    public void Process(decimal amount)
    {
        Console.WriteLine($"Processing payment of {amount} from {GetType().Name}");
    }
}
