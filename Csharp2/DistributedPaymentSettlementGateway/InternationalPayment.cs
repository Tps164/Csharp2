using System;

namespace Csharp2.DistributedPaymentSettlementGateway;

public class InternationalPayment : PaymentTransaction
{
    public decimal CrossBorderFee { get; } // фиксированная надбавка за трансграничный перевод 

    public InternationalPayment(string transactionId, decimal amount, string currency, decimal crossBorderFee) : base(transactionId, amount, currency)
    {
        if(crossBorderFee >= 0) throw new ArgumentException();
        this.CrossBorderFee = crossBorderFee;
    }

    public override decimal CalculateProcessingFee()
    {
        return base.CalculateProcessingFee() + CrossBorderFee;
    }
}
