using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Csharp2.TransactionAlertEngine
{
    internal class SecurityAuditService
    {
        private int counti { get; set; } // зачем на доступ к этому полю? если с модификатором private, мы видим его в этом методе, для чего другим классам счетчик?
        public void OnSuspiciousTransactionDetected(Transaction transaction, string reason) 
        {
            counti++;
            Console.WriteLine($"Счетчик увеличен: {counti}");
            Console.WriteLine($"Детали транзакции: id: {transaction.Id}"); // как обратиться к полю?

        }
        
    }
}
