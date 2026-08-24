namespace TourAgency.Client.Services
{
    public class ToursApiClient
    {
        private readonly HttpClient _http;

        public ToursApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<TourSummaryResponse>> SearchToursAsync(string destination, DateTime? date)
        {
        }

    }
}
