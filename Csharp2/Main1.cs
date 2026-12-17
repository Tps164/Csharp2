using Csharp2.MagicShop.MagicShop;
using System;
using System.Collections.Generic;
using System.Text;
using Csharp2.SubscriptionBillingEngine;
using Csharp2.CloudClusterOrchestrator;

namespace Csharp2
{
    internal class Main1
    {
        /*        
        Нам нужно подождать завершения задачи перед выходом из программы ➔ пишем await.
        Написали await внутри Main ➔ компилятор требует изменить заголовок Main на public static async Task Main().
        */

        public static async Task Main()
        {
            // 1. Биллинг подписок
            //SubscriptionBillingEngine.BillingMain.ProgramMain();

            // 2. Климат-контроль
            // SmartClimateControl.Program.ProgramMain2();

            // 3. Аудит транзакций
            // TransactionAlertEngine.Program.ProgramMain();

            // 4. Магический магазин
            // MagicShop.MagicShop.ArtifactMain.ArtifactMain1();

            // 5. Стратегия (после устранения блокера)
            // Theory.Strategy.StrategyMain.Run();

            // 6. Платформа трейдинга
            // HighFrequencyTradeEngine.TradeProgram.TradeMain();

            // 7. Аренда серверов(vm)
            // CloudClusterOrchestrator.CloudVMMain.ProgramCloudMain();

            // теория async/await
            // await Theory.AsyncandAwait.ResourceFetcherBenchmark.AsyncProgram.AsyncProgramMain();

            // TaskWhenAll
            // await Theory.AsyncandAwait.TaskWhenAll.QuoteAggregator.Program.QuoteProgramMain();

            // AsyncFailures
            // await Theory.InterceptingAsyncFailures.Program.ProgramFileMain();

            // CancellationToken and CancellationTokenSourse(отмена задач)
            // await Theory.AsyncandAwait.ReportGeneratorCancellation.ProgramMainGeneretor.MainGenerator();

            // CloudClusterOrchestrator
            // await CloudClusterOrchestrator.ProgramPayment.PaymentMain();

            // AggregatorDeliveryRatesCheckout (async/await/cancel)
            // await AggregatorDeliveryRatesCheckout.ProgramMainDeliveryClient.DeliveryClientMain();

            // async практика
            // await ReadingDataFromFastReplica.ReplicsProgramMain.ReplicsMain();

            // SemaphoreSlim(турникет)
            await WebhookSenderWithLoadLimiting.ProgramMainWebhookServise.MainWebhookServise();
        }
    }
}

