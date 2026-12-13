using System;

namespace Csharp2.AggregatorDeliveryRatesCheckout;

public class DeliveryRate
{
    public string ServiceName { get; }
    public decimal Price { get; }
    public int ResponceTimeMs { get; }

    public DeliveryRate(string name, decimal price, int responceTimeMs)
    {
        if (string.IsNullOrWhiteSpace(name) || price < 0 && responceTimeMs <= 0)
        {
            throw new ArgumentException();
        }

        this.ServiceName = name;
        this.Price = price;
        this.ResponceTimeMs = responceTimeMs;
    }
}
