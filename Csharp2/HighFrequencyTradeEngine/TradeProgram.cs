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

            // 1. Создаем пачку ордеров в списке:
            var ordersToProcess = new List<Order>
            {
                new Order(1, "Марат", "BTC", 92000m, 53000m, 1),
                new Order(2, "Павел", "ETH", 1000m, 33000m, 20),
                new Order(3, "Тимофей", "BTC", 92000m, 1000000m, 11000),
                new Order(4, "Кирилл", "ETH", 100m, 53000m, 1000)
            };

            // 2. Объявляем правила один раз в переменные-делегаты: 
            //что такое переменные-делегаты?
            Func<Order, decimal> feeRule = b => (b.CountPromotions * b.BaseCost) > 500000 ? 0.015m : 0.03m;
            Func<Order, bool> riskRule = b => b.CountPromotions >= 1000 || b.TypeActive == "MONERO";

            // 3. Прогоняем весь пакет циклом:
            foreach (var order in ordersToProcess)
            {
                tradingEngine.PlacingOrder(order, feeRule, riskRule);
            }


            var list1 = tradingEngine.FilterOrders(b => b.Status == "Заблокирован");
            foreach (var el in list1)
            {
                Console.WriteLine($"Ордер #{el.Id} | Трейдер: {el.Name} | Актив: {el.TypeActive} | Статус: {el.Status}");
            }

            tradingEngine.AggregationsOrders(
                b => b.Status == "Заблокирован" && b.Name?.FirstOrDefault() == 'К',
                b => b.BaseCost
            );


            Console.WriteLine($"Количество подозрительных инцидентов: {complianceAndFinMonitor.CountIncidents}");
            Console.WriteLine($"Казначейство брокера заработало: {feeCollector.CommissionsMoney}");
        }
    }
}
