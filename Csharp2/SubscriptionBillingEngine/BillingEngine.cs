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

        // как этот метод будет работать в программ?? (что будет передавать в discountRules
        public void ProcessSubscription(User user, Func<User, decimal> discountRules) // , decimal discount) // абстрактно в Program: discountRules(user1, b => b.)
        {
            //decimal finalCost = CalculatePrice(user, discount);

            decimal finalCost = discountRules(user);

            if (user.CurrentBalance >= finalCost)
            {
                user.CurrentBalance -= finalCost;
                user.IsActive = true;
                SubscriptionRenewed?.Invoke(user, finalCost); // что будет с этим? все методы которые слушают событие SubscriptionRenewed, вызовуться, с этими аргументами?
            }
            else
            {
                user.IsActive = false;
                ChargeFailed?.Invoke(user, finalCost - user.CurrentBalance);
            }
        }

        //public decimal CalculatePrice(User user, decimal discount)
        //{
        //    if(discount < 0 || discount > 100)
        //    {
        //        throw new ArgumentException();
        //    }
        //    return (user.BaseCost * (100 - discount)) / 100;
        //}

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
