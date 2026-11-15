using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal class Program
    {
        public static void ProgramMain()
        {
            OrderProcessor orderProcessor = new OrderProcessor();

            //orderProcessor.OrderProcessed += order =>
            //{
            //    $"[УСПЕХ] Заказ #{order.Id} для {order.ClientName}. Итого к оплате: {order.GetTotalCost()} руб."; // че значит?
            //};

            //orderProcessor.OrderFailed += order => // как это работает
            //{
            //    Console.WriteLine($"[ОШИБКА] Заказ #{order.Id} отклонен. Причина: {error}");
            //};
        }
    }
}
