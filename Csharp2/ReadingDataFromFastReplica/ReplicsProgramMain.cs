using System.Diagnostics;

namespace Csharp2.ReadingDataFromFastReplica;

public class ReplicsProgramMain
{
    public static async Task ReplicsMain()
    {
        // сценарий А
        Console.WriteLine("сценарий а");

        List<Replica> replics =
        [
            new Replica("RU-FastFail", 150, "", true),
            new Replica("EU-Winner", 400, "UserProfile_v1", false),
            new Replica("US-Slow", 3000, "", false),
            new Replica("Asia-Lag", 5000, "", false),
        ];

        Stopwatch sw = new();
        ReplicaPollingService pollingService = new();
        CancellationToken ct = CancellationToken.None;

        sw.Start();
        var winReplica = await pollingService.GetFastestResponseAsync(replics, ct);

        sw.Stop();

        await Task.Delay(50);

        Console.WriteLine($"затраченное время {sw.ElapsedMilliseconds}");

        foreach (var el in replics)
        {
            Console.WriteLine($"Статус реплики: {el.Status}");
        }

        Console.WriteLine($"победившая реплика: {winReplica?.RegionName}, ее данные: {winReplica?.ReturnedData}");
        // вопрос значит что если ует null, то ниче страшного?


        // сценарий б
        Console.WriteLine("сценарий б");

        List<Replica> replics2 =
        [
            new Replica("RU-FastFail", 150, "", true),
            new Replica("EU-Winner", 400, "UserProfile_v1", false),
            new Replica("US-Slow", 3000, "", false),
            new Replica("Asia-Lag", 5000, "", false),
        ];

        using var cts = new CancellationTokenSource();
        cts.CancelAfter(100);

        sw.Restart();
        var winReplica2 = await pollingService.GetFastestResponseAsync(replics2, cts.Token);
        sw.Stop();

        await Task.Delay(50); // микропауза

        Console.WriteLine($"победившая реплика: {winReplica2?.RegionName ?? "Нет ответа"}, ее данные: {winReplica2?.ReturnedData ?? "Нет ответа"}");

        foreach (var el in replics2)
        {
            Console.WriteLine($"Статус реплики: {el.Status}");
        }

        Console.WriteLine($"затраченное время {sw.ElapsedMilliseconds}");


    }
}

/*
мои вопросы: 
как именно работает вот эти все такены
        CancellationToken ct = CancellationToken.None;
что эти строчки значат и как они связаны между собой,
что мы передаем в параметры метода, и как именно работют и что вообще такое эти ваши токены(св-во)

        var winReplica = await pollingService.GetFastestResponseAsync(replics, ct);
что такое ct

        using var cts = new CancellationTokenSource();
что это значит?
        var winReplica2 = await pollingService.GetFastestResponseAsync(replics2, cts.Token);
что это за токен? cts.Token

ты же сам говорил что пульт отмены может быть токо у босса, но не у рабочего,а тут мы рабочему даем пульт отмены

        cts.CancelAfter(100);
что это

*/