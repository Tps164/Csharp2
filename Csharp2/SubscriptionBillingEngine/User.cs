using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class User
    {
        public int Id { get; }
        public string Name { get; }
        public decimal BaseCost { get; } // можно было и decimal
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; } // статус подписки

        public User(int id, string name, decimal baseCost, decimal currentBalance)
        {
            Id = id;
            Name = name;
            
            if (baseCost <= 0) throw new ArgumentException();
            else BaseCost = baseCost;

            if(currentBalance < 0) throw new ArgumentException();
            else CurrentBalance = currentBalance;

            IsActive = false;
        }
    }
}
