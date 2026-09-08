namespace TourAgency.Contracts.Responses.Users;

public sealed class UserProfileResponse
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? PersonalId { get; set; }
    public DateTime? DoB { get; set; }
}
