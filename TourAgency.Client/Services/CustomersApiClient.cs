using System.Net.Http.Json;
using TourAgency.Contracts.Responses.Common;
using TourAgency.Contracts.Responses.Customers;
using TourAgency.Contracts.Responses.Orders;

namespace TourAgency.Client.Services
{
    public class CustomersApiClient
    {
        private readonly HttpClient _http;

        public CustomersApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<PagedResult<CustomerSummaryResponse>> FetchCustomers(int page = 1, int pageSize = 10)
        {
            var response = await _http.GetAsync($"api/customers?page={page}&pageSize={pageSize}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<PagedResult<CustomerSummaryResponse>>() ?? new PagedResult<CustomerSummaryResponse>();
        }

        public async Task<List<OrderSummaryResponse>> FetchCustomerOrders(int customerId)
        {
            var response = await _http.GetAsync($"api/customers/{customerId}/orders");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<OrderSummaryResponse>>() ?? [];
        }
    }
}
