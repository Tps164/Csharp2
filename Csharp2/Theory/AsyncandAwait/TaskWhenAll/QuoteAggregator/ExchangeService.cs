namespace Csharp2.Theory.AsyncandAwait.TaskWhenAll.QuoteAggregator;

public class ExchangeService
{
    public async Task<decimal> GetPriceAsync(string exchangeName, int delayMs, decimal price)
    {
        if (delayMs < 0 || price < 0 || string.IsNullOrWhiteSpace(exchangeName)) throw new ArgumentException();
        await Task.Delay(delayMs);
        return price;
    }

}