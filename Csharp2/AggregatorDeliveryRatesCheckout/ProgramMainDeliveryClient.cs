using System;
using System.Diagnostics;

namespace Csharp2.AggregatorDeliveryRatesCheckout;

public class ProgramMainDeliveryClient
{
    public static async Task DeliveryClientMain()
    {
        // сценарий А
        List<ProviderConfiguration> providers =
        [
            new("fast", 300, 450m, false),
            new("sred", 900, 320m, false),
            new("failed", 500, 290m, true),
            new("zavish", 5000, 200m, false)
        ];


        ShippingCalculationService shippingCalculationService = new();

        using var cts = new CancellationTokenSource(); // TimeSpan.FromMilliseconds(1200)

        // using - когда выполнение метода дойдет до конца, у cts вызовется метод .Dispose(),
        // который остановит таймер и освободит таймер

        cts.CancelAfter(1200); // TimeSpan.FromMilliseconds(1200) можно двумя способами назначить время отмены

        var sw = Stopwatch.StartNew(); // запускаем секундомер

        var provadersgood = await shippingCalculationService.PollingAllProvidersAsync(providers, cts.Token);

        sw.Stop();
        System.Console.WriteLine($"прошедшее время: {sw.ElapsedMilliseconds}");

        var res1 = provadersgood.ToList();

        System.Console.WriteLine($"список всех тарифов: ");

        foreach (var el in res1)
        {
            System.Console.WriteLine(el.ServiceName);
        }

        var res2 = provadersgood.OrderBy(b => b.Price).FirstOrDefault();
        System.Console.WriteLine("Самый дешевый: ");

        System.Console.WriteLine(res2?.ServiceName);


        // Сценарий Б

        using var ctsAbort = new CancellationTokenSource();
        ctsAbort.CancelAfter(200);

        sw.Restart();
        var provaders2 = await shippingCalculationService.PollingAllProvidersAsync(providers, ctsAbort.Token);

        sw.Stop();
        System.Console.WriteLine($"прошедшее время: {sw.ElapsedMilliseconds}, колво полученных тарифов: {provaders2.Count}");

    }
}
