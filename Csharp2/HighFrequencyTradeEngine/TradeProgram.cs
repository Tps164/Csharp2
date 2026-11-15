using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.HighFrequencyTradeEngine
{
    internal class TradeProgram
    {
        public static void TradeMain()
        {
            TradingEngine tradingEngine = new();
            NotificationService notificationService = new();
            ComplianceAndFinMonitor complianceAndFinMonitor = new();
            FeeCollector feeCollector = new();

            tradingEngine.SuccessOrder += notificationService.SuccessNotification;
            tradingEngine.SuccessOrder += feeCollector.BrokerProfit;
            tradingEngine.FailureOrder += notificationService.FailedNotification;
            tradingEngine.BlockedOrder += complianceAndFinMonitor.BlockedOrder;

            // могу ли я объявить все ордеры так? как мне потом обращаться к ним чтобы работать с ними через PlacingOrder?
            // чтобы так сделать нужно было изначально делать другую релазиацию метода(чтобы он проходился foreach по списку,
            // и проверял каждый ордер самостоятельно по очереди в списке)?

            //tradingEngine.AddOrders(new Order(1, "Марат", "BTC", 92000, 53000, 1));
            //tradingEngine.AddOrders(new Order(2, "Павел", "ETH", 1000, 33000, 20));
            //tradingEngine.AddOrders(new Order(3, "Тимофей", "BTC", 92000, 1000000, 11000));
            //tradingEngine.AddOrders(new Order(4, "Кирилл", "ETH", -1, 53000, 1000));

            var o1 = new Order(1, "Марат", "BTC", 92000, 53000, 1);
            var o2 = new Order(2, "Павел", "ETH", 1000, 33000, 20);
            var o3 = new Order(3, "Тимофей", "BTC", 92000, 1000000, 11000);
            var o4 = new Order(4, "Кирилл", "ETH", -1, 53000, 1000);

            tradingEngine.PlacingOrder(o1, b =>
            {
                if ((b.CountPromotions * b.BaseCost) > 500000) return 0.015m;
                return 0.03m;
            });
            tradingEngine.PlacingOrder(o2, b =>
            {
                if ((b.CountPromotions * b.BaseCost) > 500000) return 0.015m;
                return 0.03m;
            });
            tradingEngine.PlacingOrder(o3, b =>
            {
                if ((b.CountPromotions * b.BaseCost) > 500000) return 0.015m;
                return 0.03m;
            });
            tradingEngine.PlacingOrder(o4, b =>
            {
                if ((b.CountPromotions * b.BaseCost) > 500000) return 0.015m;
                return 0.03m;
            });

            tradingEngine.FilterOrders(b => b.Status == "Заблокирован");
            tradingEngine.AggregationsOrders(
                b => b.Status == "Заблокирован" && b.Name?.FirstOrDefault() == 'К',
                b => b.BaseCost
            );


            Console.WriteLine($"Количество подозрительных инцидентов: {complianceAndFinMonitor.CountIncidents}");
            Console.WriteLine($"Казначейство брокера заработало: {feeCollector.CommissionsMoney}");
        }
    }
}
