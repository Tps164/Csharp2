using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.FlightBookingRefundEngine
{
    internal class PassengerNotification
    {
        public void SuccessfulPurchase(Ticket ticket, decimal amount)
        {
            Console.WriteLine($"Номер билета: {ticket.Id}, сумма списания: {amount}, остаток баланса: {ticket.PassengerBalance}.");
        }

        public void RefusalPurchase(Ticket ticket, decimal amount)
        {
            Console.WriteLine($"Отказано в покупке. На балансе не хватает {amount} рублей.");
        }

        public void TicketRefund(Ticket ticket, decimal fine, decimal amountRefunded)
        {
            Console.WriteLine($"Сумма удерженной неустойки: {fine}, на баланс возвращено: {amountRefunded}");
        }
    }
}
