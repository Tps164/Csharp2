using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class FinancialAnalytics
    {
        public int TotalAmount { get; private set; }

        public void СountTotalAmount(User user)
        {
            TotalAmount =+ user.CurrentBalance;
        }


    }
}
