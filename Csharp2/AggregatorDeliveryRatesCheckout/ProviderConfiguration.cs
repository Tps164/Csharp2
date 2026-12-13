using System;

namespace Csharp2.AggregatorDeliveryRatesCheckout;

public class ProviderConfiguration
{
    public string ServiceName { get; }
    public int ResponceTimeMs { get; }
    public decimal Price { get; }
    public bool NetworkFailure { get; }

    public ProviderConfiguration(string name, int responceTimeMs, decimal price, bool flag)
    {
        this.ServiceName = name;
        this.ResponceTimeMs = responceTimeMs;
        this.Price = price;
        this.NetworkFailure = flag;
    }

}
