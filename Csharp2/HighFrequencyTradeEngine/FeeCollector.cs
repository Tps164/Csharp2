using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class FeeCollector
    {
        public decimal CommissionsMoney { get; private set; }
        public void BrokerProfit(Order order, decimal amount)
        {
            
            CommissionsMoney += amount;
        }
    }
}
