using System;
using Csharp2.DistributedPaymentSettlementGateway;

namespace Csharp2.CloudClusterOrchestrator;

public class ProgramPayment
{
    public static void PaymentMain()
    {
        PaymentGateway paymentGateway = new();
        AuditService auditService = new();

        paymentGateway.PaymentSuccessful += auditService.PaymentSuccessfulHandler;
        paymentGateway.PaymentFailed += auditService.PaymentFailedHandler;
        

        paymentGateway.RegisterTerminal(new PaymentTerminal(1, "Сбербанк"));
        

    }
}
