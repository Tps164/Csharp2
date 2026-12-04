using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal class OrderProcessor
    {
        public List<Order> Orders { get; } = new List<Order>(); // создали список с автосвойством только для чтения ссылки { get; }

        // События
        public event Action<Order>? OrderProcessed; // срабатывает при успешной обработке заказа
        public event Action<Order, string>? OrderFailed; // срабатывает при неудаче

        public void RegisterOrder(Order order) // добавляет заказ в список
        {
            Orders.Add(order);
        }

        public void Process(Order order)
        {
            try
            {
                order.GetTotalCost();
                order.Status = "Processed";
                OrderProcessed?.Invoke(order); // если никто не подписался, программа не упадет, Invoke - оператор безопасного вызова
            }
            catch (Exception ex)
            {
                order.Status = "Failed";
                OrderFailed?.Invoke(order, ex.Message); // вызываем ошибку, передаем заказ и текст ошибки
            }
        }

        public List<Order> FilterOrders(Func<Order, bool> predicate) // делигат, принимающий заказ и возвращающий true/false
        {
            return Orders.Where(predicate).ToList(); // а по какому признаку фильтровать?
        }


    }
}
