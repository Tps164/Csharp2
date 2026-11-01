using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Transaction_Alert_Engine
{
    internal class TransactionProcessor
    {
        private List<Transaction> transactionList = new List<Transaction>();

        // события
        public event Action<Transaction>? ProcessTransaction;
        public event Action<Transaction, string>? SuspiciousTransactionDetected;

        public void RegisterTransaction(Transaction transaction) => transactionList.Add(transaction);

        // тоесть события action которые мы объявили ранее, ни как не связаны с func которые мы объявлеяем в методе?

        public void Process(Transaction transaction, Func<Transaction, bool> fraundCheckRule, string suspicionReason)
        {
            bool isFraund = fraundCheckRule(transaction);
            if (isFraund == true)
            {
                transaction.isSuspicious = true; // меняем флаг
                SuspiciousTransactionDetected?.Invoke(transaction, suspicionReason); // Если подписчики не null - вызвать их, если подписчики null - ниче не делать
            }
            else
            {
                ProcessTransaction?.Invoke(transaction);
            }
        }

        public List<Transaction> FilterTransactions(Func<Transaction, bool> predicate) //предикат это любая функция которая возвращает false/true
        {
            var k = transactionList.Where(predicate).ToList();
            return k;
        }

        public decimal CalculateTotal(Func<Transaction, bool> predicate, Func<Transaction, decimal> selector)
        {
            var k = transactionList.Where(predicate).Sum(selector);
            return k;
        }
    }
}
