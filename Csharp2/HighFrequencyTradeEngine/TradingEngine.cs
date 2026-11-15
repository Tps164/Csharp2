using Csharp2.SubscriptionBillingEngine;
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class TradingEngine
    {
        public event Action<Order, decimal>? SuccessOrder;
        public event Action<Order, decimal>? FailureOrder;
        public event Action<Order, string>? BlockedOrder;

        List<Order> orders = new(); // что это за запись списка?

        public void AddOrders(Order order)
        {
            orders.Add(order);
        }

        public void PlacingOrder(Order order, Func<Order, decimal> calculateRules)
        {
            decimal finalCost = calculateRules(order);

            if (order.CountPromotions >= 1000)
            {
                BlockedOrder?.Invoke(order, "Слишком много акций!");
                order.Status = "Заблокирован";
            } else
            {
                if (order.CurrentBalance < finalCost)
                {
                    FailureOrder?.Invoke(order, finalCost - order.CurrentBalance);
                    order.Status = "Отклонен";
                } else
                {
                    order.CurrentBalance -= finalCost;
                    SuccessOrder?.Invoke(order, finalCost);
                }
            }
        }

        public List<Order> FilterOrders(Func<Order, bool> filter) // почему должно возвращаться bool?
        {
            return orders.Where(filter).ToList();
        }

        public decimal AggregationsOrders(Func<Order, bool> filter, Func<Order, decimal> selector) // чпочему у этих делегатов, возвращаемое значения bool и decimal? Where и Select их принимают? как это работает
        {
            return orders.Where(filter).Select(selector).Sum(); // что мы можем вообще передавать в where и select?
        }



    }
}
