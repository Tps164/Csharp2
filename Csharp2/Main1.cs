using Csharp2.MagicShop.MagicShop;
using System;
using System.Collections.Generic;
using System.Text;
using Csharp2.SubscriptionBillingEngine;

namespace Csharp2
{
    internal class Main1
    {
        public static void Main()
        {
            // 1. Биллинг подписок
            //SubscriptionBillingEngine.BillingMain.ProgramMain();

            // 2. Климат-контроль
            // SmartClimateControl.Program.ProgramMain2();

            // 3. Аудит транзакций
            // TransactionAlertEngine.Program.ProgramMain();

            // 4. Магический магазин
            // MagicShop.MagicShop.ArtifactMain.ArtifactMain1();

            // 5. Стратегия (после устранения блокера)
            // Theory.Strategy.StrategyMain.Run();

            // 6. Платформа трейдинга
            HighFrequencyTradeEngine.TradeProgram.TradeMain();
        }
    }
}

