using System;

namespace Csharp2.ITSupportDispatchHub;

public class Incident
{
    public string TicketId { get; } // уникальный id записи
    public string ClientName { get; } // имя клиента
    public int Sevetity { get; } // критичность проблемы
    public string Status { get; set; } // статус инцидента

    public void SetStatus(string newStatus)
    {
        Status = newStatus;
    }

    public virtual decimal CalculateResolutionWeight()
    {
        return Sevetity * 1.5m; // базовая формула расчета веса сложности
    }

    public Incident(string ticketId, string clientName, int sevetity)
    {
        if (ticketId == null && ticketId == "" && clientName == null && clientName == "")
        {
            throw new ArgumentException("ticketId and clientName cannot be null or empty.");
        }

        if (sevetity < 1 || sevetity > 5)
        {
            throw new ArgumentException("Sevetity must be between 1 and 5.");
        }

        TicketId = ticketId;
        ClientName = clientName;
        Sevetity = sevetity;
        Status = "New"; // по умолчанию статус инцидента "Новый"
    }
}
