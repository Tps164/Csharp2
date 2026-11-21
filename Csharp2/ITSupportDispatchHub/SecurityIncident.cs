using System;

namespace Csharp2.ITSupportDispatchHub;

public class SecurityIncident : Incident
{
    public int ThreatLevel { get; } // уровень угрозы безопасности

    public SecurityIncident(string ticketId, string clientName, int sevetity, string status, int threatLevel) : base(ticketId, clientName, sevetity, status)
    {
        if(threatLevel < 1 || threatLevel > 3)
        {
            throw new ArgumentException("Threat level must be between 1 and 5.");
        }

        ThreatLevel = threatLevel;
    }

    public override decimal CalculateResolutionWeight()
    {
        return Sevetity * 5.0m; // увеличенный вес сложности для инцидентов безопасности
    }
}
