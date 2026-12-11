
public class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card Payment Selected");
        Console.WriteLine("Validating card details...");
        Console.WriteLine("Sending authorization request...");
        Console.WriteLine("Credit Card Payment Successful!");
    }
}
