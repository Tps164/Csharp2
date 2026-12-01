// using System;

// namespace Csharp2.ITSupportDispatchHub;

// public class SupportHub
// {
//     Queue<Incident> incidentQueue = new Queue<Incident>(); // очередь входящих тикетов
//     HashSet<string> trackingNumber = new HashSet<string>(); // журнал трек номеров TicketId(для проверки уникальности)
//     Dictionary<int, SupportEngineer>? engineers = new Dictionary<int, SupportEngineer>(); // реестр инженеров для поиска по id
//     List<Incident> archivedIncidents = new List<Incident>(); // архив распределенных инцидентов

//     public event Action<Incident, SupportEngineer>? IncidentAssigned; // успешное назначение инцидента инженеру
//     public event Action<Incident, string>? IncidentEscalated; // отказ в назначении инцидента

//     public void RegisterEngineer(SupportEngineer engineer)
//     {
//         if(engineers.ContainsKey(engineer.Id))
//         {
//             throw new ArgumentException($"Engineer with ID {engineer.Id} is already registered.");
//         }
//         engineers.Add(engineer.Id, engineer);
//     }

//     public void EnqueueIncident(Incident incident)
//     {
//         if(!trackingNumber.Contains(incident.TicketId))
//         {
//             throw new InvalidOperationException("Такой TicketId, уже существует!");
//         }

//         trackingNumber.Add(incident.TicketId);
//         incidentQueue.Enqueue(incident);
//     }

//     public void DispatchNext(Func<SupportEngineer, Incident, bool> qualificationRule)
//     {
//         if(incidentQueue.Dequeue())
//         {
            
//         } else
//         {
//             incidentQueue.Dequeue();
            
//             int i = 0;
            
//             var b = engineers.Where(qualificationRule).Min(b => b.CurrentWorkload);

//             if(b.CanTakeIncident() = true)
//             {
//                 b.AssignIncident();
//                 b.Status = "In Progress";
//                 // где взять инцидент? мы должны его передавать в параметрах? но его забирает делегат.. я уже неделю не кодил на c#,
//                 // уставал после учебы(куратор дает много заданий)
//                 IncidentAssigned?.Invoke(Incident incident); // заглушка
//             } else
//             {
//                 b.Status = "Escalated";
//                 IncidentEscalated(Incident incident, "Нет доступных инженеров с достаточной квалификацией или лимитом нагрузки"); // заглушка
//             }
//         }
//     }

//     public List<Incident> GetIncidentsByStatus(string status)
//     {
//         archivedIncidents.Where(b => b.Status == status);
//     }

//     public decimal GetAvarageWorkload()
//     {
//         engineers.Select(b => b.CurrentWorkload).Avarage(); // как работать с дикшионари linq?
//     }
// }
