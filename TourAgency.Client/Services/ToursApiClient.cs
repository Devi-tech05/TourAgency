using System.Net.Http.Json;
using TourAgency.Contracts.Responses.Tours;

namespace TourAgency.Client.Services
{
    public class ToursApiClient
    {
        private readonly HttpClient _http;

        public ToursApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<TourSummaryResponse>> FetchActiveTours()
        {
            var response = await _http.GetAsync("api/tours");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<TourSummaryResponse>>() ?? new List<TourSummaryResponse>();
        }
    }
}
