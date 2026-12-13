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
        if (amount <= 0 || string.IsNullOrWhiteSpace(transactionId) || string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Недопустимые параметры транзакции.");
        }

        TransactionId = transactionId;
        Amount = amount;
        Currency = currency;
        Status = "Pending";
    }
}
