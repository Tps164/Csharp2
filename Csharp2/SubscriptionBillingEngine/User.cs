using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class User
    {
        public int Id { get; }
        public string Name { get; }
        public int BaseCost { get; } // можно было и decimal
        public int CurrentBalance { get; set; } 
        public string Status { get; set; }
        
        public User(int id, string name, int baseCost, int currentBalance)
        {
            Id = id;
            Name = name;
            
            if (baseCost < 0) throw new ArgumentException();
            else BaseCost = baseCost;

            if(currentBalance < 0) throw new ArgumentException();
            else CurrentBalance = currentBalance;
            
            Status = "Неактивна";
        }
    }
}
