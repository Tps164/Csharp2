using System.Diagnostics;

namespace Csharp2.Theory.AsyncandAwait.TaskWhenAll.QuoteAggregator;

public class Program
{

    public async static Task QuoteProgramMain()
    {
        
        Stopwatch _stopwatch = new Stopwatch();
        ExchangeService _exchangeService = new ExchangeService();
        
        _stopwatch.Start();
        var t1 = _exchangeService.GetPriceAsync("Binance", 1500, 95000m);
        var t2 = _exchangeService.GetPriceAsync("Bybit", 3000, 95200m);
        var t3 = _exchangeService.GetPriceAsync("OKX", 2000, 94800m);
        
        decimal[] prices = await Task.WhenAll(t1, t2, t3);
        _stopwatch.Stop();

        Console.WriteLine($"Время работы программы: {_stopwatch.ElapsedMilliseconds}");

        foreach (var el in prices)
        {
            Console.WriteLine($"price: {el}");
        }

        var avaregePrice = prices.Average();
        Console.WriteLine($"средняя цена по всем биржам: {avaregePrice}");
    }
    
}