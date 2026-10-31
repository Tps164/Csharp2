using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Csharp2.Transaction_Alert_Engine
{
    internal class Transaction
    {
        public int Id {  get; }
        public string AccountNumber { get; }
        public decimal Amount { get; }
        public string Category { get; }
        public bool isSuspicious { get; set; } // префикс "_" допустим для полей класса, но запрещен для свойств { get; set; }

        public Transaction(int id, string accountNumber, decimal amount, string category, bool isSuspicious)
        {
            Id = id;

            if (accountNumber == null || accountNumber == " ") throw new ArgumentException(); 
            else AccountNumber = accountNumber;

            if(amount <= 0) throw new ArgumentException(); // встроенный класс ошибки(программа упадет, и выводит в консоль текст ошибки)
            else Amount = amount;
            
            Category = category;
            this.isSuspicious = isSuspicious;
        }

    }
}
