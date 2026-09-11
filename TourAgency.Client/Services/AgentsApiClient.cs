using System.Net.Http.Json;
using TourAgency.Contracts.Responses.Agents;
using TourAgency.Contracts.Responses.Common;

namespace TourAgency.Client.Services
{
    public class AgentsApiClient
    {
        private readonly HttpClient _http;

        public AgentsApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<PagedResult<AgentSummaryResponse>> FetchAgents(int page = 1, int pageSize = 10)
        {
            var response = await _http.GetAsync($"api/agents?page={page}&pageSize={pageSize}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<PagedResult<AgentSummaryResponse>>() ?? new PagedResult<AgentSummaryResponse>();
        }
    }
}
