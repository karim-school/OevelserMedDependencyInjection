namespace Betalingsgateway;

class Program
{
    static void Main(string[] args)
    {
        var service = new CheckoutService(new PayPalPaymentProcessor());
        service.PaymentProcessor.Process(100);
        service.PaymentProcessor = new StripePaymentProcessor();
        service.PaymentProcessor.Process(100);
    }
}
