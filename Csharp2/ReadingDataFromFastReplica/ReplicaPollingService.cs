using System;

namespace Csharp2.ReadingDataFromFastReplica;

public class ReplicaPollingService
{
    public async Task<ReplicaResult> PollReplicaAsync(Replica replica, CancellationToken ct)
    {
        try
        {
            replica.SetStatus("Running");
            await Task.Delay(replica.ResponseDelayMs, ct);

            if (replica.FailureFlag == true)
            {
                replica.SetStatus("Failed");
                throw new HttpRequestException();
            }

            replica.SetStatus("Completed");
            return new ReplicaResult(replica.RegionName, replica.ReturnedData);
        }
        catch (OperationCanceledException)
        {
            replica.SetStatus("Canceled");
            // тоесть catch в давнном случае нужен просто для смены статуса
            throw; // передает исключение наверх, чтобы вызывающий код знал об отмене
        }
    }

    public async Task<ReplicaResult?> GetFastestResponseAsync(IEnumerable<Replica> replics, CancellationToken externaCt)
    {
        // опять.. что значит using???

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externaCt);
        // linkedCts сработает в 2 случаях - либо если внешний мир отменил externaCt, 
        // либо если внутри метода вызвать linkedCts.Cancel()
        // тот же пульт(грубо говоря соедененный вместе CancellationToken и CancellationTokenSourse)

        List<Task<ReplicaResult>> tasks = new();
        foreach (var el in replics)
        {
            var task = PollReplicaAsync(el, linkedCts.Token);

            tasks.Add(task);
            // tasks.Select(Ad);
        }

        while (tasks.Count > 0)
        {
            var finishedTask = await Task.WhenAny(tasks); // дожидается первую завершившуюся задачу

            tasks.Remove(finishedTask); // чтобы на след итерации не ловить ее снова

            try
            {
                var result = await finishedTask;

                linkedCts.Cancel(); // обрываем все остальные реплики который еще висят в Task.Delay
                return result;

            }
            catch (OperationCanceledException)
            {
                if (externaCt.IsCancellationRequested) return null;
            }
            catch (HttpRequestException) { } // ниче не делаем(если реплика упала, то ждем другую
        }

        return null; // упали все
    }
}

/*
что это 
            await Task.Delay(replica.ResponseDelayMs, ct);

    public async Task<ReplicaResult?> GetFastestResponseAsync(IEnumerable<Replica> replics, CancellationToken externaCt)
что мы передаем в параметры этих методов

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externaCt); 
что это?
            var task = PollReplicaAsync(el, linkedCts.Token);

                linkedCts.Cancel(); // обрываем все остальные реплики который еще висят в Task.Delay

                if(externaCt.IsCancellationRequested) return null;
что это?
*/