using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.DelegatesAndEvents
{

    /*
        События(enent) не могут существовать без делегатов, т.к. они явл оберткой для него
    */

    public delegate void Handler(string alpha, int beta);

    internal class Events
    {

        public static event Handler Stuck;

        public void Main()
        {
            Stuck += ShowPrice;

            Stuck("Text", 100);

            Console.ReadLine();
        }

        public static void ShowPrice(string alpha, int beta)
        {
            Console.WriteLine($"alpha: {alpha}, beta: {beta}");
        }
    }
}
}
