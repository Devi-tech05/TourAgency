using TourAgency.Entities.Enums;

namespace TourAgency.Contracts.Responses.Agents;

public sealed class AgentSummaryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string Specialty { get; set; } = null!;
    public EmployeeStatus Status { get; set; }
    public int OrderCount { get; set; }
}
