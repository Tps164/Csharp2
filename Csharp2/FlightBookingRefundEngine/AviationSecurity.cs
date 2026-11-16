using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.FlightBookingRefundEngine
{
    internal class AviationSecurity
    {
        public int BlockedTickets { get; private set; }

        public void Block(Ticket ticket, string msg)
        {
            Console.WriteLine(msg);
        }
    }
}
