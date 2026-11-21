using System;

namespace Csharp2.ITSupportDispatchHub;

public class Incident
{
    public string TicketId { get; } // уникальный id записи
    public string ClientName { get; } // имя клиента
    public int Sevetity { get; } // критичность проблемы
    public string Status { get; set; } // статус инцидента

    public void SetStatus(string status)
    {
        Status = status;
    }

    public virtual decimal CalculateResolutionWeight()
    {
        return Sevetity * 1.5m; // базовая формула расчета веса сложности
    }

    public Incident(string ticketId, string clientName, int sevetity, string status)
    {
        if(ticketId == null && ticketId == "" && clientName == null && clientName == "")
        {
            throw new ArgumentException("ticketId and clientName cannot be null or empty.");
        }
        TicketId = ticketId;
        ClientName = clientName;
        Sevetity = sevetity;
        Status = status;
    }
}
