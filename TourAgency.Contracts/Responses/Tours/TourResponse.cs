namespace TourAgency.Contracts.Responses.Tours;

public sealed class TourResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
}
