using System.Net.Http.Json;
using TourAgency.Contracts.Requests.Orders;
using TourAgency.Contracts.Responses.Orders;

namespace TourAgency.Client.Services
{
    public class OrdersApiClient
    {
        private readonly HttpClient _http;

        public OrdersApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<OrderResponse> CreateOrderAsync(OrderRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/orders", request);

            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? "Couldn't book that tour." : message);
            }

            return (await response.Content.ReadFromJsonAsync<OrderResponse>())!;
        }
    }
}
