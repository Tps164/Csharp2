using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class NotificationService
    {
        public void SuccessNotification(Order order, decimal amount)
        {
            Console.WriteLine($"Исполнение ордера, списано: {amount}, ваш баланс: {order.CurrentBalance}");
        }

        public void FailedNotification(Order order, decimal amount)
        {
            Console.WriteLine($"Предупреждение о маржин-колле. Для покупки необходимо еще: {amount - order.CurrentBalance}"); // что такое маржин-колл?
        }
    }
}
