using System.Net.Http.Json;
using TourAgency.Contracts.Responses.Common;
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

        public async Task<PagedResult<TourSummaryResponse>> FetchActiveTours(int page = 1, int pageSize = 10)
        {
            var response = await _http.GetAsync($"api/tours?page={page}&pageSize={pageSize}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<PagedResult<TourSummaryResponse>>() ?? new PagedResult<TourSummaryResponse>();
        }

        public async Task<PagedResult<TourSummaryResponse>> FetchAllTours(int page = 1, int pageSize = 10)
        {
            var response = await _http.GetAsync($"api/tours/all?page={page}&pageSize={pageSize}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<PagedResult<TourSummaryResponse>>() ?? new PagedResult<TourSummaryResponse>();
        }

        public async Task ActivateTourAsync(int id)
        {
            var response = await _http.PostAsync($"api/tours/{id}/activate", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeactivateTourAsync(int id)
        {
            var response = await _http.PostAsync($"api/tours/{id}/deactivate", null);
            response.EnsureSuccessStatusCode();
        }
    }
}
