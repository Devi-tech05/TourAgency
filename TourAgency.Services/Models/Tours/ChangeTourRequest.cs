using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Services.Models.Tours;

public sealed class ChangeTourDto : CreateTourDto
{
    public int Id { get; set; }
}