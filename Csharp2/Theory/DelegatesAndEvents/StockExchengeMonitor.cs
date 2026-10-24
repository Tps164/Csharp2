using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.DelegatesAndEvents
{

    // пример(так и ни че не понял)

    internal class StockExchengeMonitor
    {
        public delegate void PriceChange(int price);

        public PriceChange PriceChangeHandler { get; set; }

        public void Start()
        {
            while (true)
            {
                int bankOfAmericaPrice = (new Random()).Next(100); // Linq?

                PriceChangeHandler(bankOfAmericaPrice);
                Thread.Sleep(2000); // ждем 2 сек и вновь опрашиваем
            }
        }

        public static void Main(string[] args)
        {
            StockExchengeMonitor stockExchengeMonitor = new StockExchengeMonitor();

            stockExchengeMonitor.PriceChangeHandler = ShowPrice;
            stockExchengeMonitor.Start();

        }

        public static void ShowPrice(int price)
        {
            Console.WriteLine($"New price is: {price}");
        }
    }
}
