using System;
using System.Collections.Generic;
using System.Text;
using Csharp2.Transaction_Alert_Engine;


namespace Csharp2.TransactionAlertEngine
{
    internal class SecurityAuditService
    {
        public int IncidentCount { get; private set; } // запретели менять

        public void OnSuspiciousTransactionDetected(Transaction transaction, string reason) 
        {
            IncidentCount++;
            Console.WriteLine($"Счетчик увеличен: {IncidentCount}");
            Console.WriteLine($"Детали транзакции: id: {transaction.Id}"); // как обратиться к полю?

        }
        
    }
}
