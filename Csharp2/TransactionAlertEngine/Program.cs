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

            transactionProcessor.ProcessTransaction += t => Console.WriteLine($"Успешно обработан ID: {t.Id}");

            transactionProcessor.RegisterTransaction(new Transaction(1, "535353", 4242, "шото там", false));
            transactionProcessor.RegisterTransaction(new Transaction(2, "5353", 4242, "шотоам", true));
            transactionProcessor.RegisterTransaction(new Transaction(3, "535423353", 4242, "ш там", false));
            transactionProcessor.RegisterTransaction(new Transaction(4, "53543353", 4242, "шото там", true));

            transactionProcessor.SuspiciousTransactionDetected += securityAuditService.OnSuspiciousTransactionDetected; // что делает эта строчка? 
            var t1 = new Transaction(1, "535353", 150000m, "Transfer", false);
            
            // передаем: 1) объект, лямбду-проверку (Func), 3) причину
            transactionProcessor.Process(
                t1,
                t => t.Amount > 100000 || (t.Category == "Withdrawal" && t.Amount > 50000), // объясни для дауна, что тут происходит и как оно понимает и передает это и переводит эту строку в функцию?? я верно понял что этот делегат переданный в Process, ищет похожую. функцию в коде в которой переданны Trans, и bool возвращается? 
                "Превышен лимит операции"
            );
        }
    }


}
