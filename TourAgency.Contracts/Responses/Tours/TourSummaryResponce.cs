namespace TourAgency.Contracts.Responses.Tours;

public sealed record TourSummaryResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public List<TourStopResponse> Stops { get; set; } = [];
}

public sealed record TourStopResponse
{
    public int Days { get; set; }
    public int Sequence { get; set; }
    public string CityName { get; set; } = null!;
    public string CountryName { get; set; } = null!;
    public string? HotelName { get; set; }
}
