
public class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal Payment Selected");
        Console.WriteLine("Checking PayPal login...");
        Console.WriteLine("Verifying PayPal account...");
        Console.WriteLine("PayPal Payment Successful!");
    }
}
