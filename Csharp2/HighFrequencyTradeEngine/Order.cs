using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class Order
    {
        // Свойства с корректно ограниченными аксессорами

        public int Id { get; }
        public string Name { get; }
        public string TypeActive {  get; }
        public decimal BaseCost { get; }
        public decimal CurrentBalance { get; set; }
        public string Status { get; set; }
        public int CountPromotions { get; }

        public Order(int id, string name, string typeActive, decimal baseCost, decimal currentBalance, int countPromotions)
        {
            if (baseCost < 0) throw new ArgumentException();
            else BaseCost = baseCost;
            Id = id;
            Name = name;
            TypeActive = typeActive;
            CurrentBalance = currentBalance;
            Status = "На проверке";
            CountPromotions = countPromotions;
        }
    }
}
