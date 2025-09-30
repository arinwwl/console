using System;


interface IPayment
{
    void Process(decimal amount);
}


class CreditCardPayment : IPayment
{
    public void Process(decimal amount) =>
        Console.WriteLine($"Оплата {amount} через CreditCard");
}

class PayPalPayment : IPayment
{
    public void Process(decimal amount) =>
        Console.WriteLine($"Оплата {amount} через PayPal");
}

class CryptoPayment : IPayment
{
    public void Process(decimal amount) =>
        Console.WriteLine($"Оплата {amount} через Crypto");
}


interface IPaymentSystem
{
    IPayment Create();
}

class CreditCardPaymentSystem : IPaymentSystem
{
    public IPayment Create() => new CreditCardPayment();
}

class PayPalPaymentSystem : IPaymentSystem
{
    public IPayment Create() => new PayPalPayment();
}

class CryptoPaymentSystem : IPaymentSystem
{
    public IPayment Create() => new CryptoPayment();
}

class Program
{
    static void Main()
    {
        IPaymentSystem creator = new CreditCardPaymentSystem();
        IPayment creditCard = creator.Create();

        creator = new PayPalPaymentSystem();
        IPayment paypal = creator.Create();

        creator = new CryptoPaymentSystem();
        IPayment crypto = creator.Create();

        creditCard.Process(1000);
        paypal.Process(2000);
        crypto.Process(3000);
    }
}
