namespace Betalingsgateway;

public interface IPaymentProcessor
{
    public void Process(decimal amount);
}
