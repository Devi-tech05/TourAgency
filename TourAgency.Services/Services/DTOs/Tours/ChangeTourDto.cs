using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Services.Services.DTOs.Tours;

public sealed class ChangeTourDto : CreateTourDto
{
    public int Id { get; set; }
}