using Csharp2.Transaction_Alert_Engine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Channels;

namespace Csharp2.TransactionAlertEngine
{
    internal class Program
    {
        public static void ProgramMain()
        {

            TransactionProcessor transactionProcessor = new TransactionProcessor();
            SecurityAuditService securityAuditService = new SecurityAuditService();

            //securityAuditService += SuspiciousTranca// Хз как

            //processor.TransactionProcessor += t => Console.WriteLine("Успешная обработка транзакции");

            transactionProcessor.RegisterTransaction(new Transaction(1, "535353", 4242, "шото там", false));
            transactionProcessor.RegisterTransaction(new Transaction(2, "5353", 4242, "шотоам", true));
            transactionProcessor.RegisterTransaction(new Transaction(3, "535423353", 4242, "ш там", false));
            transactionProcessor.RegisterTransaction(new Transaction(4, "53543353", 4242, "шото там", true));

            transactionProcessor.Process()
            transactionProcessor.SuspiciousTransactionDeleted += securityAuditService.OnSuspiciousTransactionDetected;
        }
    }


}
