using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Application.Services.Interfaces;

namespace Lead_Triage_NLP.Functions.Endpoints;

public class GetContactRequests
{
    private readonly IContactRequestsAppService _contactRequestAppService;

    public GetContactRequests(IContactRequestsAppService contactRequestAppService)
    {
        _contactRequestAppService = contactRequestAppService;
    }

    [Function("GetContactRequests")]
    public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "contact-requests")] HttpRequestData req)
    {
        var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        response.Headers.Add("Access-Control-Allow-Methods", "GET, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");

        // Handle OPTIONS preflight request
        if (req.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            return response;
        }

        var contactRequests = _contactRequestAppService.GetContactRequests();

        if (contactRequests == null)
        {
            response.WriteAsJsonAsync(Array.Empty<ContactLead>());
            return response;
        }

        response.WriteAsJsonAsync(contactRequests);
        return response;
    }
}
