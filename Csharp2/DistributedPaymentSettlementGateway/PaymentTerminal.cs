using System;

namespace Csharp2.DistributedPaymentSettlementGateway;

public class PaymentTerminal
{
    public int TerminalId { get; } // уникальный id терминала
    public string BankName { get; } // имя банка
    public decimal TotalProcessedVolume { get; private set; } // общий объем успешно проведенных средст

    public async Task ProgressTransactionAsync(PaymentTransaction transaction, decimal finalFee, CancellationToken ct)
    {
        await Task.Delay(1000, ct); // имитация сетевого запроса через неблокирующую паузу
        ct.ThrowIfCancellationRequested();
        TotalProcessedVolume += transaction.Amount;
    }

    public PaymentTerminal(int terminalId, string bankName)
    {
        this.TerminalId = terminalId;
        this.BankName = bankName;
    }
}
