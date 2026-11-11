using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class Subscription : User
    {
        public Subscription(int id, string name, int baseCost, int currentBalance) 
            : base(id, name, baseCost, currentBalance) {}
    }
}
