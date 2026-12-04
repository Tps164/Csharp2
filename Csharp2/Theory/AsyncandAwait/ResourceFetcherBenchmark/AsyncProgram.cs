using System.Diagnostics;

namespace Csharp2.Theory.AsyncandAwait.ResourceFetcherBenchmark;

public class AsyncProgram
{
    public async static Task AsyncProgramMain()
    {
        Stopwatch stopwatch = new Stopwatch();

        DataDetcher dataDetcher = new DataDetcher();
        
        // Эксперимент 1 (Последовательный запуск):
        
        stopwatch.Start();
        var res1 = await dataDetcher.FetchDataAsync("Ресурс 1", 2000, 1024);
        var res2 = await dataDetcher.FetchDataAsync("Ресурс 2", 3000, 2048);
        stopwatch.Stop();

        Console.WriteLine($"Суммарный объем полученных байт: {res1 + res2}. Общее затраченное время в мс: {stopwatch.Elapsed}");
        
        // Эксперимент 2 (Конкурентный/Параллельный запуск):
        
        stopwatch.Reset();
        
        stopwatch.Start();
        var res3 = dataDetcher.FetchDataAsync("Ресурс 1", 2000, 1024);
        var res4 = dataDetcher.FetchDataAsync("Ресурс 2", 3000, 2048);

        var bytes1 = await res3;
        var bytes2 = await res4;
        
        stopwatch.Stop();

        Console.WriteLine($"суммарный объем полученных байт: {bytes1 + bytes2}. общее затраченное время в миллисекундах: {stopwatch.ElapsedMilliseconds}");
    }
}