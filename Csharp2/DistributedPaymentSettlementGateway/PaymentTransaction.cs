using System;

namespace Csharp2.DistributedPaymentSettlementGateway;

public class PaymentTransaction
{
    // что значит шлюз?

    public string TransactionId { get; } // номер транзакции
    public decimal Amount { get; private set; } // сумма платежа
    public string Currency { get; } // валюта
    public string Status { get; private set; } // статус транзакции

    public void setStatus(string newStatus)
    {
        this.Status = newStatus;
    }

    public virtual decimal CalculateProcessingFee() // расчет базовой коммисии шлюза
    {
        return this.Amount *= 0.02m;
    }

    public PaymentTransaction(string transactionId, decimal amount, string currency)
    {
        try
        {
            if(amount < 0 || transactionId == null || currency == null) throw new ArgumentException();
            this.Amount = amount;
            this.TransactionId = transactionId;
            this.Currency = currency;
            this.Status = "Pending";
        } catch(Exception ex)
        {
            System.Console.WriteLine($"Amount меньше нуля / TransactionId или Currency пуст. Ошибка: {ex}");
        }
        // try-catch не надо?
    }
}
