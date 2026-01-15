using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Lead_Triage_NLP.Application.Services.Interfaces;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace Lead_Triage_NLP.Functions.Endpoints;

public class UpdateContactLeadArchiveStatus
{
    private readonly IContactLeadsAppService _contactLeadAppService;
    private readonly IMemoryCache _cache;
    private const string CacheKeyPrefix = "ContactLeads";

    public UpdateContactLeadArchiveStatus(
        IContactLeadsAppService contactLeadAppService,
        IMemoryCache cache)
    {
        _contactLeadAppService = contactLeadAppService;
        _cache = cache;
    }

    [Function("UpdateContactLeadArchiveStatus")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", "options", Route = "contact-leads/{id}/archive")] HttpRequestData req,
        string id)
    {
        // Handle OPTIONS preflight request
        if (req.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(System.Net.HttpStatusCode.OK);
            AddCorsHeaders(optionsResponse);
            return optionsResponse;
        }

        try
        {
            // Validate the ID
            if (!Guid.TryParse(id, out var contactLeadId))
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                AddCorsHeaders(response);
                await response.WriteAsJsonAsync(new { error = "Invalid contact lead ID format" });
                return response;
            }

            // Parse the request body
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(requestBody))
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                AddCorsHeaders(response);
                await response.WriteAsJsonAsync(new { error = "Request body is required" });
                return response;
            }

            var updateRequest = JsonSerializer.Deserialize<UpdateArchiveStatusRequest>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (updateRequest == null)
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                AddCorsHeaders(response);
                await response.WriteAsJsonAsync(new { error = "Invalid request body" });
                return response;
            }

            // Update the archive status
            var success = await _contactLeadAppService.UpdateArchiveStatusAsync(contactLeadId, updateRequest.IsArchived);

            if (!success)
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
                AddCorsHeaders(response);
                await response.WriteAsJsonAsync(new { error = $"Contact lead with ID {contactLeadId} not found" });
                return response;
            }

            // Invalidate all contact leads cache entries since data has changed
            InvalidateContactLeadsCache();

            var successResponse = req.CreateResponse(System.Net.HttpStatusCode.OK);
            AddCorsHeaders(successResponse);
            await successResponse.WriteAsJsonAsync(new
            {
                message = $"Archive status updated successfully",
                id = contactLeadId,
                isArchived = updateRequest.IsArchived
            });
            return successResponse;
        }
        catch (JsonException ex)
        {
            var response = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
            AddCorsHeaders(response);
            await response.WriteAsJsonAsync(new { error = $"Invalid JSON format: {ex.Message}" });
            return response;
        }
        catch (Exception ex)
        {
            var response = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
            AddCorsHeaders(response);
            await response.WriteAsJsonAsync(new { error = $"An error occurred: {ex.Message}" });
            return response;
        }
    }

    private void AddCorsHeaders(HttpResponseData response)
    {
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        response.Headers.Add("Access-Control-Allow-Methods", "PATCH, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
    }

    private void InvalidateContactLeadsCache()
    {
        // Clear all cache entries by compacting the cache
        // This is a workaround since IMemoryCache doesn't have a Clear method
        if (_cache is MemoryCache memoryCache)
        {
            memoryCache.Compact(1.0); // Remove 100% of cache entries
        }
        else
        {
            // Fallback: just remove the "All" cache entry
            _cache.Remove($"{CacheKeyPrefix}_All");
        }
    }

    private class UpdateArchiveStatusRequest
    {
        public bool IsArchived { get; set; }
    }
}
