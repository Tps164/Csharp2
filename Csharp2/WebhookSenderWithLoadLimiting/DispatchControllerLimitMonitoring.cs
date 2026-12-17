using System;

namespace Csharp2.WebhookSenderWithLoadLimiting;

/*

SemaphoreSlim - асинхронный турнкет с ограниченным числом пропусков(например 3)
await semaphore.WaitAsync(ct) - запрашивает пропуск перед запросом.

первые 3 задачи забирают пропуска и работают, 4 задача не блокирует поток ОС,
а асинхронно ждет в очереди семафора, пока кто то освободит место

await semaphore.WaitAsync(ct) вызывается до блока try
внутри блока try выполняет полезная работа 
в блоке finally вызывается samephore.Realise(); // возврат пропуска

Почему именно так: если отмена ct сработает в момент ожидания на WaitAsync(ct), 
пропуск задача так и не получила; если бы WaitAsync стоял внутри try, 
блок finally попытался бы вернуть чужой пропуск, и вылетел бы SemaphoreFullException. 

А если ошибка или отмена случилась уже после получения пропуска, finally гарантирует,
что пропуск не сгорит и не повесит все остальные задачи в вечном ожидании.

*/

public class DispatchControllerLimitMonitoring
{
    public int ActiveRequests => _activeRequests; // { get { return _activeRequests; }}
    private int _activeRequests;
    public int MaxObservedConcurency { get; private set; }

    private readonly object _lock = new(); // служебный объект замок для оператора lock(_lock) {}.
    // Нужен чтобы в критическую секцию кода мог войти только один поток одновременно.

    public async Task SendingSingleWebhookAsync(WebhookNotification notification, CancellationToken ct)
    {

        try
        {
            var a = Interlocked.Increment(ref _activeRequests); // безопасный инкремент ++
            // ref - передает прямой адрес переменной в памяти(как указатель)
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
                        semaphore.Release(); // возвращает 1 пропуск в семафор
                        // находитьс в finally, чтобы не потеряться при отмене
                    }
                }
            )
            .ToList();

        bool[] result = await Task.WhenAll(tasks); // нужен новый лист? // какая то ошибка

        return result.Count(b => b);

    }
}
