namespace TourAgency.Contracts.Requests.Tours
{
    public sealed class TourSearchRequest
    {
        public string? Query { get; set; }
        public string? Region { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinDays { get; set; }
        public int? MaxDays { get; set; }
        public int? Month { get; set; }
        public double? MinRating { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
