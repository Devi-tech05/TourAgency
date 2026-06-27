using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities.Entities;

public class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required byte[] PasswordHash { get; set; }

    public SystemColumns SystemColumns { get; set; } = null!;
}