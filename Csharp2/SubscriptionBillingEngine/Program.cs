using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine
{
    internal class Program
    {
        public static void ProgramMain()
        {
            BillingEngine billingEngine = new BillingEngine();
            FinancialAnalytics financialAnalytics = new FinancialAnalytics();
            SendingNotifications sendingNotifications = new SendingNotifications();

            billingEngine.SubscriptionRenewed += sendingNotifications.ReplenishmentSuccess;
            billingEngine.SubscriptionRenewed += sendingNotifications.LackOfFunds;

            //billingEngine.AddUser(new User(1, "Коля", 100, 75));
            //billingEngine.AddUser(new User(2, "Никита", 700, 350));
            //billingEngine.AddUser(new User(3, "Влад", 32, 100));
            //billingEngine.AddUser(new User(4, "Саша", 50, 50));

            var user1 = new User(1, "Коля", 100, 75);
            var user2 = new User(2, "Никита", 700, 350);
            var user3 = new User(3, "Влад", 32, 100);
            var user4 = new User(4, "Саша", 50, 50);

            billingEngine.AddUser(user1);
            billingEngine.AddUser(user2);
            billingEngine.AddUser(user3);
            billingEngine.AddUser(user4);

            billingEngine.ProcessSubscription(user1, b => b.BaseCost > 1000); // мне кажется метод написан не верно,
            billingEngine.ProcessSubscription(user2, b => b.BaseCost > 1000); // я не понимаю что должно быть в методе(для чего он),
            billingEngine.ProcessSubscription(user3, b => b.BaseCost > 1000); // и что должно делать правило? не подсказывай реализацию, помоги понять
            billingEngine.ProcessSubscription(user4, b => b.BaseCost > 1000);

            billingEngine.UserFiltering(b => b.IsActive == false);
            billingEngine.CalculationTotalBalance(b => b.IsActive == false);

            financialAnalytics.СountTotalAmount();

        }

    }
}
