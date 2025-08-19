namespace Betalingsgateway;

public class CheckoutService(IPaymentProcessor paymentProcessor)
{
    public IPaymentProcessor PaymentProcessor = paymentProcessor;
}
