using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SubscriptionBillingEngine // как в терминале перейти на SubscriptionBillingEngine? если я в Csharp2?
{
    internal class BillingMain
    {
        public static void ProgramMain()
        {
            BillingEngine billingEngine = new BillingEngine();
            FinancialAnalytics financialAnalytics = new FinancialAnalytics();
            SendingNotifications sendingNotifications = new SendingNotifications();

            billingEngine.SubscriptionRenewed += sendingNotifications.ReplenishmentSuccess; // удачное списание подписка метода
            billingEngine.ChargeFailed += sendingNotifications.LackOfFunds; // подписка метода на неудачное списание
            billingEngine.SubscriptionRenewed += financialAnalytics.СountTotalAmount;

            //billingEngine.AddUser(new User(1, "Коля", 100, 75));
            //billingEngine.AddUser(new User(2, "Никита", 700, 350));
            //billingEngine.AddUser(new User(3, "Влад", 32, 100));
            //billingEngine.AddUser(new User(4, "Саша", 50, 50));

            var user1 = new User(1, "Коля", 1500m, 75);
            var user2 = new User(2, "Никита", 700m, 350m);
            var user3 = new User(3, "Влад", 32m, 100m);
            var user4 = new User(4, "Саша", 50m, 50m);

            // тоесть когда вызывается событие все методы подписанные на него вызываются в этими параметрами?? и че с ними происходит после этого? это прикольно

            billingEngine.AddUser(user1);
            billingEngine.AddUser(user2);
            billingEngine.AddUser(user3);
            billingEngine.AddUser(user4);

            // мне кажется метод написан не верно,
            // я не понимаю что должно быть в методе(для чего он),
            // и что должно делать правило? не подсказывай реализацию, помоги понять

            billingEngine.ProcessSubscription(user1, u =>
            {
                if (u.BaseCost > 1000)
                {
                    return u.BaseCost * 0.8m; // скидка 20%
                }
                return u.BaseCost; // без скидки
            });
            billingEngine.ProcessSubscription(user2, u =>
            {
                if (u.BaseCost > 1000)
                {
                    return u.BaseCost * 0.8m; // скидка 20%
                }
                return u.BaseCost; // без скидки
            });
            billingEngine.ProcessSubscription(user3, u =>
            {
                if (u.BaseCost > 1000)
                {
                    return u.BaseCost * 0.8m; // скидка 20% // а че значит 0.8m? в каком формате идут числа в decimal? и че значит m
                }
                return u.BaseCost; // без скидки
            });
            billingEngine.ProcessSubscription(user4, u =>
            {
                if (u.BaseCost > 1000)
                {
                    return u.BaseCost * 0.8m; // скидка 20%
                }
                return u.BaseCost; // без скидки
            });


            var filter1 = billingEngine.UserFiltering(b => b.IsActive == false);
            var filter2 = billingEngine.CalculationTotalBalance(b => b.IsActive == true);

            Console.WriteLine($"Список заблокированных пользователей: ");
            foreach (var el in filter1)
            {
                Console.WriteLine($"Пользователь: {el.Name}");
            }

            Console.WriteLine($"Итоговый баланс пользователей с подписой: {filter2}");

            Console.WriteLine($"Собрано средств за биллинг: {financialAnalytics.TotalAmount}");
        }

    }
}
