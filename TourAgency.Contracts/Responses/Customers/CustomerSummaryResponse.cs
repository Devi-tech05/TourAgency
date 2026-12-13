namespace TourAgency.Contracts.Responses.Customers;

public sealed class CustomerSummaryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
}
