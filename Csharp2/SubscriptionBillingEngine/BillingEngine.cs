using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class BillingEngine
    {
        public event Action<User, decimal>? SubscriptionRenewed; // (передает юзера и списанную сумму)
        public event Action<User, decimal>? ChargeFailed; // (передает юзера и сумму нехватки)

        private List<User> _users = new();

        public void AddUser(User user)
        {
            _users.Add(user);
        }

        // Метод списания

        public void ProcessSubscription(User user, Func<User, decimal, decimal> discountRules, decimal finalCost) // абстрактно в Program: discountRules(user1, b => b.)
        {
            if(user.CurrentBalance >= finalCost)
            {
                user.CurrentBalance -= finalCost;
                user.IsActive = true;
                SubscriptionRenewed?.Invoke(user, finalCost);
                //discountRules(user, finalCost);
            } else
            {
                user.IsActive = false;
                ChargeFailed?.Invoke(user, finalCost - user.CurrentBalance);
            }
        }

        // Методы фильтрации

        public List<User> UserFiltering(Func<User, bool> filter)
        {
            return _users.Where(filter).ToList();
        }

        public decimal CalculationTotalBalance(Func<User, bool> filter)
        {
            return _users.Where(filter).Select(b => b.CurrentBalance).Sum();
        }

    }
}
