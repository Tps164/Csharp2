using System;

namespace Csharp2.DistributedPaymentSettlementGateway;

public class AuditService
{
    public decimal TotalFeesCollected { get; private set; }

    public void PaymentSuccessfulHandler(PaymentTransaction paymentTransaction, decimal fee)
    {
        TotalFeesCollected += fee;
        System.Console.WriteLine("Успешно! Коммисия пополнена");
    }

    public void PaymentFailedHandler(PaymentTransaction paymentTransaction, string msg)
    {
        System.Console.WriteLine("Произошел сбой! Отмена транзакции");
    }
}
