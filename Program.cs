
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>
        {
            new CreditCardProcessor(2500),
            new PayPalProcessor(1500),
            new CreditCardProcessor(3000),
            new PayPalProcessor(2000)
        };

        foreach (PaymentProcessor payment in payments)
        {
            Console.WriteLine("----------------------------");

            payment.ProcessPayment();

            payment.PrintReceipt();
        }

        Console.WriteLine("----------------------------");
        Console.WriteLine("All Payments Processed!");
    }
}
