using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Services.Models.Tours;

public sealed class ChangeTourRequest : CreateTourRequest
{
    public int Id { get; set; }
}