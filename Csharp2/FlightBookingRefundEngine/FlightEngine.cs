using Csharp2.SubscriptionBillingEngine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Csharp2.FlightBookingRefundEngine
{
    internal class FlightEngine
    {
        List<Ticket> tickets = new();

        public event Action<Ticket, decimal>? BookingSucceeded; // Передает: объект билета и списанную сумму с учетом сборов
        public event Action<Ticket, decimal>? BookingFailed; // Передает: объект билета и точную сумму нехватки средств
        public event Action<Ticket, decimal, decimal>? RefundProcessed; // Передает: объект билета, сумму удержанного штрафа и сумму, фактически возвращенную на баланс
        public event Action<Ticket, string>? SecuriryIntervantion; // Передает: объект билета и строковую причину аннулирования

        // Регистрация:

        public void AddTicket(Ticket ticket)
        {
            tickets.Add(ticket);
        }

        // Покупка билета:

        public void BuyingTicket(Ticket ticket, Func<Ticket, decimal> calculation, Func<Ticket, bool> predicate) // делегат расчета сервисного сбора, и предикат допуска к рейсу
        {
            if (predicate(ticket) == false)
            {
                ticket.StatusTicket = "Анулирован службой безопасности";
                SecuriryIntervantion?.Invoke(ticket, "Анулирован службой безопасности. Списание средст отменено");
            }

            decimal finalCost = ticket.BasePrice + calculation(ticket);

            if (ticket.PassengerBalance < finalCost)
            {
                ticket.StatusTicket = "Отказано. На балансе недостаточно средст";
                BookingFailed?.Invoke(ticket, finalCost - ticket.PassengerBalance);
            }
            else
            {
                ticket.PassengerBalance -= finalCost;
                ticket.StatusTicket = "Забронирован";
                BookingSucceeded?.Invoke(ticket, finalCost);
            }
        }

        // Возврат билета:

        public void TicketRefund(Ticket ticket, Func<Ticket, decimal> fineCalculation)
        {
            decimal fine = fineCalculation(ticket);

            if (fine > ticket.BasePrice)
            {
                fine = ticket.BasePrice;
            }

            decimal amountRefunded = ticket.BasePrice - fine;
            ticket.PassengerBalance = +amountRefunded;
            ticket.StatusTicket = "Возвращен";
            RefundProcessed?.Invoke(ticket, fine, amountRefunded);

        }

        // Аналитические методы ядра(только LINQ) :

        public List<Ticket> FilterTickets(Func<Ticket, bool> filter)
        {
            return tickets.Where(filter).ToList();
        }

        public decimal Aggregation(Func<Ticket, bool> filter, Func<Ticket, decimal> selector)
        {
            return tickets.Where(filter).Select(selector).Sum();
        }
    }
}
