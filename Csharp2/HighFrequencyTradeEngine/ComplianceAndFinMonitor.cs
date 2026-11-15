using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class ComplianceAndFinMonitor // что такое комплаенс и финмониторинг?
    {
        public int CountIncidents { get; private set; }

        public void BlockedOrder(Order order, string msg)
        {
            CountIncidents++;
            Console.WriteLine($"Тревожное оповещение: <<{msg}>>");
        }
    }
}
