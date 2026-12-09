using System;

namespace Csharp2.DistributedPaymentSettlementGateway;

public class CryptoPayment : PaymentTransaction
{
    public decimal NetworkGasFee { get; } // коммисия за блокчейн-сети
 
    public CryptoPayment(string transactionId, decimal amount, string currency, decimal networkGasFee) : base(transactionId, amount, currency)
    {
        this.NetworkGasFee = networkGasFee;
    }

    public override decimal CalculateProcessingFee()
    {
        return base.CalculateProcessingFee() * 0.5m + NetworkGasFee;
    }
}
