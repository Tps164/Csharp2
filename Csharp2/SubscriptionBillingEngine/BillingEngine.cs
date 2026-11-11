using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class BillingEngine
    {
        public event Action<User> Subscriptioenxtension;
        public event Action<User, int> NoCharges;

        public void GDF(User user, int discount, Func<User, int, int> discountRules, int debitAmount) // абстрактно в Program: discountRules(user1, b => b.)
        {
            if(discountRules(user, discount) >= user.CurrentBalance)
            {
                user.CurrentBalance -= debitAmount;
                user.Status = "Активна";
                Subscriptioenxtension?.Invoke(user);
            } else
            {
                user.Status = "Неактивна";
                NoCharges?.Invoke(user, user.CurrentBalance - discount);
            }
        }
    }
}
