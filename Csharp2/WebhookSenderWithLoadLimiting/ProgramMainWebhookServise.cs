using System;
using System.Diagnostics;

namespace Csharp2.WebhookSenderWithLoadLimiting;

public class ProgramMainWebhookServise
{
    public static async Task MainWebhookServise() // static нужен для того чтобы метод был доптупен везде
    {
        System.Console.WriteLine("тест а");

        Stopwatch sw = new();

        DispatchControllerLimitMonitoring dispatchController = new();
        CancellationToken ct = CancellationToken.None;

        List<WebhookNotification> webhookNotifications = [
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),
            new WebhookNotification(1, "отдел", 400),

        ];

        sw.Start();

        var result = await dispatchController.BulkMailingAsync(webhookNotifications, 3, ct);

        sw.Stop();

        System.Console.WriteLine($"Время: {sw.ElapsedMilliseconds}");
        System.Console.WriteLine($"Успешно отправлено: {result}");
        System.Console.WriteLine($"Активные запросы: {dispatchController.ActiveRequests}");
        System.Console.WriteLine($"Максимальное колво запросов: {dispatchController.MaxObservedConcurency}");

        sw.Restart();



        System.Console.WriteLine("тест б");

        DispatchControllerLimitMonitoring dispatchController2 = new();
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(600);

        sw.Start();
        
        var result2 = await dispatchController2.BulkMailingAsync(webhookNotifications, 3, cts.Token);

        sw.Stop();

        System.Console.WriteLine($"Время: {sw.ElapsedMilliseconds}");
        System.Console.WriteLine($"Успешно отправлено: {result2}");
    }
}
