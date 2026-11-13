using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class FinancialAnalytics
    {
        public decimal TotalAmount { get; private set; }

        public decimal СountTotalAmount(User user, decimal chargedAmount) 
        {
            return TotalAmount =+ chargedAmount;
        }

        // зачем принимать user? (этот класс будет в подпиcчиках? я верно понял чтобы сделаться подписчиком события,
        // метод должен иметь туже сигнатуру? почему у меня не получается понять события и делигаты?..
        // я изначально посмотрел плохой источник где ничего не понял?.. раньше было проще понять
    }
}
