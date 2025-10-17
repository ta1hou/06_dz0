interface IPaymentStrategy
{
    void Pay();
}

class CreditCardPayment : IPaymentStrategy
{
    public void Pay()
    {
        Console.WriteLine("Paid with Credit Card");
    }
}

class PayPalPayment : IPaymentStrategy
{
    public void Pay()
    {
        Console.WriteLine("Paid with PayPal");
    }
}

class CryptoPayment : IPaymentStrategy
{
    public void Pay()
    {
        Console.WriteLine("Paid with Cryptocurrency");
    }
}

class PaymentContext
{
    private readonly IPaymentStrategy _strategy;

    public PaymentContext(IPaymentStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void ExecutePayment()
    {
        _strategy.Pay();
    }
}

class Program
{
    static void Main()
    {
        //Console.WriteLine("Hello, Taihou");

        var payments = new PaymentContext[]
        {
            new PaymentContext(new CreditCardPayment()),
            new PaymentContext(new PayPalPayment()),
            new PaymentContext(new CryptoPayment())
        };

        foreach (var payment in payments)
        {
            payment.ExecutePayment();
        }
    }
}