using System;

namespace Csharp2.ITSupportDispatchHub;

public class SupportHub
{
    Queue<Incident> incidentQueue = new Queue<Incident>();
    HashSet<string> trackingNumber = new HashSet<string>();
    Dictionary<int, SupportEngineer> engineers = new Dictionary<int, SupportEngineer>();
    List<Incident> archivedIncidents = new List<Incident>();

    event Action<Incident, SupportEngineer>? IncidentAssigned; // успешное назначение инцидента инженеру
    event Action<Incident, string>? IncidentEscalated; // отказ в назначении инцидента

    public void RegisterEngineer(SupportEngineer engineer)
    {
        if(engineers.ContainsKey(engineer.Id))
        {
            throw new ArgumentException($"Engineer with ID {engineer.Id} is already registered.");
        }
        engineers.Add(engineer.Id, engineer);
    }

}
