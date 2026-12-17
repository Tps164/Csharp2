using System;

namespace Csharp2.WebhookSenderWithLoadLimiting;

public class DispatchControllerLimitMonitoring
{
    public int ActiveRequests => _activeRequests; // это как работает?
    private int _activeRequests;
    public int MaxObservedConcurency { get; private set; }
    private readonly object _lock = new(); // что это?

    public async Task SendingSingleWebhookAsync(WebhookNotification notification, CancellationToken ct)
    {

        try
        {
            var a = Interlocked.Increment(ref _activeRequests); // безопасный инкремент ++
            // что такое ref и др? out..
            if (a > MaxObservedConcurency) {
                lock (_lock) // в один момет в фигруных скобках может находиться тольк один поток
                {
                    MaxObservedConcurency = a;
                }
            }

            if (a > 3) throw new InvalidOperationException("429 Too Many Requests");

            await Task.Delay(notification.ProcessingDelayMs, ct);
        }
        finally
        { // что такое finally? ее можно исп только с try catch?
            Interlocked.Decrement(ref _activeRequests); // чтобы был всегда 0
        } // не ловим ошибок (они отправляются наверх)
    }

    public async Task<int> BulkMailingAsync(IEnumerable<WebhookNotification> notifications, int maxConcurency, CancellationToken ct) // пакетная рассылка
    {
        using var semaphore = new SemaphoreSlim(maxConcurency, maxConcurency); // турникет // (<скоко пропуском изначально>, <жесткий потолок пропусков>)

        // как это сделать через select, без вспомогательного метода?

        // не понял что нужно сделать

        var tasks = notifications
            .Select(
                async b =>
                {
                    try
                    {
                        await semaphore.WaitAsync(ct);

                    }
                    catch (OperationCanceledException)
                    {
                        return false;
                    }

                    try
                    {
                        await SendingSingleWebhookAsync(b, ct);
                        return true;
                    }
                    catch (OperationCanceledException)
                    {
                        return false;
                    }
                    finally
                    {
                        semaphore.Release(); // что это значит?
                    }
                }
            )
            .ToList();

        bool[] result = await Task.WhenAll(tasks); // нужен новый лист? // какая то ошибка

        return result.Count(b => b);

    }
}
