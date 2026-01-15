// using System.Text.Json;
// using Lead_Triage_NLP.Application.Mappers;
// using Lead_Triage_NLP.Application.Models;
// using Lead_Triage_NLP.Domain.Entities;
// using Lead_Triage_NLP.Domain.Repositories;

// namespace Lead_Triage_NLP.Infrastructure.JsonData.Repositories;

// public class ContactRequestRepository : IContactRequestRepository
// {
//     /// <summary>
//     /// Load contact requests from JSON file
//     /// </summary>
//     /// <returns></returns>
//     public ContactRequest[]? LoadContactRequests()
//     {
//         var contactRequestsPath = Path.Combine(AppContext.BaseDirectory, "Data", "contact-requests.json");
//         var contactRequestsJson = File.ReadAllText(contactRequestsPath);
//         var contactRequestsData = JsonSerializer.Deserialize<ContactRequestData>(contactRequestsJson);
//         var contactRequests = ContactRequestMapper.MapToContactRequests(contactRequestsData);

//         return contactRequests;
//     }
// }

