using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class SendingNotifications
    {
        
        // При успехе
        public void ReplenishmentSuccess(User user, decimal amount)
        {
            Console.WriteLine($"Попдписка продлена! Ваш баланс: {user.CurrentBalance}"); // как обратить?
        }

        // При нехватке средств
        public void LackOfFunds(User user, decimal amount)
        {
            Console.WriteLine($"Нехватка средств! Приостановка доступа к сервису!");
        }
    }
}
