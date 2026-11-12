using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class Analytics
    {
        public List<User> UserFiltering(List<User> users, Func<User, bool> filter)
        {
            return users.Where(filter).ToList();
        }

        public int CalculationTotalBalance(List<User> users, Func<User, bool> filter)
        {
            return users.Where(filter).Select(b => b.CurrentBalance).Sum();
        }
    }
}
