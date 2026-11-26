using System;

namespace Csharp2.ITSupportDispatchHub;

public class CriticalIncident : Incident
{
    public CriticalIncident(string ticketId, string clientName, int sevetity) : base(ticketId, clientName, sevetity)
    {
    }

    public override decimal CalculateResolutionWeight()
    {
        return Sevetity * 2.0m; // увеличенный вес сложности для критических инцидентов
    }
}   
