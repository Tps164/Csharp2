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

        public void PlacingOrder(Order order, Func<Order, decimal> calculateRules, Func<Order, bool> securityCheck)
        {
            orders.Add(order);

            decimal tradeAmount = order.CountPromotions * order.BaseCost; // Посчитать стоимость самого актива

            // Посчитать комиссию через процент из правила
            decimal feePercent = calculateRules(order); // вернет 0.015m
            decimal feeAmount = tradeAmount * feePercent; // размер комиссии в деньгах

            decimal finalCost = tradeAmount + feeAmount; // Итоговая сумма к списанию с трейдера

            decimal deficit = finalCost - order.CurrentBalance; // 94 760 - 53 000 = 41 760

            if (securityCheck(order))
            {
                BlockedOrder?.Invoke(order, "Слишком много акций!");
                order.Status = "Заблокирован";
            }
            else
            {
                if (order.CurrentBalance < finalCost)
                {
                    FailureOrder?.Invoke(order, deficit);
                    order.Status = "Отклонен";
                }
                else
                {
                    order.CurrentBalance -= finalCost;
                    SuccessOrder?.Invoke(order, feeAmount);
                }
            }
        }

        public List<Order> FilterOrders(Func<Order, bool> filter) // почему должно возвращаться bool?
        {
            return orders.Where(filter).ToList();
        }

        public decimal AggregationsOrders(Func<Order, bool> filter, Func<Order, decimal> selector) // чпочему у этих делегатов, возвращаемое значения bool и decimal? Where и Select их принимают? как это работает
        {
            return orders.Where(filter).Select(selector).Sum(); // Where возвращает bool(true/false) по каждому эл-ту(подходит или нет).
                                                                // Where решает, брать объект или нет. Select выделяет какое то поле и выполняет всю цепочку чисто для него (.Select(b => b.BaseCost))
        }



    }
}
