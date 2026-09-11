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

        public async Task<TourSummaryResponse?> FetchTourById(int id)
        {
            var response = await _http.GetAsync($"api/tours/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TourSummaryResponse>();
            }
            return null;
        }

#pragma warning disable S107
        public async Task<PagedResult<TourSummaryResponse>> FetchFilteredTours(
            string? query, string? region, decimal? maxPrice, int? minDays, int? maxDays,
            int? month, double? minRating, string? sort, int page = 1, int pageSize = 10)
#pragma warning restore S107
        {
            var queryString = new List<string> { $"page={page}", $"pageSize={pageSize}" };

            if (!string.IsNullOrWhiteSpace(query)) queryString.Add($"query={Uri.EscapeDataString(query)}");
            if (!string.IsNullOrWhiteSpace(region)) queryString.Add($"region={Uri.EscapeDataString(region)}");
            if (maxPrice.HasValue) queryString.Add($"maxPrice={maxPrice.Value}");
            if (minDays.HasValue) queryString.Add($"minDays={minDays.Value}");
            if (maxDays.HasValue) queryString.Add($"maxDays={maxDays.Value}");
            if (month.HasValue) queryString.Add($"month={month.Value}");
            if (minRating.HasValue) queryString.Add($"minRating={minRating.Value}");
            if (!string.IsNullOrWhiteSpace(sort)) queryString.Add($"sort={Uri.EscapeDataString(sort)}");

            var response = await _http.GetAsync($"api/tours/search?{string.Join("&", queryString)}");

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
