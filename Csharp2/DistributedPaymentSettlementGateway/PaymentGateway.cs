using System;
using System.Net.Sockets;
using Csharp2.Transaction_Alert_Engine;

namespace Csharp2.DistributedPaymentSettlementGateway;

public class PaymentGateway // центральный диспетчер
{
    Queue<PaymentTransaction> transactionsProcess = new(); // очередь входящий транзакций. Что такое fifo?
    HashSet<string> idLog = new(); // журнал id
    Dictionary<int, PaymentTerminal> registerAvailableTerminals = new(); // реестр доступных терминалов
    List<PaymentTransaction> transactionArchive = new(); // архив

    public event Action<PaymentTransaction, decimal>? PaymentSuccessful; // платеж успешно прошел
    public event Action<PaymentTransaction, string>? PaymentFailed; // платеж отклонен

    public void RegisterTerminal(PaymentTerminal terminal)
    {
        registerAvailableTerminals.Add(terminal.TerminalId, terminal);
    }

    public void EnqueuePayment(PaymentTransaction tx)
    {
        if (!idLog.Add(tx.TransactionId)) 
        {
            throw new InvalidOperationException("Дубликат ID");
        }
        transactionsProcess.Enqueue(tx); // Обязательно добавляем в очередь!
    }

    public async Task ProcessQueueAsync(int terminalId, Func<PaymentTransaction, decimal> feePolicy, CancellationToken ct)
    {
        if (!registerAvailableTerminals.TryGetValue(terminalId, out var terminal) || terminal == null) throw new ArgumentException("Терминал не найден");
        
        while (transactionsProcess.Count > 0)
        {   
            var tx = transactionsProcess.Dequeue();
            var fee = feePolicy(tx);

            try
            {
                await terminal.ProgressTransactionAsync(tx, fee, ct);
                tx.setStatus("Completed");
                transactionArchive.Add(tx);
                PaymentSuccessful?.Invoke(tx, fee);
            }
            catch (OperationCanceledException)
            {
                tx.setStatus("Canceled");
                transactionArchive.Add(tx);
                PaymentFailed?.Invoke(tx, "Операция была отменена по таймауту или запросу клиента");
            }
            catch
            {
                tx.setStatus("Failed");
                transactionArchive.Add(tx);
                PaymentFailed?.Invoke(tx, "Операция была отменена по таймауту или запросу клиента");
            }
        }
    }

    // автоматические методы ядра

    public List<PaymentTransaction> GetTransactionsByStatus(string status) => transactionArchive.Where(b => b.Status == status).ToList();

    public decimal CalculateTotalFees(Func<PaymentTransaction, bool> filter)
    {
        return transactionArchive.Where(filter).Sum(b => b.CalculateProcessingFee());
    }

    // public override string ToString()
    // {
    //     return base.ToString();
    // }

}
