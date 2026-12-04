using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.FlightBookingRefundEngine
{
    internal class AirlineFinancialTreasury
    {
        public decimal TotalRevenue { get; private set; }

        public void AirlineRevenue(Ticket ticket, decimal fine) // не знаю как реализовать, я могу привязать метод сразу к двум службам? чтобы при разном исходе срабатывала определенная служба?
                                                                // просто штрафы мы считаем при одном событии, а стоимость билета с коммисией в другом
        {
            TotalRevenue += ticket.BasePrice + fine;
        }
    }
}
