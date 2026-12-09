using System;
using Csharp2.DistributedPaymentSettlementGateway;

namespace Csharp2.CloudClusterOrchestrator;

public class ProgramPayment
{
    public async static Task PaymentMain()
    {
        PaymentGateway paymentGateway = new();
        AuditService auditService = new();

        paymentGateway.PaymentSuccessful += auditService.PaymentSuccessfulHandler;
        paymentGateway.PaymentFailed += auditService.PaymentFailedHandler;

        // tokens
        CancellationTokenSource cts = new(); // создали пульт управл отменой
        cts.CancelAfter(1500); // таймер на 1.5с (через 1.5с нажмется Cancel)

        paymentGateway.RegisterTerminal(new PaymentTerminal(1, "Сбербанк"));

        List<PaymentTransaction> paymentTransactions = new List<PaymentTransaction>()
        {
            new PaymentTransaction("TX-101", 10000m, "RUB"),
            new InternationalPayment("TX-102", 50000m, "USD", 1500m),
            new CryptoPayment("TX-103", 30000m, "USDT", 200m)
        };

        /* try
        {
            paymentGateway.EnqueuePayment(new PaymentTransaction("TX-101", 10000m, "RUB"));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"[ПЕРЕХВАЧЕН ДУБЛИКАТ]: {ex.Message}");
        }
        */

        foreach (var tx in paymentTransactions)
        {
            paymentGateway.EnqueuePayment(tx);
        }

        await paymentGateway.ProcessQueueAsync(
            1,
            b => b.CalculateProcessingFee() > 20000m ? b.CalculateProcessingFee() * 0.9m : b.CalculateProcessingFee(),
            CancellationToken.None
        );

        List<PaymentTransaction> paymentTransactions2 = new List<PaymentTransaction>()
        {
            new PaymentTransaction("TX-241", 1000m, "RUB"),
            new InternationalPayment("TX-2542", 5000m, "USD", 1500m),
            new CryptoPayment("TX-4043", 3000m, "USDT", 200m),
        };

        foreach (var tx in paymentTransactions2)
        {
            paymentGateway.EnqueuePayment(tx);
        }

        await paymentGateway.ProcessQueueAsync(
            1,
            b => b.CalculateProcessingFee() > 20000m ? b.CalculateProcessingFee() * 0.9m : b.CalculateProcessingFee(),
            cts.Token
        );

        var statusCanceled = paymentGateway.GetTransactionsByStatus("Canceled");

        System.Console.WriteLine("транзакции со статусом Canceled: ");
        foreach (var el in statusCanceled)
        {
            System.Console.WriteLine($"{el.ToString()}");
        }

        var totalFee = auditService.TotalFeesCollected;
        System.Console.WriteLine($"общая собранная коммисия: {totalFee}");
    }
}
