namespace TourAgency.Services.Models.Responses.Tours;

public sealed class TourResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
}
