using Csharp2.SubscriptionBillingEngine;
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class TradingEngine
    {
        public event Action<Order>? SuccessOrder;
        public event Action<Order>? FailureOrder;
        public event Action<Order, string>? BlockedOrder;

        public void PlacingOrder(Order order, Func<Order, decimal> calculateRules)
        {
            decimal finalCost = calculateRules(order);

            if(order.CountPromotions >= 1000)
            {
                BlockedOrder?.Invoke(order, "Слишком много акций!");
                order.Status = "Заблокирован";
            } else
            {
                if(order.CurrentBalance < finalCost)
                {
                    FailureOrder?.Invoke(order, finalCost - order.CurrentBalance);
                    order.Status = "Отклонен";
                } 
            }

            

            


        }



    }
}
